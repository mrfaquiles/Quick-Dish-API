# Arquitetura, Camadas e Integração

## Stack
- Backend: ASP.NET Core 9.0 (net9.0 target), MariaDB via Pomelo EF Core, JSON snake_case, soft delete em entidades configuradas.
- Frontend: Vue 3 + Webpack + Vuetify/Pinia/i18n (pasta `frontend/`), consumo REST via `axios` (`VUE_APP_BACKEND_API` define a base URL).
- Persistência: EF Core Code First com migrations em `backend/Migrations`.

## Camadas atuais
- Presentation (API): `backend/Controllers` (CRUD simples herdam `BaseApiController`; Orders/Reservations/Auth usam services).
- Application/Services: `backend/Application/Services` (OrdersService, ReservationsService, AuthService) concentram validações e orquestração.
- Domain/Entities: `backend/Models` (+ Extensions com interfaces de auditoria/soft delete) e DTOs em `backend/Requests`.
- Infrastructure/Persistence: `backend/Models/DemoDbContext`, `backend/Infrastructure/Repositories` (GenericRepository), `backend/Migrations`, configs `appsettings*.json`.
- Cross-cutting: `backend/Utilities` (JSON converters, CORS em `Program.cs`), CORS liberado por configuração.

## Padrões aplicados
- Repository Pattern: `Domain/Interfaces/IGenericRepository` + `Infrastructure/Repositories/GenericRepository` registrado no DI e usado por `BaseApiController`/services.
- DTOs centralizados: `backend/Requests/*` (Auth, Orders, Users); demais controllers ainda recebem entidades diretamente.
- JSON: snake_case global, envelope de resposta tratado no frontend para manter `{ data, message }`.

## Fluxos
- Atual: Frontend → Controllers → Services (Orders/Reservations/Auth) → Repositórios → DbContext/EF → MariaDB; CRUDs simples vão de Controllers → Repositórios → DbContext → MariaDB.
- Meta: mover regras de negócio restantes para services e expor apenas DTOs validados.

```mermaid
flowchart LR
    FE[Frontend Vue] --> C[Controllers]
    C --> S[Services (Orders/Reservations/Auth)]
    S --> R[Generic Repository]
    R --> DB[(MariaDB/EF Core)]
    C --> R2[Repos diretos (CRUD simples)]
    R2 --> DB
```

## Pontos de atenção
- Autenticação inexistente e senhas em texto claro (ver `documentation/quality-review.md` para detalhes).
- Validação insuficiente (controllers aceitam entidades cruas); responses expõem modelos completos.
- Status `completed` em pedidos nunca é atingido por falta na lista `AllowedStatuses`.
- Sem testes automatizados; logs de debug persistem payloads de usuários em disco.

## Integração API/Frontend
- API: `https://localhost:7173` (Swagger disponível). CORS liberado para `http://localhost:8080/8081` por padrão (ajustável via `appsettings.json`).
- Frontend: definir `.env` com `VUE_APP_BACKEND_API=https://localhost:7173/api` e, opcionalmente, `VUE_APP_PORT=8080`. Endpoints principais: `/api/products`, `/api/orders`, `/api/reservations`, `/api/users`, `/api/auth/*`, `/api/addresses`, etc.

## Como rodar
1) `cd backend`
2) Definir connection string: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=quick_dish;Uid=usuario;Pwd=senha;"`
3) `dotnet ef database update`
4) `dotnet run` (Swagger em https://localhost:7173/swagger)
