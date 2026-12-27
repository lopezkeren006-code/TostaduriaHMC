using System.Drawing;
using System.Drawing.Printing;

namespace Tostaduria;

internal sealed class ReporteInventarioSecciones(List<(string Titulo,string[] Columnas,List<string[]> Filas)> secciones)
{
    internal void Mostrar(IWin32Window propietario)
    {
        int seccion=0, fila=-1;
        var vista=new VistaPreviaReporte("Inventario de café",new Margins(40,40,40,40),
            ()=>{ seccion=0; fila=-1; }, (g,limites)=>Dibujar(g,limites,ref seccion,ref fila));
        vista.Mostrar(propietario,$"Inventario-{DateTime.Today:yyyyMMdd}.pdf");
    }
    private bool Dibujar(Graphics g, Rectangle limites, ref int seccion, ref int fila)
    {
        using var titulo=new Font("Arial",14,FontStyle.Bold);
        using var negrita=new Font("Arial",9,FontStyle.Bold);
        using var normal=new Font("Arial",9);
        using var cafe=new SolidBrush(Estilo.Cafe);
        using var centro=new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center, Trimming=StringTrimming.EllipsisCharacter };
        float y=limites.Top;
        g.DrawString("INVENTARIO DE CAFÉ  ·  "+DateTime.Today.ToString("dd/MM/yyyy"),titulo,Brushes.Black,limites.Left,y); y+=35;
        while(seccion<secciones.Count)
        {
            var s=secciones[seccion];
            if(y+65>limites.Bottom) return true;
            g.DrawString(s.Titulo,negrita,Brushes.Black,limites.Left,y); y+=20;
            float ancho=(float)limites.Width/s.Columnas.Length;
            for(int j=0;j<s.Columnas.Length;j++)
            {
                var r=new RectangleF(limites.Left+j*ancho,y,ancho,26);
                g.FillRectangle(cafe,r); g.DrawRectangle(Pens.Gray,r.X,r.Y,r.Width,r.Height);
                g.DrawString(s.Columnas[j],negrita,Brushes.White,r,centro);
            }
            y+=26;
            if(fila<0) fila=0;
            while(fila<s.Filas.Count && y+24<=limites.Bottom)
            {
                var valores=s.Filas[fila];
                for(int j=0;j<s.Columnas.Length;j++)
                {
                    var r=new RectangleF(limites.Left+j*ancho,y,ancho,24);
                    g.DrawRectangle(Pens.Gray,r.X,r.Y,r.Width,r.Height);
                    g.DrawString(j<valores.Length?valores[j]:"",normal,Brushes.Black,r,centro);
                }
                y+=24; fila++;
            }
            if(fila<s.Filas.Count) return true;
            seccion++; fila=-1; y+=18;
        }
        return false;
    }
}
