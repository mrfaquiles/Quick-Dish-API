# Quick Dish - Frontend (Vue + Webpack)

Stack
- Vue 3 + TypeScript
- Webpack 5 + Babel + Sass
- Vuetify 3, Pinia, Vue Router, Vue I18n

Configuração
```sh
cd frontend
npm install
```

Variáveis de ambiente (`frontend/.env`)
```
VUE_APP_BACKEND_API=https://localhost:7173/api
VUE_APP_PORT=8080        # opcional (porta do webpack dev server)
```

Scripts
- `npm run dev` — webpack dev server (hot-reload).
- `npm run build` — build de desenvolvimento (modo padrão do webpack.config.js).
- `npm run build:prod` — build otimizado.
- `npm run lint` — ESLint com autofix.
- `npm run format` — Prettier em `src/`.

Notas
- O axios usa `VUE_APP_BACKEND_API` como base. Garanta que o CORS da API permita a origem configurada (por padrão 8080/8081).
- Saídas de build são geradas em `frontend/dist`.
