# Exemplos de Requests/Responses

## Auth
### Register
POST `/api/auth/register`
```json
{
  "name": "Alice",
  "email": "alice@example.com",
  "phone": "31999990000",
  "password": "12345678"
}
```
Resposta (200): `{ "message": "Registrado com sucesso.", "user": { ... } }`

### Login
POST `/api/auth/login`
```json
{ "email": "alice@example.com", "password": "12345678" }
```
Resposta (200): `{ "message": "Login realizado.", "user": { ... } }`

### Change Password
POST `/api/auth/change-password`
```json
{ "userId": 1, "currentPassword": "12345678", "newPassword": "NovaSenha!" }
```

## Orders
### Criar Pedido
POST `/api/orders`
```json
{
  "user_id": 1,
  "employee_id": 2,
  "order_type": "delivery",
  "delivery_id": 1,
  "notes": "Sem cebola",
  "items": [
    {
      "product_id": 1,
      "quantity": 2,
      "additionals": [ { "ingredient_id": 3, "quantity": 1 } ]
    }
  ]
}
```
Resposta: 201 Created com pedido completo (itens, additionals, totals).

### Atualizar Status
PUT `/api/orders/10`
```json
{ "status": "ready" }
```
Resposta: 200 com pedido atualizado.

### Cancelar
POST `/api/orders/10/cancel`
```json
{ "user_id": 1 }
```

## Reservations
### Disponibilidade
GET `/api/available-tables?guests_count=2&reservation_date=2025-12-04&start_time=19:00&end_time=21:00`
Resposta: lista de mesas disponíveis.

### Criar Reserva
POST `/api/reservations`
```json
{
  "table_id": 1,
  "user_id": 1,
  "reservation_date": "2025-12-04",
  "start_time": "19:00",
  "end_time": "21:00",
  "guests_count": 2,
  "notes": "Aniversário"
}
```

## Addresses
### Criar
POST `/api/addresses`
```json
{
  "zipcode": "31231",
  "street": "Rua X",
  "number": "100",
  "city": "BH",
  "state": "MG",
  "complement": "Ap 202",
  "refference": "Perto da praça",
  "is_default": true,
  "status": true,
  "user_id": 1
}
```

## Observações
- JSON em snake_case.
- Soft delete em entidades configuradas (DELETE mantém `deleted_at`).
- Imagens em base64: `product.image_base64`, `category.image_base64`, `user.avatar_base64`.
- Regras de negócio: `OrdersService`, `ReservationsService`, `AuthService`.
