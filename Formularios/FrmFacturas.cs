using System.Drawing;

namespace Tostaduria;

public sealed class FrmFacturas : Form
{
    private readonly Repositorio repo;
    private readonly TextBox numero = new() { MaxLength=80 }, cliente = new() { MaxLength=150 };
    private readonly DateTimePicker fecha = Estilo.Fecha();
    private readonly ComboBox producto = new() { DropDownStyle=ComboBoxStyle.DropDownList };
    private readonly TextBox disponible = new() { ReadOnly=true };
    private readonly NumericUpDown cantidad = Estilo.Numero(0, 1000000), precio = Estilo.Numero(2,10000000);
    private readonly DataGridView tabla = Estilo.Tabla();
    private readonly Label total = new() { AutoSize=true, Font=new Font("Segoe UI",12,FontStyle.Bold) };
    private readonly Label saldo = new() { AutoSize=true, Font=new Font("Segoe UI",12,FontStyle.Bold) };
    private readonly List<LineaFacturaBolsa> lineas = new();
    private List<SaldoProductoBolsa> existencias = new();
    public FrmFacturas(Repositorio repositorio)
    {
        repo=repositorio; BackColor=Estilo.Fondo;
        var raiz = new TableLayoutPanel { Dock=DockStyle.Fill, Padding=new Padding(16), ColumnCount=1, RowCount=4 };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,225));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,54));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,58));
        var campos = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, RowCount=1 };
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        campos.Controls.Add(Grupo("Datos de la factura",("Número de factura",numero),("Fecha",fecha),("Cliente",cliente)),0,0);
        campos.Controls.Add(Grupo("Producto a entregar",("Producto",producto),("Bolsas disponibles",disponible),("Cantidad a entregar",cantidad),("Precio unitario (L)",precio)),1,0);
        raiz.Controls.Add(campos,0,0);
        var barra = new FlowLayoutPanel { Dock=DockStyle.Fill };
        barra.Controls.Add(Estilo.Boton("AGREGAR",(_,_)=>Estilo.Intentar(Agregar)));
        barra.Controls.Add(Estilo.Boton("QUITAR",(_,_)=>Estilo.Intentar(Quitar)));
        barra.Controls.Add(Estilo.Boton("GUARDAR FACTURA",(_,_)=>Estilo.Intentar(Guardar)));
        barra.Controls.Add(Estilo.Boton("NUEVA / LIMPIAR",(_,_)=>Estilo.Intentar(Nueva)));
        barra.Controls.Add(Estilo.Boton("VER FACTURAS",(_,_)=>Estilo.Intentar(VerFacturas)));
        raiz.Controls.Add(barra,0,1);
        foreach(string c in new[]{"Código","Producto","Presentación","Disponible antes","Entregar","Saldo restante"}) tabla.Columns.Add(c,c);
        tabla.Columns[1].FillWeight=220;
        raiz.Controls.Add(tabla,0,2);
        var pie = new FlowLayoutPanel { Dock=DockStyle.Fill, Padding=new Padding(4,10,0,0) };
        pie.Controls.Add(total); pie.Controls.Add(saldo); raiz.Controls.Add(pie,0,3);
        Controls.Add(raiz);
        CambiosPendientes.Registrar(this, () => numero.TextLength > 0 || cliente.TextLength > 0 || lineas.Count > 0 || cantidad.Value > 0 || precio.Value > 0);
        producto.SelectedIndexChanged += (_,_)=> MostrarDisponible();
        Refrescar();
    }
    private static Control Grupo(string titulo, params (string,Control)[] campos)
    {
        var grupo=new GroupBox { Text=titulo, Dock=DockStyle.Fill, Padding=new Padding(10), Margin=new Padding(4) };
        var tabla=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, RowCount=campos.Length };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,37)); tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,63));
        for(int i=0;i<campos.Length;i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent,100f/campos.Length));
            tabla.Controls.Add(new Label { Text=campos[i].Item1, Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleLeft },0,i);
            campos[i].Item2.Dock=DockStyle.Fill; tabla.Controls.Add(campos[i].Item2,1,i);
        }
        grupo.Controls.Add(tabla); return grupo;
    }
    private void Refrescar()
    {
        var anterior=producto.SelectedItem as SaldoProductoBolsa;
        existencias=Repositorio.BolsasFacturables(repo.Datos);
        producto.Items.Clear();
        foreach(var x in existencias.Where(x=>x.Disponibles>0)) producto.Items.Add(x);
        if(producto.Items.Count>0)
        {
            int i=Enumerable.Range(0,producto.Items.Count).FirstOrDefault(i=>producto.Items[i] is SaldoProductoBolsa x && anterior!=null && x.Producto==anterior.Producto && x.Onzas==anterior.Onzas);
            producto.SelectedIndex=i;
        }

        MostrarDisponible(); Pintar();
    }
    private void MostrarDisponible()
    {
        disponible.Text=producto.SelectedItem is SaldoProductoBolsa x
            ? Math.Max(0,x.Disponibles-lineas.Where(l=>l.Producto==x.Producto && l.Onzas==x.Onzas).Sum(l=>l.Cantidad)).ToString() : "0";
    }
    private static string Codigo(string producto) => producto.Contains(" - ") ? producto.Split(" - ")[0] : "";
    private static string Nombre(string producto) => producto.Contains(" - ") ? producto[(producto.IndexOf(" - ",StringComparison.Ordinal)+3)..] : producto;
    private void Agregar()
    {
        if(producto.SelectedItem is not SaldoProductoBolsa x || cantidad.Value<=0 || precio.Value<=0) throw new Exception("Seleccione un producto disponible e ingrese cantidad y precio.");
        int q=(int)cantidad.Value;
        int usado=lineas.Where(l=>l.Producto==x.Producto && l.Onzas==x.Onzas).Sum(l=>l.Cantidad);
        if(q>x.Disponibles-usado) throw new Exception("La cantidad supera las bolsas disponibles.");
        lineas.Add(new LineaFacturaBolsa { Producto=x.Producto, Onzas=x.Onzas, Cantidad=q, Precio=precio.Value });
        cantidad.Value=0; precio.Value=0; Pintar(); MostrarDisponible();
    }
    private void Quitar()
    {
        if(tabla.CurrentRow==null) return;
        lineas.RemoveAt(tabla.CurrentRow.Index); Pintar(); MostrarDisponible();
    }
    private void Pintar()
    {
        tabla.Rows.Clear();
        var usados=new Dictionary<(string,decimal),int>();
        foreach(var l in lineas)
        {
            var k=(l.Producto,l.Onzas);
            int antes=existencias.FirstOrDefault(x=>x.Producto==l.Producto && x.Onzas==l.Onzas)?.Disponibles ?? 0;
            antes-=usados.GetValueOrDefault(k);
            tabla.Rows.Add(Codigo(l.Producto),Nombre(l.Producto),l.Onzas.ToString("0.#")+" oz",antes,l.Cantidad,antes-l.Cantidad);
            usados[k]=usados.GetValueOrDefault(k)+l.Cantidad;
        }
        total.Text="Total factura: "+Estilo.Dinero(lineas.Sum(l=>l.Total))+"     ";
        saldo.Text="Bolsas a entregar: "+lineas.Sum(l=>l.Cantidad);
    }
    private void Guardar()
    {
        repo.RegistrarFacturaBolsas(numero.Text,fecha.Value,cliente.Text,lineas);
        Limpiar(); Refrescar(); Estilo.Mostrar("Factura registrada. Se descontaron las bolsas entregadas.");
    }
    private void Limpiar() { numero.Clear(); cliente.Clear(); fecha.Value=DateTime.Today; cantidad.Value=0; precio.Value=0; lineas.Clear(); }
    private void Nueva()
    {
        if(lineas.Count>0 && MessageBox.Show(this,"¿Descartar la factura sin guardar?","Nueva factura",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
        Limpiar(); repo.ActualizarDesdeServidor(); Refrescar();
    }
    private void VerFacturas()
    {
        repo.ActualizarDesdeServidor();
        using var f=new Form { Text="Facturas registradas", Size=new Size(900,520), StartPosition=FormStartPosition.CenterParent };
        var grid=Estilo.Tabla(); f.Controls.Add(grid);
        foreach(string c in new[]{"Factura","Fecha","Cliente","Producto","Bolsas","Precio (L)","Total (L)"}) grid.Columns.Add(c,c);
        foreach(var factura in repo.Datos.FacturasBolsas.OrderByDescending(x=>x.Fecha))
            foreach(var l in factura.Lineas) grid.Rows.Add(factura.Numero,factura.Fecha.ToString("dd/MM/yyyy"),factura.Cliente,l.Producto,l.Cantidad,l.Precio.ToString("N2"),l.Total.ToString("N2"));
        f.ShowDialog(this);
    }
    public void Actualizar() { repo.ActualizarDesdeServidor(); Refrescar(); }
}
