
using Microsoft.EntityFrameworkCore;
using WarehouseAccounting.Data;
using WarehouseAccounting.Models;

namespace WarehouseAccounting;

public partial class Form1 : Form
{
    private readonly string _connectionString;

    private readonly DataGridView _grid = new();
    private readonly TextBox _name = new();
    private readonly TextBox _article = new();
    private readonly NumericUpDown _price = new();

    public Form1(string connectionString)
    {
        InitializeComponent();
        _connectionString = connectionString;

        Text = "Складской учёт";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;

        BuildInterface();
        LoadProducts();
    }

    private AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        return new AppDbContext(options);
    }

    private void BuildInterface()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var productsTab = new TabPage("Товары");
        var warehousesTab = new TabPage("Склады");
        var stockTab = new TabPage("Остатки");
        var movementsTab = new TabPage("Движения");

        tabs.TabPages.AddRange(new[]
        {
            productsTab, warehousesTab, stockTab, movementsTab
        });

        Controls.Add(tabs);

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 110,
            Padding = new Padding(10),
            AutoSize = false
        };

        _name.Width = 180;
        _article.Width = 140;
        _price.Width = 100;
        _price.DecimalPlaces = 2;
        _price.Maximum = 100000000;

        panel.Controls.Add(new Label { Text = "Название", AutoSize = true });
        panel.Controls.Add(_name);
        panel.Controls.Add(new Label { Text = "Артикул", AutoSize = true });
        panel.Controls.Add(_article);
        panel.Controls.Add(new Label { Text = "Цена", AutoSize = true });
        panel.Controls.Add(_price);

        var addButton = new Button { Text = "Добавить", AutoSize = true };
        var editButton = new Button { Text = "Изменить", AutoSize = true };
        var deleteButton = new Button { Text = "Удалить", AutoSize = true };
        var refreshButton = new Button { Text = "Обновить", AutoSize = true };

        addButton.Click += (_, _) => AddProduct();
        editButton.Click += (_, _) => EditProduct();
        deleteButton.Click += (_, _) => DeleteProduct();
        refreshButton.Click += (_, _) => LoadProducts();

        panel.Controls.AddRange(new Control[]
        {
            addButton, editButton, deleteButton, refreshButton
        });

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        productsTab.Controls.Add(_grid);
        productsTab.Controls.Add(panel);
    }

    private void LoadProducts()
    {
        using var db = CreateDb();

        _grid.DataSource = db.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Article,
                p.Price
            })
            .ToList();
    }

    private void AddProduct()
    {
        if (string.IsNullOrWhiteSpace(_name.Text) ||
            string.IsNullOrWhiteSpace(_article.Text) ||
            _price.Value <= 0)
        {
            MessageBox.Show("Заполните все поля. Цена должна быть больше нуля.");
            return;
        }

        using var db = CreateDb();

        var product = new Product
        {
            Name = _name.Text.Trim(),
            Article = _article.Text.Trim(),
            Price = _price.Value
        };

        db.Products.Add(product);

        try
        {
            db.SaveChanges();
            LoadProducts();
            ClearFields();
            MessageBox.Show("Товар добавлен.");
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Не удалось добавить товар. Проверьте уникальность артикула.");
        }
    }

    private void EditProduct()
    {
        if (_grid.CurrentRow == null) return;

        int id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);

        using var db = CreateDb();
        var product = db.Products.Find(id);

        if (product == null) return;

        if (string.IsNullOrWhiteSpace(_name.Text) ||
            string.IsNullOrWhiteSpace(_article.Text) ||
            _price.Value <= 0)
        {
            MessageBox.Show("Заполните поля новыми значениями.");
            return;
        }

        product.Name = _name.Text.Trim();
        product.Article = _article.Text.Trim();
        product.Price = _price.Value;

        try
        {
            db.SaveChanges();
            LoadProducts();
            ClearFields();
            MessageBox.Show("Товар изменён.");
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Не удалось изменить товар. Проверьте артикул.");
        }
    }

    private void DeleteProduct()
    {
        if (_grid.CurrentRow == null) return;

        int id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);

        var answer = MessageBox.Show(
            "Удалить выбранный товар?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes) return;

        using var db = CreateDb();
        var product = db.Products.Find(id);

        if (product == null) return;

        db.Products.Remove(product);

        try
        {
            db.SaveChanges();
            LoadProducts();
            MessageBox.Show("Товар удалён.");
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Нельзя удалить товар, который используется в остатках или движениях.");
        }
    }

    private void ClearFields()
    {
        _name.Clear();
        _article.Clear();
        _price.Value = 0;
    }
}
