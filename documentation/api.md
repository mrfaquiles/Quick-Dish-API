# API Reference (Quick Dish)

Base (dev)
- URL: `https://localhost:7173` — Swagger em `/swagger`.
- CORS: por padrão libera `http://localhost:8080/8081` (configurável em `appsettings.json`).

Convenções
- JSON: snake_case global.
- Envelope: o backend pode responder com modelo puro; o frontend envolve em `{ data, message }` via interceptor (`src/plugins/axios.ts`).
- Erros comuns: `400` (payload inválido), `401/403` (quando autenticação existir), `404` (não encontrado), `409` (conflito), `422` (regras de negócio).
- Soft delete: `DELETE` marca `deleted_at` para entidades configuradas.
- Imagens: `image_base64`/`avatar_base64` aceitas para Product/Category/User.

Segurança (estado atual)
- MVP sem autenticação/tokens; senhas são recebidas em texto claro e comparadas diretamente. Recomenda-se JWT/cookies + hashing (ver `documentation/quality-review.md`).

Principais endpoints

## Auth (MVP)
- POST `/api/auth/register` — body: `{ name, email, phone?, password }`
- POST `/api/auth/login` — body: `{ email, password }`
- POST `/api/auth/change-password` — body: `{ userId, currentPassword, newPassword }`
- GET `/api/auth/me/{id}`
- Observação: fluxo simples, sem sessão/token.

## Users
- GET `/api/users` — filtro opcional `?is_employee=true|false`
- GET `/api/users/{id}`
- POST `/api/users` — body: User
- PUT `/api/users/{id}` — body: `UserUpdateDto`
- DELETE `/api/users/{id}` — soft delete

## Products
- GET `/api/products`
- GET `/api/products/{id}`
- POST `/api/products` — body: Product (`image_base64` opcional)
- PUT `/api/products/{id}`
- DELETE `/api/products/{id}` — soft delete

## Categories
- GET `/api/categories`
- POST `/api/categories` — body: Category (`image_base64` opcional)
- PUT `/api/categories/{id}`
- DELETE `/api/categories/{id}` — soft delete

## Ingredients
- GET `/api/ingredients`
- POST `/api/ingredients`
- PUT `/api/ingredients/{id}`
- DELETE `/api/ingredients/{id}` — soft delete

## Orders
- GET `/api/orders` — filtros: `?category_id=...&search=...`
- GET `/api/orders/{id}`
- GET `/api/orders/by-user/{userId}`
- POST `/api/orders` — body: `OrderCreateRequest`
- PUT `/api/orders/{id}` — body: `OrderStatusUpdateRequest` (status atuais: pending, confirmed, preparing, ready, delivered, cancelled; `completed` ainda não é aceito)
- POST `/api/orders/{id}/cancel` — body: `{ userId }`
- Regras de pedido centralizadas em `OrdersService` (validação, criação, status/cancelamento).

## Reservations
- GET `/api/reservations`
- GET `/api/reservations/{id}`
- GET `/api/reservations/by-user/{userId}`
- GET `/api/available-tables?guests_count=...&reservation_date=YYYY-MM-DD&start_time=HH:mm&end_time=HH:mm`
- POST `/api/reservations`
- PUT `/api/reservations/{id}`
- DELETE `/api/reservations/{id}` — soft delete
- Conflitos/validadores em `ReservationsService`.

## Addresses
- GET `/api/addresses` — filtro: `?user_id=...`
- GET `/api/addresses/{id}`
- POST `/api/addresses`
- PUT `/api/addresses/{id}`
- DELETE `/api/addresses/{id}` — soft delete

## Deliveries
- GET `/api/deliveries`
- GET `/api/deliveries/{id}`
- POST `/api/deliveries`
- PUT `/api/deliveries/{id}`
- DELETE `/api/deliveries/{id}` — soft delete

## Reviews
- GET `/api/reviews`
- GET `/api/reviews/{id}`
- POST `/api/reviews`
- DELETE `/api/reviews/{id}` — soft delete

## Payment Types, Tables, Suppliers, UnitMeasures, Coupons
- CRUD padrão em `/api/paymentTypes`, `/api/tables`, `/api/suppliers`, `/api/unitMeasures`, `/api/coupons` (DELETE = soft delete quando aplicável).

Payloads (principais DTOs)
- Auth: RegisterRequest, LoginRequest, ChangePasswordRequest (`backend/Requests/Auth`).
- Orders: OrderCreateRequest, OrderItemRequest, AdditionalRequest, OrderStatusUpdateRequest (`backend/Requests/Orders`).
- Users: UserUpdateDto (`backend/Requests/Users`).
