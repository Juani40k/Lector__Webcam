using AForge.Imaging.Filters;
using AForge.Video;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lector_webcam
{
    public class Lector
    {

        public FilterInfoCollection dispositivos;  // Lista de cámaras disponibles
        public VideoCaptureDevice camara;          // Cámara activa
        public PictureBox salidaVideo;             // Donde mostrar el video (opcional)
        public Image ultimaCaptura;                // Donde guardar la imagen capturada

        public Lector(PictureBox vistaPrevia)
        {
            salidaVideo = vistaPrevia;
        }

        public void Prender(int indiceCamara)
        {
            dispositivos = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (dispositivos.Count == 0)
            {
                MessageBox.Show("No se detectaron cámaras.");
                return;
            }

            if (indiceCamara < 0 || indiceCamara >= dispositivos.Count)
            {
                MessageBox.Show("Índice de cámara inválido.");
                return;
            }

            camara = new VideoCaptureDevice(dispositivos[indiceCamara].MonikerString);
            camara.NewFrame += new NewFrameEventHandler(CapturarFrame);
            camara.Start();
        }

        public void CapturarFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            salidaVideo.Image = frame;
        }

        public void Apagar()
        {
            if (camara != null && camara.IsRunning)
            {
                camara.SignalToStop();
                camara = null;
            }
        }

        public Image Capturar()
        {
            if (salidaVideo.Image != null)
            {
                ultimaCaptura = (Image)salidaVideo.Image.Clone();
                return ultimaCaptura;
            }

            MessageBox.Show("No hay imagen para capturar.");
            return null;
        }
    }
}

