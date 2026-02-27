using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

// LIBRERÍAS DE VISIÓN (RA2)
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;

// LIBRERÍAS DE PDF (RA3)
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace HobbyMania_Examen
{
    public partial class Form1 : Form
    {
        // VARIABLES GLOBALES
        private Mat _imatgeActual = new Mat();
        private List<Peca> _llistaPeces = new List<Peca>();
        private string _ultimNomDetectat = "";
        private double _ultimaAreaDetectada = 0;

        public Form1() { InitializeComponent(); }

        // =========================================================================
        // BLOQUE 1: PROCESAMIENTO DE IMAGEN (RA2)
        // =========================================================================

        // 1. CARGAR IMAGEN (Línea 40: Inicio del flujo)
        private void btnCarregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _imatgeActual = CvInvoke.Imread(ofd.FileName);
                ActualizarDisplay();
            }
        }

        // 2. GRIS (Línea 50: Eliminamos canales de color para simplificar)
        private void btnGris1_Click(object sender, EventArgs e)
        {
            if (_imatgeActual.IsEmpty) return;
            CvInvoke.CvtColor(_imatgeActual, _imatgeActual, ColorConversion.Bgr2Gray);
            ActualizarDisplay();
        }

        // 3. SUAVIZADO (Línea 57: Borramos ruido con desenfoque Gaussiano)
        private void btnSuavitzat1_Click(object sender, EventArgs e)
        {
            if (_imatgeActual.IsEmpty) return;
            CvInvoke.GaussianBlur(_imatgeActual, _imatgeActual, new Size(5, 5), 0);
            ActualizarDisplay();
        }

        // 4. SEGMENTACIÓN (Línea 64: Binarización para separar piezas del fondo)
        private void btnSegmentacio1_Click(object sender, EventArgs e)
        {
            if (_imatgeActual.IsEmpty) return;
            CvInvoke.Threshold(_imatgeActual, _imatgeActual, 150, 255, ThresholdType.BinaryInv);
            ActualizarDisplay();
        }

        // 5. DETECCIÓN (Línea 71: Clasificación geométrica y marcado visual)
        private void btnContorn1_Click(object sender, EventArgs e)
        {
            if (_imatgeActual.IsEmpty) return;
            VectorOfVectorOfPoint contornos = new VectorOfVectorOfPoint();
            CvInvoke.FindContours(_imatgeActual, contornos, null, RetrType.External, ChainApproxMethod.ChainApproxSimple);

            // Mat temporal para dibujar en color sobre fondo gris/binario
            Mat imatgeVisual = new Mat();
            CvInvoke.CvtColor(_imatgeActual, imatgeVisual, ColorConversion.Gray2Bgr);

            for (int i = 0; i < contornos.Size; i++)
            {
                double perimetre = CvInvoke.ArcLength(contornos[i], true);
                VectorOfPoint aprox = new VectorOfPoint();
                CvInvoke.ApproxPolyDP(contornos[i], aprox, 0.04 * perimetre, true);

                // Clasificación por vértices (Líneas 87-90)
                if (aprox.Size == 3) _ultimNomDetectat = "Triángulo";
                else if (aprox.Size == 4) _ultimNomDetectat = "Rectángulo";
                else if (aprox.Size >= 5) _ultimNomDetectat = "Círculo";

                _ultimaAreaDetectada = CvInvoke.ContourArea(contornos[i]);

                // Dibujamos el rectángulo rojo de selección
                Rectangle rect = CvInvoke.BoundingRectangle(contornos[i]);
                CvInvoke.Rectangle(imatgeVisual, rect, new MCvScalar(0, 0, 255), 2);
            }

            // Actualizamos la interfaz (Línea 102)
            pbDisplay.Image = imatgeVisual.ToBitmap();
            lblTipus.Text = "Pieza detectada: " + _ultimNomDetectat;
        }

        // =========================================================================
        // BLOQUE 2: GESTIÓN DE DATOS Y PDF (RA3)
        // =========================================================================

        // AÑADIR (Línea 111: Creamos objeto Peca y guardamos en lista)
        private void btnAfegir1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_ultimNomDetectat)) return;
            Peca novaPeca = new Peca(_ultimNomDetectat, _ultimaAreaDetectada);
            _llistaPeces.Add(novaPeca);
            RefrescarTabla(_llistaPeces);
        }

        // BUSCADOR (Línea 119: Filtro LINQ en tiempo real)
        private void tbCerca1_TextChanged(object sender, EventArgs e)
        {

        }

        // INFORME (Línea 127: Generación de PDF con PdfSharp)
        private void btnInforme1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;

            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            // Solución XFontStyle: Usamos la ruta completa para evitar errores
            XFont fontNormal = new XFont("Arial", 12);

            int y = 60;
            gfx.DrawString("INFORME DE PIEZAS DETECTADAS", new XFont("Arial", 16), XBrushes.Black, 50, 40);

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Peca p)
                {
                    string texto = string.Format("{0} | Area: {1:F2} | Fecha: {2}", p.Tipus, p.Area, p.Data);
                    gfx.DrawString(texto, fontNormal, XBrushes.Black, 50, y);
                    y += 20;
                }
            }
            gfx.DrawString("Total: " + dataGridView1.Rows.Count, fontNormal, XBrushes.Red, 50, y + 20);

            document.Save("Resultados.pdf");
            MessageBox.Show("PDF generado con éxito.");
        }

        // AUXILIARES
        private void ActualizarDisplay()
        {
            if (_imatgeActual != null && !_imatgeActual.IsEmpty)
            {
                // Forzamos la llamada a la extensión sin depender del 'using'
                pbDisplay.Image = Emgu.CV.BitmapExtension.ToBitmap(_imatgeActual);
            }
        }

        private void RefrescarTabla(List<Peca> datos)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = datos;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    // CLASE MODELO (Línea 171: Estructura de datos RA3)
    public class Peca
    {
        public string Tipus { get; set; }
        public double Area { get; set; }
        public DateTime Data { get; set; }

        public Peca(string tipus, double area)
        {
            Tipus = tipus;
            Area = area;
            Data = DateTime.Now;
        }
    }
}