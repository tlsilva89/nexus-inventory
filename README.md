# Nexus Inventory

Plataforma compartilhada de controle de estoque com suporte a ferramentas, insumos químicos e consumíveis, sistema de movimentação, localizações padronizadas, relatórios e assistente de dados via IA local (Ollama).

---

## Stack Tecnológico

| Camada         | Tecnologia                                               |
|----------------|----------------------------------------------------------|
| Backend        | ASP.NET 10 · Clean Architecture (CQRS / MediatR 12)      |
| Frontend       | Vue 3 (Composition API + `<script setup>`) · Tailwind CSS 4 |
| Banco de Dados | MySQL 8.x (Dapper · raw SQL · sem ORM)                   |
| Autenticação   | JWT Bearer · Argon2id (Isopoh.Cryptography)              |
| IA / Chat      | Ollama local · gemma4:e4b (streaming NDJSON)             |
| UI / Ícones    | Heroicons · vue-toastification · composable `useConfirm` |
| Infraestrutura | Docker Compose (MySQL)                                   |

---

## Fluxo Completo da Plataforma

```
┌─────────────────────────────────────────────────────────────────┐
│                         FRONTEND (Vue 3)                        │
│                                                                 │
│  /login ──► /register ──► /recover-password                     │
│       │                                                         │
│       └──► /dashboard (autenticado)                             │
│               ├── Estoque                                       │
│               │     ├── Aba: Ferramentas                        │
│               │     ├── Aba: Químico  ← data de validade        │
│               │     └── Aba: Consumível                         │
│               ├── Movimentação                                  │
│               │     ├── Entrada (compra / devolução)            │
│               │     └── Saída  (empréstimo / consumo)           │
│               ├── Relatórios                                    │
│               │     ├── Movimentação por período                │
│               │     └── Saldo atual por categoria               │
│               ├── Localizações  ← catálogo de locais            │
│               │     ├── Grid de cards com busca                 │
│               │     ├── Create / Edit modal                     │
│               │     └── Soft delete (desativar)                 │
│               └── Chat IA (balão flutuante)                     │
│                     └── Ollama gemma4:e4b → SQL Agent           │
└─────────────────────────────────────────────────────────────────┘
         │  HTTP/JSON (JWT Bearer)
┌─────────────────────────────────────────────────────────────────┐
│                     BACKEND (ASP.NET 10)                        │
│                                                                 │
│  API Layer         → Controllers + Middleware + Filters         │
│  Application Layer → CQRS (MediatR) + FluentValidation          │
│  Domain Layer      → Entities + Interfaces                      │
│  Infrastructure    → Dapper + MySQL + Argon2 + Ollama Client    │
└─────────────────────────────────────────────────────────────────┘
         │  Dapper (Raw SQL · snake_case → PascalCase auto)
┌─────────────────────────────────────────────────────────────────┐
│                       MySQL 8.x (Docker)                        │
│  nexus_inventory database                                       │
└─────────────────────────────────────────────────────────────────┘
         │  HTTP REST (streaming NDJSON)
┌─────────────────────────────────────────────────────────────────┐
│  Ollama Server  http://localhost:30068                       │
│  Model: gemma4:e4b                                              │
└─────────────────────────────────────────────────────────────────┘
```

---

## Fluxo de Autenticação

```
Registro
  └── POST /api/auth/register
        ├── Validação de senha (min 8 chars, maiúscula, número, especial)
        ├── Confirmação de senha
        ├── Hash Argon2id via Isopoh.Cryptography.Argon2
        └── Armazena 5 perguntas/respostas secretas (hash individual)

Login
  └── POST /api/auth/login
        ├── Verifica hash Argon2id
        └── Emite JWT (claims: userId, username, role)

Recuperação de Senha
  └── POST /api/auth/recover-password
        ├── Usuário informa username
        ├── Backend retorna 2 perguntas aleatórias das 5 cadastradas
        ├── Usuário responde
        ├── Backend valida hashes das respostas
        └── Se corretas: permite definir nova senha
```

---

## Fluxo de Estoque

```
Categorias de Estoque
  ├── TOOL       → Ferramentas (item rastreável, emprestável, devolvível)
  ├── CHEMICAL   → Químico (tintas, resinas — obrigatório informar data de validade)
  └── CONSUMABLE → Consumível (lixas, parafusos — controlado por quantidade)

Ciclo de Vida de um Item
  ┌─────────┐    Entrada    ┌──────────┐    Saída      ┌──────────────┐
  │ Compra  │ ──────────►  │ Estoque  │ ──────────►   │ Em Uso /     │
  │ /Cad.   │              │ (qtd +)  │               │ Consumido    │
  └─────────┘              └──────────┘               └──────────────┘
                                ▲                            │
                                │         Devolução          │
                                └────────────────────────────┘
                                        (apenas TOOL)

Alertas de Validade (CHEMICAL)
  ├── Verde   → Dentro da validade (> 30 dias)
  ├── Amarelo → Próximo ao vencimento (≤ 30 dias)
  └── Vermelho→ Vencido

Localização no Cadastro de Item
  └── Campo usa <datalist> com sugestões do catálogo /api/locations
        └── Garante padronização e rastreabilidade entre colaboradores
```

---

## Fluxo do Chat IA

```
Usuário digita pergunta (ex: "Qual ferramenta mais emprestada este mês?")
  │
  ▼
Frontend → POST /api/ai/chat  { "question": "..." }
  │
  ▼
AiAssistant Handler (Application)
  ├── Monta System Prompt com schema do banco
  ├── Envia para Ollama (gemma4:e4b) com instrução de gerar SQL seguro
  ├── Recebe resposta via streaming NDJSON (HttpCompletionOption.ResponseHeadersRead)
  ├── Executa SQL em modo READ-ONLY (SELECT apenas)
  ├── Formata resultado como tabela/texto
  └── Devolve resposta humanizada ao frontend
  │
  ▼
Balão flutuante exibe resposta formatada
```

---

## Estrutura de Pastas

```
nexus-inventory/
├── .gitignore
├── README.md
├── docker-compose.yml
├── backend/
│   ├── NexusInventory.sln
│   ├── NexusInventory.Domain/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── SecretQuestion.cs
│   │   │   ├── InventoryItem.cs           ← ExpirationDate (CHEMICAL)
│   │   │   ├── InventoryMovement.cs
│   │   │   ├── MovementItem.cs
│   │   │   └── Location.cs               ← Catálogo de locais de armazenamento
│   │   ├── Enums/
│   │   │   ├── ItemCategory.cs           ← TOOL | CHEMICAL | CONSUMABLE
│   │   │   ├── MovementType.cs           ← ENTRY | EXIT
│   │   │   └── MovementReason.cs
│   │   ├── Interfaces/
│   │   │   ├── IUserRepository.cs
│   │   │   ├── IInventoryRepository.cs
│   │   │   ├── IMovementRepository.cs
│   │   │   └── ILocationRepository.cs
│   │   └── Common/
│   │       ├── BaseEntity.cs
│   │       └── AuditableEntity.cs
│   │
│   ├── NexusInventory.Application/
│   │   ├── Features/
│   │   │   ├── Auth/Commands/            ← Register, Login, RecoverPassword
│   │   │   ├── Auth/Queries/             ← GetSecretQuestions
│   │   │   ├── Inventory/Items/Commands/ ← Create, Update, Delete
│   │   │   ├── Inventory/Items/Queries/  ← GetItems, GetItemById
│   │   │   ├── Inventory/Movements/Commands/ ← RegisterEntry, RegisterExit
│   │   │   ├── Inventory/Movements/Queries/  ← GetMovements
│   │   │   ├── Locations/Commands/       ← Create, Update, Delete (soft)
│   │   │   ├── Locations/Queries/        ← GetLocations
│   │   │   ├── Reports/Queries/          ← GetBalance, GetMovementReport
│   │   │   └── AiAssistant/Commands/     ← AskDataAssistant
│   │   ├── Common/
│   │   │   ├── Interfaces/               ← IJwtService, IPasswordHasher, IOllamaService
│   │   │   ├── Behaviors/               ← ValidationBehavior (MediatR pipeline)
│   │   │   └── Exceptions/              ← ValidationException, NotFoundException
│   │   └── DTOs/
│   │       ├── Auth/
│   │       ├── Inventory/
│   │       ├── Location/
│   │       └── Reports/
│   │
│   ├── NexusInventory.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/DapperContext.cs
│   │   │   └── Repositories/
│   │   │       ├── UserRepository.cs
│   │   │       ├── InventoryRepository.cs
│   │   │       ├── MovementRepository.cs
│   │   │       └── LocationRepository.cs
│   │   ├── Security/
│   │   │   ├── Argon2PasswordHasher.cs
│   │   │   └── JwtService.cs
│   │   └── ExternalServices/Ollama/
│   │       └── OllamaService.cs          ← Streaming NDJSON
│   │
│   └── NexusInventory.API/
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── InventoryController.cs
│       │   ├── MovementsController.cs
│       │   ├── ReportsController.cs
│       │   ├── LocationsController.cs
│       │   └── AiAssistantController.cs
│       ├── Middleware/GlobalExceptionMiddleware.cs
│       ├── Filters/ApiResponseFilter.cs
│       ├── appsettings.json
│       └── Program.cs
│
└── frontend/
    ├── package.json
    ├── vite.config.ts
    └── src/
        ├── components/
        │   ├── layout/
        │   │   ├── AppSidebar.vue
        │   │   ├── AppHeader.vue
        │   │   ├── AppLayout.vue
        │   │   └── AppFooter.vue         ← © (ano) Nexus Inventory · Powered by Digital Spark
        │   ├── ui/
        │   │   └── AppConfirmDialog.vue  ← Teleport-based, variantes danger/warning/primary
        │   ├── inventory/
        │   │   ├── ItemTable.vue
        │   │   └── ItemForm.vue          ← <datalist> com localizações da API
        │   └── ai/
        │       ├── AiChatBubble.vue
        │       └── AiChatWindow.vue
        ├── composables/
        │   └── useConfirm.ts             ← Singleton reativo (sem PrimeVue)
        ├── pages/
        │   ├── LoginPage.vue
        │   ├── RegisterPage.vue
        │   ├── RecoverPasswordPage.vue
        │   ├── DashboardPage.vue
        │   ├── InventoryPage.vue
        │   ├── MovementsPage.vue
        │   ├── ReportsPage.vue
        │   └── LocationsPage.vue         ← Catálogo de localizações
        ├── router/index.ts
        ├── store/
        │   ├── auth.store.ts
        │   └── inventory.store.ts
        ├── services/
        │   ├── api.ts
        │   ├── auth.service.ts
        │   ├── inventory.service.ts
        │   ├── movement.service.ts
        │   ├── report.service.ts
        │   ├── ai.service.ts
        │   └── location.service.ts
        ├── types/index.ts
        └── style.css
```

---

## Script SQL — Banco de Dados Completo

> **Este projeto não utiliza migrations.** Execute o script abaixo para criar o banco do zero.
> O Docker Compose monta este script automaticamente na primeira inicialização do volume.

```sql
-- =============================================================
-- Nexus Inventory — Schema Completo
-- MySQL 8.x  |  Engine: InnoDB  |  Charset: utf8mb4
-- =============================================================

CREATE DATABASE IF NOT EXISTS nexus_inventory
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE nexus_inventory;

-- -------------------------------------------------------------
-- Autenticação nativa (necessário para o driver MySqlConnector)
-- -------------------------------------------------------------
ALTER USER 'nexus_user'@'%' IDENTIFIED WITH mysql_native_password BY 'nexus_pass_2024';
ALTER USER 'root'@'%'       IDENTIFIED WITH mysql_native_password BY 'nexus_root_2024';
FLUSH PRIVILEGES;

-- -------------------------------------------------------------
-- Tabela: users
-- -------------------------------------------------------------
CREATE TABLE users (
    id            CHAR(36)     NOT NULL DEFAULT (UUID()),
    username      VARCHAR(50)  NOT NULL,
    email         VARCHAR(150) NOT NULL,
    password_hash VARCHAR(512) NOT NULL,
    full_name     VARCHAR(150) NOT NULL,
    is_active     TINYINT(1)   NOT NULL DEFAULT 1,
    role          VARCHAR(20)  NOT NULL DEFAULT 'operator',
    created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
                               ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT pk_users          PRIMARY KEY (id),
    CONSTRAINT uq_users_username UNIQUE (username),
    CONSTRAINT uq_users_email    UNIQUE (email),
    CONSTRAINT chk_users_role    CHECK (role IN ('admin', 'operator'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -------------------------------------------------------------
-- Tabela: secret_questions_catalog
-- -------------------------------------------------------------
CREATE TABLE secret_questions_catalog (
    id       SMALLINT     NOT NULL AUTO_INCREMENT,
    question VARCHAR(255) NOT NULL,
    CONSTRAINT pk_sqc PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO secret_questions_catalog (question) VALUES
    ('Qual o nome do seu primeiro animal de estimação?'),
    ('Qual o nome da cidade onde você nasceu?'),
    ('Qual o nome do seu professor favorito?'),
    ('Qual o modelo do seu primeiro carro?'),
    ('Qual o nome do seu melhor amigo de infância?');

-- -------------------------------------------------------------
-- Tabela: user_secret_answers
-- -------------------------------------------------------------
CREATE TABLE user_secret_answers (
    id          INT          NOT NULL AUTO_INCREMENT,
    user_id     CHAR(36)     NOT NULL,
    question_id SMALLINT     NOT NULL,
    answer_hash VARCHAR(512) NOT NULL,
    CONSTRAINT pk_usa               PRIMARY KEY (id),
    CONSTRAINT fk_usa_user          FOREIGN KEY (user_id)
        REFERENCES users(id)                    ON DELETE CASCADE,
    CONSTRAINT fk_usa_question      FOREIGN KEY (question_id)
        REFERENCES secret_questions_catalog(id) ON DELETE RESTRICT,
    CONSTRAINT uq_usa_user_question UNIQUE (user_id, question_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -------------------------------------------------------------
-- Tabela: inventory_items
-- -------------------------------------------------------------
CREATE TABLE inventory_items (
    id              CHAR(36)      NOT NULL DEFAULT (UUID()),
    name            VARCHAR(150)  NOT NULL,
    description     TEXT          NULL,
    category        VARCHAR(20)   NOT NULL,
    unit            VARCHAR(20)   NOT NULL,
    quantity        DECIMAL(10,3) NOT NULL DEFAULT 0,
    minimum_stock   DECIMAL(10,3) NOT NULL DEFAULT 0,
    location        VARCHAR(100)  NULL,
    expiration_date DATE          NULL,
    notes           TEXT          NULL,
    is_active       TINYINT(1)    NOT NULL DEFAULT 1,
    created_by      CHAR(36)      NOT NULL,
    created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP
                                  ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT pk_items           PRIMARY KEY (id),
    CONSTRAINT fk_items_user      FOREIGN KEY (created_by)
        REFERENCES users(id)      ON DELETE RESTRICT,
    CONSTRAINT chk_items_category CHECK (category IN ('TOOL', 'CHEMICAL', 'CONSUMABLE')),
    CONSTRAINT chk_items_qty      CHECK (quantity >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX idx_items_category ON inventory_items(category);
CREATE INDEX idx_items_name     ON inventory_items(name);

-- -------------------------------------------------------------
-- Tabela: inventory_movements
-- -------------------------------------------------------------
CREATE TABLE inventory_movements (
    id             CHAR(36)    NOT NULL DEFAULT (UUID()),
    movement_type  VARCHAR(10) NOT NULL,
    reason         VARCHAR(20) NOT NULL,
    reference_code VARCHAR(50) NULL,
    notes          TEXT        NULL,
    performed_by   CHAR(36)    NOT NULL,
    performed_at   DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_movements      PRIMARY KEY (id),
    CONSTRAINT fk_movements_user FOREIGN KEY (performed_by)
        REFERENCES users(id)     ON DELETE RESTRICT,
    CONSTRAINT chk_mv_type   CHECK (movement_type IN ('ENTRY', 'EXIT')),
    CONSTRAINT chk_mv_reason CHECK (reason IN (
        'PURCHASE', 'LOAN', 'CONSUMPTION', 'RETURN', 'ADJUSTMENT'
    ))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX idx_mv_performed_at ON inventory_movements(performed_at);
CREATE INDEX idx_mv_type         ON inventory_movements(movement_type);
CREATE INDEX idx_mv_reason       ON inventory_movements(reason);

-- -------------------------------------------------------------
-- Tabela: movement_items
-- -------------------------------------------------------------
CREATE TABLE movement_items (
    id                 INT           NOT NULL AUTO_INCREMENT,
    movement_id        CHAR(36)      NOT NULL,
    item_id            CHAR(36)      NOT NULL,
    quantity           DECIMAL(10,3) NOT NULL,
    unit_cost          DECIMAL(12,4) NULL,
    borrower_name      VARCHAR(150)  NULL,
    expected_return_at DATE          NULL,
    returned_at        DATETIME      NULL,
    notes              TEXT          NULL,
    CONSTRAINT pk_mi          PRIMARY KEY (id),
    CONSTRAINT fk_mi_movement FOREIGN KEY (movement_id)
        REFERENCES inventory_movements(id) ON DELETE CASCADE,
    CONSTRAINT fk_mi_item     FOREIGN KEY (item_id)
        REFERENCES inventory_items(id)     ON DELETE RESTRICT,
    CONSTRAINT chk_mi_qty     CHECK (quantity > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX idx_mi_item_id     ON movement_items(item_id);
CREATE INDEX idx_mi_movement_id ON movement_items(movement_id);

-- -------------------------------------------------------------
-- Tabela: locations
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS locations (
    id          CHAR(36)     NOT NULL,
    name        VARCHAR(100) NOT NULL,
    code        VARCHAR(20)  NULL,
    type        VARCHAR(50)  NULL,
    description VARCHAR(255) NULL,
    is_active   TINYINT(1)   NOT NULL DEFAULT 1,
    created_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
                             ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_locations_name (name),
    UNIQUE KEY uq_locations_code (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -------------------------------------------------------------
-- View: vw_current_balance — Saldo atual por item
-- -------------------------------------------------------------
CREATE OR REPLACE VIEW vw_current_balance AS
SELECT
    i.id,
    i.name,
    i.category,
    i.unit,
    i.quantity            AS current_quantity,
    i.minimum_stock,
    i.location,
    i.expiration_date,
    CASE
        WHEN i.quantity <= 0               THEN 'OUT_OF_STOCK'
        WHEN i.quantity <= i.minimum_stock THEN 'LOW_STOCK'
        ELSE 'OK'
    END                   AS stock_status,
    i.updated_at          AS last_updated
FROM inventory_items i
WHERE i.is_active = 1;

-- -------------------------------------------------------------
-- View: vw_movement_report — Movimentações detalhadas
-- -------------------------------------------------------------
CREATE OR REPLACE VIEW vw_movement_report AS
SELECT
    m.id               AS movement_id,
    m.movement_type,
    m.reason,
    m.reference_code,
    m.performed_at,
    u.username         AS performed_by,
    u.full_name        AS performed_by_name,
    i.id               AS item_id,
    i.name             AS item_name,
    i.category,
    mi.quantity,
    i.unit,
    mi.unit_cost,
    mi.borrower_name,
    mi.expected_return_at,
    mi.returned_at,
    mi.notes           AS movement_item_notes
FROM inventory_movements m
JOIN users           u  ON u.id           = m.performed_by
JOIN movement_items  mi ON mi.movement_id = m.id
JOIN inventory_items i  ON i.id           = mi.item_id;

-- -------------------------------------------------------------
-- View: vw_tool_loans_open — Empréstimos de ferramentas em aberto
-- -------------------------------------------------------------
CREATE OR REPLACE VIEW vw_tool_loans_open AS
SELECT
    mi.id               AS movement_item_id,
    m.id                AS movement_id,
    i.id                AS item_id,
    i.name              AS tool_name,
    mi.quantity,
    mi.borrower_name,
    mi.expected_return_at,
    m.performed_at      AS loaned_at,
    u.username          AS loaned_by,
    u.full_name         AS loaned_by_name,
    DATEDIFF(CURRENT_DATE, mi.expected_return_at) AS overdue_days
FROM movement_items      mi
JOIN inventory_movements m  ON m.id  = mi.movement_id
JOIN inventory_items     i  ON i.id  = mi.item_id
JOIN users               u  ON u.id  = m.performed_by
WHERE m.movement_type = 'EXIT'
  AND m.reason        = 'LOAN'
  AND mi.returned_at  IS NULL
  AND i.category      = 'TOOL';

-- -------------------------------------------------------------
-- View: vw_most_used_tools — Top ferramentas por saídas (mês atual)
-- Exposta ao agente de IA para consultas de linguagem natural
-- -------------------------------------------------------------
CREATE OR REPLACE VIEW vw_most_used_tools AS
SELECT
    i.id,
    i.name                       AS tool_name,
    COUNT(mi.id)                 AS total_exits,
    SUM(mi.quantity)             AS total_quantity_out,
    MAX(m.performed_at)          AS last_exit_at
FROM movement_items      mi
JOIN inventory_movements m  ON m.id = mi.movement_id
JOIN inventory_items     i  ON i.id = mi.item_id
WHERE m.movement_type = 'EXIT'
  AND i.category      = 'TOOL'
  AND MONTH(m.performed_at) = MONTH(CURRENT_DATE)
  AND YEAR(m.performed_at)  = YEAR(CURRENT_DATE)
GROUP BY i.id, i.name
ORDER BY total_exits DESC;
```

---

## Como Executar

### 1. Banco de Dados (Docker Compose)

```bash
docker compose up -d
# MySQL disponível em: localhost:3306
```

> Credenciais padrão:
> - Usuário: `nexus_user`  |  Senha: `nexus_pass_2024`  |  Banco: `nexus_inventory`

```bash
docker compose down      # para os containers
docker compose down -v   # para E remove o volume (apaga os dados)
```

### 2. Backend

```bash
cd backend/NexusInventory.API
dotnet restore
dotnet run
# API em:     http://localhost:5039
# Swagger em: http://localhost:5039/swagger
```

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
# App em: http://localhost:5173
```

---

## Endpoints da API (Referência Rápida)

| Método | Rota                                  | Descrição                              | Auth |
|--------|---------------------------------------|----------------------------------------|------|
| POST   | /api/auth/register                    | Registro de usuário                    | Não  |
| POST   | /api/auth/login                       | Login · retorna JWT                    | Não  |
| GET    | /api/auth/secret-questions/{username} | 2 perguntas aleatórias                 | Não  |
| POST   | /api/auth/recover-password            | Valida respostas + redefine senha      | Não  |
| GET    | /api/inventory/items                  | Lista itens (filtro: `?category=`)     | Sim  |
| POST   | /api/inventory/items                  | Cadastra item                          | Sim  |
| PUT    | /api/inventory/items/{id}             | Atualiza item                          | Sim  |
| DELETE | /api/inventory/items/{id}             | Desativa item (soft delete)            | Sim  |
| POST   | /api/movements/entry                  | Registra entrada                       | Sim  |
| POST   | /api/movements/exit                   | Registra saída / empréstimo            | Sim  |
| GET    | /api/movements                        | Lista movimentações (filtros)          | Sim  |
| GET    | /api/reports/balance                  | Saldo atual por categoria              | Sim  |
| GET    | /api/reports/movements                | Relatório de movimentações             | Sim  |
| GET    | /api/locations                        | Lista localizações (`?includeInactive`)| Sim  |
| POST   | /api/locations                        | Cria localização                       | Sim  |
| PUT    | /api/locations/{id}                   | Atualiza localização                   | Sim  |
| DELETE | /api/locations/{id}                   | Desativa localização (soft delete)     | Sim  |
| POST   | /api/ai/chat                          | Pergunta ao Data Assistant (Ollama)    | Sim  |

---

## Decisões Técnicas Relevantes

| Decisão | Detalhe |
|---------|---------|
| `GuidFormat=None` na connection string | MySqlConnector converte CHAR(36) para `Guid` por padrão. Como as entidades usam `string` para IDs, `GuidFormat=None` desativa essa conversão. |
| `MatchNamesWithUnderscores = true` | Dapper mapeia colunas `snake_case` do MySQL para propriedades `PascalCase` do C# automaticamente, sem aliases no SQL. |
| Ollama streaming (`stream: true`) | Com `stream: false` o servidor aguarda a geração completa antes de responder. Em modelos 8B isso ultrapassa o timeout de 60 s. O cliente lê a resposta linha a linha via NDJSON. |
| `AppConfirmDialog` sem PrimeVue | O PrimeVue ConfirmDialog conflitava com Tailwind CSS v4. Substituído por componente próprio com `<Teleport to="body">` e singleton reativo via `useConfirm`. |
| Catálogo de Localizações | Campo livre de localização gerava inconsistência quando diferentes colaboradores cadastravam o mesmo local com grafia diferente. O catálogo serve como `<datalist>` no formulário de item. |

---

## Segurança

- Senhas e respostas secretas hasheadas com **Argon2id** (`MemoryCost=65536, TimeCost=3, Parallelism=2` — recomendação OWASP)
- JWT com expiração de 8 horas, `SecurityAlgorithms.HmacSha256`
- Agente de IA executa **somente SELECT** — nenhuma query de escrita é permitida
- CORS configurado para aceitar apenas a origin do frontend

---

## Convenções de Nomenclatura

| Contexto        | Padrão            | Exemplo                |
|-----------------|-------------------|------------------------|
| C# Classes      | PascalCase        | `InventoryItem`        |
| C# Propriedades | PascalCase        | `ExpirationDate`       |
| C# Interfaces   | I + PascalCase    | `IInventoryRepository` |
| SQL Tabelas     | snake_case plural | `inventory_items`      |
| SQL Colunas     | snake_case        | `expiration_date`      |
| Vue Componentes | PascalCase        | `ItemTable.vue`        |
| Rotas de API    | kebab-case plural | `/api/inventory/items` |

---

© 2026 Nexus Inventory · Powered by Digital Spark
