Quick Dish - ASP.NET Core + Vue
================================

Visão geral
- Backend em ASP.NET Core 9 (net9.0), MariaDB via EF Core (Code First, migrations em `backend/Migrations`).
- Frontend Vue 3 + Webpack/Vuetify (pasta `frontend/`), consumo via REST com `axios`.
- Padrão: MVC com Repository Pattern e Services para casos de uso (Orders, Reservations, Auth). JSON em snake_case e soft delete para entidades configuradas.

Estrutura de pastas
- `backend/`
  - `Controllers/` (API; CRUD simples usam BaseApiController + repositório; Orders/Reservations/Auth usam services)
  - `Application/Services/` (OrdersService, ReservationsService, AuthService)
  - `Domain/Interfaces/` (IGenericRepository)
  - `Infrastructure/Repositories/` (GenericRepository)
  - `Models/` (entidades + DemoDbContext) e `Migrations/`
  - `Requests/` (DTOs de entrada)
  - `Utilities/` (converters JSON/decimal)
- `frontend/` (Vue + Webpack + Vuetify/Pinia/i18n)
- `documentation/` (architecture.md, api.md, examples.md, migration-plan.md, quality-review.md)

Como rodar (backend)
1) `cd backend`
2) Definir connection string (user-secrets ou env):
   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=quick_dish;Uid=usuario;Pwd=senha;"
   ```
3) (Opcional) `dotnet ef database update`
4) `dotnet run` (Swagger: https://localhost:7173/swagger)

Como rodar (frontend)
1) `cd frontend`
2) Criar `.env` com `VUE_APP_BACKEND_API=https://localhost:7173/api` (ajuste a origem conforme CORS) e opcional `VUE_APP_PORT=8080`
3) `npm install`
4) `npm run dev` (webpack dev server) ou `npm run build`/`npm run build:prod`

Notas de arquitetura
- Repository Pattern registrado no DI: `IGenericRepository<,>` → `GenericRepository<,>`.
- Services: Orders/Reservations/Auth concentram regras de negócio; controllers apenas orquestram HTTP.
- Soft delete em entidades configuradas (UseSoftDelete nos controllers/serviços CRUD).
- Imagens base64: `product.image_base64`, `category.image_base64`, `user.avatar_base64`.
- Segurança atual é básica: não há autenticação/token e as senhas ainda são recebidas em texto claro (ver `documentation/quality-review.md` para recomendações).

Doc de referência
- `documentation/architecture.md` – camadas, fluxos e diagrama.
- `documentation/api.md` – endpoints e payloads.
- `documentation/examples.md` – exemplos de requests/responses.
- `documentation/migration-plan.md` – checklist de adequação.
- `documentation/quality-review.md` – achados críticos e próximos passos de qualidade.
