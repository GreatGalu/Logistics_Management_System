using Logistics_Management_System.Benchmarks;
using Logistics_Management_System.Domain.Enums;
using Logistics_Management_System.Services;

namespace Logistics_Management_System.UI;

/// <summary>
/// Formulario principal de la aplicación.
/// Construye la interfaz gráfica completamente por código para evitar
/// dependencias del diseñador de Visual Studio y facilitar la portabilidad.
/// 
/// NO contiene lógica de negocio ni manipula estructuras de datos directamente.
/// Toda operación se delega a <see cref="LogisticsService"/>.
/// </summary>
public sealed class MainForm : Form
{
    private readonly LogisticsService _service = new();
    private TextBox   _txtCustomerName  = null!;
    private TextBox   _txtAddress       = null!;
    private TextBox   _txtPostalCode    = null!;
    private TextBox   _txtTracking      = null!;
    private TextBox   _txtDescription   = null!;
    private TextBox   _txtWeight        = null!;
    private ComboBox  _cmbPriority      = null!;
    private Button    _btnRegister      = null!;
    private Button    _btnDispatch      = null!;
    private Button    _btnUndo          = null!;
    private TextBox   _txtSearchTracking = null!;
    private Button    _btnSearch        = null!;
    private Label     _lblSearchResult  = null!;
    private DataGridView _dgvOrders     = null!;
    private Label     _lblQueueStatus   = null!;
    private ComboBox  _cmbOrigin        = null!;
    private ComboBox  _cmbDestination   = null!;
    private Button    _btnCalculateRoute = null!;
    private TextBox   _txtRouteResult   = null!;
    private Button     _btnRunBenchmark = null!;
    private DataGridView _dgvBenchmarks = null!;
    private Label      _lblBenchStatus  = null!;
    public MainForm()
    {
        // Propiedades del formulario principal
        Text            = "Sistema de Gestión Logística y Ruteo Dinámico — v1";
        Size            = new Size(900, 680);
        MinimumSize     = new Size(800, 600);
        StartPosition   = FormStartPosition.CenterScreen;
        Font            = new Font("Segoe UI", 9f);

        BuildInterface();
        LoadRoutingCombos();
    }

    // ── Construcción de la interfaz ──────────────────────────────────────────

    /// <summary>
    /// Construye y organiza todos los controles del formulario en un TabControl de 3 pestañas.
    /// </summary>
    private void BuildInterface()
    {
        TabControl tabs = new()
        {
            Dock     = DockStyle.Fill,
            Padding  = new Point(10, 4),
            Font     = new Font("Segoe UI", 9f)
        };

        tabs.TabPages.Add(BuildDispatchTab());
        tabs.TabPages.Add(BuildRoutingTab());
        tabs.TabPages.Add(BuildBenchmarkTab());

        Controls.Add(tabs);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // PESTAÑA 1: Despacho y Catálogo
    // ══════════════════════════════════════════════════════════════════════════

    private TabPage BuildDispatchTab()
    {
        TabPage page = new(" Despacho y Catálogo");

        // ── Panel superior: formulario de registro ──
        GroupBox grpRegister = new()
        {
            Text     = "Registrar Nuevo Envío",
            Location = new Point(8, 8),
            Size     = new Size(860, 190),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        // Fila 1: Nombre, Dirección, Código Postal
        grpRegister.Controls.Add(MakeLabel("Cliente:", 10, 25));
        _txtCustomerName = MakeTextBox(80, 22, 180, 22);
        grpRegister.Controls.Add(_txtCustomerName);

        grpRegister.Controls.Add(MakeLabel("Dirección:", 275, 25));
        _txtAddress = MakeTextBox(345, 22, 220, 22);
        grpRegister.Controls.Add(_txtAddress);

        grpRegister.Controls.Add(MakeLabel("C.P.:", 578, 25));
        _txtPostalCode = MakeTextBox(615, 22, 80, 22);
        grpRegister.Controls.Add(_txtPostalCode);

        // Fila 2: Número de Guía, Descripción, Peso, Prioridad
        grpRegister.Controls.Add(MakeLabel("N° Guía:", 10, 60));
        _txtTracking = MakeTextBox(80, 57, 150, 22);
        grpRegister.Controls.Add(_txtTracking);

        grpRegister.Controls.Add(MakeLabel("Descripción:", 245, 60));
        _txtDescription = MakeTextBox(330, 57, 180, 22);
        grpRegister.Controls.Add(_txtDescription);

        grpRegister.Controls.Add(MakeLabel("Peso (kg):", 525, 60));
        _txtWeight = MakeTextBox(600, 57, 70, 22);
        grpRegister.Controls.Add(_txtWeight);

        grpRegister.Controls.Add(MakeLabel("Prioridad:", 685, 60));
        _cmbPriority = new ComboBox
        {
            Location     = new Point(748, 57),
            Size         = new Size(100, 22),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbPriority.Items.Add("Express");
        _cmbPriority.Items.Add("Estándar");
        _cmbPriority.SelectedIndex = 1; // Estándar por defecto
        grpRegister.Controls.Add(_cmbPriority);

        // Fila 3: Botones de acción principal
        _btnRegister = MakeButton(" Registrar Envío", 10, 100, 160, 34);
        _btnRegister.BackColor = Color.FromArgb(0, 120, 215);
        _btnRegister.ForeColor = Color.White;
        _btnRegister.FlatStyle = FlatStyle.Flat;
        _btnRegister.Click    += BtnRegister_Click;
        grpRegister.Controls.Add(_btnRegister);

        _btnDispatch = MakeButton("🚚 Despachar Siguiente", 185, 100, 185, 34);
        _btnDispatch.BackColor = Color.FromArgb(16, 124, 16);
        _btnDispatch.ForeColor = Color.White;
        _btnDispatch.FlatStyle = FlatStyle.Flat;
        _btnDispatch.Click    += BtnDispatch_Click;
        grpRegister.Controls.Add(_btnDispatch);

        _btnUndo = MakeButton("↩ Revertir Último", 385, 100, 160, 34);
        _btnUndo.BackColor = Color.FromArgb(164, 38, 44);
        _btnUndo.ForeColor = Color.White;
        _btnUndo.FlatStyle = FlatStyle.Flat;
        _btnUndo.Click    += BtnUndo_Click;
        grpRegister.Controls.Add(_btnUndo);

        // Indicador de estado de la cola
        _lblQueueStatus = new Label
        {
            Text      = "Cola de despacho: 0 pedidos pendientes",
            Location  = new Point(560, 108),
            Size      = new Size(295, 20),
            ForeColor = Color.DimGray
        };
        grpRegister.Controls.Add(_lblQueueStatus);

        // Barra de búsqueda por guía (ABB)
        grpRegister.Controls.Add(MakeLabel("Buscar guía (ABB O(log n)):", 10, 148));
        _txtSearchTracking = MakeTextBox(205, 145, 150, 22);
        grpRegister.Controls.Add(_txtSearchTracking);

        _btnSearch = MakeButton(" Buscar", 365, 143, 90, 26);
        _btnSearch.Click += BtnSearch_Click;
        grpRegister.Controls.Add(_btnSearch);

        _lblSearchResult = new Label
        {
            Text      = "Ingrese un número de guía y presione Buscar.",
            Location  = new Point(465, 148),
            Size      = new Size(385, 20),
            ForeColor = Color.DimGray
        };
        grpRegister.Controls.Add(_lblSearchResult);

        page.Controls.Add(grpRegister);

        // ── Panel inferior: catálogo de pedidos ──
        GroupBox grpCatalog = new()
        {
            Text     = "Catálogo de Pedidos Registrados",
            Location = new Point(8, 206),
            Size     = new Size(860, 390),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };

        _dgvOrders = BuildDataGridView();
        _dgvOrders.Dock = DockStyle.Fill;
        ConfigureOrdersGrid();
        grpCatalog.Controls.Add(_dgvOrders);

        page.Controls.Add(grpCatalog);

        return page;
    }

    /// <summary>Configura las columnas del DataGridView de pedidos.</summary>
    private void ConfigureOrdersGrid()
    {
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColOrderId",   HeaderText = "# Pedido",    Width = 70  });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColCustomer",  HeaderText = "Cliente",     Width = 160 });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColTracking",  HeaderText = "N° Guía",     Width = 130 });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColWeight",    HeaderText = "Peso (kg)",   Width = 80  });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColPriority",  HeaderText = "Prioridad",   Width = 90  });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColStatus",    HeaderText = "Estado",      Width = 100 });
        _dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColCreated",   HeaderText = "Registrado",  Width = 130 });
    }

    // ══════════════════════════════════════════════════════════════════════════
    // PESTAÑA 2: Ruteo Óptimo (Dijkstra)
    // ══════════════════════════════════════════════════════════════════════════

    private TabPage BuildRoutingTab()
    {
        TabPage page = new(" Ruteo Óptimo (Dijkstra)");

        // Panel de descripción de la red
        GroupBox grpNetwork = new()
        {
            Text     = "Red Logística de Ejemplo — 6 Nodos / 8 Aristas",
            Location = new Point(8, 8),
            Size     = new Size(860, 130)
        };

        TextBox txtNetworkInfo = new()
        {
            Multiline  = true,
            ReadOnly   = true,
            ScrollBars = ScrollBars.Vertical,
            Dock       = DockStyle.Fill,
            BackColor  = Color.WhiteSmoke,
            Font       = new Font("Consolas", 8.5f),
            Text       =
                "Nodo 0: Centro Norte   (Centro de Distribución)\r\n" +
                "Nodo 1: Almacén Este   (Almacén)         ← 0→1: 10 km\r\n" +
                "Nodo 2: Centro Sur     (Centro de Dist.) ← 0→2: 20 km\r\n" +
                "Nodo 3: Punto A        (Entrega)         ← 1→3:  5 km\r\n" +
                "Nodo 4: Punto B        (Entrega)         ← 1→4: 15 km, 2→4:  8 km\r\n" +
                "Nodo 5: Almacén Oeste  (Almacén)         ← 2→5: 12 km, 3→5: 25 km, 4→5:  6 km"
        };
        grpNetwork.Controls.Add(txtNetworkInfo);
        page.Controls.Add(grpNetwork);

        // Panel de selección de ruta
        GroupBox grpRoute = new()
        {
            Text     = "Calcular Ruta Óptima",
            Location = new Point(8, 148),
            Size     = new Size(860, 80)
        };

        grpRoute.Controls.Add(MakeLabel("Nodo Origen:", 10, 30));
        _cmbOrigin = new ComboBox
        {
            Location      = new Point(100, 27),
            Size          = new Size(200, 22),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        grpRoute.Controls.Add(_cmbOrigin);

        grpRoute.Controls.Add(MakeLabel("Nodo Destino:", 320, 30));
        _cmbDestination = new ComboBox
        {
            Location      = new Point(420, 27),
            Size          = new Size(200, 22),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        grpRoute.Controls.Add(_cmbDestination);

        _btnCalculateRoute = MakeButton("📡 Calcular Ruta", 640, 24, 160, 34);
        _btnCalculateRoute.BackColor = Color.FromArgb(0, 99, 177);
        _btnCalculateRoute.ForeColor = Color.White;
        _btnCalculateRoute.FlatStyle = FlatStyle.Flat;
        _btnCalculateRoute.Click    += BtnCalculateRoute_Click;
        grpRoute.Controls.Add(_btnCalculateRoute);

        page.Controls.Add(grpRoute);

        // Panel de resultado de la ruta
        GroupBox grpResult = new()
        {
            Text     = "Resultado de la Ruta",
            Location = new Point(8, 240),
            Size     = new Size(860, 340),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };

        _txtRouteResult = new TextBox
        {
            Multiline  = true,
            ReadOnly   = true,
            ScrollBars = ScrollBars.Vertical,
            Dock       = DockStyle.Fill,
            BackColor  = Color.White,
            Font       = new Font("Consolas", 10f),
            Text       = "Seleccione un nodo de origen y destino, luego presione 'Calcular Ruta'."
        };
        grpResult.Controls.Add(_txtRouteResult);
        page.Controls.Add(grpResult);

        return page;
    }

    // ══════════════════════════════════════════════════════════════════════════
    // PESTAÑA 3: Benchmarks
    // ══════════════════════════════════════════════════════════════════════════

    private TabPage BuildBenchmarkTab()
    {
        TabPage page = new("⏱️ Benchmarks (10k – 100k)");

        // Descripción del benchmark
        GroupBox grpDesc = new()
        {
            Text     = "Banco de Pruebas de Rendimiento",
            Location = new Point(8, 8),
            Size     = new Size(860, 100)
        };

        Label lblDesc = new()
        {
            Text     =
                "Mide el tiempo real (wall-clock) y el tiempo de CPU de:\r\n" +
                "  • QuickSort in-place O(n log n) sobre arreglos de paquetes por peso.\r\n" +
                "  • Inserción + búsqueda en el Árbol Binario de Búsqueda (ABB) O(log n).\r\n" +
                "Se ejecuta calentamiento previo del JIT para garantizar mediciones representativas.",
            Location = new Point(10, 18),
            Size     = new Size(840, 72),
            ForeColor = Color.FromArgb(50, 50, 50)
        };
        grpDesc.Controls.Add(lblDesc);
        page.Controls.Add(grpDesc);

        // Botón ejecutar + estado
        _btnRunBenchmark = MakeButton("▶ Ejecutar Banco de Pruebas", 8, 118, 240, 36);
        _btnRunBenchmark.BackColor = Color.FromArgb(16, 110, 190);
        _btnRunBenchmark.ForeColor = Color.White;
        _btnRunBenchmark.FlatStyle = FlatStyle.Flat;
        _btnRunBenchmark.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
        _btnRunBenchmark.Click    += BtnRunBenchmark_Click;
        page.Controls.Add(_btnRunBenchmark);

        _lblBenchStatus = new Label
        {
            Text      = "Listo para ejecutar.",
            Location  = new Point(265, 128),
            Size      = new Size(590, 22),
            ForeColor = Color.DimGray
        };
        page.Controls.Add(_lblBenchStatus);

        // DataGridView de resultados
        GroupBox grpResults = new()
        {
            Text     = "Resultados del Benchmark",
            Location = new Point(8, 165),
            Size     = new Size(860, 400),
            Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };

        _dgvBenchmarks = BuildDataGridView();
        _dgvBenchmarks.Dock = DockStyle.Fill;
        ConfigureBenchmarkGrid();
        grpResults.Controls.Add(_dgvBenchmarks);

        page.Controls.Add(grpResults);

        return page;
    }

    /// <summary>Configura las columnas del DataGridView de benchmarks.</summary>
    private void ConfigureBenchmarkGrid()
    {
        _dgvBenchmarks.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColTest",     HeaderText = "Prueba",             Width = 170 });
        _dgvBenchmarks.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColRecords",  HeaderText = "Registros",          Width = 90  });
        _dgvBenchmarks.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColWall",     HeaderText = "Tiempo Real (ms)",   Width = 140 });
        _dgvBenchmarks.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColCpu",      HeaderText = "Tiempo CPU (ms)",    Width = 140 });
        _dgvBenchmarks.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ColThroughput", HeaderText = "Registros/ms",    Width = 120 });
    }

    // ── Manejadores de eventos ───────────────────────────────────────────────

    /// <summary>Registra un nuevo envío con los datos del formulario.</summary>
    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        // Validaciones básicas de la UI
        if (string.IsNullOrWhiteSpace(_txtCustomerName.Text) ||
            string.IsNullOrWhiteSpace(_txtTracking.Text)     ||
            string.IsNullOrWhiteSpace(_txtWeight.Text))
        {
            MessageBox.Show("Por favor complete los campos obligatorios: Cliente, N° Guía y Peso.",
                            "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(_txtWeight.Text.Replace(',', '.'),
                             System.Globalization.NumberStyles.Any,
                             System.Globalization.CultureInfo.InvariantCulture,
                             out double weight) || weight <= 0)
        {
            MessageBox.Show("El peso debe ser un número positivo (ej. 3.5).",
                            "Peso inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ShipmentPriority priority = _cmbPriority.SelectedIndex == 0
            ? ShipmentPriority.Express
            : ShipmentPriority.Standard;

        try
        {
            var order = _service.RegisterOrder(
                customerName:   _txtCustomerName.Text.Trim(),
                address:        _txtAddress.Text.Trim(),
                postalCode:     _txtPostalCode.Text.Trim(),
                trackingNumber: _txtTracking.Text.Trim().ToUpper(),
                description:    _txtDescription.Text.Trim(),
                weightKg:       weight,
                priority:       priority
            );

            RefreshOrdersGrid();
            UpdateQueueStatus();
            ClearRegistrationForm();

            MessageBox.Show(
                $" Pedido #{order.OrderId} registrado correctamente.\n" +
                $"Guía: {order.Packages[0].TrackingNumber}\n" +
                $"Prioridad: {priority}",
                "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Error de registro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Datos inválidos",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Despacha el siguiente pedido según prioridad (extrae del min-heap).</summary>
    private void BtnDispatch_Click(object? sender, EventArgs e)
    {
        var order = _service.DispatchNextOrder();

        if (order is null)
        {
            MessageBox.Show("No hay pedidos en la cola de despacho.",
                            "Cola vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RefreshOrdersGrid();
        UpdateQueueStatus();

        MessageBox.Show(
            $" Pedido #{order.OrderId} despachado.\n" +
            $"Cliente: {order.Customer.FullName}\n" +
            $"Guía: {order.Packages[0].TrackingNumber}\n" +
            $"Estado: {order.Status}",
            "Despacho exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Revierte el último evento de la pila de auditoría (Undo).</summary>
    private void BtnUndo_Click(object? sender, EventArgs e)
    {
        var record = _service.UndoLastAction();

        if (record is null)
        {
            MessageBox.Show("No hay acciones para revertir en la pila de auditoría.",
                            "Pila vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RefreshOrdersGrid();
        UpdateQueueStatus();
        MessageBox.Show(
            $"↩ Acción revertida:\n{record}",
            "Reversión (Pila LIFO)", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Busca un paquete por guía en el ABB O(log n).</summary>
    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        string query = _txtSearchTracking.Text.Trim().ToUpper();
        if (string.IsNullOrWhiteSpace(query))
        {
            _lblSearchResult.Text      = " Ingrese un número de guía para buscar.";
            _lblSearchResult.ForeColor = Color.DarkOrange;
            return;
        }

        var package = _service.FindPackageByTracking(query);

        if (package is null)
        {
            _lblSearchResult.Text      = $" Guía '{query}' no encontrada en el ABB.";
            _lblSearchResult.ForeColor = Color.DarkRed;
        }
        else
        {
            _lblSearchResult.Text      = $"✅ {package}";
            _lblSearchResult.ForeColor = Color.DarkGreen;
        }
    }

    /// <summary>Calcula la ruta óptima entre dos nodos con Dijkstra.</summary>
    private void BtnCalculateRoute_Click(object? sender, EventArgs e)
    {
        if (_cmbOrigin.SelectedIndex < 0 || _cmbDestination.SelectedIndex < 0)
        {
            MessageBox.Show("Seleccione el nodo de origen y el nodo de destino.",
                            "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int sourceNode = _cmbOrigin.SelectedIndex;
        int destNode   = _cmbDestination.SelectedIndex;

        if (sourceNode == destNode)
        {
            _txtRouteResult.Text = " El origen y el destino son el mismo nodo. Distancia: 0 km.";
            return;
        }

        var (distance, description) = _service.CalculateOptimalRoute(sourceNode, destNode);

        if (distance == double.MaxValue)
        {
            _txtRouteResult.Text = " No existe ruta entre los nodos seleccionados.";
        }
        else
        {
            _txtRouteResult.Text =
                $" Ruta óptima calculada con Dijkstra\r\n" +
                $"{'─', -60}\r\n" +
                $"  Origen  : {_cmbOrigin.Text}\r\n"  +
                $"  Destino : {_cmbDestination.Text}\r\n" +
                $"  Distancia mínima: {distance:F1} km\r\n\r\n" +
                $"  Ruta reconstruida:\r\n" +
                $"  {description}";
        }
    }

    /// <summary>Ejecuta el banco de pruebas completo y muestra los resultados.</summary>
    private async void BtnRunBenchmark_Click(object? sender, EventArgs e)
    {
        _btnRunBenchmark.Enabled = false;
        _lblBenchStatus.Text     = " Ejecutando benchmarks... (esto puede tardar unos segundos)";
        _lblBenchStatus.ForeColor = Color.DarkOrange;

        try
        {
            var results = await Task.Run(() =>
            {
                PerformanceBenchmarkRunner runner = new();
                return runner.RunAll();
            });

            _dgvBenchmarks.SuspendLayout();
            try
            {
                _dgvBenchmarks.Rows.Clear();

                for (int i = 0; i < results.Length; i++)
                {
                    var r = results[i];
                    double throughput = r.RecordCount / (r.WallClockMs > 0 ? r.WallClockMs : 1);
                    _dgvBenchmarks.Rows.Add(
                        r.TestName,
                        $"{r.RecordCount:N0}",
                        $"{r.WallClockMs:F2}",
                        $"{r.CpuTimeMs:F2}",
                        $"{throughput:F0}"
                    );
                }
            }
            finally
            {
                _dgvBenchmarks.ResumeLayout();
            }

            // Exportar CSV
            CsvBenchmarkExporter exporter = new();
            string fileName = exporter.GenerateFileName();
            string outputDir = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            if (string.IsNullOrWhiteSpace(outputDir) || !Directory.Exists(outputDir))
                outputDir = AppContext.BaseDirectory;
            string filePath = Path.Combine(outputDir, fileName);
            exporter.Export(results, filePath);

            _lblBenchStatus.Text      = $" Completado. CSV exportado: {fileName}";
            _lblBenchStatus.ForeColor = Color.DarkGreen;
        }
        catch (Exception ex)
        {
            _lblBenchStatus.Text      = $" Error: {ex.Message}";
            _lblBenchStatus.ForeColor = Color.DarkRed;
        }
        finally
        {
            _btnRunBenchmark.Enabled = true;
        }
    }

    // ── Métodos auxiliares de UI ─────────────────────────────────────────────

    /// <summary>Recarga el DataGridView de pedidos con los datos actuales del servicio.</summary>
    private void RefreshOrdersGrid()
    {
        _dgvOrders.SuspendLayout();
        try
        {
            _dgvOrders.Rows.Clear();
            var (orders, count) = _service.GetAllOrders();

            for (int i = 0; i < count; i++)
            {
                var order = orders[i];
                string tracking = order.PackageCount > 0
                    ? order.Packages[0].TrackingNumber
                    : "—";
                string weight = order.PackageCount > 0
                    ? $"{order.Packages[0].WeightKg:F2}"
                    : "—";

                _dgvOrders.Rows.Add(
                    order.OrderId,
                    order.Customer.FullName,
                    tracking,
                    weight,
                    order.Priority.ToString(),
                    order.Status.ToString(),
                    order.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                );
            }
        }
        finally
        {
            _dgvOrders.ResumeLayout();
        }
    }

    /// <summary>Actualiza la etiqueta con el estado actual de la cola de despacho.</summary>
    private void UpdateQueueStatus()
    {
        int queued = _service.QueuedOrderCount;
        _lblQueueStatus.Text = queued == 0
            ? "Cola de despacho: vacía"
            : $"Cola de despacho: {queued} pedido(s) pendiente(s)";
        _lblQueueStatus.ForeColor = queued > 0 ? Color.DarkOrange : Color.DimGray;
    }

    /// <summary>Limpia los campos del formulario de registro tras un registro exitoso.</summary>
    private void ClearRegistrationForm()
    {
        _txtCustomerName.Clear();
        _txtAddress.Clear();
        _txtPostalCode.Clear();
        _txtTracking.Clear();
        _txtDescription.Clear();
        _txtWeight.Clear();
        _cmbPriority.SelectedIndex = 1;
        _txtCustomerName.Focus();
    }

    /// <summary>Carga los ComboBoxes de Origen y Destino con los nodos del grafo.</summary>
    private void LoadRoutingCombos()
    {
        int n = _service.LogisticsGraph.VertexCount;
        for (int i = 0; i < n; i++)
        {
            string nodeName = _service.LogisticsGraph.GetNode(i).Name;
            _cmbOrigin.Items.Add($"{i}: {nodeName}");
            _cmbDestination.Items.Add($"{i}: {nodeName}");
        }
        _cmbOrigin.SelectedIndex      = 0;
        _cmbDestination.SelectedIndex = n - 1; // Destino = último nodo por defecto
    }

    // ── Fábricas de controles ────────────────────────────────────────────────

    private static Label MakeLabel(string text, int x, int y) => new()
    {
        Text     = text,
        Location = new Point(x, y),
        AutoSize = true
    };

    private static TextBox MakeTextBox(int x, int y, int width, int height) => new()
    {
        Location = new Point(x, y),
        Size     = new Size(width, height)
    };

    private static Button MakeButton(string text, int x, int y, int width, int height) => new()
    {
        Text     = text,
        Location = new Point(x, y),
        Size     = new Size(width, height)
    };

    private static DataGridView BuildDataGridView() => new()
    {
        ReadOnly          = true,
        AllowUserToAddRows = false,
        SelectionMode     = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
        BackgroundColor   = Color.White,
        BorderStyle       = BorderStyle.None,
        RowHeadersVisible = false,
        Font              = new Font("Segoe UI", 8.5f)
    };
}