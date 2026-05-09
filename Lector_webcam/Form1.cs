using AForge.Imaging.Filters;
using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Lector_webcam
{
    public partial class Form1 : Form
    {
        Lector lector;
        ListaEnlazada lista = new ListaEnlazada();

        FilterInfoCollection filterInfoCollection; // Lista de dispositivos disponibles
        VideoCaptureDevice videoCaptureDevice; //dispositivo seleccionado de video

        public Form1()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form1_Load);
            lector = new Lector(pbCamLector);
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            //seteo del valor minimo del timepicker a HOY para el vencimiento
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            btnCaptura.Enabled = false;
            btnApagar.Enabled = false;
            btnConsultar.Enabled = false;
            btnElimFinal.Enabled = false;
            btnElimPrincipio.Enabled = false;
            btnAgPrincipio.Enabled = false;
            btnAgFinal.Enabled = false;

            try
            {
                comboCamaras.Items.Clear();
                filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (filterInfoCollection == null || filterInfoCollection.Count == 0)
                {
                    MessageBox.Show("No se detectaron cámaras.");
                    btnEncender.Enabled = false;
                    return;
                }
                foreach (FilterInfo device in filterInfoCollection)
                    comboCamaras.Items.Add(device.Name);
                comboCamaras.SelectedIndex = 0;
                btnEncender.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cámaras: " + ex.Message);
                btnEncender.Enabled = false;
            }
        }


        public bool Verificacion()
        {
            //procedimiento que verifica que todos los campos esten completos

            //seteamos el valor minimo del timepicker a HOY para el vencimiento
            //dateTimePicker1.MinDate = DateTime.Today;

            if (dateTimePicker1.Value <= DateTime.Today)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser anterior a la fecha actual.");
                return true;
            }

            if (txtCodActual.Text == "")
            {
                MessageBox.Show("No se ha escaneado ningún código.");
                return true;
            }
            if (txtNombre.Text == "" || txtGondola.Text == "" || txtStock.Text == "" || txtCodActual.Text == "")
            {
                MessageBox.Show("Complete todos los datos.");
                return true;
            }
            if (pbProducto.Image == null)
            {
                MessageBox.Show("No se ha capturado la imagen del producto.");
                return true;
            }
            return false;
        }
        public void ActualizarGrilla()
        {
            Nodo Actual_Producto = lista.Inicio;

            dgvProductos.Rows.Clear();

            while (Actual_Producto != null)
            {
                dgvProductos.Rows.Add(Actual_Producto.NOMBRE, Actual_Producto.VENCIMIENTO.ToShortDateString(), Actual_Producto.GONDOLA, Actual_Producto.STOCK, Actual_Producto.CODIGO, Actual_Producto.PRECIOUNIT);
                Actual_Producto = Actual_Producto.SIGUIENTE;
            }

        }
        private void FinalFrame_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pbCamLector.Image = (Bitmap)eventArgs.Frame.Clone();
        }
        private void VideoCaptureDevice_NewFrame(object sender, AForge.Video.NewFrameEventArgs eventArgs)
        {
            try
            {
                using (Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone())
                {
                    // Mostrar preview 
                    Bitmap preview = (Bitmap)bitmap.Clone();
                    pbCamLector.Invoke(new MethodInvoker(() =>
                    {
                        // liberar anterior si aplica
                        if (pbCamLector.Image != null)
                            pbCamLector.Image.Dispose();
                        pbCamLector.Image = preview;
                    }));

                    // Decodificar código de barras
                    BarcodeReader reader = new BarcodeReader { AutoRotate = true/*, TryInverted = true */};
                    var result = reader.Decode(bitmap);
                    if (result != null)
                    {
                        string text = result.Text;
                        txtCodActual.Invoke(new MethodInvoker(() => txtCodActual.Text = text));
                    }
                }
            }
            catch (Exception ex)
            {
               
                // opcional: ignorar errores transitorios en frames
            }
        }
        private void btnEncender_Click(object sender, EventArgs e)
        {
            try
            {
                if (filterInfoCollection == null || comboCamaras.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccioná una cámara válida.");
                    return;
                }

                if (videoCaptureDevice != null && videoCaptureDevice.IsRunning)
                {
                    videoCaptureDevice.SignalToStop();
                    videoCaptureDevice = null;
                }

                videoCaptureDevice = new VideoCaptureDevice(filterInfoCollection[comboCamaras.SelectedIndex].MonikerString);
                videoCaptureDevice.NewFrame += VideoCaptureDevice_NewFrame;
                videoCaptureDevice.Start();
                btnEncender.Enabled = false;
                btnCaptura.Enabled = true;
                btnApagar.Enabled = true;
                btnConsultar.Enabled = true;
                btnAgPrincipio.Enabled = true;
                btnAgFinal.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar la cámara: " + ex.Message);
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pbCamLector.Image != null)
            {
                // zxing read qr code from image c#
                BarcodeReader Reader = new BarcodeReader();
                Result result = Reader.Decode((Bitmap)pbCamLector.Image);

                if (result != null)
                    pbCamLector.Text = result.ToString();
                timer1.Stop();
            }
        }
        private void btnApagar_Click(object sender, EventArgs e)
        {
            videoCaptureDevice.Stop();
            pbCamLector.Image = null;
        }
        private void btnCaptura_Click(object sender, EventArgs e)
        {
            if (pbCamLector.Image != null)
            {
                pbProducto.Image?.Dispose(); // liberar anterior
                pbProducto.Image = (Bitmap)pbCamLector.Image.Clone(); // copiar el frame actual
            }

        }
        private void btnAgPrincipio_Click(object sender, EventArgs e)
        {
            if (Verificacion()) return;

            Nodo nuevo = new Nodo(
                txtNombre.Text,
                dateTimePicker1.Value,
                int.Parse(txtGondola.Text),
                int.Parse(txtStock.Text),
                txtCodActual.Text, float.Parse(txtPrecioUnit.Text));
             /*   (Bitmap)pbProducto.Image.Clone()*/

            lista.AgregarPrincipio(nuevo);
            btnElimFinal.Enabled = true;
            btnElimPrincipio.Enabled = true;
            ActualizarGrilla();
        }
        private void btnAgFinal_Click(object sender, EventArgs e)
        {
            if (Verificacion()) return;

            Nodo nuevo = new Nodo(
                txtNombre.Text,
                dateTimePicker1.Value,
                int.Parse(txtGondola.Text),
                int.Parse(txtStock.Text),
                txtCodActual.Text, float.Parse(txtPrecioUnit.Text));
             /*   (Bitmap)pbProducto.Image.Clone()*/

            lista.AgregarFinal(nuevo);
            btnElimFinal.Enabled = true;
            btnElimPrincipio.Enabled = true;
            ActualizarGrilla();
        }
        private void btnElimPrincipio_Click(object sender, EventArgs e)
        {
            lista.EliminarPrincipio();
            ActualizarGrilla();
        }
        private void btnElimFinal_Click(object sender, EventArgs e)
        {
            lista.EliminarFinal();
            ActualizarGrilla();
        }
        private void btnExportar_Click(object sender, EventArgs e)
        {

            if (lista.Inicio == null)
            {
                MessageBox.Show("No hay productos para exportar.");
                return;
            }
            if (dgvProductos.Rows.Count == 0)
            {

                MessageBox.Show("No hay productos para exportar.");
                return;

            }

            //string path = "PRODUCTOS_CARGADOS.csv";

            try
            {
                FileStream FS = new FileStream("PRODUCTOS_CARGADOS.csv", FileMode.Create, FileAccess.ReadWrite);
                StreamWriter SW = new StreamWriter(FS);
                StreamReader SR = new StreamReader(FS); // lee lo anterior


                string encabezado = "NOMBRE;VTO.;GONDOLA;STOCK;CODIGO";
                string productos_cargados = SR.ReadToEnd();

                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    string nombre = row.Cells[0].Value?.ToString() ?? "";
                    string vto = row.Cells[1].Value?.ToString() ?? "";
                    string gondola = row.Cells[2].Value?.ToString() ?? "";
                    string stock = row.Cells[3].Value?.ToString() ?? "";
                    string codigo = row.Cells[4].Value?.ToString() ?? "";
                    string preciounit = row.Cells[5].Value?.ToString() ?? "";

                    string linea_producto = nombre + ";" + vto + ";" + gondola + ";" + stock + ";" + codigo + ";" + preciounit;
                    productos_cargados += linea_producto + Environment.NewLine;
                }

                //string linea = txtNombre.Text + ";" + dateTimePicker1.Value.ToString("dd/MM/yyyy") + ";" + txtGondola.Text + ";" + txtStock.Text + ";" + txtCodActual.Text;

                SW.WriteLine(encabezado);
                SW.Write(productos_cargados); // reescribe lo anterior
                //SW.Write(linea_producto);

                SW.Close();
                FS.Close();

                MessageBox.Show("Datos exportados correctamente a PRODUCTOS_CARGADOS.csv", "Éxito", MessageBoxButtons.OK);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
                throw;
            }
        }
        private void btnImportar_Click(object sender, EventArgs e)
        {
            String path = nombreArchivoTxt.Text;

            if (!File.Exists(@path))
            {
                MessageBox.Show("El archivo no existe.", "Error", MessageBoxButtons.OK);
                return;
            }

            try
            {
                FileStream FS = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamReader SR = new StreamReader(FS);

                richTextBox1.Text = SR.ReadToEnd();

                SR.Close();
                FS.Close();

                string linea = string.Empty;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnConsultar_Click_1(object sender, EventArgs e)
        {

            string codigoBuscado = txtCodConsulta.Text;
            bool encontrado = false;

            if (txtCodConsulta.Text == "")
            {
                MessageBox.Show("No se ha escaneado ningún código.");
                return;
            }

            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (fila.Cells[4].Value != null && fila.Cells[4].Value.ToString() == codigoBuscado)
                {
                    fila.Selected = true;
                    MessageBox.Show("Producto encontrado:\n" +
                                    "Nombre: " + fila.Cells[0].Value.ToString() + "\n" +
                                    "Vencimiento: " + fila.Cells[1].Value.ToString() + "\n" +
                                    "Góndola: " + fila.Cells[2].Value.ToString() + "\n" +
                                    "Stock: " + fila.Cells[3].Value.ToString() + "\n" +
                                    "Código: " + fila.Cells[4].Value.ToString() + "\n" +
                                    "Precio: " + fila.Cells[5].Value.ToString() , "Consulta Exitosa", MessageBoxButtons.OK);
                    encontrado = true;
                    return;
                }
                else
                {
                    encontrado = false;
                }
            }
            if (encontrado == false)
            {
                MessageBox.Show("Código no encontrado.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
