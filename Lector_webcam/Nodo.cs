using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Lector_webcam
{
    public class Nodo
    {

        public Nodo(string nombre, DateTime vencimiento, int gondola, int stock, string codigo, float preciounit/*, Image imagen*/) 
        {

            this.NOMBRE = nombre;
            this.VENCIMIENTO = vencimiento;
            this.GONDOLA = gondola;
            this.STOCK = stock;
            this.CODIGO = codigo;
            this.PRECIOUNIT= preciounit;
            //  this.IMAGEN = imagen;

            this.SIGUIENTE = null;

        }

        public string NOMBRE { get; set; }
        public DateTime VENCIMIENTO { get; set; }
        public int GONDOLA { get; set; }
        public int STOCK { get; set; }
        public string CODIGO { get; set; }
        public object PRECIOUNIT { get; set; }

        // public Image IMAGEN { get; set; }
        public Nodo SIGUIENTE { get; set; }
    }
}
