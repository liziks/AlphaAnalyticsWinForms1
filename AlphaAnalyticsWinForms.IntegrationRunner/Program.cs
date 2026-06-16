using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

internal static class Program
{
    private const string DefaultConnStr =
        "Server=WIN-5CGQDE67GH1;Database=AlphaAnalytics;Trusted_Connection=True;TrustServerCertificate=True;";

    private static int Main()
    {
        var connStr = Environment.GetEnvironmentVariable("ALPHA_ANALYTICS_CONNSTR");
        if (string.IsNullOrWhiteSpace(connStr))
        {
            connStr = DefaultConnStr;
        }

        var keepData = string.Equals(
            Environment.GetEnvironmentVariable("ALPHA_ANALYTICS_KEEP_DATA"),
            "1",
            StringComparison.OrdinalIgnoreCase);

        var scenario = new IntegrationScenario(connStr, keepData);
        return scenario.Run();
    }
}

internal sealed class IntegrationScenario
{
    private readonly string _connStr;
    private readonly bool _keepData;

    public IntegrationScenario(string connStr, bool keepData)
    {
        _connStr = connStr;
        _keepData = keepData;
    }

    public int Run()
    {
        long? insertedId = null;
        var logs = new List<StepLog>();

        // Уникальные данные нужны, чтобы тест можно было запускать много раз подряд.
        var uniqueSuffix = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var eventType = $"IntegrationEvent_{uniqueSuffix}";
        var userPseudoId = $"integration-user-{uniqueSuffix}";
        var sessionId = $"integration-session-{uniqueSuffix}";
        var deviceType = "desktop-test";
        var payload = $"{{\"source\":\"integration-runner\",\"case\":\"{uniqueSuffix}\"}}";
        var eventDate = DateTime.Today;

        try
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            // Шаг 1. Подготовка данных: находим канал для тестового события.
            var channel = GetFirstChannel(conn);
            logs.Add(StepLog.Pass(
                "Подготовка данных",
                $"Найден канал: Id={channel.Id}, Name={channel.Name}"));

            // Шаг 2. Вставка события. В учебной адаптации этот шаг заменяет создание данных через API.
            insertedId = InsertEvent(
                conn,
                eventDate,
                channel.Id,
                eventType,
                userPseudoId,
                sessionId,
                deviceType,
                payload);

            logs.Add(StepLog.Pass(
                "Создание тестового события",
                $"Событие вставлено в dbo.UserEvents, Id={insertedId}"));

            // Шаг 3. Проверяем, что запись реально появилась в БД и поля заполнены корректно.
            var dbRow = LoadInsertedEvent(conn, insertedId.Value);
            var rowPassed =
                dbRow.Id == insertedId.Value &&
                dbRow.ChannelId == channel.Id &&
                dbRow.EventType == eventType &&
                dbRow.UserPseudoId == userPseudoId &&
                dbRow.SessionId == sessionId &&
                dbRow.DeviceType == deviceType &&
                dbRow.Payload == payload;

            logs.Add(rowPassed
                ? StepLog.Pass("Проверка записи в БД", "Поля записи совпадают с ожидаемыми значениями.")
                : StepLog.Fail("Проверка записи в БД", "Одна или несколько колонок в dbo.UserEvents не совпали с ожидаемыми значениями."));

            // Шаг 4. Проверяем аналитическую выборку.
            var metrics = LoadMetrics(conn, eventDate, channel.Id, eventType);
            var metricsPassed =
                metrics.EventsCount >= 1 &&
                metrics.UsersCount >= 1 &&
                metrics.AvgDau >= 1;

            logs.Add(metricsPassed
                ? StepLog.Pass(
                    "Проверка аналитических метрик",
                    $"Events={metrics.EventsCount}, Users={metrics.UsersCount}, AvgDAU={metrics.AvgDau}")
                : StepLog.Fail(
                    "Проверка аналитических метрик",
                    $"Неожиданные значения: Events={metrics.EventsCount}, Users={metrics.UsersCount}, AvgDAU={metrics.AvgDau}"));

            // Шаг 5. Проверяем, что аналитик сможет увидеть событие в журнале.
            var journalRowExists = JournalContainsEvent(conn, eventDate, channel.Id, eventType, userPseudoId);
            logs.Add(journalRowExists
                ? StepLog.Pass("Проверка журнальной выборки", "Тестовое событие найдено в выборке журнала.")
                : StepLog.Fail("Проверка журнальной выборки", "Тестовое событие не найдено в выборке журнала."));
        }
        catch (Exception ex)
        {
            logs.Add(StepLog.Fail("Общий запуск сценария", ex.Message));
        }
        finally
        {
            if (insertedId.HasValue && !_keepData)
            {
                try
                {
                    using var cleanupConn = new SqlConnection(_connStr);
                    cleanupConn.Open();
                    DeleteEvent(cleanupConn, insertedId.Value);
                    logs.Add(StepLog.Pass("Очистка данных", $"Тестовая запись Id={insertedId.Value} удалена."));
                }
                catch (Exception ex)
                {
                    logs.Add(StepLog.Fail("Очистка данных", ex.Message));
                }
            }
        }

        return PrintSummary(logs);
    }

    private static ChannelInfo GetFirstChannel(SqlConnection conn)
    {
        using var cmd = new SqlCommand("SELECT TOP 1 Id, Name FROM dbo.Channels ORDER BY Name;", conn);
        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            throw new InvalidOperationException("В таблице dbo.Channels нет ни одной записи.");
        }

        return new ChannelInfo(reader.GetInt32(0), reader.GetString(1));
    }

    private static long InsertEvent(
        SqlConnection conn,
        DateTime eventDate,
        int channelId,
        string eventType,
        string userPseudoId,
        string sessionId,
        string deviceType,
        string payload)
    {
        using var cmd = new SqlCommand(@"
INSERT INTO dbo.UserEvents
(EventTime, ChannelId, EventType, UserPseudoId, SessionId, DeviceType, IpHash, Payload)
OUTPUT INSERTED.Id
VALUES
(@time, @channelId, @eventType, @userPseudoId, @sessionId, @deviceType, NULL, @payload);", conn);

        cmd.Parameters.AddWithValue("@time", eventDate);
        cmd.Parameters.AddWithValue("@channelId", channelId);
        cmd.Parameters.AddWithValue("@eventType", eventType);
        cmd.Parameters.AddWithValue("@userPseudoId", userPseudoId);
        cmd.Parameters.AddWithValue("@sessionId", sessionId);
        cmd.Parameters.AddWithValue("@deviceType", deviceType);
        cmd.Parameters.AddWithValue("@payload", payload);

        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    private static InsertedEvent LoadInsertedEvent(SqlConnection conn, long id)
    {
        using var cmd = new SqlCommand(@"
SELECT TOP 1 Id, ChannelId, EventType, UserPseudoId, SessionId, DeviceType, Payload
FROM dbo.UserEvents
WHERE Id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            throw new InvalidOperationException("Вставленное событие не найдено в БД.");
        }

        return new InsertedEvent(
            GetInt64(reader, 0),
            GetInt32(reader, 1),
            reader.GetString(2),
            reader.GetString(3),
            reader.IsDBNull(4) ? null : reader.GetString(4),
            reader.IsDBNull(5) ? null : reader.GetString(5),
            reader.IsDBNull(6) ? null : reader.GetString(6));
    }

    private static MetricsInfo LoadMetrics(SqlConnection conn, DateTime eventDate, int channelId, string eventType)
    {
        var from = eventDate.Date;
        var to = from.AddDays(1);

        using var cmd = new SqlCommand(@"
WITH Daily AS (
    SELECT
        CAST(EventTime AS date) AS [Day],
        COUNT(DISTINCT UserPseudoId) AS Dau
    FROM dbo.UserEvents
    WHERE EventTime >= @from AND EventTime < @to
      AND ChannelId = @channelId
      AND EventType = @eventType
    GROUP BY CAST(EventTime AS date)
)
SELECT
    (SELECT COUNT(*) FROM dbo.UserEvents
     WHERE EventTime >= @from AND EventTime < @to
       AND ChannelId = @channelId
       AND EventType = @eventType) AS EventsCount,
    (SELECT COUNT(DISTINCT UserPseudoId) FROM dbo.UserEvents
     WHERE EventTime >= @from AND EventTime < @to
       AND ChannelId = @channelId
       AND EventType = @eventType) AS UsersCount,
    ISNULL((SELECT AVG(CAST(Dau AS float)) FROM Daily), 0) AS AvgDau;", conn);

        cmd.Parameters.AddWithValue("@from", from);
        cmd.Parameters.AddWithValue("@to", to);
        cmd.Parameters.AddWithValue("@channelId", channelId);
        cmd.Parameters.AddWithValue("@eventType", eventType);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Не удалось получить метрики по тестовому событию.");
        }

        return new MetricsInfo(
            Convert.ToInt32(reader[0]),
            Convert.ToInt32(reader[1]),
            (int)Math.Round(Convert.ToDouble(reader[2])));
    }

    private static bool JournalContainsEvent(
        SqlConnection conn,
        DateTime eventDate,
        int channelId,
        string eventType,
        string userPseudoId)
    {
        var from = eventDate.Date;
        var to = from.AddDays(1);

        using var cmd = new SqlCommand(@"
SELECT TOP 1 ue.Id
FROM dbo.UserEvents ue
WHERE ue.EventTime >= @from AND ue.EventTime < @to
  AND ue.ChannelId = @channelId
  AND ue.EventType = @eventType
  AND ue.UserPseudoId = @userPseudoId
ORDER BY ue.EventTime DESC;", conn);

        cmd.Parameters.AddWithValue("@from", from);
        cmd.Parameters.AddWithValue("@to", to);
        cmd.Parameters.AddWithValue("@channelId", channelId);
        cmd.Parameters.AddWithValue("@eventType", eventType);
        cmd.Parameters.AddWithValue("@userPseudoId", userPseudoId);

        return cmd.ExecuteScalar() is not null;
    }

    private static void DeleteEvent(SqlConnection conn, long id)
    {
        using var cmd = new SqlCommand("DELETE FROM dbo.UserEvents WHERE Id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static int GetInt32(SqlDataReader reader, int ordinal)
    {
        var value = reader.GetValue(ordinal);
        return value switch
        {
            int intValue => intValue,
            long longValue => checked((int)longValue),
            short shortValue => shortValue,
            byte byteValue => byteValue,
            _ => Convert.ToInt32(value)
        };
    }

    private static long GetInt64(SqlDataReader reader, int ordinal)
    {
        var value = reader.GetValue(ordinal);
        return value switch
        {
            long longValue => longValue,
            int intValue => intValue,
            short shortValue => shortValue,
            byte byteValue => byteValue,
            _ => Convert.ToInt64(value)
        };
    }

    private static int PrintSummary(IReadOnlyList<StepLog> logs)
    {
        foreach (var log in logs)
        {
            Console.WriteLine($"{(log.Passed ? "[PASS]" : "[FAIL]")} {log.Step}");
            Console.WriteLine($"       {log.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Summary");
        Console.WriteLine("-------");
        Console.WriteLine($"Total steps: {logs.Count}");
        Console.WriteLine($"Passed: {logs.Count(x => x.Passed)}");
        Console.WriteLine($"Failed: {logs.Count(x => !x.Passed)}");

        return logs.All(x => x.Passed) ? 0 : 1;
    }

    private sealed record ChannelInfo(int Id, string Name);
    private sealed record InsertedEvent(long Id, int ChannelId, string EventType, string UserPseudoId, string? SessionId, string? DeviceType, string? Payload);
    private sealed record MetricsInfo(int EventsCount, int UsersCount, int AvgDau);
    private sealed record StepLog(string Step, bool Passed, string Message)
    {
        public static StepLog Pass(string step, string message) => new(step, true, message);
        public static StepLog Fail(string step, string message) => new(step, false, message);
    }
}
