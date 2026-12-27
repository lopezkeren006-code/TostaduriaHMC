using System.Drawing;
using System.Windows.Forms;
namespace Tostaduria;
static class Estilo
{
    public static readonly Color Fondo = Color.FromArgb(245, 242, 238), Cafe = Color.FromArgb(112, 57, 25), Oscuro = Color.FromArgb(90, 43, 18);
    public static Button Boton(string texto, EventHandler evento)
    {
        var b = new Button { Text = texto, AutoSize = true, Height = 36, MinimumSize = new Size(110,36), BackColor = Cafe, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(6) };
        b.FlatAppearance.BorderSize = 0; b.Click += evento; return b;
    }
    public static TextBox Texto(bool lectura = false) => new() { ReadOnly = lectura, TabStop = !lectura };
    public static NumericUpDown Numero(int decimales = 2, decimal max = 10000000) => new() { DecimalPlaces = decimales, Maximum = max, ThousandsSeparator = true };
    public static DateTimePicker Fecha() => new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
    public static ComboBox Lista(IEnumerable<string> valores, bool editable = false)
    {
        var c = new ComboBox { DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList };
        c.Items.AddRange(valores.Cast<object>().ToArray()); if (!editable && c.Items.Count > 0) c.SelectedIndex = 0; return c;
    }
    public static DataGridView Tabla() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, EnableHeadersVisualStyles = false,
        ColumnHeadersHeight = 34, RowTemplate = { Height = 28 },
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Cafe, ForeColor = Color.White, Alignment = DataGridViewContentAlignment.MiddleCenter },
        DefaultCellStyle = new DataGridViewCellStyle { SelectionBackColor = Color.FromArgb(213,177,145), SelectionForeColor = Color.Black, Alignment = DataGridViewContentAlignment.MiddleCenter },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(246,242,237) }
    };
    public static void Intentar(Action accion) { try { accion(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Revise los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); } }
    public static void Mostrar(string texto) => MessageBox.Show(texto,"Tostaduría de Café",MessageBoxButtons.OK,MessageBoxIcon.Information);
    public static string Lb(decimal valor) => valor.ToString("N3") + " lb";
    public static string FormatoDecimal(string columna)
    {
        bool peso = columna.EndsWith("_lb", StringComparison.OrdinalIgnoreCase)
            || columna.StartsWith("Libra", StringComparison.OrdinalIgnoreCase)
            || columna is "Oro" or "Tostado" or "Empacado" or "Recibido";
        return peso ? "N3" : "N2";
    }
    public static string Dinero(decimal valor) => "L " + valor.ToString("N2");
}

