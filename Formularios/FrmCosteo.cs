using System.Drawing;
using System.Windows.Forms;

namespace Tostaduria;

internal sealed class FrmCosteo : Form
{
    private readonly Repositorio repo;
    private readonly ComboBox lote = Lista(), tipo = Lista(), modalidad = Lista(), estado = Lista(), presentacion = Lista();
    private readonly CheckedListBox producciones = new() { CheckOnClick = true, Height = 86, Dock = DockStyle.Fill };
    private readonly DateTimePicker fecha = new() { Format = DateTimePickerFormat.Short };
    private readonly NumericUpDown oro = Numero(), tostado = Numero(), pergamino = Numero(), empaque = Numero();
    private readonly TextBox etapa = new(), precio = Lectura(), rendimiento = Lectura(), merma = Lectura();
    private readonly CheckBox tieneEmpaque = new() { Text = "Costo de empaque capturado" };
    private readonly DataGridView tabla = Estilo.Tabla();
    private readonly TextBox seleccion = Lectura(), librasQuintal = Lectura();
    private readonly ToolTip ayudaSeleccion = new();
    private readonly DateTimePicker fechaPrecio = new() { Format=DateTimePickerFormat.Short };
    private readonly Label[] valoresResumen = Enumerable.Range(0,5).Select(_=>new Label { AutoSize=true, Anchor=AnchorStyles.Right }).ToArray();
    private readonly Label[] nombresResumen = new Label[5];
    private readonly Label costoBolsa = new() { AutoSize=true, Font=new Font("Segoe UI",13,FontStyle.Bold), ForeColor=Estilo.Oscuro, Anchor=AnchorStyles.Left };
    private readonly Label aviso = new() { AutoSize = true, ForeColor = Color.DarkRed };
    private readonly List<DetalleCosteo> detalles = new();
    private bool cargando;
    private CosteoGuardado? calculado;
    private string? ultimoGuardado;
    private bool precioEditado;
    private bool librasEditadas;
    private bool fechaPrecioEditada;

    private static ComboBox Lista() => new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private static TextBox Lectura() => new() { ReadOnly = true, TabStop=false, Dock = DockStyle.Fill, BackColor=Color.FromArgb(234,227,219), BorderStyle=BorderStyle.FixedSingle };
    private static NumericUpDown Numero() => new() { DecimalPlaces = 3, Maximum = 100000000, Dock = DockStyle.Fill, ThousandsSeparator = false };
    private static bool LeerDecimal(string texto, out decimal valor) =>
        decimal.TryParse(texto, System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingWhite | System.Globalization.NumberStyles.AllowTrailingWhite,
            System.Globalization.CultureInfo.CurrentCulture,out valor) ||
        decimal.TryParse(texto, System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingWhite | System.Globalization.NumberStyles.AllowTrailingWhite,
            System.Globalization.CultureInfo.InvariantCulture,out valor);
    private static FlowLayoutPanel Botones() => new() { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
    private static GroupBox Grupo(string nombre, Control contenido)
    {
        var g = new GroupBox { Text = nombre, Dock = DockStyle.Fill, Padding = new Padding(8), ForeColor=Estilo.Oscuro };
        g.Controls.Add(contenido);
        return g;
    }
    private static TableLayoutPanel Cuadricula(int columnas)
    {
        var t = new TableLayoutPanel { ColumnCount = columnas, Dock = DockStyle.Fill, Padding = new Padding(4) };
        for (int i=0;i<columnas;i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/columnas));
        return t;
    }
    private static void Campo(TableLayoutPanel t, int col, int fila, string nombre, Control control)
    {
        t.Controls.Add(new Label { Text = nombre, AutoSize = true, Anchor = AnchorStyles.Left },col,fila);
        control.Dock = DockStyle.Fill;
        t.Controls.Add(control,col,fila+1);
    }
    internal FrmCosteo(Repositorio repo)
    {
        this.repo=repo;
        Text="Costeo"; BackColor=Estilo.Fondo; Font=new Font("Segoe UI",10); Padding=new Padding(12);
        var scroll=new Panel { Dock=DockStyle.Fill, AutoScroll=true };
        var raiz=new TableLayoutPanel { Dock=DockStyle.Top, ColumnCount=1, Height=720, Padding=new Padding(0) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{165,105,245,110,95}) raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        Controls.Add(scroll); scroll.Controls.Add(raiz);
        modalidad.Items.AddRange(new object[] { "Manual", "Real" });
        estado.Items.AddRange(new object[] { "Oro", "Pergamino" });
        presentacion.Items.AddRange(new object[] { 8, 12, 14, 16, 32, 80, 160 });
        presentacion.FormattingEnabled=true;
        presentacion.Format+=(_,e)=> { if(e.ListItem is int oz) e.Value=$"Bolsa de {oz} oz"; };
        empaque.DecimalPlaces=2;
        tipo.Items.AddRange(repo.Datos.Producciones.Select(p=>p.Tipo).Distinct().OrderBy(x=>x).Cast<object>().ToArray());
        lote.Items.AddRange(repo.Datos.Producciones.Select(p=>p.Lote).Distinct().OrderBy(x=>x).Cast<object>().ToArray());
        foreach(var n in new[]{oro,tostado}) { n.ReadOnly=true; n.BackColor=Color.FromArgb(234,227,219); n.BorderStyle=BorderStyle.FixedSingle; }
        var prod=Cuadricula(4);
        foreach(int h in new[]{25,33,25,33}) prod.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        Campo(prod,0,0,"Lote",lote); Campo(prod,1,0,"Tipo de café",tipo);
        Campo(prod,2,0,"Producción",seleccion); Campo(prod,3,0,"Modalidad",modalidad);
        Campo(prod,0,2,"Café oro consumido (lb)",oro); Campo(prod,1,2,"Café tostado obtenido (lb)",tostado);
        Campo(prod,2,2,"Rendimiento",rendimiento); Campo(prod,3,2,"Merma de tostado",merma);
        seleccion.Cursor=Cursors.Hand;
        seleccion.Click+=(_,_)=>ElegirProducciones();
        raiz.Controls.Add(Grupo("Datos de la producción",prod),0,0);
        var pr=Cuadricula(4);
        pr.RowStyles.Add(new RowStyle(SizeType.Absolute,27)); pr.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
        Campo(pr,0,0,"Precio por quintal (L)",precio);
        Campo(pr,1,0,"Libras por quintal",librasQuintal);
        Campo(pr,2,0,"Estado del café",estado);
        Campo(pr,3,0,"Fecha del precio",fechaPrecio);
        precio.ReadOnly=false; precio.TabStop=true; precio.BackColor=Color.White;
        librasQuintal.ReadOnly=false; librasQuintal.TabStop=true; librasQuintal.BackColor=Color.White;
        librasQuintal.TextChanged+=(_,_)=> { if(!cargando && librasQuintal.Focused) librasEditadas=true; };
        librasQuintal.KeyDown+=(_,e)=> {
            if(e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; RegistrarPrecio(Vigente()!=null); }
        };
        fechaPrecio.ValueChanged+=(_,_)=> { if(!cargando) fechaPrecioEditada=true; };
        precio.TextChanged+=(_,_)=> { if(!cargando && precio.Focused) precioEditado=true; };
        precio.KeyDown+=(_,e)=> { if(e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; RegistrarPrecio(Vigente()!=null); } };
        raiz.Controls.Add(Grupo("Precio de referencia del café",pr),0,1);
        var medio=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2 };
        medio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,60)); medio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));
        tabla.Dock=DockStyle.Fill; tabla.Columns.Add("Concepto","Concepto"); tabla.Columns.Add("Tipo","Tipo"); tabla.Columns.Add("Monto","Monto (L)");
        tabla.Columns["Monto"]!.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
        tabla.Columns["Concepto"]!.FillWeight=48; tabla.Columns["Tipo"]!.FillWeight=24; tabla.Columns["Monto"]!.FillWeight=28;
        tabla.DefaultCellStyle.ForeColor=Color.FromArgb(45,35,29);
        tabla.AlternatingRowsDefaultCellStyle.ForeColor=Color.FromArgb(45,35,29);
        tabla.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        tabla.ColumnHeadersDefaultCellStyle.BackColor=Estilo.Cafe;
        tabla.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor=Estilo.Cafe;
        tabla.ColumnHeadersDefaultCellStyle.SelectionForeColor=Color.White;
        tabla.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",10,FontStyle.Bold);
        tabla.ColumnHeadersHeight=36;
        tabla.RowTemplate.Height=32;
        tabla.DefaultCellStyle.SelectionBackColor=Color.FromArgb(213,177,145);
        tabla.DefaultCellStyle.SelectionForeColor=Color.FromArgb(45,35,29);
        tabla.Columns["Concepto"]!.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        tabla.Columns["Tipo"]!.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        var det=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=2 };
        det.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        det.RowStyles.Add(new RowStyle(SizeType.Absolute,45));
        det.Controls.Add(tabla,0,0);
        var detalleBotones=Botones();
        detalleBotones.Controls.Add(Estilo.Boton("Agregar",(_,_)=>EditarDetalle(false)));
        detalleBotones.Controls.Add(Estilo.Boton("Editar",(_,_)=>EditarDetalle(true)));
        detalleBotones.Controls.Add(Estilo.Boton("Quitar",(_,_)=>Quitar()));
        det.Controls.Add(detalleBotones,0,1);
        medio.Controls.Add(Grupo("Detalle de costos",det),0,0);
        var sum=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, Padding=new Padding(5) };
        sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,47)); sum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,53));
        string[] nombres={"Directos","Indirectos","Costo total","Onzas obtenidas","Costo por onza"};
        for(int i=0;i<5;i++) {
            var etiqueta=new Label { Text=nombres[i],AutoSize=true,Anchor=AnchorStyles.Left };
            nombresResumen[i]=etiqueta;
            if(i==2) { etiqueta.Font=new Font(Font,FontStyle.Bold); valoresResumen[i].Font=new Font(Font,FontStyle.Bold); }
            sum.Controls.Add(etiqueta,0,i); sum.Controls.Add(valoresResumen[i],1,i);
        }
        medio.Controls.Add(Grupo("Resumen del café tostado",sum),1,0); raiz.Controls.Add(medio,0,2);
        var bolsa=Cuadricula(3);
        bolsa.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); bolsa.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        Campo(bolsa,0,0,"Presentación (oz)",presentacion);
        Campo(bolsa,1,0,"Empaque por bolsa (L)",empaque);
        Campo(bolsa,2,0,"Costo por bolsa",costoBolsa);
        raiz.Controls.Add(Grupo("Costo por presentación",bolsa),0,3);
        var acciones=Botones();
        acciones.Controls.Add(Estilo.Boton("Nuevo",(_,_)=>Nuevo()));
        acciones.Controls.Add(Estilo.Boton("Fecha / producción",(_,_)=>ElegirProducciones()));
        acciones.Controls.Add(Estilo.Boton("Registrar precio",(_,_)=>RegistrarPrecio()));
        acciones.Controls.Add(Estilo.Boton("Editar precio",(_,_)=>RegistrarPrecio(true)));
        acciones.Controls.Add(Estilo.Boton("Calcular",(_,_)=>Actualizar(true)));
        acciones.Controls.Add(Estilo.Boton("Vista previa",(_,_)=>VistaPrevia()));
        acciones.Controls.Add(Estilo.Boton("Guardar costeo",(_,_)=>Guardar()));
        acciones.Controls.Add(Estilo.Boton("Ver historial",(_,_)=>Historial()));
        raiz.Controls.Add(acciones,0,4);
        var menu=new ContextMenuStrip();
        menu.Items.Add("Seleccionar producción / fecha",null,(_,_)=>ElegirProducciones());
        menu.Items.Add("Registrar precio",null,(_,_)=>RegistrarPrecio());
        menu.Items.Add("Editar precio",null,(_,_)=>RegistrarPrecio(true));
        menu.Items.Add("Calcular",null,(_,_)=>Actualizar(true));
        menu.Items.Add("Nuevo",null,(_,_)=>Nuevo());
        menu.Items.Add("Vista previa",null,(_,_)=>VistaPrevia());
        menu.Items.Add("Guardar costeo",null,(_,_)=>Guardar());
        menu.Items.Add("Ver historial",null,(_,_)=>Historial());
        ContextMenuStrip=menu;
        foreach(Control control in new Control[]{lote,tipo,seleccion,modalidad,precio,estado})
            control.ContextMenuStrip=menu;
        var detalleMenu=new ContextMenuStrip();
        detalleMenu.Items.Add("Agregar concepto",null,(_,_)=>EditarDetalle(false));
        detalleMenu.Items.Add("Editar concepto",null,(_,_)=>EditarDetalle(true));
        detalleMenu.Items.Add("Quitar concepto",null,(_,_)=>Quitar());
        detalleMenu.Items.Add(new ToolStripSeparator());
        detalleMenu.Items.Add("Guardar costeo",null,(_,_)=>Guardar());
        detalleMenu.Items.Add("Ver historial",null,(_,_)=>Historial());
        tabla.ContextMenuStrip=detalleMenu;
        tabla.CellDoubleClick+=(_,e)=> { if(e.RowIndex>0) EditarDetalle(true); };
        // Las acciones también están disponibles con el teclado.
        KeyPreview=true;
        KeyDown+=(_,e)=> {
            if(e.Control && e.KeyCode==Keys.S) { e.SuppressKeyPress=true; Guardar(); }
            else if(e.Control && e.KeyCode==Keys.H) { e.SuppressKeyPress=true; Historial(); }
        };
        empaque.Enter+=(_,_)=>tieneEmpaque.Checked=true;
        lote.SelectedIndexChanged+=(_,_)=>Filtrar();
        tipo.SelectedIndexChanged+=(_,_)=>Filtrar();
        modalidad.SelectedIndexChanged+=(_,_)=>Actualizar(false);
        estado.SelectedIndexChanged+=(_,_)=>Actualizar(false);
        fecha.ValueChanged+=(_,_)=>Actualizar(false);
        producciones.ItemCheck+=(_,_)=> { if (IsHandleCreated) BeginInvoke(new Action(()=>Actualizar(false))); };
        foreach(var n in new[]{oro,tostado,pergamino,empaque}) n.ValueChanged+=(_,_)=>Actualizar(false);
        etapa.TextChanged+=(_,_)=>Actualizar(false);
        presentacion.SelectedIndexChanged+=(_,_)=>Actualizar(false);
        tieneEmpaque.CheckedChanged+=(_,_)=>Actualizar(false);
        cargando=true;
        if(lote.Items.Count>0) lote.SelectedIndex=0;
        if(tipo.Items.Count>0) tipo.SelectedIndex=0;
        modalidad.SelectedIndex=1; estado.SelectedIndex=0; presentacion.SelectedIndex=1;
        CargarConceptosHabituales();
        cargando=false; Filtrar();
    }
    private void CargarConceptosHabituales()
    {
        detalles.Clear();
        var habituales=new (string Concepto,string Tipo)[] {
            ("Gas LPG","Directo"),("Energía eléctrica","Directo"),
            ("Administración","Indirecto"),("Gasto comercial","Indirecto")
        };
        static string Normalizar(string texto) => string.Concat(
            texto.Normalize(System.Text.NormalizationForm.FormD)
                .Where(c=>System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.NonSpacingMark))
                .Trim().ToUpperInvariant();
        var anteriores=repo.Datos.Costeos.OrderByDescending(c=>c.Fecha).ThenByDescending(c=>c.Id)
            .SelectMany(c=>c.Detalles).ToList();
        foreach(var habitual in habituales) {
            var previo=anteriores.FirstOrDefault(d=>Normalizar(d.Concepto)==Normalizar(habitual.Concepto));
            detalles.Add(new DetalleCosteo {
                Concepto=habitual.Concepto,Tipo=previo?.Tipo??habitual.Tipo,
                Monto=previo?.Monto??0,Origen="Manual"
            });
        }
    }
    private void ElegirProducciones()
    {
        using var d=new Form { Text="Seleccionar producción", ClientSize=new Size(550,390), StartPosition=FormStartPosition.CenterParent, Font=Font };
        var panel=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, Padding=new Padding(12) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute,36));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute,36));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute,36));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
        var sim=modalidad.Text=="Manual";
        var info=new Label { Text=sim?"Indique la fecha del costeo y el peso de pergamino si aplica.":"Marque las producciones del lote seleccionado.", AutoSize=true };
        panel.Controls.Add(info,0,0);
        producciones.Parent?.Controls.Remove(producciones);
        panel.Controls.Add(producciones,0,1);
        producciones.Visible=!sim;
        var campos=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2 };
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55)); campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45));
        campos.Controls.Add(new Label { Text="Fecha del costeo", AutoSize=true },0,0);
        campos.Controls.Add(fecha,1,0);
        panel.Controls.Add(campos,0,2);
        var extras=new FlowLayoutPanel { Dock=DockStyle.Fill };
        if(estado.Text=="Pergamino") {
            extras.Controls.Add(new Label { Text="Pergamino (lb)",AutoSize=true }); extras.Controls.Add(pergamino);
        }
        panel.Controls.Add(extras,0,3);
        var ok=new Button { Text="Aceptar", DialogResult=DialogResult.OK, Dock=DockStyle.Right };
        panel.Controls.Add(ok,0,4); d.Controls.Add(panel); d.AcceptButton=ok;
        void SeleccionarFecha() {
            if(sim) return;
            cargando=true;
            try {
                for(int i=0;i<producciones.Items.Count;i++)
                    if(producciones.Items[i] is Opcion o)
                        producciones.SetItemChecked(i,repo.Datos.Producciones.Any(p=>p.Numero==o.Numero && p.Fecha.Date==fecha.Value.Date));
            } finally { cargando=false; }
        }
        EventHandler alCambiarFecha=(_,_)=>SeleccionarFecha();
        fecha.ValueChanged+=alCambiarFecha;
        SeleccionarFecha();
        try { d.ShowDialog(this); }
        finally { fecha.ValueChanged-=alCambiarFecha; }
        panel.Controls.Remove(producciones);
        campos.Controls.Remove(fecha); extras.Controls.Remove(etapa); extras.Controls.Remove(pergamino);
        Actualizar(false);
    }
    private void Filtrar()
    {
        if(cargando) return;

        cargando=true;
        producciones.Items.Clear();
        foreach(var p in repo.Datos.Producciones.Where(p=>p.Lote==lote.Text && p.Tipo==tipo.Text).OrderBy(p=>p.Numero))
        {
            int i=producciones.Items.Add(new Opcion(p.Numero,$"N.º {p.Numero:D4} · {p.Fecha:dd/MM/yyyy} · {p.Oro:N3} / {p.Tostado:N3} lb"));
            if(p.Fecha.Date==fecha.Value.Date) producciones.SetItemChecked(i,true);
        }
        cargando=false; Actualizar(false);
    }
    private sealed record Opcion(int Numero,string Nombre) { public override string ToString()=>Nombre; }
    private PrecioCosteo? Vigente() => repo.Datos.PreciosCosteo.Where(p=>p.EstadoCafe==estado.Text && p.Fecha.Date<=fecha.Value.Date)
        .OrderByDescending(p=>p.Fecha).FirstOrDefault();
    private void Actualizar(bool mostrar)
    {
        if(cargando) return;
        calculado=null;
        bool sim=modalidad.Text=="Manual";
        producciones.Enabled=!sim; oro.ReadOnly=!sim; tostado.ReadOnly=!sim;
        foreach(var peso in new[]{oro,tostado}) {
            peso.BackColor=sim?Color.White:Color.FromArgb(234,227,219);
            peso.TabStop=sim;
        }
        etapa.Enabled=sim; pergamino.Enabled=estado.Text=="Pergamino";
        var elegidas=producciones.CheckedItems.Cast<Opcion>().Select(o=>repo.Datos.Producciones.First(p=>p.Numero==o.Numero)).ToList();
        if(!sim)
        {
            cargando=true; oro.Value=Math.Min(oro.Maximum,elegidas.Sum(p=>p.Oro)); tostado.Value=Math.Min(tostado.Maximum,elegidas.Sum(p=>p.Tostado)); cargando=false;
        }
        var p=Vigente();
        seleccion.Text=sim?"Datos ingresados a mano":elegidas.Count==0?"Seleccionar fecha / producción":
            $"{string.Join(", ",elegidas.Select(x=>x.Fecha.Date).Distinct().OrderBy(x=>x).Select(x=>x.ToString("dd/MM/yyyy")))} · {elegidas.Count} producción(es)";
        var numeros=string.Join(", ",elegidas.Select(x=>$"N.º {x.Numero:D4}"));
        ayudaSeleccion.SetToolTip(seleccion,numeros.Length>0?numeros:"Seleccione fecha / producción");
        if(!librasEditadas) {
            cargando=true;
            librasQuintal.Text=p==null?"":p.LibrasQuintal.ToString("0.000");
            cargando=false;
        }
        if(!fechaPrecioEditada) {
            cargando=true;
            fechaPrecio.Value=p?.Fecha??fecha.Value.Date;
            cargando=false;
        }
        if(!precioEditado) {
            cargando=true;
            precio.Text=p==null?"":p.PrecioQuintal.ToString("0.00");
            cargando=false;
        }
        rendimiento.Text=oro.Value>0?$"{tostado.Value/ oro.Value*100:N2} %":"Pendiente";
        merma.Text=oro.Value>0?$"{oro.Value-tostado.Value:N3} lb / {(oro.Value-tostado.Value)/oro.Value*100:N2} %":"Pendiente";
        tabla.Rows.Clear();
        if(oro.Value>0 || tostado.Value>0 || detalles.Count>0)
        {
            tabla.Rows.Add("Café","Directo","Pendiente");
            foreach(var d in detalles) tabla.Rows.Add(d.Concepto,d.Tipo,$"L {d.Monto:N2}");
        }
        foreach(var v in valoresResumen) v.Text="Pendiente";
        costoBolsa.Text="Pendiente";
        try
        {
            if(precioEditado || librasEditadas || fechaPrecioEditada) throw new ArgumentException("Pulse Editar precio o Registrar precio para guardar los cambios escritos.");
            if(p==null) throw new ArgumentException("Registre un precio vigente para el estado seleccionado.");
            if(!sim && elegidas.Count==0) throw new ArgumentException("Seleccione al menos una producción.");
            var c=new CosteoGuardado { Fecha=fecha.Value.Date,Lote=lote.Text,TipoCafe=tipo.Text,Modalidad=modalidad.Text,
                Oro=oro.Value,Tostado=tostado.Value,Pergamino=estado.Text=="Pergamino"?pergamino.Value:null,Etapa=sim?"Oro a tostado (lb)":"",
                Precio=p,Producciones=elegidas.Where(x=>!sim).Select(x=>new ProduccionCosteo { Numero=x.Numero,Oro=x.Oro,Tostado=x.Tostado }).ToList(),
                Detalles=detalles.Select(d=>new DetalleCosteo { Concepto=d.Concepto,Tipo=d.Tipo,Monto=d.Monto,Origen=d.Origen,Referencia=d.Referencia }).ToList(),
                OnzasBolsa=tieneEmpaque.Checked && presentacion.SelectedItem is int oz ? oz : null,
                EmpaqueBolsa=tieneEmpaque.Checked?empaque.Value:null };
            calculado=CalculoCosteo.Calcular(c);
            tabla.Rows[0].Cells[2].Value=$"L {c.Detalles[0].Monto:N2}";
            valoresResumen[0].Text=$"L {c.Directos:N2}"; nombresResumen[0].Text=$"Directos {c.PorcentajeDirectos:N2} %";
            valoresResumen[1].Text=$"L {c.Indirectos:N2}"; nombresResumen[1].Text=$"Indirectos {c.PorcentajeIndirectos:N2} %";
            valoresResumen[2].Text=$"L {c.Total:N2}";
            valoresResumen[3].Text=$"{c.Onzas:N2} oz";
            valoresResumen[4].Text=$"L {c.CostoOnza:N4}";
            costoBolsa.Text=c.CostoBolsa.HasValue?$"L {c.CostoBolsa:N2}":"Pendiente";
            aviso.Text="";
        }
        catch(ArgumentException ex) { aviso.Text=ex.Message; if(mostrar) MessageBox.Show(this,ex.Message,"Costeo"); }
        tabla.ClearSelection();
        tabla.CurrentCell=null;
    }
    private void Nuevo()
    {
        if(MessageBox.Show(this,"¿Desea iniciar otro costeo? Se limpiarán los pesos y conceptos de la pantalla actual.",
            "Nuevo costeo",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
        cargando=true;
        try {
            modalidad.SelectedItem="Real";
            for(int i=0;i<producciones.Items.Count;i++) producciones.SetItemChecked(i,false);
            oro.Value=0; tostado.Value=0; pergamino.Value=0; empaque.Value=0;
            tieneEmpaque.Checked=false;
            CargarConceptosHabituales();
            presentacion.SelectedIndex=1;
            fecha.Value=DateTime.Today;
            precioEditado=false; librasEditadas=false; fechaPrecioEditada=false;
            ultimoGuardado=null;
        }
        finally { cargando=false; }
        Actualizar(false);
    }

    private void VistaPrevia()
    {
        Actualizar(true);
        if(calculado==null) return;
        MostrarFicha(calculado,this,"Vista previa del costeo");
    }

    private void MostrarFicha(CosteoGuardado c, IWin32Window propietario, string titulo)
    {
        using var ventana=new Form {
            Text=titulo, ClientSize=new Size(850,650),
            MinimumSize=new Size(680,500), StartPosition=FormStartPosition.CenterParent,
            BackColor=Estilo.Fondo, Font=new Font("Segoe UI",10)
        };
        var raiz=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, Padding=new Padding(16) };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,76));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,155));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute,125));
        ventana.MinimumSize=new Size(760,590);
        ventana.Controls.Add(raiz);
        var cabecera=new Panel { Dock=DockStyle.Fill,BackColor=Estilo.Cafe,Padding=new Padding(14) };
        cabecera.Controls.Add(new Label { Text="COSTEO DE CAFÉ",Font=new Font("Segoe UI",17,FontStyle.Bold),
            ForeColor=Color.White,AutoSize=true,Location=new Point(14,6) });
        cabecera.Controls.Add(new Label { Text=$"Fecha: {c.Fecha:dd/MM/yyyy}     ·     Lote: {c.Lote}     ·     {c.TipoCafe}",
            ForeColor=Color.White,AutoSize=true,Location=new Point(16,37) });
        raiz.Controls.Add(cabecera,0,0);

        var datos=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=4,Padding=new Padding(8) };
        datos.RowCount=4;
        for(int i=0;i<4;i++) datos.RowStyles.Add(new RowStyle(SizeType.Percent,25));
        for(int i=0;i<4;i++) datos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        void Dato(int col,int fila,string titulo,string valor) {
            datos.Controls.Add(new Label { Text=titulo,ForeColor=Estilo.Oscuro,AutoSize=true },col,fila);
            datos.Controls.Add(new Label { Text=valor,Font=new Font("Segoe UI",11,FontStyle.Bold),AutoSize=true },col,fila+1);
        }
        Dato(0,0,"Café oro",$"{c.Oro:N3} lb");
        Dato(1,0,"Café tostado",$"{c.Tostado:N3} lb");
        Dato(2,0,"Rendimiento",$"{c.Rendimiento:N2} %");
        Dato(3,0,"Merma",$"{c.MermaPorcentaje:N2} %");
        Dato(0,2,"Precio por quintal",$"L {c.Precio.PrecioQuintal:N2}");
        Dato(1,2,"Libras por quintal",$"{c.Precio.LibrasQuintal:N3} lb");
        Dato(2,2,"Estado del café",c.Precio.EstadoCafe);
        Dato(3,2,"Fecha del precio",c.Precio.Fecha.ToString("dd/MM/yyyy"));
        raiz.Controls.Add(Grupo("Datos de la producción",datos),0,1);

        var grid=Estilo.Tabla();
        grid.Columns.Add("Concepto","Concepto"); grid.Columns.Add("Tipo","Tipo"); grid.Columns.Add("Monto","Monto (L)");
        grid.Columns[0].FillWeight=48; grid.Columns[1].FillWeight=22; grid.Columns[2].FillWeight=30;
        grid.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.DefaultCellStyle.ForeColor=Color.FromArgb(45,35,29);
        grid.AlternatingRowsDefaultCellStyle.ForeColor=Color.FromArgb(45,35,29);
        grid.Columns[0].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        grid.Columns[1].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft;
        grid.Columns[2].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
        foreach(var d in c.Detalles) grid.Rows.Add(d.Concepto,d.Tipo,$"L {d.Monto:N2}");
        grid.ClearSelection(); grid.CurrentCell=null;
        raiz.Controls.Add(Grupo("Detalle de costos",grid),0,2);

        var resumenPanel=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=4,Padding=new Padding(8) };
        for(int i=0;i<4;i++) resumenPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        void Total(int col,string titulo,string valor,bool destacar=false) {
            var panel=new Panel { Dock=DockStyle.Fill,Padding=new Padding(6) };
            panel.Controls.Add(new Label { Text=titulo,AutoSize=true,ForeColor=Estilo.Oscuro,Location=new Point(6,5) });
            panel.Controls.Add(new Label { Text=valor,AutoSize=true,Location=new Point(6,29),
                Font=new Font("Segoe UI",destacar?14:11,FontStyle.Bold),ForeColor=Estilo.Oscuro });
            resumenPanel.Controls.Add(panel,col,0);
        }
        Total(0,"Directos",$"L {c.Directos:N2}");
        Total(1,"Indirectos",$"L {c.Indirectos:N2}");
        Total(2,"Costo total",$"L {c.Total:N2}",true);
        Total(3,"Costo por onza",$"L {c.CostoOnza:N4}");
        raiz.Controls.Add(Grupo("Resumen del café tostado",resumenPanel),0,3);

        var pie=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(10) };
        pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65)); pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));
        pie.Controls.Add(new Label { AutoSize=true,Anchor=AnchorStyles.Left,
            Text=c.OnzasBolsa.HasValue ? $"Bolsa de {c.OnzasBolsa:N0} oz · Empaque L {c.EmpaqueBolsa:N2}\nOnzas obtenidas: {c.Onzas:N2}" : $"Onzas obtenidas: {c.Onzas:N2}" },0,0);
        pie.Controls.Add(new Label { AutoSize=true,Anchor=AnchorStyles.Left,ForeColor=Estilo.Oscuro,
            Font=new Font("Segoe UI",14,FontStyle.Bold),
            Text=c.CostoBolsa.HasValue?$"Costo / bolsa  L {c.CostoBolsa:N2}":"Costo / bolsa pendiente" },1,0);
        var botones=new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.RightToLeft, WrapContents=false };
        botones.Controls.Add(Estilo.Boton("Cerrar",(_,_)=>ventana.Close()));
        botones.Controls.Add(Estilo.Boton("Imprimir",(_,_)=>ImprimirCosteo.Mostrar(ventana,c)));
        pie.SetColumnSpan(botones,2); pie.Controls.Add(botones,0,1);
        raiz.Controls.Add(pie,0,4);
        ventana.ShowDialog(propietario);
    }

    private void Guardar()
    {
        Actualizar(true);
        if(calculado==null) return;
        if(string.IsNullOrWhiteSpace(lote.Text) || string.IsNullOrWhiteSpace(tipo.Text)) { MessageBox.Show(this,"Indique lote y tipo de café."); return; }
        string firma=System.Text.Json.JsonSerializer.Serialize(new { calculado.Fecha, calculado.Lote, calculado.TipoCafe,
            calculado.Modalidad, calculado.Oro, calculado.Tostado, calculado.Pergamino, calculado.Etapa,
            calculado.Precio, calculado.Producciones, calculado.Detalles, calculado.OnzasBolsa, calculado.EmpaqueBolsa });
        if(firma==ultimoGuardado) { MessageBox.Show(this,"Este costeo ya fue guardado."); return; }
        try { repo.GuardarCosteo(calculado); ultimoGuardado=firma; MessageBox.Show(this,"Costeo guardado."); calculado=null; }
        catch(Exception ex) { MessageBox.Show(this,ex.Message,"No se pudo guardar"); }
    }
    private void RegistrarPrecio(bool editar=false)
    {
        var vigente=Vigente();
        if(editar && vigente==null) {
            MessageBox.Show(this,"No hay un precio vigente para editar.");
            return;
        }
        if(!LeerDecimal(precio.Text,out var valor) || valor<=0 ||
           !LeerDecimal(librasQuintal.Text,out var lb) || lb<=0) {
            MessageBox.Show(this,"Ingrese un precio y las libras por quintal, ambos mayores que cero.");
            return;
        }
        var dato=new PrecioCosteo {
            Id=editar? vigente!.Id:Guid.NewGuid(), Fecha=fechaPrecio.Value.Date,
            EstadoCafe=estado.Text, PrecioQuintal=valor, LibrasQuintal=lb,
            Origen=editar?vigente!.Origen:"Manual"
        };
        try {
            if(editar) repo.EditarPrecioCosteo(dato); else repo.GuardarPrecioCosteo(dato);
            precioEditado=false; librasEditadas=false; fechaPrecioEditada=false;
            Actualizar(false);
            MessageBox.Show(this,"Precio guardado.");
        }
        catch(Exception ex) { MessageBox.Show(this,ex.Message,"No se pudo guardar el precio"); }
    }
    private void EditarDetalle(bool editar)
    {
        int i=tabla.CurrentRow?.Index??-1;
        if(editar && (i<1 || i>detalles.Count)) { MessageBox.Show(this,"Seleccione una partida manual."); return; }
        var actual=editar?detalles[i-1]:new DetalleCosteo();
        using var d=new Form { Text="Partida de costo",ClientSize=new Size(510,205),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog };
        var n=new TextBox { Text=actual.Concepto }; var e=Lista(); e.Items.AddRange(new object[]{"Directo","Indirecto"}); e.SelectedItem=actual.Tipo;
        var m=Numero(); m.Value=actual.Monto;
        var origen=Lista();
        var fuentes=new List<Fuente> { new("Manual",null,"Sin referencia",0) };
        fuentes.AddRange(repo.Datos.Gastos.Select(g=>new Fuente("Gasto",g.Numero,g.Descripcion,g.Monto)));
        fuentes.AddRange(repo.Datos.Pagos.Select(p=>new Fuente("Pago",p.Numero,p.Trabajador,p.Total)));
        origen.Items.AddRange(fuentes.Cast<object>().ToArray());
        origen.SelectedItem=fuentes.FirstOrDefault(f=>f.Tipo==actual.Origen && f.Numero==actual.Referencia) ?? fuentes[0];
        origen.SelectedIndexChanged+=(_,_)=> {
            if(origen.SelectedItem is Fuente f && f.Numero.HasValue && string.IsNullOrWhiteSpace(n.Text))
            { n.Text=f.Nombre; m.Value=Math.Min(m.Maximum,f.Monto); }
        };
        var t=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(10) };
        void F(string s,Control c) { t.Controls.Add(new Label { Text=s,AutoSize=true }); c.Dock=DockStyle.Fill; t.Controls.Add(c); }
        F("Concepto",n); F("Tipo",e); F("Referencia opcional",origen); F("Monto aplicado (L)",m);
        var ok=new Button { Text="Aceptar" };
        ok.Click+=(_,_)=> {
            try
            {
                CalculoCosteo.ValidarConcepto(n.Text.Trim());
                if (e.SelectedIndex < 0) throw new ArgumentException("Seleccione el tipo de costo.");
                d.DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(d, ex.Message);
            }
        };
        t.Controls.Add(ok); d.Controls.Add(t);
        if(d.ShowDialog(this)!=DialogResult.OK) return;
        var fuente=origen.SelectedItem as Fuente;
        var nuevo=new DetalleCosteo { Concepto=n.Text.Trim(),Tipo=e.Text,Monto=m.Value,
            Origen=fuente?.Tipo??"Manual",Referencia=fuente?.Numero };
        if(editar) detalles[i-1]=nuevo; else detalles.Add(nuevo);
        Actualizar(false);
    }
    private sealed record Fuente(string Tipo,int? Numero,string Nombre,decimal Monto)
    {
        public override string ToString()=>Numero.HasValue?$"{Tipo} #{Numero} · {Nombre}":Nombre;
    }
    private void Quitar()
    {
        int i=tabla.CurrentRow?.Index??-1;
        if(i>=1 && i<=detalles.Count) { detalles.RemoveAt(i-1); Actualizar(false); }
    }
    private void Historial()
    {
        using var d=new Form { Text="Historial de costeos",Size=new Size(850,500),StartPosition=FormStartPosition.CenterParent };
        var grid=Estilo.Tabla(); grid.Dock=DockStyle.Fill;
        grid.Columns.Add("Fecha","Fecha"); grid.Columns.Add("Lote","Lote"); grid.Columns.Add("Tipo","Tipo"); grid.Columns.Add("Modo","Modalidad"); grid.Columns.Add("Total","Total (L)");
        foreach(var x in repo.Datos.Costeos.OrderByDescending(x=>x.Fecha))
        { int i=grid.Rows.Add(x.Fecha.ToString("dd/MM/yyyy"),x.Lote,x.TipoCafe,x.Modalidad,x.Total.ToString("N2")); grid.Rows[i].Tag=x; }
        grid.CellDoubleClick+=(_,e)=>{
            if(e.RowIndex<0 || grid.Rows[e.RowIndex].Tag is not CosteoGuardado x) return;
            MostrarFicha(x,d,"Costeo guardado");
        };
        d.Controls.Add(grid); d.ShowDialog(this);
    }
}
