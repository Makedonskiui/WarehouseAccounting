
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
    private readonly DataGridView _warehousesGrid = new();
    private readonly TextBox _warehouseName = new();
    private readonly TextBox _warehouseAddress = new();
    private readonly DataGridView _stockGrid = new();
    private readonly DataGridView _movementsGrid = new();
    private readonly ComboBox _movementProduct = new();
    private readonly ComboBox _movementWarehouse = new();
    private readonly ComboBox _movementType = new();
    private readonly NumericUpDown _movementQuantity = new();
    private readonly TextBox _movementComment = new();  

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
        BuildWarehousesInterface(warehousesTab);
        BuildStockInterface(stockTab);
        BuildMovementsInterface(movementsTab);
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

private void BuildWarehousesInterface(TabPage tab)
{
    var panel = new FlowLayoutPanel
    {
        Dock = DockStyle.Top,
        Height = 90,
        Padding = new Padding(10)
    };

    _warehouseName.Width = 180;
    _warehouseAddress.Width = 220;

    panel.Controls.Add(new Label { Text = "Название", AutoSize = true });
    panel.Controls.Add(_warehouseName);

    panel.Controls.Add(new Label { Text = "Адрес", AutoSize = true });
    panel.Controls.Add(_warehouseAddress);

    var addButton = new Button { Text = "Добавить", AutoSize = true };
    var editButton = new Button { Text = "Изменить", AutoSize = true };
    var deleteButton = new Button { Text = "Удалить", AutoSize = true };
    var refreshButton = new Button { Text = "Обновить", AutoSize = true };

    addButton.Click += (_, _) => AddWarehouse();
    editButton.Click += (_, _) => EditWarehouse();
    deleteButton.Click += (_, _) => DeleteWarehouse();
    refreshButton.Click += (_, _) => LoadWarehouses();

    panel.Controls.AddRange(new Control[]
    {
        addButton, editButton, deleteButton, refreshButton
    });

    _warehousesGrid.Dock = DockStyle.Fill;
    _warehousesGrid.ReadOnly = true;
    _warehousesGrid.AllowUserToAddRows = false;
    _warehousesGrid.SelectionMode =
        DataGridViewSelectionMode.FullRowSelect;
    _warehousesGrid.MultiSelect = false;
    _warehousesGrid.AutoSizeColumnsMode =
        DataGridViewAutoSizeColumnsMode.Fill;

    _warehousesGrid.SelectionChanged += (_, _) =>
    {
        if (_warehousesGrid.CurrentRow == null) return;

        _warehouseName.Text =
            Convert.ToString(_warehousesGrid.CurrentRow.Cells["Name"].Value) ?? "";

        _warehouseAddress.Text =
            Convert.ToString(_warehousesGrid.CurrentRow.Cells["Address"].Value) ?? "";
    };

    tab.Controls.Add(_warehousesGrid);
    tab.Controls.Add(panel);

    LoadWarehouses();
}

private void LoadWarehouses()
{
    using var db = CreateDb();

    _warehousesGrid.DataSource = db.Warehouses
        .AsNoTracking()
        .OrderBy(w => w.Id)
        .Select(w => new
        {
            w.Id,
            w.Name,
            w.Address
        })
        .ToList();
}

private void AddWarehouse()
{
    if (string.IsNullOrWhiteSpace(_warehouseName.Text) ||
        string.IsNullOrWhiteSpace(_warehouseAddress.Text))
    {
        MessageBox.Show("Заполните название и адрес склада.");
        return;
    }

    using var db = CreateDb();

    db.Warehouses.Add(new Warehouse
    {
        Name = _warehouseName.Text.Trim(),
        Address = _warehouseAddress.Text.Trim()
    });

    db.SaveChanges();

    LoadWarehouses();
    ClearWarehouseFields();

    MessageBox.Show("Склад добавлен.");
}

private void EditWarehouse()
{
    if (_warehousesGrid.CurrentRow == null) return;

    int id = Convert.ToInt32(
        _warehousesGrid.CurrentRow.Cells["Id"].Value);

    if (string.IsNullOrWhiteSpace(_warehouseName.Text) ||
        string.IsNullOrWhiteSpace(_warehouseAddress.Text))
    {
        MessageBox.Show("Заполните название и адрес склада.");
        return;
    }

    using var db = CreateDb();

    var warehouse = db.Warehouses.Find(id);

    if (warehouse == null) return;

    warehouse.Name = _warehouseName.Text.Trim();
    warehouse.Address = _warehouseAddress.Text.Trim();

    db.SaveChanges();

    LoadWarehouses();
    ClearWarehouseFields();

    MessageBox.Show("Данные склада изменены.");
}

private void DeleteWarehouse()
{
    if (_warehousesGrid.CurrentRow == null) return;

    int id = Convert.ToInt32(
        _warehousesGrid.CurrentRow.Cells["Id"].Value);

    var answer = MessageBox.Show(
        "Удалить выбранный склад?",
        "Подтверждение",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

    if (answer != DialogResult.Yes) return;

    using var db = CreateDb();

    var warehouse = db.Warehouses.Find(id);

    if (warehouse == null) return;

    bool hasStocks = db.Stocks.Any(s => s.WarehouseId == id);
    bool hasMovements = db.Movements.Any(m => m.WarehouseId == id);

    if (hasStocks || hasMovements)
    {
        MessageBox.Show(
            "Нельзя удалить склад: с ним связаны остатки или движения товаров.");
        return;
    }

    db.Warehouses.Remove(warehouse);
    db.SaveChanges();

    LoadWarehouses();
    ClearWarehouseFields();

    MessageBox.Show("Склад удалён.");
}

private void ClearWarehouseFields()
{
    _warehouseName.Clear();
    _warehouseAddress.Clear();
}


private void BuildStockInterface(TabPage tab)
{
    var panel = new FlowLayoutPanel
    {
        Dock = DockStyle.Top,
        Height = 60,
        Padding = new Padding(10)
    };

    var refreshButton = new Button
    {
        Text = "Обновить остатки",
        AutoSize = true
    };

    refreshButton.Click += (_, _) => LoadStocks();

    panel.Controls.Add(refreshButton);

    _stockGrid.Dock = DockStyle.Fill;
    _stockGrid.ReadOnly = true;
    _stockGrid.AllowUserToAddRows = false;
    _stockGrid.SelectionMode =
        DataGridViewSelectionMode.FullRowSelect;
    _stockGrid.AutoSizeColumnsMode =
        DataGridViewAutoSizeColumnsMode.Fill;

    tab.Controls.Add(_stockGrid);
    tab.Controls.Add(panel);

    LoadStocks();
}

private void LoadStocks()
{
    using var db = CreateDb();

    _stockGrid.DataSource = db.Stocks
        .AsNoTracking()
        .Select(s => new
        {
            Товар = s.Product.Name,
            Артикул = s.Product.Article,
            Склад = s.Warehouse.Name,
            Количество = s.Quantity
        })
        .OrderBy(s => s.Товар)
        .ToList();
}

private void BuildMovementsInterface(TabPage tab)
{
    var panel = new FlowLayoutPanel
    {
        Dock = DockStyle.Top,
        Height = 115,
        Padding = new Padding(10),
        AutoScroll = true
    };

    _movementProduct.Width = 160;
    _movementWarehouse.Width = 160;
    _movementType.Width = 130;

    _movementProduct.DropDownStyle = ComboBoxStyle.DropDownList;
    _movementWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
    _movementType.DropDownStyle = ComboBoxStyle.DropDownList;

    _movementType.Items.AddRange(new object[]
    {
        "Поступление", "Списание"
    });
    _movementType.SelectedIndex = 0;

    _movementQuantity.Width = 100;
    _movementQuantity.DecimalPlaces = 3;
    _movementQuantity.Maximum = 1000000;
    _movementQuantity.Minimum = 0.001M;
    _movementQuantity.Value = 1;

    _movementComment.Width = 150;

    panel.Controls.Add(new Label { Text = "Товар", AutoSize = true });
    panel.Controls.Add(_movementProduct);
    panel.Controls.Add(new Label { Text = "Склад", AutoSize = true });
    panel.Controls.Add(_movementWarehouse);
    panel.Controls.Add(new Label { Text = "Операция", AutoSize = true });
    panel.Controls.Add(_movementType);
    panel.Controls.Add(new Label { Text = "Количество", AutoSize = true });
    panel.Controls.Add(_movementQuantity);
    panel.Controls.Add(new Label { Text = "Комментарий", AutoSize = true });
    panel.Controls.Add(_movementComment);

    var executeButton = new Button
    {
        Text = "Выполнить операцию",
        AutoSize = true
    };

    var refreshButton = new Button
    {
        Text = "Обновить",
        AutoSize = true
    };

    executeButton.Click += (_, _) => ExecuteMovement();
    refreshButton.Click += (_, _) => LoadMovements();

    panel.Controls.Add(executeButton);
    panel.Controls.Add(refreshButton);

    _movementsGrid.Dock = DockStyle.Fill;
    _movementsGrid.ReadOnly = true;
    _movementsGrid.AllowUserToAddRows = false;
    _movementsGrid.SelectionMode =
        DataGridViewSelectionMode.FullRowSelect;
    _movementsGrid.AutoSizeColumnsMode =
        DataGridViewAutoSizeColumnsMode.Fill;

    tab.Controls.Add(_movementsGrid);
    tab.Controls.Add(panel);

    LoadMovementOptions();
    LoadMovements();
}

private void LoadMovementOptions()
{
    using var db = CreateDb();

    _movementProduct.DataSource = db.Products
        .AsNoTracking()
        .OrderBy(p => p.Name)
        .ToList();

    _movementProduct.DisplayMember = "Name";
    _movementProduct.ValueMember = "Id";

    _movementWarehouse.DataSource = db.Warehouses
        .AsNoTracking()
        .OrderBy(w => w.Name)
        .ToList();

    _movementWarehouse.DisplayMember = "Name";
    _movementWarehouse.ValueMember = "Id";
}

private void LoadMovements()
{
    using var db = CreateDb();

    _movementsGrid.DataSource = db.Movements
        .AsNoTracking()
        .OrderByDescending(m => m.Date)
        .Select(m => new
        {
            m.Id,
            Товар = m.Product.Name,
            Склад = m.Warehouse.Name,
            Операция = m.Type,
            Количество = m.Quantity,
            Дата = m.Date,
            Пользователь = m.User.FullName,
            Комментарий = m.Comment
        })
        .ToList();
}

private void ExecuteMovement()
{
    if (_movementProduct.SelectedValue == null ||
        _movementWarehouse.SelectedValue == null ||
        _movementType.SelectedItem == null)
    {
        MessageBox.Show("Сначала добавьте товар и склад.");
        return;
    }

    int productId = Convert.ToInt32(_movementProduct.SelectedValue);
    int warehouseId = Convert.ToInt32(_movementWarehouse.SelectedValue);

    decimal quantity = _movementQuantity.Value;
    string type = _movementType.SelectedItem.ToString()!;

    using var db = CreateDb();

    var stock = db.Stocks.FirstOrDefault(s =>
        s.ProductId == productId &&
        s.WarehouseId == warehouseId);

    if (type == "Списание")
    {
        if (stock == null || stock.Quantity < quantity)
        {
            MessageBox.Show("Недостаточно товара на складе.");
            return;
        }

        stock.Quantity -= quantity;
    }
    else
    {
        if (stock == null)
        {
            stock = new Stock
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = 0
            };

            db.Stocks.Add(stock);
        }

        stock.Quantity += quantity;
    }

    var user = db.Users.FirstOrDefault(u => u.Login == "operator");

    if (user == null)
    {
        user = new User
        {
            Login = "operator",
            PasswordHash = string.Empty,
            FullName = "Оператор системы",
            Role = "Оператор"
        };

        db.Users.Add(user);
    }

    db.Movements.Add(new Movement
    {
        ProductId = productId,
        WarehouseId = warehouseId,
        User = user,
        Type = type,
        Quantity = quantity,
        Date = DateTime.UtcNow,
        Comment = _movementComment.Text.Trim()
    });

    try
    {
        db.SaveChanges();

        LoadStocks();
        LoadMovements();

        _movementQuantity.Value = 1;
        _movementComment.Clear();

        MessageBox.Show("Операция успешно выполнена.");
    }
    catch (DbUpdateException ex)
    {
        MessageBox.Show(
            $"Ошибка сохранения операции:\n{ex.GetBaseException().Message}");
    }
}


}
