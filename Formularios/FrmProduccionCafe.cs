
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmProduccionCafe : Form
    {
        public FrmProduccionCafe()
        {
            InitializeComponent();
        }

        public FrmProduccionCafe(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            ValidacionFormulario.Inicializar(this);
            SelectorLotes.Enlazar(this, lote, repo);

            var refrescarPantalla = Refrescar;
            Refrescar = () =>
            {
                repo.ActualizarDesdeServidor();
                refrescarPantalla();
            };
        }

        private Repositorio repo = null!;
        private Action<Entrada> aplicarEntrada = _ => { };

        public void UsarEntrada(int numeroEntrada)
        {
            var entrada = repo.Datos.Entradas
                .SingleOrDefault(e => e.Numero == numeroEntrada);

            if (entrada != null)
                aplicarEntrada(entrada);
        }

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
                c.HeaderText = c.Name.Replace("_", " ")
                    .Replace("Merma porcentaje", "Merma %")
                    .Replace("Numero", "No.");

                c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;

                if (c.ValueType == typeof(decimal))
                    c.DefaultCellStyle.Format =
                        Estilo.FormatoDecimal(c.Name);

                if (c.Name == "Inicio_C")
                    c.DefaultCellStyle.Format = "N3";

                if (c.Name is "Trabajador" or "Presentacion" or "Descripcion" or "Observacion")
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
                repo.LotesDisponibles.Cast<object>().ToArray());

            c.Text = texto;
        }

        private static string Lote(ComboBox c)
        {
            return c.Text.Trim().ToUpperInvariant();
        }

        private static void Bloquear(
            IEnumerable<Control> controles, bool bloqueado)
        {
            foreach (Control c in controles)
                c.Enabled = !bloqueado;
        }

        protected override bool ProcessCmdKey(
            ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData, navegarCaptura: true))
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ConfigurarComportamiento()
        {
            Resumen.Visible = true;
            var p = this;
            var numero = this.numero;
            var fecha = this.fecha;
            var tipo = this.tipo;
            var lote = this.lote;
            var destino = this.destino;
            var nota = this.nota;
            destino.Text = "Tostaduría";

            var oro = this.oro;
            var tostado = this.tostado;
            var temp1 = this.temp1;
            var temp2 = this.temp2;
            var minutos = this.minutos;

            var tandas = new List<Tanda>();

            bool guardado = false;
            int produccionGuardada = 0;

            label6.Text = "No. Bach del día:";
            groupbox12.Text = "Datos del bach";

            int GuardadosDelDia()
            {
                return repo.Datos.Producciones
                    .Where(x => x.Fecha.Date == fecha.Value.Date)
                    .Sum(x => x.Tandas.Count);
            }

            var tiempo = new MaskedTextBox(@"00\:00")
            {
                Name = "tiempoTostado",
                Text = "0000",
                PromptChar = '0',
                ResetOnPrompt = false,
                ResetOnSpace = false,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = minutos.Margin,
                Font = minutos.Font,
                TabIndex = minutos.TabIndex,
                TextMaskFormat = MaskFormat.IncludePromptAndLiterals,
                InsertKeyMode = InsertKeyMode.Overwrite
            };

            derecha.Controls.Remove(minutos);
            minutos.Visible = false;
            derecha.Controls.Add(tiempo, 1, 2);

            label17.Text = "Tiempo (mm:ss):";

            bool TiempoValido()
            {
                try
                {
                    return TiempoIngresado() > 0;
                }
                catch (ArgumentException)
                {
                    return false;
                }
            }

            decimal TiempoIngresado()
            {
                return TiempoTostado.DesdeTexto(tiempo.Text);
            }

            bool TieneTiempo()
            {
                return tiempo.Text.Any(c => c >= '1' && c <= '9');
            }

            void CalcularMerma()
            {
                if (oro.Value <= 0)
                {
                    txtMerma.Text = "0.00 %";
                    return;
                }

                if (tostado.Value > oro.Value)
                {
                    txtMerma.Text = "Revise los pesos";
                    return;
                }

                var tanda = new Tanda
                {
                    Oro = oro.Value,
                    Tostado = tostado.Value
                };

                txtMerma.Text =
                    tanda.Porcentaje.ToString("N2") + " %";
            }

            eliminar.Enabled = repo.EsAdministrador;

            eliminar.Click += (_, _) => Estilo.Intentar(() =>
            {
                if (!repo.EsAdministrador)
                    throw new Exception(
                        "Esta operación requiere un administrador.");

                EliminacionRegistros.Mostrar(
                    this,
                    repo,
                    "Registros guardados — ProduccionCafe",
                    "la producción",
                    () => repo.Datos.Producciones
                        .OrderByDescending(x => x.Numero)
                        .Select(x => new
                        {
                            x.Numero,
                            Fecha = x.Fecha.ToShortDateString(),
                            x.Tipo,
                            x.Lote,
                            Oro_lb = x.Oro,
                            Tostado_lb = x.Tostado,
                            x.Autor
                        }).ToList(),
                    id =>
                    {
                        int documento = Convert.ToInt32(id);
                        repo.EliminarProduccion(documento);

                        if (guardado &&
                            produccionGuardada == documento)
                        {
                            Descendientes(this)
                                .OfType<Button>()
                                .Single(b =>
                                    b.Text == "NUEVO / LIMPIAR")
                                .PerformClick();
                        }
                    });

                Refrescar();
            });

            oro.ValueChanged += (_, _) => CalcularMerma();
            tostado.ValueChanged += (_, _) => CalcularMerma();

            CalcularMerma();

            Control[] controles =
            {
                fecha, tipo, lote, destino, nota,
                oro, tostado, temp1, temp2, tiempo
            };

            bool entradaInicialCargada = false;

            bool PuedeCargar()
            {
                return !guardado &&
                       tandas.Count == 0 &&
                       oro.Value == 0 &&
                       tostado.Value == 0 &&
                       temp1.Value == 0 &&
                       temp2.Value == 0 &&
                       !TieneTiempo() &&
                       string.IsNullOrWhiteSpace(nota.Text);
            }

            aplicarEntrada = entrada =>
            {
                if (!PuedeCargar())
                    return;

                tipo.SelectedItem = entrada.Tipo;
                lote.Text = entrada.Lote;
                entradaInicialCargada = true;
                Pintar();
            };

            void Pintar()
            {
                if (!guardado)
                {
                    numero.Text =
                        (GuardadosDelDia() + tandas.Count + 1)
                        .ToString();
                }

                p.Datos(
                    repo.Datos.Producciones
                    .Where(x => x.Fecha.Date == fecha.Value.Date)
                    .OrderBy(x => x.Numero)
                    .SelectMany(x => x.Tandas.Select((t, i) => new
                    {
                        Documento = Repositorio.Numero(x.Numero),
                        Fecha = x.Fecha.ToShortDateString(),
                        Tipo = x.Tipo,
                        Lote = x.Lote,
                        Observacion = x.Nota,
                        Tanda = i + 1,
                        Oro_lb = t.Oro,
                        Tostado_lb = t.Tostado,
                        Inicio_C = t.TemperaturaInicial,
                        Final_C = t.TemperaturaFinal,
                        Tiempo_min_seg =
                            TiempoTostado.Formatear(t.Minutos),
                        Merma_lb = t.Merma,
                        Merma_porcentaje =
                            Math.Round(t.Porcentaje, 2),
                        Estado = "Guardado"
                    }))
                    .Select((r, i) => new
                    {
                        Bach = i + 1,
                        r.Documento,
                        r.Fecha,
                        r.Tipo,
                        r.Lote,
                        r.Observacion,
                        r.Tanda,
                        r.Oro_lb,
                        r.Tostado_lb,
                        r.Inicio_C,
                        r.Final_C,
                        r.Tiempo_min_seg,
                        r.Merma_lb,
                        r.Merma_porcentaje,
                        r.Estado
                    })
                    .Concat(
                        tandas.Where(_ => !guardado)
                        .Select((t, i) => new
                        {
                            Bach = GuardadosDelDia() + i + 1,
                            Documento = Repositorio.Numero(
                                repo.ProximaProduccion),
                            Fecha = fecha.Value.ToShortDateString(),
                            Tipo = tipo.Text,
                            Lote = Lote(lote),
                            Observacion = nota.Text,
                            Tanda = i + 1,
                            Oro_lb = t.Oro,
                            Tostado_lb = t.Tostado,
                            Inicio_C = t.TemperaturaInicial,
                            Final_C = t.TemperaturaFinal,
                            Tiempo_min_seg =
                                TiempoTostado.Formatear(t.Minutos),
                            Merma_lb = t.Merma,
                            Merma_porcentaje =
                                Math.Round(t.Porcentaje, 2),
                            Estado = "Sin guardar"
                        }))
                    .ToList()
                );

                Tabla.Columns["Documento"].Visible = false;
                Tabla.Columns["Tanda"].Visible = false;

                var tandasDia = repo.Datos.Producciones
                    .Where(x => x.Fecha.Date == fecha.Value.Date)
                    .SelectMany(x => x.Tandas)
                    .ToList();
                if (!guardado) tandasDia.AddRange(tandas);
                long segundosTotales = decimal.ToInt64(decimal.Round(tandasDia.Sum(t => t.Minutos) * 60m, 0, MidpointRounding.AwayFromZero));
                string tiempoTotalDia = $"{segundosTotales / 3600} h {(segundosTotales % 3600) / 60:00} min {segundosTotales % 60:00} s";
                p.Resumen.Text =
                    $"Totales del día — Tandas: {tandasDia.Count}   |   " +
                    $"Oro: {Estilo.Lb(tandasDia.Sum(t => t.Oro))}   |   " +
                    $"Tostado: {Estilo.Lb(tandasDia.Sum(t => t.Tostado))}   |   " +
                    $"Merma: {Estilo.Lb(tandasDia.Sum(t => t.Merma))}   |   " +
                    $"Tiempo total: {tiempoTotalDia}";
            }

            var agregar = p.Accion("AGREGAR TANDA", () =>
            {
                if (guardado)
                    return;

                if (GuardadosDelDia() + tandas.Count >= 40)
                    throw new Exception(
                        "Ya hay 40 bach para esta fecha. Consulte los días anteriores en Historial.");

                if (!TiempoValido())
                    throw new Exception(
                        "Ingrese un tiempo válido en formato mm:ss. Ejemplo: 19:00 o 25:00.");

                if (oro.Value <= 0 ||
                    tostado.Value <= 0 ||
                    tostado.Value > oro.Value)
                    throw new Exception(
                        "Revise los pesos de la tanda.");

                if (tandas.Sum(t => t.Oro) + oro.Value >
                    repo.Oro(Lote(lote), tipo.Text))
                    throw new Exception(
                        "No hay suficiente café oro para esta tanda.");

                tandas.Add(new Tanda
                {
                    Oro = oro.Value,
                    Tostado = tostado.Value,
                    TemperaturaInicial = temp1.Value,
                    TemperaturaFinal = temp2.Value,
                    Minutos = TiempoIngresado()
                });

                fecha.Enabled = false;
                tipo.Enabled = false;
                lote.Enabled = false;

                oro.Value = 0;
                tostado.Value = 0;
                tiempo.Text = "0000";

                Pintar();

                txtMerma.Text =
                    tandas.Last().Porcentaje.ToString("N2") + " %";
            });

            var quitar = p.Accion("QUITAR TANDA", () =>
            {
                if (Tabla.SelectedRows.Count == 1 &&
                    Convert.ToString(Tabla.SelectedRows[0].Cells["Estado"].Value) == "Guardado")
                {
                    if (!repo.EsAdministrador)
                        throw new Exception("Para quitar una tanda guardada se requiere un administrador.");
                    var fila = Tabla.SelectedRows[0];
                    if (!int.TryParse(Convert.ToString(fila.Cells["Documento"].Value), out int documento) ||
                        !int.TryParse(Convert.ToString(fila.Cells["Tanda"].Value), out int tanda))
                        throw new Exception("No se pudo identificar la tanda.");
                    if (MessageBox.Show(this, $"¿Desea quitar la tanda {tanda} de la producción {documento:D3}? Se ajustarán los saldos.",
                        "Quitar tanda guardada", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;
                    repo.EliminarTandaGuardada(documento, tanda - 1);
                    if (guardado && produccionGuardada == documento)
                    {
                        tandas.Clear();
                        var restante = repo.Datos.Producciones.FirstOrDefault(x => x.Numero == documento);
                        if (restante != null) tandas.AddRange(restante.Tandas);
                    }
                    Pintar();
                    CalcularMerma();
                    return;
                }
                int indice = FilaPendiente.Indice(
                    Tabla, "Tanda", tandas.Count, guardado);

                tandas.RemoveAt(indice);

                fecha.Enabled =
                    tipo.Enabled =
                    lote.Enabled = tandas.Count == 0;

                Pintar();
                CalcularMerma();
            });

            var guardar = p.Accion("GUARDAR", () =>
            {
                if (guardado)
                    return;

                var x = repo.RegistrarProduccion(
                    fecha.Value,
                    tipo.Text,
                    Lote(lote),
                    destino.Text,
                    tandas,
                    nota.Text);

                produccionGuardada = x.Numero;

                numero.Text =
                    (GuardadosDelDia() - tandas.Count + 1)
                    .ToString();

                guardado = true;

                Bloquear(controles, true);

                p.Refrescar();

                Estilo.Mostrar(
                    "Producción guardada. El café oro se descontó y el tostado ya está disponible para empaque.");
            });

            p.Accion("NUEVO / LIMPIAR", () =>
            {
                if (!CambiosPendientes.Confirmar(
                    this, "limpiar el formulario"))
                    return;

                entradaInicialCargada = true;
                guardado = false;
                tandas.Clear();

                Bloquear(controles, false);

                lote.Text = "";
                fecha.Value = DateTime.Today;

                oro.Value = 0;
                tostado.Value = 0;
                temp1.Value = 0;
                temp2.Value = 0;

                tiempo.Text = "0000";
                destino.Text = "Tostaduría";
                nota.Clear();

                txtMerma.Text = "0.00 %";

                p.Refrescar();
            });

            tipo.SelectedIndexChanged += (_, _) => Pintar();
            lote.TextChanged += (_, _) => Pintar();

            p.Refrescar = () =>
            {
                ActualizarLotes(lote);

                if (!entradaInicialCargada && PuedeCargar())
                {
                    var ultima = repo.Datos.Entradas
                        .OrderByDescending(e => e.Numero)
                        .FirstOrDefault(e =>
                            repo.Oro(e.Lote, e.Tipo) > 0)
                        ?? repo.Datos.Entradas
                        .OrderByDescending(e => e.Numero)
                        .FirstOrDefault();

                    if (ultima != null)
                        aplicarEntrada(ultima);
                }

                agregar.Enabled = !guardado;
                quitar.Enabled = !guardado;
                guardar.Enabled = !guardado;

                Pintar();
            };

            agregar.Text = "AGREGAR BACH";
            quitar.Text = "QUITAR BACH";

            var imprimirTandas = new Button
            {
                Name = "btnImprimirTandas",
                Text = "IMPRIMIR TANDAS",
                AutoSize = true,
                Height = button1.Height,
                MinimumSize = new System.Drawing.Size(145, 36),
                Margin = button1.Margin,
                BackColor = button1.BackColor,
                ForeColor = button1.ForeColor,
                Font = button1.Font,
                FlatStyle = button1.FlatStyle,
                UseVisualStyleBackColor = false
            };
            imprimirTandas.FlatAppearance.BorderSize = button1.FlatAppearance.BorderSize;
            acciones.Controls.Add(imprimirTandas);
            imprimirTandas.Click += (_, _) => Estilo.Intentar(() =>
            {
                repo.ActualizarDesdeServidor();
                var datos = repo.Datos.Producciones
                    .Where(x => x.Fecha.Date == fecha.Value.Date)
                    .OrderBy(x => x.Numero)
                    .SelectMany(x => x.Tandas.Select(t =>
                        (Tipo: x.Tipo, Tanda: t, Nota: x.Nota)))
                    .ToList();
                if (!guardado)
                    datos.AddRange(tandas.Select(t =>
                        (Tipo: tipo.Text, Tanda: t, Nota: nota.Text)));
                new ReporteTandas(fecha.Value, datos).Mostrar(this);
            });

            fecha.ValueChanged += (_, _) => Pintar();

            CambiosPendientes.Registrar(this, () =>
                !guardado &&
                (
                    tandas.Count > 0 ||
                    oro.Value != 0 ||
                    tostado.Value != 0 ||
                    temp1.Value != 0 ||
                    temp2.Value != 0 ||
                    TieneTiempo() ||
                    nota.TextLength > 0 ||
                    fecha.Value.Date != DateTime.Today ||
                    destino.Text != "Tostaduría"
                ));
        }
    }
}
