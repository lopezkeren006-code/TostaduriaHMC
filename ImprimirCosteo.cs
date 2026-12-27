using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Tostaduria;

internal static class ImprimirCosteo
{
    internal static void Mostrar(IWin32Window propietario, CosteoGuardado c)
    {
        using var documento=new PrintDocument { DocumentName="Costeo de café" };
        using var normal=new Font("Segoe UI",10);
        using var bold=new Font("Segoe UI",10,FontStyle.Bold);
        using var titulo=new Font("Segoe UI",18,FontStyle.Bold);
        using var cafe=new SolidBrush(Color.FromArgb(105,55,28));
        using var claro=new SolidBrush(Color.FromArgb(242,235,228));
        using var borde=new Pen(Color.FromArgb(194,180,168));
        int fila=0;
        documento.BeginPrint+=(_,_)=>fila=0;
        documento.PrintPage+=(_,e)=>{
            var g=e.Graphics;
            if(g==null) return;
            var a=e.MarginBounds;
            var estado=g.Save();
            g.TranslateTransform(a.Left,a.Top);
            float escala=a.Width/760f;
            g.ScaleTransform(escala,escala);
            float limite=a.Height/escala;
            float y=0;
            void Texto(string t,Font f,Brush b,float x,float top,float ancho,float alto,bool derecha=false) {
                using var formato=new StringFormat { Trimming=StringTrimming.EllipsisCharacter,
                    Alignment=derecha?StringAlignment.Far:StringAlignment.Near, LineAlignment=StringAlignment.Center };
                g.DrawString(t,f,b,new RectangleF(x,top,ancho,alto),formato);
            }
            void Caja(string t,float x,float top,float ancho,float alto) {
                g.DrawRectangle(borde,x,top,ancho,alto);
                Texto(t,bold,Brushes.Black,x+8,top+3,ancho-16,22);
            }
            g.FillRectangle(cafe,0,y,760,60);
            Texto("COSTEO DE CAFÉ",titulo,Brushes.White,12,y+3,730,30);
            Texto($"Fecha: {c.Fecha:dd/MM/yyyy}     ·     Lote: {c.Lote}     ·     {c.TipoCafe}",normal,Brushes.White,12,y+33,730,22);
            y+=72;
            if(fila==0) {
                Caja("Datos de la producción",0,y,760,132);
                string[] etiquetas={"Café oro","Café tostado","Rendimiento","Merma","Precio por quintal","Libras por quintal","Estado del café","Fecha del precio"};
                string[] valores={$"{c.Oro:N3} lb",$"{c.Tostado:N3} lb",$"{c.Rendimiento:N2} %",$"{c.MermaPorcentaje:N2} %",$"L {c.Precio.PrecioQuintal:N2}",$"{c.Precio.LibrasQuintal:N3} lb",c.Precio.EstadoCafe,c.Precio.Fecha.ToString("dd/MM/yyyy")};
                for(int i=0;i<8;i++) {
                    float x=10+(i%4)*187, top=y+28+(i/4)*49;
                    Texto(etiquetas[i],normal,Brushes.Black,x,top,180,21);
                    Texto(valores[i],bold,Brushes.Black,x,top+21,180,23);
                }
                y+=144;
            }
            Texto("Detalle de costos",bold,Brushes.Black,0,y,760,24); y+=26;
            void Cabecera() {
                g.FillRectangle(cafe,0,y,760,26);
                Texto("Concepto",bold,Brushes.White,8,y,370,26);
                Texto("Tipo",bold,Brushes.White,390,y,140,26);
                Texto("Monto (L)",bold,Brushes.White,540,y,210,26,true);
                y+=26;
            }
            Cabecera();
            while(fila<c.Detalles.Count && y+26<=limite-12) {
                var d=c.Detalles[fila];
                if(fila%2==0) g.FillRectangle(claro,0,y,760,26);
                g.DrawRectangle(borde,0,y,760,26);
                Texto(d.Concepto,bold,Brushes.Black,8,y,370,26);
                Texto(d.Tipo,normal,Brushes.Black,390,y,140,26);
                Texto($"L {d.Monto:N2}",normal,Brushes.Black,540,y,210,26,true);
                y+=26; fila++;
            }
            if(fila<c.Detalles.Count) { e.HasMorePages=true; g.Restore(estado); return; }
            y+=14;
            if(y+155>limite && fila>0) {
                fila=c.Detalles.Count+1;
                e.HasMorePages=true; g.Restore(estado); return;
            }
            if(fila<=c.Detalles.Count) {
                Caja("Resumen del café tostado",0,y,760,78);
                string[] tit={"Directos","Indirectos","Costo total","Costo por onza"};
                string[] val={$"L {c.Directos:N2}",$"L {c.Indirectos:N2}",$"L {c.Total:N2}",$"L {c.CostoOnza:N4}"};
                for(int i=0;i<4;i++) {
                    Texto(tit[i],normal,Brushes.Black,10+i*187,y+27,180,20);
                    Texto(val[i],bold,Brushes.Black,10+i*187,y+47,180,25);
                }
                y+=87;
            }
            Texto($"Onzas obtenidas: {c.Onzas:N2} oz",normal,Brushes.Black,8,y,360,23);
            Texto(c.OnzasBolsa.HasValue?$"Bolsa de {c.OnzasBolsa:N0} oz · Empaque L {c.EmpaqueBolsa:N2}":"Presentación pendiente",normal,Brushes.Black,8,y+23,380,23);
            Texto(c.CostoBolsa.HasValue?$"Costo / bolsa  L {c.CostoBolsa:N2}":"Costo / bolsa pendiente",bold,Brushes.Black,390,y,360,40,true);
            g.Restore(estado); e.HasMorePages=false;
        };
        using var dialogo=new PrintDialog { Document=documento, UseEXDialog=true };
        try { if(dialogo.ShowDialog(propietario)==DialogResult.OK) documento.Print(); }
        catch(Exception ex) { MessageBox.Show(propietario,ex.Message,"No se pudo imprimir"); }
    }
}