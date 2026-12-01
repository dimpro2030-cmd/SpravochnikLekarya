/*
    Справочник лекаря — Microsoft SQL Server
    Скрипт создаёт/обновляет таблицы users, categories и medicines.
    Миграция переносит значения из старого medicines.category в categories
    и сохраняет существующие записи лекарств.
*/
IF DB_ID(N'spravochnik_lekarya') IS NULL
    EXEC(N'CREATE DATABASE spravochnik_lekarya');
GO

USE spravochnik_lekarya;
GO

-- Начало схемы приложения
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @lockResult int;
    EXEC @lockResult = sys.sp_getapplock
        @Resource = N'SpravochnikLekarya.Initialize', @LockMode = N'Exclusive',
        @LockOwner = N'Transaction', @LockTimeout = 20000;
    IF @lockResult < 0
        THROW 50001, N'Не удалось получить блокировку для обновления справочника.', 1;

    /* Пользователи приложения */
    IF OBJECT_ID(N'dbo.users', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.users (
            id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_users PRIMARY KEY,
            username NVARCHAR(50) NOT NULL CONSTRAINT UQ_users_username UNIQUE,
            password_hash NVARCHAR(255) NOT NULL,
            role NVARCHAR(10) NOT NULL CONSTRAINT DF_users_role DEFAULT N'Viewer'
                CHECK (role IN (N'Admin', N'Editor', N'Viewer')),
            is_active BIT NOT NULL CONSTRAINT DF_users_active DEFAULT 1,
            created_at DATETIME2 NOT NULL CONSTRAINT DF_users_created DEFAULT SYSDATETIME()
        );
    END;

    /* Категории лекарств */
    IF OBJECT_ID(N'dbo.categories', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.categories (
            id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_categories PRIMARY KEY,
            name NVARCHAR(100) NOT NULL,
            description NVARCHAR(500) NULL,
            created_at DATETIME2 NOT NULL CONSTRAINT DF_categories_created DEFAULT SYSDATETIME(),
            updated_at DATETIME2 NOT NULL CONSTRAINT DF_categories_updated DEFAULT SYSDATETIME(),
            is_active BIT NOT NULL CONSTRAINT DF_categories_active DEFAULT 1,
            CONSTRAINT UQ_categories_name UNIQUE (name)
        );

        INSERT INTO dbo.categories (name, description)
        SELECT v.name, v.description
        FROM (VALUES
            (N'Анальгетик и жаропонижающее средство', N'Средства для облегчения боли и снижения повышенной температуры.'),
            (N'Нестероидное противовоспалительное средство (НПВС)', N'Препараты с обезболивающим, противовоспалительным и жаропонижающим действием.'),
            (N'Антигистаминное средство (блокатор H1-рецепторов)', N'Средства для уменьшения симптомов аллергических реакций.'),
            (N'Ингибитор протонной помпы', N'Препараты, снижающие выработку соляной кислоты в желудке.'),
            (N'Антибиотики', N'Противомикробные препараты для лечения бактериальных инфекций по назначению специалиста.'),
            (N'Противовирусные препараты', N'Лекарственные средства, применяемые при отдельных вирусных инфекциях.'),
            (N'Витамины и минеральные комплексы', N'Препараты и комплексы, содержащие витамины и минеральные вещества.'),
            (N'Без категории', N'Используется, если категория лекарства пока не определена.')
        ) AS v(name, description)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.categories AS c WHERE c.name = v.name);
    END;

    /* Лекарства. category_id — внешний ключ на dbo.categories.id. */
    IF OBJECT_ID(N'dbo.medicines', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.medicines (
            id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_medicines PRIMARY KEY,
            name NVARCHAR(150) NOT NULL,
            active_ingredient NVARCHAR(200) NOT NULL CONSTRAINT DF_medicines_ingredient DEFAULT N'',
            category_id INT NULL,
            description NVARCHAR(MAX) NULL,
            indications NVARCHAR(MAX) NULL,
            contraindications NVARCHAR(MAX) NULL,
            instructions NVARCHAR(MAX) NULL,
            pharmaceutical_form NVARCHAR(150) NOT NULL CONSTRAINT DF_medicines_form DEFAULT N'Не указано',
            composition_full NVARCHAR(MAX) NULL,
            precautions NVARCHAR(MAX) NULL,
            side_effects NVARCHAR(MAX) NULL,
            storage_conditions NVARCHAR(MAX) NULL,
            package_contents NVARCHAR(MAX) NULL,
            information_source NVARCHAR(MAX) NULL,
            created_at DATETIME2 NOT NULL CONSTRAINT DF_medicines_created DEFAULT SYSDATETIME(),
            updated_at DATETIME2 NOT NULL CONSTRAINT DF_medicines_updated DEFAULT SYSDATETIME()
        );
    END;

    /* Добавление новых полей в существующую таблицу medicines, если их ещё нет. */
    IF COL_LENGTH('dbo.medicines', 'category_id') IS NULL
        ALTER TABLE dbo.medicines ADD category_id INT NULL;
    IF COL_LENGTH('dbo.medicines', 'pharmaceutical_form') IS NULL
        ALTER TABLE dbo.medicines ADD pharmaceutical_form NVARCHAR(150) NOT NULL
            CONSTRAINT DF_medicines_form_migration DEFAULT N'Не указано' WITH VALUES;
    IF COL_LENGTH('dbo.medicines', 'composition_full') IS NULL
        ALTER TABLE dbo.medicines ADD composition_full NVARCHAR(MAX) NULL;
    IF COL_LENGTH('dbo.medicines', 'precautions') IS NULL
        ALTER TABLE dbo.medicines ADD precautions NVARCHAR(MAX) NULL;
    IF COL_LENGTH('dbo.medicines', 'side_effects') IS NULL
        ALTER TABLE dbo.medicines ADD side_effects NVARCHAR(MAX) NULL;
    IF COL_LENGTH('dbo.medicines', 'storage_conditions') IS NULL
        ALTER TABLE dbo.medicines ADD storage_conditions NVARCHAR(MAX) NULL;
    IF COL_LENGTH('dbo.medicines', 'package_contents') IS NULL
        ALTER TABLE dbo.medicines ADD package_contents NVARCHAR(MAX) NULL;
    IF COL_LENGTH('dbo.medicines', 'information_source') IS NULL
        ALTER TABLE dbo.medicines ADD information_source NVARCHAR(MAX) NULL;

    /* Компиляция этого SQL происходит после добавления category_id. */
    IF COL_LENGTH(N'dbo.medicines', N'category') IS NOT NULL
        EXEC sys.sp_executesql N'
            INSERT INTO dbo.categories (name, description)
            SELECT DISTINCT COALESCE(NULLIF(LTRIM(RTRIM(m.category)), N''''), N''Без категории''),
                   N''Категория перенесена из предыдущей версии справочника.''
            FROM dbo.medicines AS m
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.categories AS c
                WHERE c.name = COALESCE(NULLIF(LTRIM(RTRIM(m.category)), N''''), N''Без категории'')
            );

            UPDATE m
               SET category_id = c.id
            FROM dbo.medicines AS m
            INNER JOIN dbo.categories AS c
                ON c.name = COALESCE(NULLIF(LTRIM(RTRIM(m.category)), N''''), N''Без категории'')
            WHERE m.category_id IS NULL;
        ';

    EXEC sys.sp_executesql N'
        IF EXISTS (SELECT 1 FROM dbo.medicines WHERE category_id IS NULL)
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE name = N''Без категории'')
                INSERT INTO dbo.categories (name, description)
                VALUES (N''Без категории'', N''Используется, если категория лекарства пока не определена.'');

            UPDATE m
               SET category_id = c.id
            FROM dbo.medicines AS m
            CROSS JOIN dbo.categories AS c
            WHERE m.category_id IS NULL AND c.name = N''Без категории'';
        END;
    ';

    /* Обязательность категории и внешний ключ. */
    IF EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_medicines_categories'
          AND parent_object_id = OBJECT_ID(N'dbo.medicines')
    ) AND EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.medicines')
          AND name = N'category_id' AND is_nullable = 1
    )
        ALTER TABLE dbo.medicines DROP CONSTRAINT FK_medicines_categories;

    IF EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.medicines')
          AND name = N'category_id' AND is_nullable = 1
    )
        EXEC sys.sp_executesql N'ALTER TABLE dbo.medicines ALTER COLUMN category_id INT NOT NULL;';

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_medicines_categories'
          AND parent_object_id = OBJECT_ID(N'dbo.medicines')
    )
        EXEC sys.sp_executesql N'ALTER TABLE dbo.medicines ADD CONSTRAINT FK_medicines_categories
            FOREIGN KEY (category_id) REFERENCES dbo.categories(id);';

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_medicines_category_id'
          AND object_id = OBJECT_ID(N'dbo.medicines')
    )
        EXEC sys.sp_executesql N'CREATE INDEX IX_medicines_category_id ON dbo.medicines(category_id);';

    /* Старое поле удаляется только после успешного переноса всех значений. */
    IF COL_LENGTH('dbo.medicines', 'category') IS NOT NULL
    BEGIN
        DECLARE @categoryDefault sysname;
        DECLARE @dropCategoryDefault nvarchar(max);

        SELECT @categoryDefault = dc.name
        FROM sys.default_constraints AS dc
        INNER JOIN sys.columns AS col
            ON col.object_id = dc.parent_object_id
           AND col.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.medicines')
          AND col.name = N'category';

        IF @categoryDefault IS NOT NULL
        BEGIN
            SET @dropCategoryDefault = N'ALTER TABLE dbo.medicines DROP CONSTRAINT ' + QUOTENAME(@categoryDefault);
            EXEC sp_executesql @dropCategoryDefault;
        END;

        EXEC sys.sp_executesql N'ALTER TABLE dbo.medicines DROP COLUMN category;';
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
