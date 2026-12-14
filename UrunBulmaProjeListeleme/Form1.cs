using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UrunBulmaProjeListeleme;

public partial class Form1 : Form
{
    private const int MaterialCacheVersion = 1;
    private readonly string _depotFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
        "Depo Malzeme Listesi");
    private readonly string _materialCachePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "UrunBulmaProjeListeleme",
        "materials-cache.json");
    private readonly string _brandOverridesPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "UrunBulmaProjeListeleme",
        "marka-duzeltmeleri.json");
    private readonly string _deletedItemsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "UrunBulmaProjeListeleme",
        "silinen-malzemeler.json");
    private Dictionary<string, DeletedItem> _deletedItems = new(StringComparer.Ordinal);
    private readonly Button _deleteButton = new();
    private const string UnknownBrand = "Bilinmiyor";
    private const int BrandColumnIndex = 4;
    private Dictionary<string, BrandOverride> _brandOverrides = new(StringComparer.Ordinal);
    private string? _confirmedBrand;

    private readonly TextBox _searchBox = new();
    private readonly ComboBox _categoryFilter = new();
    private readonly ComboBox _brandFilter = new();
    private readonly ComboBox _projectFilter = new();
    private readonly CheckBox _showSelectedOnlyCheckBox = new();
    private readonly DataGridView _grid = new();
    private readonly Label _statusLabel = new();
    private readonly Label _resultsLabel = new();
    private readonly Label _selectionLabel = new();
    private readonly Button _exportButton = new();
    private readonly Button _selectVisibleButton = new();
    private readonly Button _clearSelectionsButton = new();
    private static readonly (string Brand, string[] Aliases)[] KnownBrands =
    [
        ("Phoenix Contact", ["phoenix contact", "phoenix"]),
        ("Pepperl+Fuchs", ["pepperl+fuchs", "pepperl fuchs", "pepperl-fuchs"]),
        ("Schneider Electric", ["schneider electric", "schneider", "xs7", "xcmd", "xck"]),
        ("SKF", ["skf"]),
        ("FAG", ["fag"]),
        ("INA", ["ina"]),
        ("NSK", ["nsk"]),
        ("NTN", ["ntn"]),
        ("Koyo", ["koyo"]),
        ("Timken", ["timken"]),
        ("Schaeffler", ["schaeffler"]),
        ("Wilo", ["wilo"]),
        ("Würth", ["wurth"]),
        ("Loctite", ["loctite"]),
        ("Valeo", ["valeo"]),
        ("Tridonic", ["tridonic"]),
        ("Brady", ["brady"]),
        ("Gamak", ["gamak"]),
        ("Edding", ["edding"]),
        ("Nade", ["nade"]),
        ("Schunk", ["schunk"]),
        ("KSB", ["ksb"]),
        ("Continental", ["continental"]),
        ("KUKA", ["kuka"]),
        ("Mitutoyo", ["mitutoyo"]),
        ("Tesa", ["tesa"]),
        ("Insize", ["insize"]),
        ("DeWalt", ["dewalt"]),
        ("Gedore", ["gedore"]),
        ("Optibelt", ["optibelt"]),
        ("Makita", ["makita"]),
        ("Milwaukee", ["milwaukee"]),
        ("Danfoss", ["danfoss"]),
        ("Grundfos", ["grundfos"]),
        ("Gates", ["gates"]),
        ("Bürkert", ["burkert"]),
        ("Wera", ["wera"]),
        ("Henkel", ["henkel"]),
        ("Mitsubishi Electric", ["mitsubishi electric", "mitsubishi"]),
        ("Bosch Rexroth", ["bosch rexroth", "rexroth"]),
        ("Mean Well", ["mean well"]),
        ("Murrelektronik", ["murrelektronik"]),
        ("Weidmüller", ["weidmuller"]),
        ("Siemens", ["siemens"]),
        ("Omron", ["omron"]),
        ("Festo", ["festo", "dsnu", "advu", "advul"]),
        ("SMC", ["smc"]),
        ("Fanuc", ["fanuc"]),
        ("Delta", ["delta"]),
        ("Yaskawa", ["yaskawa"]),
        ("Panasonic", ["panasonic"]),
        ("Moso", ["moso"]),
        ("Pizzato", ["pizzato"]),
        ("Keyence", ["keyence"]),
        ("Datalogic", ["datalogic"]),
        ("Balluff", ["balluff", "balluf", "bes-516"]),
        ("Turck", ["turck"]),
        ("Leuze", ["leuze"]),
        ("Baumer", ["baumer"]),
        ("Autonics", ["autonics"]),
        ("Pilz", ["pilz"]),
        ("SICK", ["sick"]),
        ("IFM", ["ifm"]),
        ("ABB", ["abb"]),
        ("WAGO", ["wago"]),
        ("Eaton", ["eaton"]),
        ("Moxa", ["moxa"]),
        ("Lenze", ["lenze"]),
        ("Parker", ["parker"]),
        ("Airtac", ["airtac"]),
        ("Camozzi", ["camozzi"]),
        ("Norgren", ["norgren"]),
        ("Harting", ["harting"]),
        ("Rittal", ["rittal"]),
        ("Beckhoff", ["beckhoff"]),
        ("Cognex", ["cognex"]),
        ("Pro-face", ["pro-face", "proface"]),
        ("Intel", ["intel"]),
        ("Dell", ["dell"]),
        ("HP", ["hewlett packard"])
    ];
    private static readonly (string Brand, string Alias)[] NormalizedBrandAliases = KnownBrands
        .SelectMany(entry => entry.Aliases.Select(alias =>
            (Brand: entry.Brand, Alias: NormalizeWords(alias))))
        .ToArray();

    private List<MaterialItem> _items = [];
    private List<MaterialItem> _visibleItems = [];
    private readonly HashSet<MaterialItem> _selectedItems = [];
    private bool _updatingFilters;
    private int _sortColumnIndex = -1;
    private bool _sortAscending = true;
    private CancellationTokenSource? _filterCancellation;
    private bool _isLoading;
    private bool _hasStockCardItems;

    public Form1()
    {
        InitializeComponent();
        BuildInterface();
        Shown += (_, _) => LoadDepotLists();
    }

    private void BuildInterface()
    {
        Text = "Ürün Bulma ve Proje Listesi";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 620);
        ClientSize = new Size(1420, 820);
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(245, 247, 250);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(18)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        Controls.Add(root);

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 55, 85),
            Padding = new Padding(16, 10, 14, 10)
        };
        root.Controls.Add(header, 0, 0);

        var title = new Label
        {
            Text = "Malzeme Bulucu",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 18F),
            AutoSize = true,
            Location = new Point(14, 16)
        };
        header.Controls.Add(title);

        var headerActions = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = header.BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        header.Controls.Add(headerActions);

        _exportButton.Text = "Seçilenleri Excel'e Çıkar";
        _exportButton.AutoSize = true;
        _exportButton.Margin = new Padding(3, 5, 3, 5);
        _exportButton.BackColor = Color.FromArgb(31, 145, 105);
        _exportButton.ForeColor = Color.White;
        _exportButton.FlatStyle = FlatStyle.Flat;
        _exportButton.Padding = new Padding(12, 6, 12, 6);
        _exportButton.Enabled = false;
        _exportButton.FlatAppearance.BorderSize = 0;
        _exportButton.Click += (_, _) => ExportSelectedItems();
        headerActions.Controls.Add(_selectVisibleButton);

        _selectVisibleButton.Text = "Filtredekileri seç";
        _selectVisibleButton.AutoSize = true;
        _selectVisibleButton.Margin = new Padding(3, 5, 3, 5);
        _selectVisibleButton.BackColor = Color.FromArgb(230, 149, 50);
        _selectVisibleButton.ForeColor = Color.White;
        _selectVisibleButton.FlatStyle = FlatStyle.Flat;
        _selectVisibleButton.Padding = new Padding(12, 6, 12, 6);
        _selectVisibleButton.Enabled = false;
        _selectVisibleButton.FlatAppearance.BorderSize = 0;
        _selectVisibleButton.Click += (_, _) => SelectVisibleItems();
        headerActions.Controls.Add(_clearSelectionsButton);

        _clearSelectionsButton.Text = "Seçimleri temizle";
        _clearSelectionsButton.AutoSize = true;
        _clearSelectionsButton.Margin = new Padding(3, 5, 3, 5);
        _clearSelectionsButton.BackColor = Color.FromArgb(180, 75, 75);
        _clearSelectionsButton.ForeColor = Color.White;
        _clearSelectionsButton.FlatStyle = FlatStyle.Flat;
        _clearSelectionsButton.Padding = new Padding(12, 6, 12, 6);
        _clearSelectionsButton.Enabled = false;
        _clearSelectionsButton.FlatAppearance.BorderSize = 0;
        _clearSelectionsButton.Click += (_, _) => ClearSelectedItems();
        headerActions.Controls.Add(_deleteButton);

        _deleteButton.Text = "Listeden Sil";
        _deleteButton.AutoSize = true;
        _deleteButton.Margin = new Padding(3, 5, 3, 5);
        _deleteButton.BackColor = Color.FromArgb(120, 40, 40);
        _deleteButton.ForeColor = Color.White;
        _deleteButton.FlatStyle = FlatStyle.Flat;
        _deleteButton.Padding = new Padding(12, 6, 12, 6);
        _deleteButton.Enabled = false;
        _deleteButton.FlatAppearance.BorderSize = 0;
        _deleteButton.Click += (_, _) => DeleteItems();
        headerActions.Controls.Add(_exportButton);

        var loadButton = new Button
        {
            Text = "Depo Listesini Yenile",
            AutoSize = true,
            Margin = new Padding(3, 5, 3, 5),
            BackColor = Color.FromArgb(45, 130, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(12, 6, 12, 6)
        };
        loadButton.FlatAppearance.BorderSize = 0;
        loadButton.Click += (_, _) => LoadDepotLists();
        headerActions.Controls.Add(loadButton);

        var filters = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 2,
            BackColor = Color.White,
            Padding = new Padding(14, 10, 14, 8),
            Margin = new Padding(0, 10, 0, 10)
        };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7));
        filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(filters, 0, 1);

        AddFilterLabel(filters, "Ara (malzeme, kod, marka, kaynak)", 0);
        AddFilterLabel(filters, "Kategori", 1);
        AddFilterLabel(filters, "Marka (seçin veya yazın)", 2);
        AddFilterLabel(filters, "Proje / Liste", 3);
        AddFilterLabel(filters, "Görünüm", 4);
        AddFilterLabel(filters, "Filtre", 5);

        _searchBox.Dock = DockStyle.Fill;
        _searchBox.PlaceholderText = "Örn. sensör, buton veya ürün kodu";
        _searchBox.Margin = new Padding(3, 3, 12, 3);
        _searchBox.TextChanged += (_, _) => ApplyFilters();
        filters.Controls.Add(_searchBox, 0, 1);

        ConfigureFilter(_categoryFilter);
        _categoryFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
        filters.Controls.Add(_categoryFilter, 1, 1);

        ConfigureFilter(_brandFilter);
        _brandFilter.DropDownStyle = ComboBoxStyle.DropDown;
        _brandFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
        _brandFilter.TextChanged += (_, _) => ApplyFilters();
        filters.Controls.Add(_brandFilter, 2, 1);

        ConfigureFilter(_projectFilter);
        _projectFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
        filters.Controls.Add(_projectFilter, 3, 1);

        _showSelectedOnlyCheckBox.Text = "Seçilenleri göster";
        _showSelectedOnlyCheckBox.Dock = DockStyle.Fill;
        _showSelectedOnlyCheckBox.AutoSize = false;
        _showSelectedOnlyCheckBox.Margin = new Padding(3, 3, 0, 3);
        _showSelectedOnlyCheckBox.CheckedChanged += (_, _) => ApplyFilters();
        filters.Controls.Add(_showSelectedOnlyCheckBox, 4, 1);

        var clearButton = new Button
        {
            Text = "Temizle",
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 3, 0, 3),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(235, 239, 244)
        };
        clearButton.Click += (_, _) =>
        {
            _searchBox.Clear();
            if (_categoryFilter.Items.Count > 0)
            {
                _categoryFilter.SelectedIndex = 0;
            }

            if (_projectFilter.Items.Count > 0)
            {
                _projectFilter.SelectedIndex = 0;
            }

            if (_brandFilter.Items.Count > 0)
            {
                _brandFilter.SelectedIndex = 0;
            }

            _showSelectedOnlyCheckBox.Checked = false;
        };
        filters.Controls.Add(clearButton, 5, 1);

        ConfigureGrid();
        root.Controls.Add(_grid, 0, 2);

        var footer = new Panel { Dock = DockStyle.Fill };
        root.Controls.Add(footer, 0, 3);
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.ForeColor = Color.FromArgb(80, 90, 105);
        footer.Controls.Add(_statusLabel);
        _resultsLabel.Dock = DockStyle.Right;
        _resultsLabel.Width = 220;
        _resultsLabel.TextAlign = ContentAlignment.MiddleRight;
        _resultsLabel.ForeColor = Color.FromArgb(30, 55, 85);
        _resultsLabel.Font = new Font(Font, FontStyle.Bold);
        footer.Controls.Add(_resultsLabel);
        _selectionLabel.Dock = DockStyle.Right;
        _selectionLabel.Width = 150;
        _selectionLabel.TextAlign = ContentAlignment.MiddleRight;
        _selectionLabel.ForeColor = Color.FromArgb(31, 115, 85);
        _selectionLabel.Font = new Font(Font, FontStyle.Bold);
        footer.Controls.Add(_selectionLabel);

        _statusLabel.Text = "Malzeme listesi yükleniyor...";
        UpdateSelectionCount();
    }

    private static void AddFilterLabel(TableLayoutPanel panel, string text, int column)
    {
        panel.Controls.Add(new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(65, 75, 90),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(3, 0, 3, 0)
        }, column, 0);
    }

    private static void ConfigureFilter(ComboBox filter)
    {
        filter.Dock = DockStyle.Fill;
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.Margin = new Padding(3, 3, 12, 3);
    }

    private void ConfigureGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = false;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.MultiSelect = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoGenerateColumns = false;
        _grid.VirtualMode = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersVisible = false;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 236, 243);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 50, 70);
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        _grid.ColumnHeadersHeight = 38;
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 233, 250);
        _grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 40, 60);
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        _grid.RowTemplate.Height = 30;

        _grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "Selected",
            HeaderText = "Seç",
            DataPropertyName = nameof(MaterialItem.IsSelected),
            FillWeight = 5,
            ReadOnly = false,
            ThreeState = false
        });
        _grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            // Yalnız onay kutusu anında işlenir; marka hücresi Enter/hücreden çıkınca kaydedilir.
            if (_grid.IsCurrentCellDirty && _grid.CurrentCell?.ColumnIndex == 0)
            {
                _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        };
        _grid.CellValueNeeded += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _visibleItems.Count)
            {
                return;
            }

            var item = _visibleItems[e.RowIndex];
            e.Value = e.ColumnIndex switch
            {
                0 => item.IsSelected,
                1 => item.Category,
                2 => item.Material,
                3 => item.Code,
                4 => item.Brand,
                5 => item.Unit,
                6 => item.Project,
                _ => null
            };
        };
        _grid.CellValuePushed += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _visibleItems.Count)
            {
                return;
            }

            if (e.ColumnIndex == BrandColumnIndex)
            {
                // Onaysız yazı hiçbir yoldan (filtre, yenileme, kapanış) kaydedilmez.
                var pushed = (Convert.ToString(e.Value) ?? string.Empty).Trim();
                var confirmed = _confirmedBrand;
                _confirmedBrand = null;
                if (confirmed is null || !string.Equals(pushed, confirmed, StringComparison.Ordinal))
                {
                    _grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
                    return;
                }

                SetManualBrand(_visibleItems[e.RowIndex], pushed);
                return;
            }

            if (e.ColumnIndex != 0)
            {
                return;
            }

            var item = _visibleItems[e.RowIndex];
            item.IsSelected = Equals(e.Value, true);
            if (item.IsSelected)
            {
                _selectedItems.Add(item);
            }
            else
            {
                _selectedItems.Remove(item);
            }

            if (_showSelectedOnlyCheckBox.Checked)
            {
                ApplyFilters();
            }
            else
            {
                UpdateSelectionCount();
            }
        };

        AddGridColumn("Kategori", nameof(MaterialItem.Category), 16);
        AddGridColumn("Malzeme", nameof(MaterialItem.Material), 34);
        AddGridColumn("Sipariş ve Stok Kodu", nameof(MaterialItem.Code), 20);
        AddGridColumn("Marka", nameof(MaterialItem.Brand), 12);
        AddGridColumn("Birim", nameof(MaterialItem.Unit), 8);
        AddGridColumn("Proje / Liste", nameof(MaterialItem.Project), 28);
        ConfigureBrandEditing();
        _grid.SelectionChanged += (_, _) => UpdateDeleteButton();
        _grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete && !_grid.IsCurrentCellInEditMode)
            {
                e.Handled = true;
                DeleteItems();
            }
        };
        _grid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.ColumnIndex == 0)
            {
                return;
            }

            _sortAscending = _sortColumnIndex != e.ColumnIndex || !_sortAscending;
            _sortColumnIndex = e.ColumnIndex;
            ApplyFilters();
        };
    }

    private void AddGridColumn(string header, string property, float fillWeight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = fillWeight,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.Programmatic
        });
    }

    // Yalnız "Bilinmiyor" markalı satırlarda hücreye tıklayınca marka yazılabilir.
    // Onaylanan marka kilitlenir (bir daha değiştirilemez). Girilenler Excel'e değil,
    // ayrı bir dosyaya kaydedilir (_brandOverridesPath) ve her yüklemede yeniden uygulanır.
    private void ConfigureBrandEditing()
    {
        var unknownFont = new Font(Font, FontStyle.Italic);
        var brandColumn = _grid.Columns[BrandColumnIndex];
        brandColumn.ReadOnly = false;
        brandColumn.ToolTipText = $"\"{UnknownBrand}\" yazan markaya tıklayıp doğru markayı yazabilirsiniz.";

        _grid.CellBeginEdit += (_, e) =>
        {
            _confirmedBrand = null;
            if (e.ColumnIndex == BrandColumnIndex && !CanEditBrand(e.RowIndex))
            {
                e.Cancel = true;
            }
        };
        _grid.CellValidating += (_, e) =>
        {
            if (e.ColumnIndex != BrandColumnIndex || !_grid.IsCurrentCellInEditMode ||
                e.RowIndex < 0 || e.RowIndex >= _visibleItems.Count)
            {
                return;
            }

            var text = Convert.ToString(e.FormattedValue)?.Trim() ?? string.Empty;
            if (IsUnknownBrand(text))
            {
                return;
            }

            var brand = CanonicalBrand(text);
            var answer = MessageBox.Show(
                this,
                $"{_visibleItems[e.RowIndex].Material}\r\n\r\nMarka \"{brand}\" olarak kaydedilsin mi?\r\n" +
                "Kaydettikten sonra bu marka değiştirilemez.",
                "Marka kaydı",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                _confirmedBrand = text; // yalnız onaylanan metin kaydedilir (CellValuePushed)
            }
            else if (answer == DialogResult.No)
            {
                e.Cancel = true; // yazmaya devam: düzeltip tekrar Enter
            }
            // İptal: onay yok → yazılan atılır, "Bilinmiyor" kalır.
        };
        _grid.CellClick += (_, e) =>
        {
            if (e.ColumnIndex == BrandColumnIndex && ModifierKeys == Keys.None &&
                !_grid.IsCurrentCellInEditMode && CanEditBrand(e.RowIndex))
            {
                _grid.BeginEdit(true);
            }
        };
        _grid.EditingControlShowing += (_, e) =>
        {
            if (e.Control is not TextBox textBox)
            {
                return;
            }

            if (_grid.CurrentCell?.ColumnIndex == BrandColumnIndex)
            {
                var suggestions = new AutoCompleteStringCollection();
                suggestions.AddRange(GetKnownBrandNames());
                textBox.AutoCompleteCustomSource = suggestions;
                textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            else
            {
                textBox.AutoCompleteMode = AutoCompleteMode.None;
            }
        };
        _grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex != BrandColumnIndex || e.RowIndex < 0 ||
                e.RowIndex >= _visibleItems.Count || e.CellStyle is null)
            {
                return;
            }

            var item = _visibleItems[e.RowIndex];
            if (item.IsManualBrand)
            {
                e.CellStyle.ForeColor = Color.FromArgb(25, 90, 160);
            }
            else if (IsUnknownBrand(item.Brand))
            {
                e.CellStyle.ForeColor = Color.FromArgb(140, 100, 30);
                e.CellStyle.Font = unknownFont;
            }
        };
        _grid.CellToolTipTextNeeded += (_, e) =>
        {
            if (e.ColumnIndex != BrandColumnIndex || e.RowIndex < 0 || e.RowIndex >= _visibleItems.Count)
            {
                return;
            }

            var item = _visibleItems[e.RowIndex];
            if (item.IsManualBrand)
            {
                e.ToolTipText = "Elle girildi (kilitli).";
            }
            else if (IsUnknownBrand(item.Brand))
            {
                e.ToolTipText = "Markayı yazmak için tıklayın.";
            }
        };
    }

    private bool CanEditBrand(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _visibleItems.Count)
        {
            return false;
        }

        var item = _visibleItems[rowIndex];
        return !item.IsManualBrand && IsUnknownBrand(item.Brand);
    }

    private static bool IsUnknownBrand(string? brand) =>
        string.IsNullOrWhiteSpace(brand) ||
        brand.Trim().Equals(UnknownBrand, StringComparison.CurrentCultureIgnoreCase);

    private string[] GetKnownBrandNames() =>
        KnownBrands.Select(entry => entry.Brand)
            .Concat(_items.Select(item => item.Brand))
            .Where(brand => !IsUnknownBrand(brand))
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(brand => brand, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();

    // Yazılan marka listede varsa onun yazılışı kullanılır ("siemens" -> "Siemens",
    // "phoenix" -> "Phoenix Contact"); yoksa yazıldığı gibi kalır.
    private string CanonicalBrand(string text)
    {
        var existing = GetKnownBrandNames()
            .FirstOrDefault(brand => brand.Equals(text, StringComparison.CurrentCultureIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        var normalized = NormalizeWords(text);
        foreach (var (brand, alias) in NormalizedBrandAliases)
        {
            if (alias == normalized)
            {
                return brand;
            }
        }

        return text;
    }

    private void SetManualBrand(MaterialItem item, string text)
    {
        var key = item.ItemKey;
        if (key.Length == 0)
        {
            _statusLabel.Text = "Bu satırın kodu ve adı boş olduğu için marka kaydedilemedi.";
            return;
        }

        text = text.Trim();
        if (IsUnknownBrand(text) || item.IsManualBrand || _brandOverrides.ContainsKey(key))
        {
            return; // boş bırakıldı ya da marka zaten elle girilmiş (kilitli)
        }

        var brand = CanonicalBrand(text);
        _brandOverrides[key] = new BrandOverride
        {
            Brand = brand,
            Code = item.Code,
            Material = item.Material,
            UpdatedAt = DateTime.Now
        };

        foreach (var target in _items.Where(other => other.ItemKey == key).Append(item).Distinct())
        {
            ApplyBrand(target, brand);
        }

        try
        {
            SaveBrandOverrides();
            _statusLabel.Text = $"Marka kaydedildi (kilitli): {item.Material} → {item.Brand}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _statusLabel.Text = $"Marka ekranda değişti ama kaydedilemedi ({_brandOverridesPath}): {ex.Message}";
        }

        AddBrandFilterOption(brand);
        _grid.InvalidateColumn(BrandColumnIndex);
    }

    private static void ApplyBrand(MaterialItem item, string manualBrand)
    {
        item.Brand = manualBrand;
        item.IsManualBrand = true;
        item.RefreshSearchText();
    }

    private void AddBrandFilterOption(string brand)
    {
        var index = 1;
        for (; index < _brandFilter.Items.Count; index++)
        {
            var existing = _brandFilter.Items[index]?.ToString() ?? string.Empty;
            var comparison = string.Compare(existing, brand, StringComparison.CurrentCultureIgnoreCase);
            if (comparison == 0)
            {
                return;
            }

            if (comparison > 0)
            {
                break;
            }
        }

        _updatingFilters = true;
        try
        {
            _brandFilter.Items.Insert(Math.Min(index, _brandFilter.Items.Count), brand);
        }
        finally
        {
            _updatingFilters = false;
        }
    }

    private static (Dictionary<string, BrandOverride> Overrides, int Applied, string? Error) LoadBrandOverrides(
        string path, List<MaterialItem> items)
    {
        var overrides = new Dictionary<string, BrandOverride>(StringComparer.Ordinal);
        var file = ReadUserFile<BrandOverrideFile>(path, "Marka düzeltmeleri", out var error);
        foreach (var (key, value) in file?.Overrides ?? [])
        {
            if (!string.IsNullOrWhiteSpace(key) && !IsUnknownBrand(value?.Brand))
            {
                overrides[key] = value!;
            }
        }

        var applied = 0;
        foreach (var item in items)
        {
            if (overrides.TryGetValue(item.ItemKey, out var entry))
            {
                ApplyBrand(item, entry.Brand.Trim());
                applied++;
            }
        }

        return (overrides, applied, error);
    }

    private void SaveBrandOverrides() =>
        WriteUserFile(_brandOverridesPath, new BrandOverrideFile
        {
            Version = 1,
            Overrides = _brandOverrides
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .ToDictionary(pair => pair.Key, pair => pair.Value)
        });

    // Listeden silinen malzemeler: Excel'e dokunulmaz, her yüklemede listeden çıkarılır.
    private static (Dictionary<string, DeletedItem> Deleted, int Removed, string? Error) LoadDeletedItems(
        string path, List<MaterialItem> items)
    {
        var deleted = new Dictionary<string, DeletedItem>(StringComparer.Ordinal);
        var file = ReadUserFile<DeletedItemFile>(path, "Silinen malzemeler", out var error);
        foreach (var (key, value) in file?.Items ?? [])
        {
            if (!string.IsNullOrWhiteSpace(key) && value is not null)
            {
                deleted[key] = value;
            }
        }

        var removed = deleted.Count == 0 ? 0 : items.RemoveAll(item => deleted.ContainsKey(item.ItemKey));
        return (deleted, removed, error);
    }

    private void SaveDeletedItems() =>
        WriteUserFile(_deletedItemsPath, new DeletedItemFile
        {
            Version = 1,
            Items = _deletedItems
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .ToDictionary(pair => pair.Key, pair => pair.Value)
        });

    private void DeleteItems()
    {
        if (_isLoading || _items.Count == 0)
        {
            return;
        }

        if (_grid.IsCurrentCellInEditMode && !_grid.EndEdit())
        {
            _grid.CancelEdit();
            _grid.EndEdit();
        }

        // İşaretli (Seç) malzemeler; işaretli yoksa listede seçili satırlar.
        var targets = _selectedItems.Count > 0
            ? _selectedItems.ToList()
            : _grid.SelectedRows.Cast<DataGridViewRow>()
                .Select(row => row.Index)
                .Where(index => index >= 0 && index < _visibleItems.Count)
                .OrderBy(index => index)
                .Select(index => _visibleItems[index])
                .ToList();
        if (targets.Count == 0)
        {
            _statusLabel.Text = "Silmek için malzemeyi işaretleyin ya da satırını seçin.";
            return;
        }

        var preview = string.Join(Environment.NewLine,
            targets.Take(8).Select(item => $"• {item.Material}  ({item.Code})"));
        if (targets.Count > 8)
        {
            preview += $"{Environment.NewLine}... ve {targets.Count - 8} malzeme daha";
        }

        var answer = MessageBox.Show(
            this,
            $"{targets.Count} malzeme listeden silinsin mi?\r\n\r\n{preview}\r\n\r\n" +
            "Silinenler bir daha listede görünmez. Depo Excel dosyalarına dokunulmaz.",
            "Malzeme sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in targets)
        {
            if (item.ItemKey.Length == 0)
            {
                continue;
            }

            keys.Add(item.ItemKey);
            _deletedItems[item.ItemKey] = new DeletedItem
            {
                Code = item.Code,
                Material = item.Material,
                Brand = item.Brand,
                DeletedAt = DateTime.Now
            };
        }

        var targetSet = targets.ToHashSet();
        var removed = _items.RemoveAll(item => targetSet.Contains(item) || keys.Contains(item.ItemKey));
        _selectedItems.RemoveWhere(item => targetSet.Contains(item) || keys.Contains(item.ItemKey));
        foreach (var item in targetSet)
        {
            item.IsSelected = false;
        }

        var culture = CultureInfo.GetCultureInfo("tr-TR");
        try
        {
            SaveDeletedItems();
            _statusLabel.Text = $"{removed.ToString("N0", culture)} malzeme listeden silindi.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _statusLabel.Text = $"Malzeme listeden çıktı ama silme kaydedilemedi ({_deletedItemsPath}): {ex.Message}";
        }

        Text = $"Ürün Bulma ve Proje Listesi - {_items.Count.ToString("N0", culture)} ürün";
        _grid.ClearSelection();
        ApplyFilters();
    }

    private static T? ReadUserFile<T>(string path, string label, out string? error) where T : class
    {
        error = null;
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            // Bozuk dosyanın üstüne yazıp kayıtları kaybetmemek için kenara al.
            var backup = Path.ChangeExtension(path, $".bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
            try
            {
                File.Move(path, backup);
            }
            catch (Exception moveError) when (moveError is IOException or UnauthorizedAccessException)
            {
                backup = path;
            }

            error = $"{label} okunamadı, dosya kenara alındı ({backup}): {ex.Message}";
            return null;
        }
    }

    private static void WriteUserFile<T>(string path, T value)
    {
        var directory = Path.GetDirectoryName(path)
            ?? throw new InvalidOperationException($"Klasör belirlenemedi: {path}");
        Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(value, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        var temporaryPath = path + ".tmp";
        File.WriteAllText(temporaryPath, json, new UTF8Encoding(false));
        File.Move(temporaryPath, path, true);
    }

    private async void LoadDepotLists()
    {
        if (_isLoading)
        {
            return;
        }

        if (_grid.IsCurrentCellInEditMode && !_grid.EndEdit())
        {
            _grid.CancelEdit();
            _grid.EndEdit();
        }

        _isLoading = true;
        _selectVisibleButton.Enabled = false;
        _clearSelectionsButton.Enabled = false;
        try
        {
            UseWaitCursor = true;
            _statusLabel.Text = "Depo malzeme dosyaları okunuyor...";
            var (loadedItems, fileErrors, loadedFromCache) = await LoadMaterialDataAsync();
            var deletedPath = _deletedItemsPath;
            var deletedItems = await Task.Run(() => LoadDeletedItems(deletedPath, loadedItems));
            if (deletedItems.Error is not null)
            {
                fileErrors.Add(deletedItems.Error);
            }

            var overridesPath = _brandOverridesPath;
            var brandOverrides = await Task.Run(() => LoadBrandOverrides(overridesPath, loadedItems));
            if (brandOverrides.Error is not null)
            {
                fileErrors.Add(brandOverrides.Error);
            }

            var filterOptions = await Task.Run(() => CreateFilterOptions(loadedItems));
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            _brandOverrides = brandOverrides.Overrides;
            _deletedItems = deletedItems.Deleted;
            _items = loadedItems;
            _selectedItems.Clear();
            _hasStockCardItems = loadedItems.Any(item => item.IsStockCardRecord);
            PopulateFilters(filterOptions);
            ApplyFilters();
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            Text = $"Ürün Bulma ve Proje Listesi - {loadedItems.Count.ToString("N0", culture)} ürün";
            _statusLabel.Text = loadedFromCache
                ? $"{loadedItems.Count.ToString("N0", culture)} ürün kayıtlı önbellekten yüklendi."
                : fileErrors.Count == 0
                    ? $"{loadedItems.Count.ToString("N0", culture)} tekil ürün yüklendi: {_depotFolder}"
                    : $"{loadedItems.Count.ToString("N0", culture)} ürün yüklendi; {fileErrors.Count} dosya incelenemedi.";
            if (brandOverrides.Applied > 0)
            {
                _statusLabel.Text += $" Elle girilen marka: {brandOverrides.Applied.ToString("N0", culture)}.";
            }

            if (deletedItems.Removed > 0)
            {
                _statusLabel.Text += $" Listeden silinmiş: {deletedItems.Removed.ToString("N0", culture)}.";
            }

            if (fileErrors.Count > 0)
            {
                var displayedErrors = fileErrors.Take(15).ToArray();
                var remainingCount = fileErrors.Count - displayedErrors.Length;
                var details = string.Join(Environment.NewLine, displayedErrors);
                if (remainingCount > 0)
                {
                    details += $"{Environment.NewLine}... ve {remainingCount} dosya daha.";
                }

                MessageBox.Show(
                    this,
                    $"Bazı dosyalar içe aktarılamadı. Diğer okunabilir listeler yüklendi.\r\n\r\n{details}",
                    "İçe aktarma uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            _statusLabel.Text = $"{ex.GetType().Name}: {ex.Message}";
            MessageBox.Show(
                this,
                $"Depo malzeme dosyaları okunamadı.\r\n\r\n{ex.Message}",
                "Depo listesi yükleme hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                UpdateDeleteButton();
            }
        }
    }

    private void PopulateFilters((string[] Categories, string[] Projects, string[] Brands) options)
    {
        _updatingFilters = true;
        try
        {
            _categoryFilter.Items.Clear();
            _categoryFilter.Items.Add("Tüm kategoriler");
            _categoryFilter.Items.AddRange(options.Categories);

            _projectFilter.Items.Clear();
            _projectFilter.Items.Add("Tüm projeler");
            _projectFilter.Items.AddRange(options.Projects);

            _brandFilter.Items.Clear();
            _brandFilter.Items.Add("Tüm markalar");
            _brandFilter.Items.AddRange(options.Brands);

            _categoryFilter.SelectedIndex = 0;
            _projectFilter.SelectedIndex = 0;
            _brandFilter.SelectedIndex = 0;
        }
        finally
        {
            _updatingFilters = false;
        }
    }

    private static (string[] Categories, string[] Projects, string[] Brands) CreateFilterOptions(
        IEnumerable<MaterialItem> items)
    {
        var materialItems = items.ToArray();
        var stockCardItems = materialItems.Where(item => item.IsStockCardRecord).ToArray();
        var projectItems = stockCardItems.Length > 0 ? stockCardItems : materialItems;
        return (
            materialItems
                .Select(item => item.Category)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
                .ToArray(),
            projectItems
                .SelectMany(item => item.Project.Split(" | ", StringSplitOptions.RemoveEmptyEntries))
                .Where(value => !string.IsNullOrWhiteSpace(value) &&
                                !value.Equals("Stok Kartı", StringComparison.CurrentCultureIgnoreCase))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
                .ToArray(),
            materialItems
                .Select(item => item.Brand)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
                .ToArray());
    }

    private async Task<(List<MaterialItem> Items, List<string> FileErrors, bool LoadedFromCache)>
        LoadMaterialDataAsync()
    {
        if (!Directory.Exists(_depotFolder))
        {
            var cachedData = await ReadMaterialCacheAsync();
            if (cachedData is null)
            {
                throw new DirectoryNotFoundException(
                    $"Depo klasörü ve kayıtlı ürün önbelleği bulunamadı: {_depotFolder}");
            }

            return (cachedData.Items, [], true);
        }

        try
        {
            var (items, fileErrors) = await ReadAllMaterialsAsync();
            try
            {
                await SaveMaterialCacheAsync(items);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                fileErrors.Add($"Ürün önbelleği kaydedilemedi ({_materialCachePath}): {ex.Message}");
            }

            return (items, fileErrors, false);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or InvalidOperationException or
                                   UnauthorizedAccessException or COMException)
        {
            var cachedData = await ReadMaterialCacheAsync();
            if (cachedData is null)
            {
                throw;
            }

            return (
                cachedData.Items,
                [$"Depo verileri okunamadı; kayıtlı önbellek kullanılıyor. {ex.Message}"],
                true);
        }
    }

    private Task<MaterialCache?> ReadMaterialCacheAsync()
    {
        return Task.Run(() =>
        {
            if (!File.Exists(_materialCachePath))
            {
                return null;
            }

            using var stream = new FileStream(
                _materialCachePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                1024 * 1024, FileOptions.SequentialScan);
            var cache = JsonSerializer.Deserialize<MaterialCache>(stream);
            if (cache is null || cache.Version != MaterialCacheVersion ||
                cache.Items is null)
            {
                throw new InvalidDataException($"Ürün önbelleği geçersiz: {_materialCachePath}");
            }

            cache.Items.RemoveAll(HasAlphabeticCode);
            foreach (var item in cache.Items)
            {
                item.IsSelected = false;
                item.RefreshSearchText();
            }

            return cache;
        });
    }

    private Task SaveMaterialCacheAsync(List<MaterialItem> items)
    {
        return Task.Run(() =>
        {
            var cacheDirectory = Path.GetDirectoryName(_materialCachePath)
                ?? throw new InvalidOperationException("Ürün önbelleği klasörü belirlenemedi.");
            Directory.CreateDirectory(cacheDirectory);
            var temporaryPath = _materialCachePath + ".tmp";
            using (var stream = new FileStream(
                       temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None,
                       1024 * 1024, FileOptions.SequentialScan))
            {
                JsonSerializer.Serialize(stream, new MaterialCache
                {
                    Version = MaterialCacheVersion,
                    SavedAtUtc = DateTime.UtcNow,
                    Items = items
                });
                stream.Flush(true);
            }

            File.Move(temporaryPath, _materialCachePath, true);
        });
    }

    private async void ApplyFilters()
    {
        if (_updatingFilters)
        {
            return;
        }

        // Satır sayısı değişmeden önce yarım kalan marka yazımını bitir (onaylanmazsa at).
        if (_grid.IsCurrentCellInEditMode && _grid.CurrentCell?.ColumnIndex == BrandColumnIndex &&
            !_grid.EndEdit())
        {
            _grid.CancelEdit();
            _grid.EndEdit();
        }

        var cancellation = new CancellationTokenSource();
        var previousCancellation = _filterCancellation;
        _filterCancellation = cancellation;
        previousCancellation?.Cancel();
        _selectVisibleButton.Enabled = false;

        var query = _searchBox.Text.Trim();
        var category = _categoryFilter.SelectedItem?.ToString();
        var brand = _brandFilter.Text.Trim();
        var project = _projectFilter.SelectedItem?.ToString();
        var requireStockCard = _hasStockCardItems &&
                               !string.IsNullOrEmpty(project) &&
                               project != "Tüm projeler";
        IEnumerable<MaterialItem> sourceItems = _showSelectedOnlyCheckBox.Checked
            ? _selectedItems.ToArray()
            : _items;
        var sortColumnIndex = _sortColumnIndex;
        var sortAscending = _sortAscending;
        var columnCount = _grid.Columns.Count;
        var shouldSort = sortColumnIndex > 0 && sortColumnIndex < columnCount;

        try
        {
            var filteredItems = await Task.Run(() =>
            {
                var filtered = FilterItems(
                    sourceItems, query, category, brand, project, requireStockCard, cancellation.Token);
                return shouldSort
                    ? SortItems(filtered, sortColumnIndex, sortAscending).ToList()
                    : filtered;
            }, cancellation.Token);

            if (cancellation.IsCancellationRequested || IsDisposed || !IsHandleCreated)
            {
                return;
            }

            _visibleItems = filteredItems;
            if (shouldSort)
            {
                foreach (DataGridViewColumn column in _grid.Columns)
                {
                    column.HeaderCell.SortGlyphDirection = SortOrder.None;
                }

                _grid.Columns[sortColumnIndex].HeaderCell.SortGlyphDirection =
                    sortAscending ? SortOrder.Ascending : SortOrder.Descending;
            }

            _grid.SuspendLayout();
            try
            {
                if (_grid.CurrentCell is { RowIndex: >= 0 } currentCell &&
                    currentCell.RowIndex >= _visibleItems.Count)
                {
                    _grid.CurrentCell = null;
                }

                _grid.RowCount = _visibleItems.Count;
                _grid.Invalidate();
            }
            finally
            {
                _grid.ResumeLayout();
            }

            var culture = CultureInfo.GetCultureInfo("tr-TR");
            _resultsLabel.Text = $"{_visibleItems.Count.ToString("N0", culture)} / {_items.Count.ToString("N0", culture)} malzeme";
            UpdateSelectionCount();
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (ReferenceEquals(_filterCancellation, cancellation))
            {
                _filterCancellation = null;
                _selectVisibleButton.Enabled = _visibleItems.Count > 0;
            }

            cancellation.Dispose();
        }
    }

    private static List<MaterialItem> FilterItems(
        IEnumerable<MaterialItem> items,
        string query,
        string? category,
        string brand,
        string? project,
        bool requireStockCard,
        CancellationToken cancellationToken)
    {
        var filtered = new List<MaterialItem>();
        var checkedItems = 0;
        foreach (var item in items)
        {
            if ((checkedItems++ & 1023) == 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            if ((string.IsNullOrEmpty(category) ||
                 category == "Tüm kategoriler" ||
                 item.Category.Equals(category, StringComparison.CurrentCultureIgnoreCase)) &&
                (string.IsNullOrEmpty(brand) ||
                 brand == "Tüm markalar" ||
                 item.Brand.Contains(brand, StringComparison.CurrentCultureIgnoreCase) ||
                 (string.IsNullOrWhiteSpace(item.Brand) &&
                  item.Material.Contains(brand, StringComparison.CurrentCultureIgnoreCase))) &&
                (!requireStockCard || item.IsStockCardRecord) &&
                (string.IsNullOrEmpty(project) ||
                 project == "Tüm projeler" ||
                 item.Project.Split(" | ", StringSplitOptions.RemoveEmptyEntries)
                     .Contains(project, StringComparer.CurrentCultureIgnoreCase)) &&
                (string.IsNullOrEmpty(query) ||
                 item.SearchText.Contains(query, StringComparison.CurrentCultureIgnoreCase)))
            {
                filtered.Add(item);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        return filtered;
    }

    private static IOrderedEnumerable<MaterialItem> SortItems(
        IEnumerable<MaterialItem> items,
        int columnIndex,
        bool ascending)
    {
        return columnIndex switch
        {
            1 => ascending
                ? items.OrderBy(item => item.Category, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Category, StringComparer.CurrentCultureIgnoreCase),
            2 => ascending
                ? items.OrderBy(item => item.Material, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Material, StringComparer.CurrentCultureIgnoreCase),
            3 => ascending
                ? items.OrderBy(item => item.Code, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Code, StringComparer.CurrentCultureIgnoreCase),
            4 => ascending
                ? items.OrderBy(item => item.Brand, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Brand, StringComparer.CurrentCultureIgnoreCase),
            5 => ascending
                ? items.OrderBy(item => item.Unit, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Unit, StringComparer.CurrentCultureIgnoreCase),
            _ => ascending
                ? items.OrderBy(item => item.Project, StringComparer.CurrentCultureIgnoreCase)
                : items.OrderByDescending(item => item.Project, StringComparer.CurrentCultureIgnoreCase)
        };
    }

    private void UpdateSelectionCount()
    {
        var selectedCount = _selectedItems.Count;
        _selectionLabel.Text = $"{selectedCount} seçildi";
        _exportButton.Enabled = selectedCount > 0;
        _clearSelectionsButton.Enabled = selectedCount > 0;
        UpdateDeleteButton();
    }

    private void UpdateDeleteButton()
    {
        var marked = _selectedItems.Count;
        _deleteButton.Text = marked > 0 ? $"İşaretlileri Sil ({marked})" : "Seçili Satırı Sil";
        _deleteButton.Enabled = !_isLoading && _items.Count > 0 &&
                                (marked > 0 || _grid.SelectedRows.Count > 0);
    }

    private void SelectVisibleItems()
    {
        foreach (var item in _visibleItems)
        {
            item.IsSelected = true;
            _selectedItems.Add(item);
        }

        _grid.Invalidate();
        UpdateSelectionCount();
    }

    private void ClearSelectedItems()
    {
        foreach (var item in _selectedItems)
        {
            item.IsSelected = false;
        }

        _selectedItems.Clear();
        _grid.Invalidate();
        if (_showSelectedOnlyCheckBox.Checked)
        {
            ApplyFilters();
        }
        else
        {
            UpdateSelectionCount();
        }
    }

    private void ExportSelectedItems()
    {
        var selectedItems = _items.Where(item => item.IsSelected).ToList();
        if (selectedItems.Count == 0)
        {
            MessageBox.Show(
                this,
                "Önce listeden çıkarmak istediğiniz malzemeleri işaretleyin.",
                "Seçim bulunamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var exportTitle = PromptForExportTitle();
        if (exportTitle is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Seçilen malzemeleri Excel listesi olarak kaydet",
            Filter = "Excel çalışma kitabı (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = $"Secilen_Malzemeler_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            WriteSelectedWorkbook(dialog.FileName, selectedItems, exportTitle);
            _statusLabel.Text = $"Seçilen liste kaydedildi: {Path.GetFileName(dialog.FileName)}";
            MessageBox.Show(
                this,
                $"{selectedItems.Count} malzeme Excel listesine aktarıldı:\r\n{dialog.FileName}",
                "Liste oluşturuldu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Seçilen malzemeler dışa aktarılamadı.\r\n\r\n{ex.Message}",
                "Dışa aktarma hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private string? PromptForExportTitle()
    {
        using var dialog = new Form
        {
            Text = "Excel başlığı",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(460, 142),
            Font = Font
        };
        var label = new Label
        {
            Text = "Proje / liste adı (seçilen ürün adedi otomatik eklenecek):",
            AutoSize = true,
            Location = new Point(14, 14)
        };
        var titleBox = new TextBox
        {
            Text = "PROJE / LİSTE ADI",
            Location = new Point(14, 40),
            Width = 430
        };
        var cancelButton = new Button
        {
            Text = "İptal",
            DialogResult = DialogResult.Cancel,
            Location = new Point(274, 92),
            Width = 80
        };
        var continueButton = new Button
        {
            Text = "Devam",
            DialogResult = DialogResult.OK,
            Location = new Point(364, 92),
            Width = 80
        };
        dialog.Controls.AddRange([label, titleBox, cancelButton, continueButton]);
        dialog.AcceptButton = continueButton;
        dialog.CancelButton = cancelButton;

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return null;
        }

        var title = titleBox.Text.Trim();
        return string.IsNullOrWhiteSpace(title) ? "SEÇİLEN MALZEMELER" : title;
    }

    private static void WriteSelectedWorkbook(string path, IReadOnlyList<MaterialItem> items, string title)
    {
        var excelType = Type.GetTypeFromProgID("Excel.Application");
        if (excelType is null)
        {
            throw new InvalidOperationException("Bu bilgisayarda Microsoft Excel bulunamadı.");
        }

        object? excel = null;
        object? workbooks = null;
        object? workbook = null;
        object? worksheets = null;
        object? worksheet = null;
        object? titleRange = null;
        object? headerRange = null;
        object? outputRange = null;
        object? tableRange = null;
        object? listObjects = null;
        object? table = null;
        object? columns = null;

        try
        {
            excel = Activator.CreateInstance(excelType)
                ?? throw new InvalidOperationException("Excel başlatılamadı.");
            dynamic excelApp = excel;
            excelApp.Visible = false;
            excelApp.DisplayAlerts = false;
            workbooks = excelApp.Workbooks;
            dynamic workbookCollection = workbooks;
            workbook = workbookCollection.Add();
            dynamic newWorkbook = workbook;
            worksheets = newWorkbook.Worksheets;
            dynamic worksheetCollection = worksheets;
            worksheet = worksheetCollection.Item(1);
            dynamic selectedWorksheet = worksheet;
            selectedWorksheet.Name = "Seçilenler";

            var headers = new[]
            {
                "SIRA NO", "SİPARİŞ KODU", "MARKA", "SİSTEM KARTI SEÇİMİ", "ADET/METRE"
            };
            var values = new object[items.Count + 1, headers.Length];
            for (var column = 0; column < headers.Length; column++)
            {
                values[0, column] = headers[column];
            }

            for (var row = 0; row < items.Count; row++)
            {
                var item = items[row];
                values[row + 1, 0] = row + 1;
                values[row + 1, 1] = item.Code;
                values[row + 1, 2] = item.Brand;
                values[row + 1, 3] = item.Material;
                values[row + 1, 4] = item.Quantity;
            }

            var lastRow = items.Count + 2;
            titleRange = selectedWorksheet.Range["A1:E1"];
            dynamic titleOutput = titleRange;
            titleOutput.Merge();
            titleOutput.Value2 = $"{title.Trim().ToUpper(CultureInfo.GetCultureInfo("tr-TR"))} ({items.Count} ADET)";
            titleOutput.HorizontalAlignment = -4108;
            titleOutput.VerticalAlignment = -4108;
            titleOutput.Font.Bold = true;
            titleOutput.Font.Size = 12;
            titleOutput.RowHeight = 25;

            headerRange = selectedWorksheet.Range["A2:E" + lastRow];
            dynamic outputHeaderAndRows = headerRange;
            outputHeaderAndRows.Value2 = values;
            outputRange = selectedWorksheet.Range["A1:E" + lastRow];
            dynamic fullOutputRange = outputRange;
            fullOutputRange.Borders.LineStyle = 1;
            tableRange = selectedWorksheet.Range["A2:E" + lastRow];
            listObjects = selectedWorksheet.ListObjects;
            dynamic worksheetTables = listObjects;
            table = worksheetTables.Add(1, tableRange, Type.Missing, 1);
            dynamic outputTable = table;
            outputTable.Name = "SecilenMalzemeler";
            outputTable.TableStyle = "TableStyleLight1";

            columns = selectedWorksheet.Columns;
            dynamic outputColumns = columns;
            outputColumns.AutoFit();
            outputColumns.Item(1).ColumnWidth = 10;
            outputColumns.Item(2).ColumnWidth = 20;
            outputColumns.Item(3).ColumnWidth = 18;
            outputColumns.Item(4).ColumnWidth = 58;
            outputColumns.Item(5).ColumnWidth = 16;
            outputColumns.Item(4).WrapText = true;
            dynamic outputWorkbook = workbook;
            outputWorkbook.SaveAs(path, 51);
        }
        finally
        {
            try
            {
                if (workbook is not null)
                {
                    ((dynamic)workbook).Close(false);
                }
            }
            finally
            {
                try
                {
                    if (excel is not null)
                    {
                        ((dynamic)excel).Quit();
                    }
                }
                finally
                {
                    ReleaseComObject(columns);
                    ReleaseComObject(table);
                    ReleaseComObject(listObjects);
                    ReleaseComObject(tableRange);
                    ReleaseComObject(outputRange);
                    ReleaseComObject(headerRange);
                    ReleaseComObject(titleRange);
                    ReleaseComObject(worksheet);
                    ReleaseComObject(worksheets);
                    ReleaseComObject(workbook);
                    ReleaseComObject(workbooks);
                    ReleaseComObject(excel);
                }
            }
        }
    }

    private Task<(List<MaterialItem> Items, List<string> FileErrors)> ReadAllMaterialsAsync()
    {
        var completion = new TaskCompletionSource<(List<MaterialItem> Items, List<string> FileErrors)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                completion.SetResult(ReadAllMaterials());
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        })
        {
            IsBackground = true,
            Name = "Depot workbook import"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }

    private (List<MaterialItem> Items, List<string> FileErrors) ReadAllMaterials()
    {
        if (!Directory.Exists(_depotFolder))
        {
            throw new DirectoryNotFoundException($"Depo malzeme klasörü bulunamadı: {_depotFolder}");
        }

        var items = ReadDepotFolder(_depotFolder, out var fileErrors);
        if (items.Count == 0)
        {
            var errorDetails = fileErrors.Count == 0
                ? string.Empty
                : $"{Environment.NewLine}{string.Join(Environment.NewLine, fileErrors)}";
            throw new InvalidDataException($"Depo klasöründe okunabilir malzeme kaydı bulunamadı.{errorDetails}");
        }

        items.RemoveAll(HasAlphabeticCode);
        var uniqueItems = MergeDuplicates(items);
        RefineCategories(uniqueItems);
        RefineBrands(uniqueItems);
        foreach (var item in uniqueItems)
        {
            item.RefreshSearchText();
        }

        return (uniqueItems, fileErrors);
    }

    private static List<MaterialItem> ReadDepotFolder(string folder, out List<string> fileErrors)
    {
        var excelType = Type.GetTypeFromProgID("Excel.Application");
        if (excelType is null)
        {
            throw new InvalidOperationException("Depo dosyalarını okumak için Microsoft Excel gerekiyor.");
        }

        object? excel = null;
        object? workbooks = null;
        var items = new List<MaterialItem>();
        fileErrors = [];

        try
        {
            excel = Activator.CreateInstance(excelType)
                ?? throw new InvalidOperationException("Excel başlatılamadı.");
            dynamic excelApp = excel;
            excelApp.Visible = false;
            excelApp.DisplayAlerts = false;
            workbooks = excelApp.Workbooks;
            dynamic workbookCollection = workbooks;

            var files = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Where(file =>
                {
                    var extension = Path.GetExtension(file);
                    return extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                           extension.Equals(".xls", StringComparison.OrdinalIgnoreCase);
                })
                .Where(file => !Path.GetFileName(file).StartsWith("~$", StringComparison.Ordinal))
                .OrderBy(file => file, StringComparer.CurrentCultureIgnoreCase);

            foreach (var file in files)
            {
                object? workbook = null;
                object? worksheets = null;
                var itemCountBeforeFile = items.Count;
                try
                {
                    workbook = OpenWorkbook(workbookCollection, file);
                    dynamic openedWorkbook = workbook;
                    worksheets = openedWorkbook.Worksheets;
                    dynamic worksheetCollection = worksheets;
                    var worksheetCount = Convert.ToInt32(worksheetCollection.Count, CultureInfo.InvariantCulture);

                    for (var index = 1; index <= worksheetCount; index++)
                    {
                        object? worksheet = null;
                        try
                        {
                            worksheet = worksheetCollection.Item(index);
                            dynamic selectedWorksheet = worksheet;
                            var sheetName = Convert.ToString(selectedWorksheet.Name, CultureInfo.CurrentCulture)
                                ?? string.Empty;
                            items.AddRange(ReadDepotSheet(worksheet, file, sheetName));
                        }
                        finally
                        {
                            ReleaseComObject(worksheet);
                        }
                    }
                }
                catch (Exception ex) when (ex is COMException or IOException or InvalidDataException or
                                           FormatException or InvalidCastException or ArgumentException or
                                           OverflowException)
                {
                    fileErrors.Add($"{file}: Dosya okunamadı ({ex.Message})");
                }
                finally
                {
                    try
                    {
                        if (workbook is not null)
                        {
                            try
                            {
                                ((dynamic)workbook).Close(false);
                            }
                            catch (COMException ex)
                            {
                                fileErrors.Add($"{file}: Excel çalışma kitabı kapatılamadı ({ex.Message})");
                            }
                        }
                    }
                    finally
                    {
                        ReleaseComObject(worksheets);
                        ReleaseComObject(workbook);
                    }
                }

                if (items.Count == itemCountBeforeFile && !fileErrors.Any(error => error.StartsWith(file, StringComparison.OrdinalIgnoreCase)))
                {
                    fileErrors.Add($"{file}: Okunabilir malzeme tablosu bulunamadı.");
                }
            }

            return items;
        }
        finally
        {
            try
            {
                if (excel is not null)
                {
                    ((dynamic)excel).Quit();
                }
            }
            finally
            {
                ReleaseComObject(workbooks);
                ReleaseComObject(excel);
            }
        }
    }

    private static object OpenWorkbook(dynamic workbookCollection, string file)
    {
        try
        {
            return workbookCollection.Open(file, 0, true);
        }
        catch (COMException)
        {
            return workbookCollection.Open(
                file,
                0,
                true,
                Type.Missing,
                Type.Missing,
                Type.Missing,
                true,
                Type.Missing,
                Type.Missing,
                Type.Missing,
                false,
                Type.Missing,
                false,
                true,
                1);
        }
    }

    private static List<MaterialItem> ReadDepotSheet(object worksheet, string file, string sheetName)
    {
        object? usedRange = null;
        try
        {
            dynamic selectedWorksheet = worksheet;
            usedRange = selectedWorksheet.UsedRange;
            dynamic range = usedRange;
            if (range.Value2 is not Array values || values.Rank != 2)
            {
                return [];
            }

            var firstRow = values.GetLowerBound(0);
            var lastRow = values.GetUpperBound(0);
            var firstColumn = values.GetLowerBound(1);
            var lastColumn = values.GetUpperBound(1);
            var baseExcelRow = Convert.ToInt32(range.Row, CultureInfo.InvariantCulture);
            var headers = new Dictionary<int, string>();
            var headerRow = -1;
            var materialColumn = 0;
            var alternateMaterialColumn = 0;
            var codeColumn = 0;
            var quantityColumn = 0;
            var unitColumn = 0;
            var brandColumn = 0;
            var categoryColumn = 0;
            var projectColumn = 0;

            for (var row = firstRow; row <= Math.Min(lastRow, firstRow + 19); row++)
            {
                var rowHeaders = new Dictionary<int, string>();
                var foundMaterial = 0;
                var foundAlternateMaterial = 0;
                var foundCode = 0;
                var foundQuantity = 0;
                var foundUnit = 0;
                var foundBrand = 0;
                var foundCategory = 0;
                var foundProject = 0;

                for (var column = firstColumn; column <= lastColumn; column++)
                {
                    var header = GetArrayText(values, row, column);
                    if (string.IsNullOrWhiteSpace(header))
                    {
                        continue;
                    }

                    var relativeColumn = column - firstColumn + 1;
                    var token = NormalizeKey(header);
                    rowHeaders[relativeColumn] = header;

                    if (token == "urunaciklamasi")
                    {
                        if (foundMaterial == 0)
                        {
                            foundMaterial = relativeColumn;
                        }
                    }
                    else if (token == "aciklama")
                    {
                        if (foundMaterial == 0)
                        {
                            foundMaterial = relativeColumn;
                        }
                        else if (foundMaterial != relativeColumn)
                        {
                            foundAlternateMaterial = relativeColumn;
                        }
                    }
                    else if (token == "sipariskodu")
                    {
                        if (foundMaterial == 0)
                        {
                            foundMaterial = relativeColumn;
                        }
                        else
                        {
                            foundCode = relativeColumn;
                        }
                    }
                    else if (token == "tanimi")
                    {
                        if (foundMaterial == 0)
                        {
                            foundMaterial = relativeColumn;
                        }
                        else if (foundMaterial != relativeColumn)
                        {
                            foundAlternateMaterial = relativeColumn;
                        }
                    }
                    else if (token is "stoktanimi" or "stokadi" or "malzeme" or "malzemeadi" or
                             "urun" or "urunadi" or "stokhizmetadi")
                    {
                        if (foundMaterial == 0)
                        {
                            foundMaterial = relativeColumn;
                        }
                    }
                    else if (token is "kodu" or "stokkodu" or "malzemekodu" or "urunkodu" or
                             "model" or "sistemkartisecimi")
                    {
                        foundCode = relativeColumn;
                    }
                    else if ((token.Contains("adet") || token.Contains("miktar") || token is "qty" or "quantity") &&
                             !token.Contains("fiyat") && !token.Contains("tutar") && !token.Contains("faiz"))
                    {
                        foundQuantity = relativeColumn;
                    }
                    else if (token is "birim" or "brimi" or "unit")
                    {
                        foundUnit = relativeColumn;
                    }
                    else if (token is "marka" or "uretici" or "urunuretici")
                    {
                        foundBrand = relativeColumn;
                    }
                    else if (token is "stokgrubu" or "urungrubu" or "urunaltgrup1" or "uruntipi")
                    {
                        foundCategory = relativeColumn;
                    }
                    else if (token is "sube" or "musteri" or "stokmusteri" or "proje" or "projeaciklama")
                    {
                        foundProject = relativeColumn;
                    }
                }

                if (foundMaterial > 0)
                {
                    headerRow = row;
                    materialColumn = foundMaterial;
                    alternateMaterialColumn = foundAlternateMaterial;
                    codeColumn = foundCode;
                    quantityColumn = foundQuantity;
                    unitColumn = foundUnit;
                    brandColumn = foundBrand;
                    categoryColumn = foundCategory;
                    projectColumn = foundProject;
                    headers = rowHeaders;
                    break;
                }

                var panoHeaders = rowHeaders.Values.Select(NormalizeKey).ToHashSet(StringComparer.Ordinal);
                if (panoHeaders.Contains("en") && panoHeaders.Contains("boy") &&
                    panoHeaders.Contains("derinlik") && panoHeaders.Contains("adet"))
                {
                    return ReadPanoRows(
                        values, row, firstRow, firstColumn, lastRow, baseExcelRow, rowHeaders, file, sheetName);
                }
            }

            if (headerRow < 0 || materialColumn == 0)
            {
                return [];
            }

            var priority = GetSourcePriority(file);
            var isStockCardFile = IsStockCardFile(file);
            var results = new List<MaterialItem>();
            for (var row = headerRow + 1; row <= lastRow; row++)
            {
                var material = GetColumnText(values, row, firstColumn, materialColumn);
                var alternateMaterial = GetColumnText(values, row, firstColumn, alternateMaterialColumn);
                if (string.IsNullOrWhiteSpace(material))
                {
                    material = alternateMaterial;
                }

                if (string.IsNullOrWhiteSpace(material) ||
                    NormalizeKey(material) is "malzeme" or "urun" or "stokadi")
                {
                    continue;
                }

                var code = GetColumnText(values, row, firstColumn, codeColumn);
                var quantity = GetColumnText(values, row, firstColumn, quantityColumn);
                var unit = GetColumnText(values, row, firstColumn, unitColumn);
                var brand = GetColumnText(values, row, firstColumn, brandColumn);
                var category = GetColumnText(values, row, firstColumn, categoryColumn);
                var project = GetColumnText(values, row, firstColumn, projectColumn);
                if (string.IsNullOrWhiteSpace(project))
                {
                    project = isStockCardFile
                        ? "Stok Kartı"
                        : sheetName.Equals("Sayfa1", StringComparison.CurrentCultureIgnoreCase)
                            ? Path.GetFileNameWithoutExtension(file)
                            : sheetName;
                }

                var extraParts = new List<string>();
                for (var column = firstColumn; column <= lastColumn; column++)
                {
                    var relativeColumn = column - firstColumn + 1;
                    var value = GetArrayText(values, row, column);
                    if (string.IsNullOrWhiteSpace(value) || relativeColumn == materialColumn ||
                        relativeColumn == categoryColumn ||
                        relativeColumn == codeColumn || relativeColumn == quantityColumn ||
                        relativeColumn == unitColumn || relativeColumn == brandColumn ||
                        relativeColumn == projectColumn ||
                        (relativeColumn == alternateMaterialColumn &&
                         value.Equals(material, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        continue;
                    }

                    var header = headers.TryGetValue(relativeColumn, out var headerText)
                        ? headerText
                        : $"Sütun {relativeColumn}";
                    extraParts.Add($"{header}: {value}");
                }

                var extra = string.Join(" | ", extraParts);
                results.Add(new MaterialItem
                {
                    Category = CategorizeDepotItem(material, extra),
                    StockGroup = category,
                    Material = material,
                    Code = code,
                    Brand = brand,
                    Unit = unit,
                    Stock = quantity,
                    Project = project,
                    SourceFile = Path.GetFileName(file),
                    SourceSheet = sheetName,
                    SourceRow = (baseExcelRow + row - firstRow).ToString(CultureInfo.InvariantCulture),
                    Extra = extra,
                    StockPriority = priority,
                    IsStockCardRecord = isStockCardFile
                });
            }

            return results;
        }
        finally
        {
            ReleaseComObject(usedRange);
        }
    }

    private static List<MaterialItem> ReadPanoRows(
        Array values,
        int headerRow,
        int firstRow,
        int firstColumn,
        int lastRow,
        int baseExcelRow,
        Dictionary<int, string> headers,
        string file,
        string sheetName)
    {
        var enColumn = FindHeaderColumn(headers, "en");
        var boyColumn = FindHeaderColumn(headers, "boy");
        var depthColumn = FindHeaderColumn(headers, "derinlik");
        var quantityColumn = FindHeaderColumn(headers, "adet");
        var results = new List<MaterialItem>();

        for (var row = headerRow + 1; row <= lastRow; row++)
        {
            var en = GetArrayText(values, row, firstColumn + enColumn - 1);
            var boy = GetArrayText(values, row, firstColumn + boyColumn - 1);
            var depth = GetArrayText(values, row, firstColumn + depthColumn - 1);
            var quantity = GetArrayText(values, row, firstColumn + quantityColumn - 1);
            if (string.IsNullOrWhiteSpace(en) || string.IsNullOrWhiteSpace(boy) ||
                string.IsNullOrWhiteSpace(depth))
            {
                continue;
            }

            results.Add(new MaterialItem
            {
                Category = "Panolar",
                Material = $"Pano {en} x {boy} x {depth} mm",
                Unit = "Adet",
                Stock = quantity,
                Project = "Depoda bulunan pano listesi",
                SourceFile = Path.GetFileName(file),
                SourceSheet = sheetName,
                SourceRow = (baseExcelRow + row - firstRow).ToString(CultureInfo.InvariantCulture),
                StockPriority = GetSourcePriority(file),
                IsStockCardRecord = IsStockCardFile(file)
            });
        }

        return results;
    }

    private static int FindHeaderColumn(Dictionary<int, string> headers, string token)
    {
        foreach (var pair in headers)
        {
            if (NormalizeKey(pair.Value) == token)
            {
                return pair.Key;
            }
        }

        return 0;
    }

    private static int GetSourcePriority(string file)
    {
        var match = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(file), @"20\d{2}");
        return match.Success && int.TryParse(match.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            ? year
            : 0;
    }

    private static bool IsStockCardFile(string file) =>
        Path.GetFileName(file).Equals("Stok Kartları.xlsx", StringComparison.CurrentCultureIgnoreCase);

    private static string GetArrayText(Array values, int row, int column)
    {
        var value = values.GetValue(row, column);
        if (value is null)
        {
            return string.Empty;
        }

        return value is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
            : value.ToString()?.Trim() ?? string.Empty;
    }

    private static string GetColumnText(Array values, int row, int firstColumn, int relativeColumn)
    {
        return relativeColumn > 0
            ? GetArrayText(values, row, firstColumn + relativeColumn - 1)
            : string.Empty;
    }

    private static string NormalizeKey(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD).ToLowerInvariant().Replace('ı', 'i');
        return new string(decomposed
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .Where(char.IsLetterOrDigit)
            .ToArray());
    }

    private static string NormalizeWords(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD).ToLowerInvariant().Replace('ı', 'i');
        return new string(decomposed
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray());
    }

    private static string ResolveBrand(string existingBrand, string material, string extra)
    {
        if (!string.IsNullOrWhiteSpace(existingBrand) &&
            !existingBrand.Equals("Bilinmiyor", StringComparison.CurrentCultureIgnoreCase))
        {
            return existingBrand.Trim();
        }

        var productText = NormalizeWords($"{material} {extra}");
        if (ContainsWholeTerm(productText, "3m") &&
            (productText.Contains("bant", StringComparison.Ordinal) ||
             productText.Contains("primer", StringComparison.Ordinal) ||
             productText.Contains("yapistirici", StringComparison.Ordinal) ||
             productText.Contains("epoxy", StringComparison.Ordinal) ||
             productText.Contains("scotch", StringComparison.Ordinal) ||
             productText.Contains("dp100", StringComparison.Ordinal) ||
             productText.Contains("vhb", StringComparison.Ordinal)))
        {
            return "3M";
        }

        foreach (var (brand, alias) in NormalizedBrandAliases)
        {
            if (brand == "SMC" &&
                !productText.Contains("pnomatik", StringComparison.Ordinal) &&
                !productText.Contains("silindir", StringComparison.Ordinal) &&
                !productText.Contains("piston", StringComparison.Ordinal) &&
                !productText.Contains("valf", StringComparison.Ordinal) &&
                !productText.Contains("rakor", StringComparison.Ordinal) &&
                !productText.Contains("rekor", StringComparison.Ordinal) &&
                !productText.Contains("regulator", StringComparison.Ordinal) &&
                !productText.Contains("filtre", StringComparison.Ordinal) &&
                !productText.Contains("kq2", StringComparison.Ordinal) &&
                !productText.Contains("aw20", StringComparison.Ordinal) &&
                !productText.Contains("cdq2", StringComparison.Ordinal))
            {
                continue;
            }

            if (ContainsWholeTerm(productText, alias))
            {
                return brand;
            }
        }

        return "Bilinmiyor";
    }

    private static void RefineBrands(List<MaterialItem> items)
    {
        foreach (var item in items)
        {
            item.Brand = ResolveBrand(item.Brand, item.Material, item.Extra);
        }

        var brandsByFamily = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var item in items.Where(item => item.Brand != "Bilinmiyor"))
        {
            foreach (var family in GetModelFamilyKeys($"{item.Material} {item.Extra}"))
            {
                if (!brandsByFamily.TryGetValue(family, out var brands))
                {
                    brands = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
                    brandsByFamily.Add(family, brands);
                }

                brands.Add(item.Brand);
            }
        }

        foreach (var item in items.Where(item => item.Brand == "Bilinmiyor"))
        {
            var candidateBrands = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
            foreach (var family in GetModelFamilyKeys($"{item.Material} {item.Extra}"))
            {
                if (brandsByFamily.TryGetValue(family, out var brands))
                {
                    candidateBrands.UnionWith(brands);
                }
            }

            if (candidateBrands.Count == 1)
            {
                item.Brand = candidateBrands.Single();
            }
        }
    }

    private static IEnumerable<string> GetModelFamilyKeys(string value)
    {
        var normalized = NormalizeWords(value);
        foreach (System.Text.RegularExpressions.Match model in
                 System.Text.RegularExpressions.Regex.Matches(
                     normalized,
                     @"(?<![a-z0-9])[a-z]{2,8}\d{2,}[a-z0-9]*(?![a-z0-9])"))
        {
            var family = System.Text.RegularExpressions.Regex.Match(model.Value, @"^[a-z]{2,8}\d{2,}");
            if (family.Success && family.Length >= 5)
            {
                yield return family.Value;
            }
        }
    }

    private static bool ContainsWholeTerm(string text, string term)
    {
        var index = text.IndexOf(term, StringComparison.CurrentCultureIgnoreCase);
        while (index >= 0)
        {
            var before = index == 0 || !char.IsLetterOrDigit(text[index - 1]);
            var afterIndex = index + term.Length;
            var after = afterIndex == text.Length || !char.IsLetterOrDigit(text[afterIndex]);
            if (before && after)
            {
                return true;
            }

            index = text.IndexOf(term, afterIndex, StringComparison.CurrentCultureIgnoreCase);
        }

        return false;
    }

    private static string CategorizeDepotItem(string material, string extra)
    {
        var text = NormalizeWords($"{material} {extra}");
        if (text.Contains("emniyet", StringComparison.Ordinal) ||
            text.Contains("safety", StringComparison.Ordinal) ||
            text.Contains("bariyer", StringComparison.Ordinal) ||
            text.Contains("emergency", StringComparison.Ordinal) ||
            text.Contains("acil stop", StringComparison.Ordinal) ||
            text.Contains("isik perde", StringComparison.Ordinal))
        {
            return "Emniyet";
        }

        if (text.Contains("buton", StringComparison.Ordinal) ||
            text.Contains("button", StringComparison.Ordinal) ||
            text.Contains("push button", StringComparison.Ordinal))
        {
            return "Butonlar";
        }

        if (text.Contains("sensor", StringComparison.Ordinal) ||
            text.Contains("enduktif", StringComparison.Ordinal) ||
            text.Contains("enkoder", StringComparison.Ordinal) ||
            text.Contains("encoder", StringComparison.Ordinal) ||
            text.Contains("proximity", StringComparison.Ordinal) ||
            text.Contains("fotoelektrik", StringComparison.Ordinal) ||
            text.Contains("ultrasonik", StringComparison.Ordinal) ||
            text.Contains("inductive", StringComparison.Ordinal) ||
            text.Contains("light curtain", StringComparison.Ordinal) ||
            text.Contains("current transducer", StringComparison.Ordinal))
        {
            return "Sensörler";
        }

        if (text.Contains("plc", StringComparison.Ordinal) ||
            text.Contains("dijital input", StringComparison.Ordinal) ||
            text.Contains("digital input", StringComparison.Ordinal) ||
            text.Contains("dijital output", StringComparison.Ordinal) ||
            text.Contains("digital output", StringComparison.Ordinal) ||
            text.Contains("modbus", StringComparison.Ordinal) ||
            text.Contains("profibus", StringComparison.Ordinal) ||
            text.Contains("profinet", StringComparison.Ordinal) ||
            text.Contains("ethernet switch", StringComparison.Ordinal) ||
            text.Contains("hmi", StringComparison.Ordinal) ||
            text.Contains("robot controller", StringComparison.Ordinal))
        {
            return "PLC ve Otomasyon";
        }

        if (text.Contains("hidrolik", StringComparison.Ordinal) ||
            text.Contains("hydraulic", StringComparison.Ordinal) ||
            text.Contains("basinc dusurucu", StringComparison.Ordinal))
        {
            return "Hidrolik";
        }

        if (text.Contains("oring", StringComparison.Ordinal) ||
            text.Contains("o-ring", StringComparison.Ordinal) ||
            text.Contains("xring", StringComparison.Ordinal) ||
            text.Contains("conta", StringComparison.Ordinal) ||
            text.Contains("kece", StringComparison.Ordinal) ||
            text.Contains("gasket", StringComparison.Ordinal))
        {
            return "Sızdırmazlık";
        }

        if (text.Contains("pnomatik", StringComparison.Ordinal) ||
            text.Contains("silindir", StringComparison.Ordinal) ||
            text.Contains("valf", StringComparison.Ordinal) ||
            text.Contains("rakor", StringComparison.Ordinal) ||
            text.Contains("hortum", StringComparison.Ordinal) ||
            text.Contains("fitting", StringComparison.Ordinal) ||
            text.Contains("piston", StringComparison.Ordinal) ||
            text.Contains("vakuum", StringComparison.Ordinal) ||
            text.Contains("susturucu", StringComparison.Ordinal))
        {
            return "Pnömatik ve Vakum";
        }

        if (text.Contains("kablo", StringComparison.Ordinal) ||
            text.Contains("cable", StringComparison.Ordinal) ||
            text.Contains("konnektor", StringComparison.Ordinal) ||
            text.Contains("connector", StringComparison.Ordinal) ||
            text.Contains("soket", StringComparison.Ordinal) ||
            text.Contains("konektor", StringComparison.Ordinal) ||
            text.Contains("buji basligi", StringComparison.Ordinal))
        {
            return "Kablo ve Bağlantı";
        }

        if (text.Contains("klemens", StringComparison.Ordinal) ||
            text.Contains("terminal", StringComparison.Ordinal) ||
            text.Contains("yuksuk", StringComparison.Ordinal) ||
            text.Contains("busbar", StringComparison.Ordinal))
        {
            return "Klemens ve Dağıtım";
        }

        if (text.Contains("servo", StringComparison.Ordinal) ||
            text.Contains("motor", StringComparison.Ordinal) ||
            text.Contains("surucu", StringComparison.Ordinal) ||
            text.Contains("inverter", StringComparison.Ordinal) ||
            text.Contains("invertor", StringComparison.Ordinal) ||
            text.Contains("frekans konvertor", StringComparison.Ordinal) ||
            text.Contains("reduktor", StringComparison.Ordinal) ||
            text.Contains("vfd", StringComparison.Ordinal))
        {
            return "Motor ve Sürücü";
        }

        if (text.Contains("ampul", StringComparison.Ordinal) ||
            text.Contains("armat", StringComparison.Ordinal) ||
            text.Contains("spot", StringComparison.Ordinal) ||
            text.Contains("lamba", StringComparison.Ordinal) ||
            text.Contains("aydinlat", StringComparison.Ordinal) ||
            ContainsWholeTerm(text, "led"))
        {
            return "Aydınlatma";
        }

        if (text.Contains("role", StringComparison.Ordinal) ||
            text.Contains("kontaktor", StringComparison.Ordinal) ||
            text.Contains("sigorta", StringComparison.Ordinal) ||
            text.Contains("salter", StringComparison.Ordinal) ||
            text.Contains("guc kaynagi", StringComparison.Ordinal) ||
            text.Contains("transformator", StringComparison.Ordinal) ||
            text.Contains("trafo", StringComparison.Ordinal) ||
            text.Contains("breaker", StringComparison.Ordinal) ||
            text.Contains("fuse", StringComparison.Ordinal) ||
            ContainsWholeTerm(text, "fan") ||
            text.Contains("pano", StringComparison.Ordinal))
        {
            return "Elektrik ve Kumanda";
        }

        if (text.Contains("res_smd", StringComparison.Ordinal) ||
            text.Contains("resistor", StringComparison.Ordinal) ||
            text.Contains("direnc", StringComparison.Ordinal) ||
            text.Contains("varistor", StringComparison.Ordinal) ||
            text.Contains("diyot", StringComparison.Ordinal) ||
            text.Contains("diode", StringComparison.Ordinal) ||
            text.Contains("kondansator", StringComparison.Ordinal) ||
            text.Contains("capacitor", StringComparison.Ordinal) ||
            text.Contains("transistor", StringComparison.Ordinal) ||
            text.Contains("inductor", StringComparison.Ordinal) ||
            text.Contains("pcb", StringComparison.Ordinal) ||
            text.Contains("plaket", StringComparison.Ordinal) ||
            text.Contains("entegre", StringComparison.Ordinal))
        {
            return "Elektronik Bileşenler";
        }

        if (text.Contains("civata", StringComparison.Ordinal) ||
            text.Contains("vida", StringComparison.Ordinal) ||
            text.Contains("somun", StringComparison.Ordinal) ||
            text.Contains("rondela", StringComparison.Ordinal) ||
            text.Contains("saplama", StringComparison.Ordinal) ||
            text.Contains("percin", StringComparison.Ordinal) ||
            text.Contains("rivet", StringComparison.Ordinal) ||
            text.Contains("bolt", StringComparison.Ordinal) ||
            text.Contains("setscrew", StringComparison.Ordinal) ||
            text.Contains("setiskur", StringComparison.Ordinal) ||
            text.Contains("segman", StringComparison.Ordinal) ||
            text.Contains("pul ", StringComparison.Ordinal))
        {
            return "Bağlantı Elemanları";
        }

        if (text.Contains("rulman", StringComparison.Ordinal) ||
            text.Contains("bearing", StringComparison.Ordinal) ||
            text.Contains("burc", StringComparison.Ordinal) ||
            text.Contains("kasnak", StringComparison.Ordinal) ||
            text.Contains("kaplin", StringComparison.Ordinal) ||
            text.Contains("kayis", StringComparison.Ordinal) ||
            text.Contains("zincir", StringComparison.Ordinal) ||
            text.Contains("sprocket", StringComparison.Ordinal) ||
            text.Contains("disli", StringComparison.Ordinal) ||
            text.Contains("shaft", StringComparison.Ordinal) ||
            ContainsWholeTerm(text, "mil"))
        {
            return "Rulman ve Aktarma";
        }

        if (text.Contains("matkap", StringComparison.Ordinal) ||
            text.Contains("freze", StringComparison.Ordinal) ||
            text.Contains("kater", StringComparison.Ordinal) ||
            text.Contains("elmas uc", StringComparison.Ordinal) ||
            text.Contains("elmas dis", StringComparison.Ordinal) ||
            text.Contains("kesici", StringComparison.Ordinal) ||
            text.Contains("tornalama", StringComparison.Ordinal) ||
            text.Contains("kilavuz", StringComparison.Ordinal) ||
            text.Contains("pafta", StringComparison.Ordinal) ||
            text.Contains("rayba", StringComparison.Ordinal) ||
            text.Contains("pcd drill", StringComparison.Ordinal) ||
            text.Contains("takim ucu", StringComparison.Ordinal))
        {
            return "Kesici Takımlar";
        }

        if (text.Contains("hammadde", StringComparison.Ordinal) ||
            text.Contains("aisi", StringComparison.Ordinal) ||
            text.Contains("ck 45", StringComparison.Ordinal) ||
            text.Contains("ck45", StringComparison.Ordinal) ||
            text.Contains("x20cr13", StringComparison.Ordinal) ||
            text.Contains("paslanmaz", StringComparison.Ordinal) ||
            text.Contains("aluminyum", StringComparison.Ordinal) ||
            text.Contains("profil", StringComparison.Ordinal) ||
            text.Contains("lama", StringComparison.Ordinal) ||
            text.Contains("levha", StringComparison.Ordinal) ||
            text.Contains("celik", StringComparison.Ordinal) ||
            text.Contains("steel", StringComparison.Ordinal) ||
            text.Contains("sae ", StringComparison.Ordinal) ||
            text.Contains("11smn", StringComparison.Ordinal) ||
            text.Contains("sac ", StringComparison.Ordinal) ||
            text.EndsWith("sac", StringComparison.Ordinal) ||
            text.Contains("boru", StringComparison.Ordinal) ||
            text.Contains("cubuk", StringComparison.Ordinal) ||
            text.Contains("tungsten", StringComparison.Ordinal) ||
            text.Contains("bakir", StringComparison.Ordinal) ||
            text.Contains("peek", StringComparison.Ordinal) ||
            text.Contains("pa6 ", StringComparison.Ordinal))
        {
            return "Hammadde ve Profil";
        }

        if (text.Contains("tornalanmis", StringComparison.Ordinal) ||
            text.Contains("kesilmis", StringComparison.Ordinal) ||
            text.Contains("boylanmis", StringComparison.Ordinal) ||
            text.Contains("islenmis", StringComparison.Ordinal) ||
            text.Contains("lazer kesim", StringComparison.Ordinal) ||
            text.Contains("enjeksiyon", StringComparison.Ordinal) ||
            text.Contains("alternator", StringComparison.Ordinal) ||
            text.Contains("rotor", StringComparison.Ordinal) ||
            text.Contains("stator", StringComparison.Ordinal) ||
            text.Contains("yolluk", StringComparison.Ordinal) ||
            text.Contains("goz kontrol", StringComparison.Ordinal) ||
            text.Contains("kaplanmis", StringComparison.Ordinal) ||
            text.Contains("taslanmis", StringComparison.Ordinal) ||
            text.Contains("oval", StringComparison.Ordinal) ||
            text.Contains("isil islem", StringComparison.Ordinal))
        {
            return "İmalat ve İşlenmiş Parçalar";
        }

        if (text.Contains("yaglama", StringComparison.Ordinal) ||
            text.Contains("gres", StringComparison.Ordinal) ||
            text.Contains("filtre", StringComparison.Ordinal) ||
            text.Contains("filter", StringComparison.Ordinal) ||
            text.Contains("lubricant", StringComparison.Ordinal) ||
            text.Contains("coolant", StringComparison.Ordinal) ||
            text.Contains("kesme sivisi", StringComparison.Ordinal))
        {
            return "Yağlama ve Filtrasyon";
        }

        if (text.Contains("cnc", StringComparison.Ordinal) ||
            text.Contains("tezgah", StringComparison.Ordinal) ||
            text.Contains("makina", StringComparison.Ordinal) ||
            text.Contains("makine", StringComparison.Ordinal) ||
        text.Contains("machine", StringComparison.Ordinal) ||
            text.Contains("robot", StringComparison.Ordinal) ||
            text.Contains("pres ", StringComparison.Ordinal) ||
            text.Contains("kaynak makinesi", StringComparison.Ordinal))
        {
            return "Makine ve Tezgahlar";
        }

        if (text.Contains("yedek parca", StringComparison.Ordinal))
        {
            return "Yedek Parçalar";
        }

        if (text.Contains("dolap", StringComparison.Ordinal) ||
            text.Contains("tabure", StringComparison.Ordinal) ||
            text.Contains("merdiven", StringComparison.Ordinal) ||
            text.Contains("sandalye", StringComparison.Ordinal) ||
            text.Contains("kagit", StringComparison.Ordinal) ||
            text.Contains("zarf", StringComparison.Ordinal) ||
            text.Contains("kalem", StringComparison.Ordinal))
        {
            return "Mobilya ve Ofis";
        }

        if (text.Contains("mekanik", StringComparison.Ordinal) ||
            text.Contains("braket", StringComparison.Ordinal) ||
            text.Contains("govde", StringComparison.Ordinal) ||
            text.Contains("kapak", StringComparison.Ordinal) ||
            text.Contains("montaj plakasi", StringComparison.Ordinal) ||
            text.Contains("tutucu", StringComparison.Ordinal) ||
            text.Contains("kapot", StringComparison.Ordinal))
        {
            return "Mekanik Parçalar";
        }

        return "İncelenecek";
    }

    private static void RefineCategories(List<MaterialItem> items)
    {
        var groupCategories = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var group in items
                     .Where(item => !string.IsNullOrWhiteSpace(item.StockGroup))
                     .GroupBy(item => NormalizeKey(item.StockGroup), StringComparer.Ordinal))
        {
            var classified = group
                .Where(item => item.Category != "İncelenecek")
                .ToList();
            if (group.Count() < 20 || classified.Count < group.Count() * 0.5)
            {
                continue;
            }

            var dominant = classified
                .GroupBy(item => item.Category, StringComparer.CurrentCultureIgnoreCase)
                .OrderByDescending(category => category.Count())
                .First();
            if (dominant.Count() / (double)classified.Count >= 0.95)
            {
                groupCategories[group.Key] = dominant.Key;
            }
        }

        foreach (var item in items)
        {
            if (item.Category == "İncelenecek")
            {
                var groupKey = NormalizeKey(item.StockGroup);
                item.Category = groupCategories.TryGetValue(groupKey, out var inferredCategory)
                    ? inferredCategory
                    : string.IsNullOrWhiteSpace(item.StockGroup)
                        ? "Diğer"
                        : $"Stok Grubu {item.StockGroup}";
            }
        }
    }

    private static List<MaterialItem> MergeDuplicates(IEnumerable<MaterialItem> items)
    {
        var merged = new List<MaterialItem>();
        var byCode = new Dictionary<string, MaterialItem>(StringComparer.Ordinal);
        var byName = new Dictionary<string, MaterialItem>(StringComparer.Ordinal);
        var ambiguousStockNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var item in items.OrderByDescending(item => item.IsStockCardRecord))
        {
            var codeKey = NormalizeKey(item.Code);
            var nameKey = NormalizeKey(item.Material);
            MaterialItem? existing = null;

            if (!string.IsNullOrEmpty(codeKey))
            {
                byCode.TryGetValue(codeKey, out existing);
            }

            if (existing is null && !string.IsNullOrEmpty(nameKey) &&
                !ambiguousStockNames.Contains(nameKey) &&
                byName.TryGetValue(nameKey, out var nameMatch))
            {
                var matchingCode = !string.IsNullOrEmpty(codeKey) &&
                                   NormalizeKey(nameMatch.Code) == codeKey;
                var projectMatchesStockCard = nameMatch.IsStockCardRecord &&
                                              !item.IsStockCardRecord &&
                                              !string.IsNullOrWhiteSpace(nameMatch.Code);
                var projectRecordsHaveMissingCode = !nameMatch.IsStockCardRecord &&
                                                    !item.IsStockCardRecord &&
                                                    (string.IsNullOrWhiteSpace(nameMatch.Code) ||
                                                     string.IsNullOrWhiteSpace(item.Code));
                if (matchingCode || projectMatchesStockCard || projectRecordsHaveMissingCode)
                {
                    existing = nameMatch;
                }
            }

            if (existing is null)
            {
                merged.Add(item);
                if (!string.IsNullOrEmpty(codeKey))
                {
                    byCode[codeKey] = item;
                }

                if (!string.IsNullOrEmpty(nameKey) && byName.TryGetValue(nameKey, out var existingName))
                {
                    if (existingName.IsStockCardRecord && item.IsStockCardRecord &&
                        NormalizeKey(existingName.Code) != codeKey)
                    {
                        ambiguousStockNames.Add(nameKey);
                    }
                }
                else if (!string.IsNullOrEmpty(nameKey))
                {
                    byName[nameKey] = item;
                }

                continue;
            }

            MergeMaterial(existing, item);
            if (!string.IsNullOrEmpty(NormalizeKey(existing.Code)))
            {
                byCode[NormalizeKey(existing.Code)] = existing;
            }

            if (!string.IsNullOrEmpty(nameKey) && !byName.ContainsKey(nameKey))
            {
                byName[nameKey] = existing;
            }
        }

        return merged;
    }

    private static bool HasAlphabeticCode(MaterialItem item) =>
        item.Code.Any(char.IsLetter);

    private static void MergeMaterial(MaterialItem existing, MaterialItem incoming)
    {
        if (existing.Category == "İncelenecek" && incoming.Category != "İncelenecek")
        {
            existing.Category = incoming.Category;
        }

        if (string.IsNullOrWhiteSpace(existing.Code))
        {
            existing.Code = incoming.Code;
        }

        existing.StockGroup = AppendUnique(existing.StockGroup, incoming.StockGroup);

        if (string.IsNullOrWhiteSpace(existing.Brand))
        {
            existing.Brand = incoming.Brand;
        }

        if (string.IsNullOrWhiteSpace(existing.Unit))
        {
            existing.Unit = incoming.Unit;
        }

        if (string.IsNullOrWhiteSpace(existing.Quantity))
        {
            existing.Quantity = incoming.Quantity;
        }
        else if (!string.IsNullOrWhiteSpace(incoming.Quantity) && existing.Quantity != incoming.Quantity)
        {
            existing.Extra = AppendUnique(existing.Extra, $"Miktar ({incoming.Project}): {incoming.Quantity}");
        }

        if (!string.IsNullOrWhiteSpace(incoming.Stock) &&
            (string.IsNullOrWhiteSpace(existing.Stock) || incoming.StockPriority >= existing.StockPriority))
        {
            existing.Stock = incoming.Stock;
            existing.StockPriority = incoming.StockPriority;
        }

        if (!string.Equals(existing.Material, incoming.Material, StringComparison.CurrentCultureIgnoreCase))
        {
            existing.Extra = AppendUnique(existing.Extra, $"Diğer kayıt adı: {incoming.Material}");
        }

        existing.Project = AppendUnique(existing.Project, incoming.Project);
        existing.SourceFile = AppendUnique(existing.SourceFile, incoming.SourceFile);
        existing.SourceSheet = AppendUnique(existing.SourceSheet, incoming.SourceSheet);
        existing.Extra = AppendUnique(existing.Extra, incoming.Extra);
    }

    private static string AppendUnique(string target, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return target;
        }

        var existingValues = target.Split(" | ", StringSplitOptions.RemoveEmptyEntries);
        if (!existingValues.Contains(value, StringComparer.CurrentCultureIgnoreCase))
        {
            return string.IsNullOrWhiteSpace(target) ? value : $"{target} | {value}";
        }

        return target;
    }

    private static void ReleaseComObject(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.FinalReleaseComObject(value);
        }
    }

    private sealed class MaterialCache
    {
        public MaterialCache()
        {
        }

        public int Version { get; set; }
        public DateTime SavedAtUtc { get; set; }
        public List<MaterialItem> Items { get; set; } = [];
    }

    private sealed class BrandOverrideFile
    {
        public int Version { get; set; }
        public Dictionary<string, BrandOverride> Overrides { get; set; } = [];
    }

    private sealed class BrandOverride
    {
        public string Brand { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
    }

    private sealed class DeletedItemFile
    {
        public int Version { get; set; }
        public Dictionary<string, DeletedItem> Items { get; set; } = [];
    }

    private sealed class DeletedItem
    {
        public string Code { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public DateTime DeletedAt { get; set; }
    }

    private sealed class MaterialItem
    {
        public MaterialItem()
        {
        }

        [JsonIgnore]
        public bool IsSelected { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string StockGroup { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string Requested { get; set; } = string.Empty;
        public string Stock { get; set; } = string.Empty;
        public string ToOrder { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string SourceFile { get; set; } = string.Empty;
        public string SourceSheet { get; set; } = string.Empty;
        public string SourceRow { get; set; } = string.Empty;
        public string Extra { get; set; } = string.Empty;
        public int StockPriority { get; set; }
        public bool IsStockCardRecord { get; set; }

        // Elle girilen marka (önbelleğe yazılmaz; marka-duzeltmeleri.json'dan gelir).
        [JsonIgnore]
        public bool IsManualBrand { get; set; }

        // Elle girilen markanın hangi ürüne ait olduğu: önce stok kodu, kod yoksa malzeme adı.
        [JsonIgnore]
        public string ItemKey => _itemKey ??= CreateItemKey();

        private string? _itemKey;

        private string CreateItemKey()
        {
            var code = NormalizeKey(Code);
            if (code.Length > 0)
            {
                return "kod:" + code;
            }

            var name = NormalizeKey(Material);
            return name.Length > 0 ? "ad:" + name : string.Empty;
        }

        [JsonIgnore]
        public string SearchText { get; private set; } = string.Empty;

        public void RefreshSearchText()
        {
            SearchText = $"{Category} {Material} {Code} {Brand} {Unit} {StockGroup} {Project} {SourceFile} {Extra}";
        }
    }
}
