using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace SpravochnikLekarya;

public sealed record AppUser(int Id, string Login, string Role);

public static class Db
{
    private const string DefaultConnectionString =
        "Server=localhost;Database=spravochnik_lekarya;Trusted_Connection=True;TrustServerCertificate=True;";
    private const string ConnectionStringVariable = "SPRAVOCHNIK_SQL_CONNECTION_STRING";
    private const string SchemaMarker = "-- Начало схемы приложения";

    public static SqlConnection GetConnection()
    {
        string? configuredConnectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);
        return new SqlConnection(string.IsNullOrWhiteSpace(configuredConnectionString)
            ? DefaultConnectionString
            : configuredConnectionString);
    }

    public static void Initialize()
    {
        using var con = GetConnection();
        con.Open();
        using var transaction = con.BeginTransaction();

        using Stream schemaStream = typeof(Db).Assembly.GetManifestResourceStream("database_sqlserver.sql")
            ?? throw new InvalidOperationException("В сборке отсутствует сценарий базы данных.");
        using var schemaReader = new StreamReader(schemaStream);
        string script = schemaReader.ReadToEnd();
        int start = script.IndexOf(SchemaMarker, StringComparison.Ordinal);
        int end = script.LastIndexOf("\nGO", StringComparison.Ordinal);
        if (start < 0 || end <= start)
            throw new InvalidOperationException("Не удалось прочитать схему из сценария базы данных.");

        using (var schema = new SqlCommand(script[start..end], con, transaction))
        {
            schema.CommandTimeout = 120;
            schema.ExecuteNonQuery();
        }

        using var countUsers = new SqlCommand("SELECT COUNT(*) FROM dbo.users", con, transaction);
        if (Convert.ToInt32(countUsers.ExecuteScalar()) == 0)
        {
            using var insert = new SqlCommand(
                "INSERT INTO dbo.users(username,password_hash,role,is_active) VALUES(@u,@p,'Admin',1)",
                con, transaction);
            insert.Parameters.AddWithValue("@u", "admin");
            insert.Parameters.AddWithValue("@p", HashPassword("Admin123!"));
            insert.ExecuteNonQuery();

            using var countMedicines = new SqlCommand("SELECT COUNT(*) FROM dbo.medicines", con, transaction);
            if (Convert.ToInt32(countMedicines.ExecuteScalar()) == 0)
                SeedDemoEntries(con, transaction);
        }

        transaction.Commit();
    }

    private static void SeedDemoEntries(SqlConnection con, SqlTransaction transaction)
    {
        var entries = new[]
        {
            new DemoMedicine(
                "Парацетамол",
                "Парацетамол",
                "Анальгетик и жаропонижающее средство",
                "Лекарственное средство с действующим веществом парацетамол. Обладает обезболивающим и жаропонижающим действием. Не относится к нестероидным противовоспалительным средствам и не оказывает выраженного противовоспалительного эффекта.",
                "Симптоматическое облегчение лёгкой и умеренной боли, а также снижение повышенной температуры при простудных и других состояниях. Препарат не устраняет причину заболевания.",
                "Не применять при известной аллергии на парацетамол или компоненты конкретного препарата. При тяжёлых заболеваниях печени, хроническом употреблении алкоголя и одновременном приёме других средств с парацетамолом необходима предварительная консультация врача или фармацевта. Полный перечень противопоказаний зависит от инструкции производителя.",
                "Принимать только в соответствии с официальной инструкцией именно к выбранному препарату и рекомендациями медицинского специалиста. Не превышать указанную в инструкции дозу и не сочетать несколько препаратов, содержащих парацетамол. При подозрении на передозировку требуется срочная медицинская помощь, даже если самочувствие не изменилось.",
                "Таблетки, капсулы, порошки/гранулы для приготовления раствора, сиропы или суспензии, суппозитории; конкретные формы зависят от производителя.",
                "Действующее вещество: парацетамол. Вспомогательные вещества, оболочка, ароматизаторы и концентрация зависят от лекарственной формы и производителя; точный состав указан на упаковке и в листке-вкладыше.",
                "Особая осторожность требуется при заболеваниях печени или почек, недостаточном питании и регулярном употреблении алкоголя. Проверять состав комбинированных средств от простуды, чтобы избежать дублирования парацетамола.",
                "Возможны аллергические реакции, кожная сыпь и нарушения со стороны крови; тяжёлое поражение печени возможно при передозировке. Частота и полный перечень нежелательных реакций указаны в инструкции конкретного препарата.",
                "Хранить в оригинальной упаковке, в сухом месте, при температуре и условиях, указанных производителем. Беречь от детей.",
                "Упаковка с таблетками или иной выбранной лекарственной формой; состав комплекта зависит от производителя.",
                "MedlinePlus, Acetaminophen: https://medlineplus.gov/druginfo/meds/a681004.html ; NHS, Paracetamol for adults: https://www.nhs.uk/medicines/paracetamol-for-adults/ . Для проекта приведено общее описание действующего вещества; юридически значимая инструкция — листок-вкладыш конкретного зарегистрированного препарата."),
            new DemoMedicine(
                "Ибупрофен",
                "Ибупрофен",
                "Нестероидное противовоспалительное средство (НПВС)",
                "Ибупрофен относится к НПВС. Уменьшает боль, воспаление и повышенную температуру за счёт подавления синтеза простагландинов. Выпускается под разными торговыми наименованиями и в нескольких лекарственных формах.",
                "Симптоматическое облегчение некоторых видов боли, воспалительных проявлений и повышенной температуры. Конкретные зарегистрированные показания различаются у разных форм и производителей.",
                "Противопоказан при аллергии на ибупрофен или другие НПВС, а также при некоторых реакциях астмы/крапивницы после приёма аспирина или НПВС. Может быть противопоказан при активной язве или желудочно-кишечном кровотечении, тяжёлой сердечной, почечной или печёночной недостаточности и в определённые сроки беременности. Проверять полный перечень по официальной инструкции.",
                "Использовать только по листку-вкладышу конкретной формы и после консультации специалиста при наличии хронических заболеваний или других принимаемых лекарств. Не сочетать самостоятельно с другими НПВС. Не превышать дозу и продолжительность, указанные в инструкции.",
                "Таблетки, капсулы, суспензии, гели и кремы для наружного применения; формы и концентрации различаются.",
                "Действующее вещество: ибупрофен. Вспомогательные компоненты и их количество зависят от производителя и лекарственной формы.",
                "Может повышать риск раздражения и кровотечения из желудочно-кишечного тракта, влиять на функцию почек и сердечно-сосудистую систему. Важна проверка взаимодействий с антикоагулянтами, некоторыми препаратами от давления и другими лекарствами.",
                "Возможны диспепсия, тошнота, боль в животе, головная боль, головокружение, кожная сыпь. Редко возможны серьёзные желудочно-кишечные, аллергические, почечные и сердечно-сосудистые осложнения.",
                "Хранить в оригинальной упаковке в соответствии с температурными условиями производителя; защищать от влаги и прямого солнечного света. Беречь от детей.",
                "Упаковка с таблетками/капсулами, флакон суспензии или туба наружной формы; комплект зависит от выбранного продукта.",
                "MedlinePlus, Ibuprofen: https://medlineplus.gov/druginfo/meds/a682159.html ; NHS, Ibuprofen for adults: https://www.nhs.uk/medicines/ibuprofen-for-adults/ . Сведения обобщены; противопоказания и показания сверять с листком-вкладышем конкретного препарата."),
            new DemoMedicine(
                "Цетиризин",
                "Цетиризина дигидрохлорид",
                "Антигистаминное средство (блокатор H1-рецепторов)",
                "Цетиризин — антигистаминный препарат второго поколения. Блокирует периферические H1-гистаминовые рецепторы и уменьшает проявления аллергии. У некоторых людей может вызывать сонливость.",
                "Симптоматическое лечение аллергического ринита и крапивницы в рамках показаний, указанных в инструкции конкретного препарата.",
                "Не применять при известной гиперчувствительности к цетиризину, гидроксизину или компонентам препарата. При нарушении функции почек, беременности, грудном вскармливании и у детей младшего возраста требуется проверка ограничений и консультация специалиста; возрастные пределы зависят от формы.",
                "Применять только согласно листку-вкладышу и возрастным ограничениям конкретной лекарственной формы. При появлении сонливости не выполнять действия, требующие повышенного внимания. Не сочетать с алкоголем и седативными средствами без консультации специалиста.",
                "Таблетки, капли для приёма внутрь, сироп или раствор; доступные формы зависят от страны и производителя.",
                "Действующее вещество: цетиризина дигидрохлорид. Вспомогательные вещества различаются в зависимости от формы и производителя.",
                "Осторожность необходима при сниженной функции почек, склонности к задержке мочи и одновременном применении средств, угнетающих центральную нервную систему. Учитывать возможность сонливости.",
                "Возможны сонливость, утомляемость, сухость во рту, головная боль и головокружение. Полный перечень нежелательных реакций приведён в инструкции конкретного препарата.",
                "Хранить в оригинальной упаковке при условиях, указанных производителем. Не использовать после срока годности; беречь от детей.",
                "Блистер с таблетками или флакон с жидкой лекарственной формой; комплектность зависит от производителя.",
                "MedlinePlus, Cetirizine: https://medlineplus.gov/druginfo/meds/a698026.html ; NHS, Cetirizine: https://www.nhs.uk/medicines/cetirizine/ . Описание обобщено по действующему веществу; сверяйте конкретный листок-вкладыш."),
            new DemoMedicine(
                "Лоратадин",
                "Лоратадин",
                "Антигистаминное средство (блокатор H1-рецепторов)",
                "Лоратадин — антигистаминный препарат второго поколения. Уменьшает действие гистамина и облегчает отдельные симптомы аллергии. Обычно обладает меньшим седативным эффектом, чем антигистаминные препараты первого поколения, однако сонливость у некоторых людей возможна.",
                "Симптоматическое облегчение проявлений аллергического ринита и хронической идиопатической крапивницы в пределах показаний конкретного препарата.",
                "Не применять при аллергии на лоратадин или любой компонент препарата. Возрастные ограничения зависят от лекарственной формы. При заболеваниях печени или почек, беременности и грудном вскармливании необходима консультация специалиста и проверка официальной инструкции.",
                "Следовать листку-вкладышу конкретного продукта. Не превышать указанные производителем ограничения. При необычной реакции, выраженной сонливости или ухудшении состояния обратиться за медицинской консультацией.",
                "Таблетки, сироп или раствор для приёма внутрь; формы и концентрации зависят от производителя.",
                "Действующее вещество: лоратадин. Вспомогательные вещества, подсластители и ароматизаторы зависят от производителя и лекарственной формы.",
                "Сообщить врачу или фармацевту о заболеваниях печени и почек, беременности, грудном вскармливании и принимаемых лекарствах. Перед аллергологическими кожными пробами уточнить у врача, требуется ли временная отмена антигистаминного средства.",
                "Возможны головная боль, сонливость, утомляемость и сухость во рту. Реже описаны сердцебиение и аллергические реакции; ориентироваться на инструкцию конкретного препарата.",
                "Хранить в оригинальной упаковке в условиях, установленных производителем; беречь от влаги, перегрева и детей.",
                "Блистер с таблетками или флакон жидкой формы; мерное устройство может входить в комплект в зависимости от производителя.",
                "MedlinePlus, Loratadine: https://medlineplus.gov/druginfo/meds/a697038.html ; NHS, Loratadine: https://www.nhs.uk/medicines/loratadine/ . Информация относится к действующему веществу; конкретные показания и ограничения сверять с листком-вкладышем."),
            new DemoMedicine(
                "Омепразол",
                "Омепразол",
                "Ингибитор протонной помпы",
                "Омепразол снижает секрецию соляной кислоты в желудке, подавляя работу протонного насоса париетальных клеток. Применяется при состояниях, связанных с кислотозависимыми заболеваниями. Доступность без рецепта и зарегистрированные показания зависят от страны и конкретного продукта.",
                "В официальных инструкциях отдельных препаратов указаны гастроэзофагеальная рефлюксная болезнь, язвенная болезнь и некоторые другие кислотозависимые состояния; схемы эрадикации Helicobacter pylori предусматривают комбинированное лечение по назначению врача.",
                "Не применять при известной аллергии на омепразол или другие ингибиторы протонной помпы либо компоненты препарата. Важны проверка взаимодействий и консультация специалиста при заболеваниях печени, беременности, грудном вскармливании и появлении тревожных симптомов со стороны пищеварительной системы. Полный перечень противопоказаний зависит от инструкции.",
                "Применять только по официальной инструкции конкретного препарата и назначению специалиста. Не использовать длительно без медицинской оценки причины симптомов. Капсулы и таблетки с кишечнорастворимым покрытием нельзя разжёвывать или измельчать, если инструкция прямо не допускает иное.",
                "Кишечнорастворимые капсулы или таблетки; существуют также порошки для приготовления раствора/суспензии и формы для медицинского применения.",
                "Действующее вещество: омепразол. Вспомогательные вещества и состав оболочки зависят от производителя и лекарственной формы.",
                "Омепразол взаимодействует с рядом лекарств, в том числе с некоторыми противовирусными средствами, антикоагулянтами и препаратами, метаболизм которых зависит от CYP2C19. Перед применением необходимо проверить совместимость всех принимаемых лекарств у врача или фармацевта.",
                "Возможны головная боль, боль в животе, тошнота, диарея, запор и метеоризм. При длительном применении описаны дополнительные риски; конкретные предупреждения и частоты указаны в инструкции.",
                "Хранить в оригинальной упаковке, защищая от влаги и света, при температуре, установленной производителем. Беречь от детей.",
                "Блистер или флакон с капсулами/таблетками; количество единиц и комплектация зависят от упаковки.",
                "MedlinePlus, Omeprazole: https://medlineplus.gov/druginfo/meds/a693050.html ; NHS, Omeprazole: https://www.nhs.uk/medicines/omeprazole/ . Описание обобщено по действующему веществу; показания, противопоказания и статус отпуска сверять с официальной инструкцией конкретного зарегистрированного препарата.")
        };

        const string sql = @"
IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE name = @category)
    INSERT INTO dbo.categories (name, description)
    VALUES (@category, N'Категория лекарственных средств в справочнике.');

IF NOT EXISTS (SELECT 1 FROM dbo.medicines WHERE name = @name)
BEGIN
    INSERT INTO dbo.medicines
    (name, active_ingredient, category_id, description, indications, contraindications,
     instructions, pharmaceutical_form, composition_full, precautions, side_effects,
     storage_conditions, package_contents, information_source)
    SELECT @name, @ingredient, c.id, @description, @indications, @contraindications,
           @instructions, @form, @composition, @precautions, @sideEffects,
           @storage, @package, @source
    FROM dbo.categories AS c
    WHERE c.name = @category;
END;";

        foreach (var entry in entries)
        {
            using var cmd = new SqlCommand(sql, con, transaction);
            cmd.Parameters.AddWithValue("@name", entry.Name);
            cmd.Parameters.AddWithValue("@ingredient", entry.Technology);
            cmd.Parameters.AddWithValue("@category", entry.Category);
            cmd.Parameters.AddWithValue("@description", entry.Description);
            cmd.Parameters.AddWithValue("@indications", entry.Indications);
            cmd.Parameters.AddWithValue("@contraindications", entry.Contraindications);
            cmd.Parameters.AddWithValue("@instructions", entry.Instructions);
            cmd.Parameters.AddWithValue("@form", entry.Form);
            cmd.Parameters.AddWithValue("@composition", entry.Composition);
            cmd.Parameters.AddWithValue("@precautions", entry.Precautions);
            cmd.Parameters.AddWithValue("@sideEffects", entry.SideEffects);
            cmd.Parameters.AddWithValue("@storage", entry.Storage);
            cmd.Parameters.AddWithValue("@package", entry.Package);
            cmd.Parameters.AddWithValue("@source", entry.Source);
            cmd.ExecuteNonQuery();
        }
    }

    private sealed record DemoMedicine(
        string Name, string Technology, string Category, string Description,
        string Indications, string Contraindications, string Instructions,
        string Form, string Composition, string Precautions, string SideEffects,
        string Storage, string Package, string Source);

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string stored)
    {
        try
        {
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch { return false; }
    }

    public static AppUser? Authenticate(string username, string password)
    {
        using var con = GetConnection();
        con.Open();
        using var cmd = new SqlCommand(
            "SELECT id, username, password_hash, role FROM dbo.users WHERE username=@u AND is_active=1", con);
        cmd.Parameters.AddWithValue("@u", username.Trim());
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        int id = reader.GetInt32(reader.GetOrdinal("id"));
        string login = reader.GetString(reader.GetOrdinal("username"));
        string storedHash = reader.GetString(reader.GetOrdinal("password_hash"));
        string role = reader.GetString(reader.GetOrdinal("role"));
        return VerifyPassword(password, storedHash) ? new AppUser(id, login, role) : null;
    }
}
