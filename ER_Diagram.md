# ER-диаграмма базы данных «Справочник лекаря»

```mermaid
erDiagram
    users {
        int id PK
        nvarchar username
        nvarchar password_hash
        nvarchar role
        bit is_active
        datetime2 created_at
    }

    categories {
        int id PK
        nvarchar name
        nvarchar description
        datetime2 created_at
        datetime2 updated_at
        bit is_active
    }

    medicines {
        int id PK
        nvarchar name
        nvarchar active_ingredient
        int category_id FK
        nvarchar description
        nvarchar indications
        nvarchar contraindications
        nvarchar instructions
        nvarchar pharmaceutical_form
        nvarchar composition_full
        nvarchar precautions
        nvarchar side_effects
        nvarchar storage_conditions
        nvarchar package_contents
        nvarchar information_source
        datetime2 created_at
        datetime2 updated_at
    }

    categories ||--o{ medicines : "содержит"
```

## Описание связи

- `categories.id` — первичный ключ таблицы категорий.
- `medicines.category_id` — внешний ключ, ссылающийся на `categories.id`.
- Тип связи — **один ко многим (1:N)**: одна категория может содержать несколько лекарств, каждое лекарство относится к одной категории.
- Таблица `users` хранит учётные записи пользователей приложения и не имеет прямой связи с таблицами справочника.

## Назначение дополнительных полей категорий

- `description` — пояснение, какие препараты относятся к категории.
- `created_at` — дата и время создания категории.
- `updated_at` — дата и время последнего изменения категории.
- `is_active` — признак активности; неактивную категорию можно оставить в базе для уже существующих лекарств.
