using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Dapper;
using Npgsql;

namespace CurrencyUpdater;

public class Worker : BackgroundService
{
    private readonly string _connectionString;
    private readonly ILogger<Worker> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);

    public Worker(IConfiguration configuration, ILogger<Worker> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? "Host=localhost;Port=5432;Database=usercurrencydb;Username=postgres;Password=postgres";
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await WaitForDatabaseAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await UpdateCurrenciesAsync(stoppingToken);
                _logger.LogInformation("Currency update completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating currencies");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task WaitForDatabaseAsync(CancellationToken ct)
    {
        for (var i = 0; i < 30; i++)
        {
            try
            {
                await using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync(ct);
                _logger.LogInformation("Database connection established");
                return;
            }
            catch
            {
                _logger.LogWarning("Waiting for database... attempt {Attempt}/30", i + 1);
                await Task.Delay(2000, ct);
            }
        }
        throw new Exception("Could not connect to database after 30 attempts");
    }

    private async Task UpdateCurrenciesAsync(CancellationToken ct)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync("http://www.cbr.ru/scripts/XML_daily.asp", ct);
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var xml = Encoding.GetEncoding("windows-1251").GetString(bytes);

        var doc = XDocument.Parse(xml);
        var valutes = doc.Root!.Elements("Valute");

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        var count = 0;
        foreach (var valute in valutes)
        {
            var charCode = valute.Element("CharCode")?.Value;
            if (string.IsNullOrEmpty(charCode)) continue;

            var name = valute.Element("Name")!.Value;
            var nominal = int.Parse(valute.Element("Nominal")!.Value);
            var valueStr = valute.Element("Value")!.Value.Replace(",", ".");
            var rate = decimal.Parse(valueStr, CultureInfo.InvariantCulture);

            await connection.ExecuteAsync(
                """
                INSERT INTO currency (char_code, name, rate, nominal)
                VALUES (@CharCode, @Name, @Rate, @Nominal)
                ON CONFLICT (char_code) DO UPDATE SET
                    name = EXCLUDED.name,
                    rate = EXCLUDED.rate,
                    nominal = EXCLUDED.nominal
                """,
                new { CharCode = charCode, Name = name, Rate = rate, Nominal = nominal });

            count++;
        }

        _logger.LogInformation("Updated {Count} currencies from CBR", count);
    }
}
