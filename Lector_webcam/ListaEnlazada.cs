using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lector_webcam
{
    public class ListaEnlazada
    {

        public Nodo Inicio;
        public Nodo Actual;
        public int Cuantos;
        public int Indice = 0;

        public Nodo BuscarUltimo(Nodo NuevoNodo) 
        {
            if (NuevoNodo.SIGUIENTE == null)
            {
                return NuevoNodo;
            }
            else
            {
                return BuscarUltimo(NuevoNodo.SIGUIENTE);
            }
        }


        public void AgregarPrincipio(Nodo NuevoNodo)
        {

            if (Inicio == null)
            {

                Inicio = NuevoNodo;
                return;
            }
            else
            {

                Nodo aux = Inicio;
                Inicio = NuevoNodo;
                Inicio.SIGUIENTE = aux;
                Cuantos++;

            }
        }

        public void AgregarFinal(Nodo NuevoNodo)
        {

            if (Inicio == null)
            {
                Inicio = NuevoNodo;
                return;
            }
            else
            {
                Nodo aux = BuscarUltimo(Inicio);
                aux.SIGUIENTE = NuevoNodo;
            }
         }

        public void AgregarEn(Nodo NuevoNodo, int posicion)
        {

            int Indice = 0;
            Actual = Inicio;

            if (Inicio == null)
            {
                Inicio = NuevoNodo;

            }
            while (Indice < posicion - 1)
            {
                Actual = Actual.SIGUIENTE;
                Indice++;
            }

            NuevoNodo.SIGUIENTE = Actual.SIGUIENTE;
            Actual.SIGUIENTE = NuevoNodo;
            Cuantos++;
        }

        public void EliminarPrincipio()
        {
            if (Inicio == null)
            {
                MessageBox.Show("Lista Vacia!");
                return;
            }
            else if (Inicio.SIGUIENTE == null)
            {
                Inicio = Inicio.SIGUIENTE;
                MessageBox.Show("Unico Producto Eliminado!");
                return;
            }
            else
            {
                Inicio = Inicio.SIGUIENTE;
                Cuantos--;
            }
        }


        public void EliminarFinal()
        {

            Nodo Actual = Inicio;

            if (Inicio == null)
            {

                MessageBox.Show("Lista Vacia!");
                return;
            }
            else if (Inicio.SIGUIENTE == null)
            {
                Inicio = Inicio.SIGUIENTE;
                MessageBox.Show("Ultimo Producto Eliminado!");
                Cuantos--;
                return;
            }
            while (Actual.SIGUIENTE.SIGUIENTE != null)
            {

                Actual = Actual.SIGUIENTE;

            }

            Actual.SIGUIENTE = null;
            Cuantos--;

        }

        public void EliminarEn(int posicion)
        {
            Actual = Inicio;

            if (Inicio == null)
            {

                MessageBox.Show("Lista Vacia!");
                return;
            }
            else if (Inicio.SIGUIENTE == null)
            {
                Inicio = Inicio.SIGUIENTE;
                MessageBox.Show("Ultimo Nodo Eliminado!");
                Cuantos--;
                return;
            }
            if (Actual == null || Actual.SIGUIENTE == null)
            {
                Console.WriteLine("Posición inválida.");
                return;
            }
            while (Indice < posicion - 1)
            {

                Actual = Actual.SIGUIENTE;
                Indice++;

            }

            Actual.SIGUIENTE = Actual.SIGUIENTE.SIGUIENTE;

        }
    }
}
