# Motorcycle Rental Manager

API REST para gerenciamento de aluguel de motos e entregadores.

## Como rodar

```bash
docker-compose up --build
```

- API: http://localhost:8080
- Swagger: http://localhost:8080/swagger
- RabbitMQ Management: http://localhost:15672 (guest/guest)
- MinIO Console: http://localhost:9001 (minioadmin/minioadmin123)

---

## System Design

### Visão geral

```
Cliente HTTP
     ↓
  API Layer          (Controllers, Middleware, DTOs)
     ↓
  Application Layer  (Handlers, Validators, CQRS)
     ↓
  Domain Layer       (Entidades, Regras de Negócio)
     ↓
  Infrastructure     (Postgres, MongoDB, RabbitMQ, MinIO)
```

A arquitetura segue **Clean Architecture** — as dependências sempre apontam para dentro. O Domain não conhece nada das camadas externas. A Infrastructure implementa as interfaces definidas pelo Domain.

---

### Fluxo de cadastro de moto

```
POST /motos
  → CreateMotorcycleCommandHandler
      → valida placa única no Postgres
      → Motorcycle.Create() ← regra de negócio no Domain
      → Postgres.Save()
      → RabbitMQ.Publish(MotorcycleRegisteredEvent)

[Background — mesmo processo]
  → MassTransit listener
      → Motorcycle2024NotificationConsumer
          → if (year == 2024) MongoDB.Save(notification)
```

O consumer roda como `IHostedService` dentro do mesmo processo da API, gerenciado pelo MassTransit. Não é um serviço separado.

---

### Fluxo de locação

```
POST /locacao
  → CreateRentalCommandHandler
      → busca entregador por identificador
      → driver.IsEligibleToRent() ← regra no Domain (só tipo A ou AB)
      → busca moto por identificador
      → Rental.Create() ← datas e taxas calculadas no Domain
      → Postgres.Save()

PUT /locacao/{id}/devolucao
  → ReturnMotorcycleCommandHandler
      → rental.CalculateTotalCost(returnDate) ← cálculo de multa no Domain
      → rental.SetReturnDate()
      → Postgres.Update()
```

---

### Bancos de dados

| Banco | Uso | Por quê |
|---|---|---|
| **PostgreSQL** | motos, entregadores, locações | dados relacionais, transações, integridade referencial |
| **MongoDB** | notificações de motos 2024 | documento JSON, schema flexível, sem necessidade de joins |
| **MinIO** | imagens de CNH | arquivos binários não pertencem ao banco relacional |

A notificação de moto 2024 vai pro MongoDB porque é **dado de negócio** — a empresa precisa consultar, gerar relatório, auditar. Não é observabilidade (log/trace), é informação que pertence ao sistema.

---

### Mensageria — RabbitMQ

O evento `MotorcycleRegisteredEvent` é publicado via RabbitMQ em vez de salvar direto no MongoDB por três motivos:

1. **Desacoplamento** — se o MongoDB cair, o cadastro da moto não é afetado
2. **Retry automático** — MassTransit reprocessa mensagens com falha
3. **Fanout** — o mesmo evento pode ser consumido por múltiplos consumers independentes:

```
MotorcycleRegisteredEvent (Exchange Fanout)
  → Motorcycle2024NotificationConsumer  ← salva no MongoDB
  → MotorcycleAnalyticsConsumer         ← métricas de negócio
  → MotorcycleEmailNotificationConsumer ← notificação por email
```

Equivalente AWS: SNS (exchange) + SQS (filas) + Lambda/ECS (consumers).

**Limitação atual:** não há Outbox Pattern. Se o RabbitMQ cair após o `SaveChanges` no Postgres, a moto é salva mas o evento se perde. A solução seria persistir o evento na mesma transação do Postgres e publicar de forma assíncrona.

---

### Armazenamento de imagens — MinIO

MinIO é um object storage S3-compatível. A imagem de CNH é convertida de base64, detectado o content-type pelos magic bytes (`0x89 0x50 0x4E 0x47` = PNG) e enviada como stream.

```
POST /entregadores/{id}/cnh
  → base64 → bytes → detecta PNG/BMP
  → MinIO.PutObject(bucket, fileName, stream)
  → retorna path: "driver-licenses/{id}-cnh.png"
  → path salvo no Postgres (não a imagem)
```

Em produção substituiria o MinIO por **Amazon S3** — mesma interface, zero mudança de código.

---

## Arquitetura — CQRS com MediatR

Comandos (escrita) e Queries (leitura) são separados. Cada operação tem seu próprio handler.

```
Commands → alteram estado → POST, PUT, DELETE
Queries  → leem estado   → GET
```

O pipeline do MediatR executa o `ValidationBehavior` antes de todo handler — as validações rodam automaticamente sem o handler precisar chamar nada.

```
Request → ValidationBehavior → Handler → Response
               ↓ falhou
          ValidationException → Middleware → 400 Bad Request
```

---

## Regras de negócio — onde vivem

As regras vivem no **Domain**, não nos handlers. Os handlers são orquestração pura.

```csharp
// Domain — regra de negócio
public decimal CalculateTotalCost(DateOnly returnDate)
{
    if (returnDate < ExpectedEndDate) return CalculateEarlyReturnCost(returnDate);
    if (returnDate > ExpectedEndDate) return CalculateLateReturnCost(returnDate);
    return Plan * DailyRate;
}

// Handler — orquestração
var totalCost = rental.CalculateTotalCost(request.ReturnDate); // chama a regra
rental.SetReturnDate(request.ReturnDate);
await rentalRepository.UpdateAsync(rental, ct);                // persiste
```

Exceção: validação de unicidade (placa, CNPJ, CNH) fica no handler porque precisa de I/O. Em DDD estrito seria um Domain Service.

---

## Ciclo de vida das dependências

| Lifetime | Usado em | Por quê |
|---|---|---|
| **Singleton** | `MongoClient`, `MinioClient` | gerenciam connection pool, thread-safe, caro recriar |
| **Scoped** | Repositórios, `AppDbContext`, `IStorageService` | um contexto por requisição, DbContext rastreia entidades |
| **Transient** | Handlers, Validators | stateless, criados e descartados a cada uso |

Regra: nunca injete um serviço de vida mais curta dentro de um de vida mais longa. Singleton não pode receber Scoped — o ASP.NET Core detecta e lança exception em Development.

---

## I/O-bound vs CPU-bound

**I/O-bound** — espera algo externo. Thread é liberada com `async/await`:
```csharp
await motorcycleRepository.AddAsync(motorcycle, ct); // espera Postgres
await messagePublisher.PublishAsync(evento, ct);      // espera RabbitMQ
```

**CPU-bound** — o processo faz o trabalho. Thread fica ocupada:
```csharp
rental.CalculateTotalCost(returnDate); // cálculo em memória — síncrono
```

Por isso `CalculateTotalCost` não é async — não tem nada externo para esperar. Adicionar async sem I/O seria ruído sem benefício.

---

## Observabilidade

### Logs — Serilog

Produz logs estruturados. O destino muda por ambiente:

```csharp
.WriteTo.Console()       // desenvolvimento
.WriteTo.Datadog(apiKey) // produção
```

Níveis utilizados: `Information` para fluxo normal, `Warning` para regras violadas, `Error` para exceções não tratadas.

### Métricas

Não implementado. Em produção adicionaria via OpenTelemetry:

```
requests por segundo, tempo de resposta, taxa de erro  ← infraestrutura
motos cadastradas por hora, locações ativas            ← negócio
```

Ferramentas: Prometheus + Grafana (self-hosted) ou Datadog Metrics (gerenciado).

### Trace

Não implementado. Em produção permitiria ver o tempo de cada etapa de uma requisição:

```
POST /motos total: 65ms
  → handler: 2ms
  → Postgres: 45ms  ← gargalo aqui
  → RabbitMQ: 8ms
```

Ferramentas: Datadog APM, Jaeger, AWS X-Ray.

---

## Testes

```bash
dotnet test
```

44 testes unitários cobrindo as entidades do Domain:

| Entidade | Casos testados |
|---|---|
| `Motorcycle` | criação, normalização de placa, guards |
| `DeliveryDriver` | elegibilidade por tipo de CNH, guards |
| `Rental` | cálculo de custo no prazo, antecipado (multa 20%/40%), com atraso (R$50/dia) |

Os repositórios e handlers não têm testes unitários intencionalmente — repositórios são wrappers do EF Core (testar seria testar o framework), handlers são orquestração pura (o valor está nos testes de integração com banco real).

---

## Estrutura do projeto

```
src/
├── MotorcycleRentalManager.Api
│   ├── Controllers/
│   ├── Middleware/        (ExceptionHandlingMiddleware)
│   ├── Requests/          (DTOs de entrada)
│   └── Responses/         (DTOs de saída)
├── MotorcycleRentalManager.Application
│   ├── Common/Behaviors/  (ValidationBehavior)
│   ├── Motorcycles/       (Commands + Queries)
│   ├── DeliveryDrivers/   (Commands)
│   └── Rentals/           (Commands + Queries)
├── MotorcycleRentalManager.Domain
│   ├── Entities/          (Motorcycle, DeliveryDriver, Rental)
│   ├── Events/            (MotorcycleRegisteredEvent)
│   ├── Exceptions/        (DomainException, NotFoundException)
│   └── Interfaces/        (Repositories, Services)
└── MotorcycleRentalManager.Infrastructure
    ├── Messaging/         (RabbitMqPublisher, Consumers)
    ├── MongoDB/           (MotorcycleNotificationRepository)
    ├── Persistence/       (AppDbContext, Repositories, Migrations)
    └── Storage/           (MinioStorageService)

tests/
└── MotorcycleRentalManager.UnitTests
    └── Domain/            (MotorcycleTests, DeliveryDriverTests, RentalTests)
```
