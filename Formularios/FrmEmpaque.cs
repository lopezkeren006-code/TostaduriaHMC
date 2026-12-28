using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmEmpaque : Form
    {
        private sealed record OpcionProducto(string Codigo, string Nombre)
        {
            public override string ToString() => $"{Codigo} - {Nombre}";
        }

        public FrmEmpaque()
        {
            InitializeComponent();
        }

        public FrmEmpaque(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            ValidacionFormulario.Inicializar(this);

            var refrescarPantalla = Refrescar;

            Refrescar = () =>
            {
                repo.ActualizarDesdeServidor();
                refrescarPantalla();
            };
        }

        private Repositorio repo = null!;
        private TextBox tiempoEmpacado = null!;

        private static string FormatoLibras(decimal valor) => valor.ToString("N2") + " lb";

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action Refrescar { get; private set; } = () => { };

        private Button Accion(string texto, Action evento)
        {
            Button boton = Descendientes(this)
                .OfType<Button>()
                .Single(b => b.Text == texto);

            boton.Click += (_, _) => Estilo.Intentar(() =>
            {
                if (ValidacionFormulario.Comprobar(this, texto))
                    evento();
            });

            return boton;
        }

        private static IEnumerable<Control> Descendientes(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                yield return c;

                foreach (Control hijo in Descendientes(c))
                    yield return hijo;
            }
        }

        private void Datos(object datos)
        {
            string? seleccion = TablaCaptura.ClaveSeleccionada(Tabla);

            Tabla.DataSource = null;
            Tabla.Columns.Clear();
            Tabla.DataSource = datos;
            Tabla.ColumnHeadersHeight = 42;

            foreach (DataGridViewColumn c in Tabla.Columns)
            {
                c.HeaderText = c.Name
                    .Replace("_", " ")
                    .Replace("Merma porcentaje", "Merma %")
                    .Replace("Numero", "No.");

                c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;

                if (c.ValueType == typeof(decimal))
                    c.DefaultCellStyle.Format = Estilo.FormatoDecimal(c.Name);

                if (c.Name is "Libra_por_bolsa" or "Total_lb")
                    c.DefaultCellStyle.Format = "N2";

                if (c.Name is "Trabajador" or "Presentacion" or "Descripcion")
                    c.FillWeight = 160;
            }

            TablaCaptura.Aplicar(Tabla, seleccion);
        }

        private void Exportar()
        {
            Exportacion.Guardar(Tabla);
        }

        private void ActualizarLotes(ComboBox c)
        {
            if (!c.Enabled)
                return;

            string texto = c.Text;
            c.Items.Clear();

            c.Items.AddRange(
                repo.Datos.Entradas
                    .Select(x => x.Lote)
                    .Distinct()
                    .OrderBy(x => x)
                    .Cast<object>()
                    .ToArray()
            );

            c.Text = texto;
        }

        private static string Lote(ComboBox c)
        {
            return c.Text.Trim().ToUpperInvariant();
        }

        private static void Bloquear(IEnumerable<Control> controles, bool bloqueado)
        {
            foreach (Control c in controles)
                c.Enabled = !bloqueado;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData, navegarCaptura: true))
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static decimal? PedirPeso(Form dueño, string nombre)
        {
            using var f = new Form
            {
                Text = "Libras por bolsa",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(380, 130),
                MaximizeBox = false,
                MinimizeBox = false
            };

            var l = new Label
            {
                Text = nombre + "\nEscriba las libras por bolsa:",
                Left = 12,
                Top = 10,
                Width = 356,
                Height = 40
            };

            var n = new NumericUpDown
            {
                Left = 12,
                Top = 58,
                Width = 120,
                DecimalPlaces = 3,
                Minimum = 0,
                Maximum = 1000,
                Increment = 0.25m
            };

            var ok = new Button { Text = "Aceptar", Left = 200, Top = 92, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancelar", Left = 285, Top = 92, DialogResult = DialogResult.Cancel };

            f.AcceptButton = ok;
            f.CancelButton = cancel;
            f.Controls.AddRange(new Control[] { l, n, ok, cancel });

            return f.ShowDialog(dueño) == DialogResult.OK && n.Value > 0
                ? n.Value
                : null;
        }

        private void ConfigurarComportamiento()
        {
            // Cada formulario nuevo de empaque comienza con la fecha de hoy.
            fecha.Value = DateTime.Today;

            label8.Text = "Tipo de café:";
            label9.Text = "Total en oro (lb):";
            label10.Text = "Salida:";
            label10.Font = new Font("Times New Roman", 13F, FontStyle.Bold);
            label10.Visible = true;
            restante.Visible = false;

            var salida = new ComboBox
            {
                Name = "salida",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Margin = new Padding(3, 5, 3, 5),
                TabIndex = restante.TabIndex
            };
            salida.Items.Add("Tostaduría");
            salida.SelectedIndex = 0;
            izquierda.Controls.Add(salida, 1, 4);

            var tipoCafe = new ComboBox
            {
                Name = "tipoCafe",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Location = prod.Location,
                Margin = prod.Margin,
                Size = prod.Size,
                TabIndex = prod.TabIndex
            };
            izquierda.Controls.Remove(prod);
            izquierda.Controls.Add(tipoCafe, 1, 2);
            prod.Visible = false;
            prod.TabStop = false;
            Controls.Add(prod); // selector de producción conservado para la asignación interna.
            tipoCafe.Items.AddRange(new object[] { "HG", "Stock" });
            tipoCafe.SelectedIndex = 0;

            var filas = new List<DetalleEmpaque>();

            bool guardado = false;
            bool actualizando = false;
            decimal pesoActual = 0;
            decimal? onzasCatalogo = null;

            var contenedorEmpaque = fecha.Parent!;

            var etiquetaEmpaque = Descendientes(this)
                .OfType<Label>()
                .FirstOrDefault(x =>
                    x.Text.Trim().StartsWith(
                        "No. Empaque",
                        StringComparison.OrdinalIgnoreCase));

            numero.Parent = contenedorEmpaque;

            int posicionY = fecha.Top - fecha.Height - 10;

            if (etiquetaEmpaque != null)
            {
                Point posicionEtiqueta =
                    contenedorEmpaque.PointToClient(
                        etiquetaEmpaque.PointToScreen(Point.Empty));

                posicionY = posicionEtiqueta.Y +
                    (etiquetaEmpaque.Height - numero.Height) / 2;
            }

            numero.Location = new Point(fecha.Left, Math.Max(0, posicionY));
            numero.Width = fecha.Width;
            numero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numero.BringToFront();

            var panelPresentacion = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(3, 5, 3, 5)
            };

            derecha.Controls.Remove(presentacion);
            derecha.Controls.Add(panelPresentacion, 1, 0);

            panelPresentacion.Controls.Add(presentacion);

            var labelOnzas = new Label
            {
                Name = "labelOnzasPorBolsa",
                Text = "Onzas por bolsa:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                BackColor = label12.BackColor,
                ForeColor = label12.ForeColor,
                Font = label12.Font,
                Margin = label12.Margin
            };
            var labelTiempoEmpacado = new Label
            {
                Name = "labelTiempoEmpacado",
                Text = "Tiempo de empacado:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                BackColor = label15.BackColor,
                ForeColor = label15.ForeColor,
                Font = label15.Font,
                Margin = label15.Margin
            };
            tiempoEmpacado = new TextBox
            {
                Name = "tiempoEmpacado",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BackColor = nota.BackColor,
                ForeColor = nota.ForeColor,
                Font = nota.Font,
                Margin = nota.Margin,
                MaxLength = 6,
                PlaceholderText = "hh:mm"
            };
            derecha.RowCount = 6;
            derecha.RowStyles.Clear();
            for (int i = 0; i < 6; i++)
                derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            derecha.Controls.Add(labelOnzas, 0, 1);
            derecha.Controls.Add(presentacion, 1, 1);
            derecha.SetRow(label13, 2);
            derecha.SetRow(bolsas, 2);
            derecha.SetRow(label14, 3);
            derecha.SetRow(lbs, 3);
            derecha.Controls.Add(labelTiempoEmpacado, 0, 4);
            derecha.Controls.Add(tiempoEmpacado, 1, 4);
            derecha.SetRow(label15, 5);
            derecha.SetRow(nota, 5);
            derecha.Height = 216;
            presentacion.Visible = true;
            presentacion.TabStop = true;
            presentacion.DropDownStyle = ComboBoxStyle.DropDownList;

            var filaProducto = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            filaProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            filaProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filaProducto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var txtCodigo = new TextBox
            {
                Name = "txtCodigo",
                Visible = false,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 0, 8, 0),
                Font = presentacion.Font,
                TabIndex = presentacion.TabIndex
            };

            var txtNombre = new TextBox
            {
                Name = "txtNombreProducto",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = Padding.Empty,
                Font = presentacion.Font,
                ReadOnly = true,
                TabStop = false
            };

            var listaPresentaciones = new ComboBox
            {
                Name = "listaPresentaciones",
                Dock = DockStyle.Fill,
                Font = presentacion.Font,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Visible = true
            };

            filaProducto.Controls.Add(txtCodigo, 0, 0);
            filaProducto.Controls.Add(listaPresentaciones, 0, 0);
            filaProducto.SetColumnSpan(listaPresentaciones, 2);

            panelPresentacion.Controls.Add(filaProducto);
            filaProducto.BringToFront();

            int Id()
            {
                return (prod.SelectedItem as OpcionProduccion)?.Numero ?? 0;
            }

            string TipoCafe() => tipoCafe.SelectedItem?.ToString() ?? "HG";

            decimal OnzasSeleccionadas() => decimal.TryParse(
                presentacion.Text.Replace(" oz", "", StringComparison.OrdinalIgnoreCase),
                NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal valor) ? valor : 0;

            bool CalcularPeso(out decimal librasPorUnidad, out int bolsasPorUnidad)
            {
                decimal onzas = OnzasSeleccionadas();
                librasPorUnidad = 0;
                bolsasPorUnidad = 1;
                if (TipoCafe() == "Stock" ? onzas is not (16m or 160m)
                    : onzas is not (8.9m or 12m or 14m or 16m)) return false;
                if (onzas == 8.9m)
                {
                    librasPorUnidad = onzas / 16m;
                    return true;
                }
                if (onzasCatalogo.HasValue && onzasCatalogo.Value != onzas) return false;
                if (pesoActual <= 0)
                {
                    librasPorUnidad = onzas / 16m;
                    return true;
                }

                decimal proporcion = pesoActual * 16m / onzas;
                if (proporcion < 1 || proporcion != decimal.Truncate(proporcion)) return false;
                bolsasPorUnidad = (int)proporcion;
                librasPorUnidad = pesoActual;
                return true;
            }

            void ElegirOnzasCompatibles()
            {
                decimal pesoPrevio = pesoActual;
                actualizando = true;
                presentacion.SelectedIndex = -1;
                var opciones = new List<string>();
                if (onzasCatalogo.HasValue && presentacion.Items.Contains(FormattableString.Invariant($"{onzasCatalogo:0.#} oz")))
                    opciones.Add(FormattableString.Invariant($"{onzasCatalogo:0.#} oz"));
                opciones.AddRange(TipoCafe() == "Stock"
                    ? new[] { "16 oz", "160 oz" } : new[] { "16 oz", "14 oz", "12 oz", "8.9 oz" });
                foreach (string opcion in opciones.Distinct())
                {
                    decimal onzas = decimal.Parse(opcion.Replace(" oz", ""), CultureInfo.InvariantCulture);
                    if (pesoPrevio <= 0 || (pesoPrevio * 16m / onzas) >= 1 &&
                        (pesoPrevio * 16m / onzas) == decimal.Truncate(pesoPrevio * 16m / onzas))
                    {
                        presentacion.SelectedItem = opcion;
                        if (presentacion.SelectedIndex >= 0) break;
                    }
                }
                actualizando = false;
            }

            void Pintar()
            {
                if (actualizando)
                    return;

                decimal solicitado = CalcularPeso(out decimal librasUnidad, out _) ? librasUnidad * bolsas.Value : 0;

                disponible.Text = FormatoLibras(
                    repo.DisponibleEmpaque(presentacion.Text, Id(), tipoCafe: TipoCafe()));

                lbs.Text = CalcularPeso(out _, out _) ? (solicitado * 16m).ToString("N2") + " oz" : (txtCodigo.TextLength == 0 ? "0.00 oz" : "Onzas incompatibles");


                Datos(
                    repo.Datos.Empaques
                        .Where(x => x.Fecha.Date == fecha.Value.Date)
                        .OrderByDescending(x => x.Numero)
                        .SelectMany(x =>
                            x.Detalles.Select((d, i) => new
                            {
                                Documento = Repositorio.Numero(x.Numero),
                                Fecha = x.Fecha.ToShortDateString(),
                                No = i + 1,
                                Presentacion = d.Presentacion,
                                Libra_por_bolsa = d.LibrasPorBolsa,
                                Bolsas = d.Bolsas,
                                Total_lb = d.Total,
                                Estado = "Guardado"
                            }))
                        .Concat(
                            filas.Where(_ => !guardado)
                                .Select((d, i) => new
                                {
                                    Documento = numero.Text,
                                    Fecha = fecha.Value.ToShortDateString(),
                                    No = i + 1,
                                    Presentacion = d.Presentacion,
                                    Libra_por_bolsa = d.LibrasPorBolsa,
                                    Bolsas = d.Bolsas,
                                    Total_lb = d.Total,
                                    Estado = "Sin guardar"
                                }))
                        .ToList());

                Resumen.Text =
                    $"Total bolsas: {filas.Sum(x => x.Bolsas)}" +
                    $"   |   Libras empacadas: {FormatoLibras(filas.Sum(x => x.Total))}";
            }

            void Presentaciones()
            {
                actualizando = true;
                presentacion.Items.Clear();
                presentacion.Items.AddRange(TipoCafe() == "Stock"
                    ? new object[] { "16 oz", "160 oz" } : new object[] { "8.9 oz", "12 oz", "14 oz", "16 oz" });
                presentacion.SelectedIndex = -1;
                actualizando = false;
                ElegirOnzasCompatibles();
            }

            void Opciones()
            {
                if (!prod.Enabled)
                    return;

                actualizando = true;

                prod.Items.Clear();
                prod.Items.Add(new OpcionProduccion(0, "Automático · café tostado disponible"));
                prod.SelectedIndex = 0;

                actualizando = false;
                Presentaciones();
            }

            string? codigoResuelto = null;

            void LimpiarProducto()
            {
                txtCodigo.Clear();
                txtNombre.Clear();
                pesoActual = 0;
                onzasCatalogo = null;
                codigoResuelto = null;
                ElegirOnzasCompatibles();
            }

            void ResolverCodigo()
            {
                string codigo = txtCodigo.Text.Trim();

                if (codigo == "")
                {
                    LimpiarProducto();
                    Pintar();
                    return;
                }

                (string Codigo, string Nombre)? p;
                try
                {
                    p = CatalogoProductos.Buscar(codigo);
                }
                catch (ArgumentException ex)
                {
                    LimpiarProducto();
                    Pintar();
                    Estilo.Mostrar(ex.Message);
                    return;
                }

                if (p == null)
                {
                    LimpiarProducto();
                    Pintar();
                    Estilo.Mostrar("Código no encontrado. Use clic derecho o F2 para buscarlo en la lista.");
                    return;
                }

                txtCodigo.Text = p.Value.Codigo;
                txtNombre.Text = p.Value.Nombre;
                pesoActual = CatalogoProductos.PesoPorBolsa(p.Value.Codigo, p.Value.Nombre);
                onzasCatalogo = CatalogoProductos.OnzasRegistradas(p.Value.Codigo);
                if (codigoResuelto != p.Value.Codigo || presentacion.SelectedIndex < 0)
                    ElegirOnzasCompatibles();
                codigoResuelto = p.Value.Codigo;

                Pintar();
            }

            listaPresentaciones.DropDown += (_, _) =>
            {
                if (listaPresentaciones.Items.Count > 0) return;
                try
                {
                    var productos = CatalogoProductos.Listar();
                    foreach (System.Data.DataRow fila in productos.Rows)
                        listaPresentaciones.Items.Add(new OpcionProducto(
                            Convert.ToString(fila["Codigo"])!, Convert.ToString(fila["Nombre"])!));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Catálogo de empaque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            listaPresentaciones.SelectedIndexChanged += (_, _) =>
            {
                if (listaPresentaciones.SelectedItem is OpcionProducto opcion)
                {
                    txtCodigo.Text = opcion.Codigo;
                    ResolverCodigo();
                }
            };

            void AbrirBusqueda()
            {
                System.Data.DataTable productos;
                try
                {
                    productos = CatalogoProductos.Listar();
                }
                catch (Microsoft.Data.SqlClient.SqlException)
                {
                    MessageBox.Show(this,
                        "No se pudo cargar el catálogo de productos de empaque. " +
                        "Cierre esta ventana e intente nuevamente. Si el problema continúa, " +
                        "avise al administrador del sistema.",
                        "Catálogo de empaque no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var frm = new FrmBuscarProducto(productos, () => repo.EsAdministrador);

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    txtCodigo.Text = frm.CodigoSeleccionado;
                    ResolverCodigo();
                }
            }

            txtCodigo.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && txtCodigo.Enabled)
                    AbrirBusqueda();
            };

            txtNombre.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && txtCodigo.Enabled)
                    AbrirBusqueda();
            };

            txtCodigo.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.F2)
                {
                    AbrirBusqueda();
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    ResolverCodigo();
                    e.SuppressKeyPress = true;
                }
            };

            txtCodigo.Leave += (_, _) => ResolverCodigo();

            prod.SelectedIndexChanged += (_, _) =>
            {
                if (!actualizando)
                {
                    Presentaciones();
                    Pintar();
                }
            };

            tipoCafe.SelectedIndexChanged += (_, _) =>
            {
                if (!actualizando)
                {
                    Presentaciones();
                    Pintar();
                }
            };

            presentacion.SelectedIndexChanged += (_, _) => Pintar();
            bolsas.ValueChanged += (_, _) => Pintar();
            fecha.ValueChanged += (_, _) => Pintar();

            var agregar = Accion("AGREGAR", () =>
            {
                if (guardado)
                    return;

                ResolverCodigo();

                if (bolsas.Value <= 0 || txtCodigo.Text.Trim() == "" || presentacion.SelectedIndex < 0)
                {
                    throw new Exception(
                        "Seleccione una presentación válida y escriba la cantidad de bolsas.");
                }

                if (!CalcularPeso(out decimal pesoEmpacado, out int bolsasPorPresentacion))
                    throw new Exception("Las onzas seleccionadas no corresponden al peso registrado para este producto.");

                var detalle = new DetalleEmpaque
                {
                    Presentacion = FormattableString.Invariant($"{txtCodigo.Text} - {txtNombre.Text} ({OnzasSeleccionadas():0.#} oz)"),
                    LibrasPorBolsa = pesoEmpacado,
                    OnzasPorBolsa = OnzasSeleccionadas(),
                    BolsasPorPresentacion = bolsasPorPresentacion,
                    TipoCafe = TipoCafe(),
                    Bolsas = (int)bolsas.Value
                };

                var candidatas = filas.Select(x => new DetalleEmpaque
                {
                    Presentacion = x.Presentacion,
                    LibrasPorBolsa = x.LibrasPorBolsa,
                    OnzasPorBolsa = x.OnzasPorBolsa,
                    BolsasPorPresentacion = x.BolsasPorPresentacion,
                    TipoCafe = x.TipoCafe,
                    Bolsas = x.Bolsas
                }).ToList();
                var existente = candidatas.FirstOrDefault(x => x.Presentacion == detalle.Presentacion
                    && x.OnzasPorBolsa == detalle.OnzasPorBolsa && x.TipoCafe == detalle.TipoCafe);
                if (existente != null) existente.Bolsas += detalle.Bolsas;
                else candidatas.Add(detalle);

                repo.PlanificarEmpaque(
                    Id(),
                    candidatas,
                    TipoCafe());

                filas.Clear();
                filas.AddRange(candidatas);
                prod.Enabled = false;
                tipoCafe.Enabled = false;
                bolsas.Value = 0;

                LimpiarProducto();
                Pintar();
            });

            var quitar = Accion("QUITAR", () =>
            {
                int indice = FilaPendiente.Indice(Tabla, "No", filas.Count, guardado);

                filas.RemoveAt(indice);
                prod.Enabled = filas.Count == 0;
                tipoCafe.Enabled = filas.Count == 0;

                Pintar();
            });

            var guardar = Accion("GUARDAR", () =>
            {
                if (guardado)
                    return;

                if (bolsas.Value > 0 || txtCodigo.TextLength > 0)
                    throw new Exception("Hay una presentación pendiente. Pulsa AGREGAR para incluirla antes de guardar el empaque.");

                var empaque = repo.RegistrarEmpaque(
                    fecha.Value,
                    Id(),
                    filas,
                    nota.Text,
                    TipoCafe(),
                    TiempoEmpaque.DesdeTexto(tiempoEmpacado.Text));

                numero.Text = Repositorio.Numero(empaque.Numero);
                guardado = true;

                prod.Enabled = false;
                tipoCafe.Enabled = false;
                fecha.Enabled = false;
                presentacion.Enabled = false;
                bolsas.Enabled = false;
                nota.Enabled = false;
                tiempoEmpacado.Enabled = false;
                txtCodigo.Enabled = false;

                Refrescar();

                Estilo.Mostrar($"Empaque {numero.Text} guardado. Se descontaron {FormatoLibras(empaque.Libras)} del café tostado {TipoCafe()}.");
            });

            Accion("NUEVO / LIMPIAR", () =>
            {
                if (!CambiosPendientes.Confirmar(this, "limpiar el formulario"))
                    return;

                actualizando = true;
                guardado = false;
                filas.Clear();

                prod.Enabled = true;
                tipoCafe.Enabled = true;
                fecha.Enabled = true;
                presentacion.Enabled = true;
                bolsas.Enabled = true;
                nota.Enabled = true;
                tiempoEmpacado.Enabled = true;
                txtCodigo.Enabled = true;

                LimpiarProducto();

                bolsas.Value = 0;
                nota.Clear();
                tiempoEmpacado.Clear();
                fecha.Value = DateTime.Today;
                prod.SelectedIndex = -1;

                actualizando = false;
                Refrescar();
            });

            Refrescar = () =>
            {
                if (!guardado)
                    numero.Text = Repositorio.Numero(repo.ProximoEmpaque);

                agregar.Enabled = !guardado;
                quitar.Enabled = !guardado;
                guardar.Enabled = !guardado;

                Opciones();
                Pintar();
            };

            CambiosPendientes.Registrar(
                this,
                () => !guardado &&
                (
                    filas.Count > 0 ||
                    bolsas.Value != 0 ||
                    nota.TextLength > 0 ||
                    tiempoEmpacado.TextLength > 0 ||
                    fecha.Value.Date != DateTime.Today ||
                    txtCodigo.TextLength > 0
                ));

            Opciones();
            Pintar();

            eliminar.Enabled = repo.EsAdministrador;

            eliminar.Click += (_, _) => Estilo.Intentar(() =>
            {
                EliminacionRegistros.Mostrar(
                    this,
                    repo,
                    "Registros guardados — Empaque",
                    "el empaque",
                    () => repo.Datos.Empaques
                        .OrderByDescending(x => x.Numero)
                        .Select(x => new
                        {
                            x.Numero,
                            Fecha = x.Fecha.ToShortDateString(),
                            Producciones = string.Join(
                                ", ",
                                Repositorio.ConsumosDe(x)
                                    .Select(c => Repositorio.Numero(c.Produccion))),
                            x.Bolsas,
                            Libras = x.Libras,
                            x.Autor
                        })
                        .ToList(),
                    id =>
                    {
                        int documento = Convert.ToInt32(id);
                        repo.EliminarEmpaque(documento);

                        if (guardado && numero.Text == Repositorio.Numero(documento))
                        {
                            Descendientes(this)
                                .OfType<Button>()
                                .Single(b => b.Text == "NUEVO / LIMPIAR")
                                .PerformClick();
                        }
                    });

                Refrescar();
            });
        }

        private void presentacion_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
        }
    }
}
