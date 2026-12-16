using Microsoft.EntityFrameworkCore;
using WarehouseAccounting.Data;

namespace WarehouseAccounting;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string? connectionString =
            Environment.GetEnvironmentVariable("WAREHOUSE_DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show("Не задана строка подключения к базе данных.");
            return;
        }

        try
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            using var db = new AppDbContext(options);

            if (!db.Database.CanConnect())
            {
                MessageBox.Show("Не удалось подключиться к PostgreSQL.");
                return;
            }

            MessageBox.Show("Подключение к PostgreSQL успешно!");
            Application.Run(new Form1(connectionString));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка подключения:\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}