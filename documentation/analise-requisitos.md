# Lista de Requisitos

- [x] Backend em ASP.NET Core (versão 9.0 / target net9.0).
- [x] Banco relacional MariaDB com Entity Framework Core (Code First) e migrations em `backend/Migrations`.
- [x] API RESTful exposta para o frontend (endpoints documentados em `documentation/api.md`).
- [x] Segregação de responsabilidades / camadas claras:
  - [x] Apresentação/UI: Frontend Vue (pasta `frontend/`).
  - [x] Controllers (Presentation): `backend/Controllers`.
  - [x] Application/Serviço: `backend/Application/Services` (Orders, Reservations, Auth).
  - [x] Domínio/Negócio: Entidades em `backend/Models` e DTOs em `backend/Requests`.
  - [x] Infraestrutura/Persistência: `backend/Models/DemoDbContext`, `backend/Infrastructure/Repositories`, `backend/Migrations`, `appsettings*.json`.
- [x] Padrão Repository Pattern (preferencial): implementado com `IGenericRepository` + `GenericRepository` e injeção no DI.

Observação
- Documentação de arquitetura e API disponível em `documentation/architecture.md`, `documentation/api.md`, `documentation/examples.md`, `documentation/migration-plan.md`.
- Serviços concentram regras de negócio principais (OrdersService, ReservationsService, AuthService); controllers orquestram HTTP.

---

## Evidências por requisito
- ASP.NET Core 9 (net9.0): `backend/Quick_Dish.csproj`, `backend/Program.cs`.
- MariaDB + EF Core Code First: `backend/Models/DemoDbContext.cs`, migrations em `backend/Migrations`, connection em `backend/appsettings*.json` e DI em `Program.cs`.
- Segregação de camadas: controllers em `backend/Controllers`, services em `backend/Application/Services`, domínio em `backend/Models` + DTOs em `backend/Requests`, infra/repos em `backend/Domain/Interfaces` e `backend/Infrastructure/Repositories`, frontend em `frontend/`.
- Repository Pattern: `backend/Domain/Interfaces/IGenericRepository.cs`, `backend/Infrastructure/Repositories/GenericRepository.cs`, registrado no DI em `Program.cs` e usado pelo `BaseApiController`/services.
- API RESTful: controllers com rotas `/api/*`, Swagger em `Program.cs`, endpoints listados em `documentation/api.md` e exemplos em `documentation/examples.md`.
- Integração com frontend: CORS em `Program.cs` (origens localhost 8080/8081); frontend em `frontend/` configurado para consumir a API; endpoints documentados em `api.md`/`examples.md`.
