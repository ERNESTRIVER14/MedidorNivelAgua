using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace nivel_de_agua
{

    public partial class Form1 : Form
    {
        SerialPort puerto;
        public Form1()
        {
            InitializeComponent();
            comboPuertos.DataSource = SerialPort.GetPortNames();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (puerto == null || !puerto.IsOpen)
                {
                    puerto = new SerialPort(comboPuertos.SelectedItem.ToString(), 9600);
                    puerto.DataReceived += Puerto_DataReceived;
                    puerto.Open();
                    MessageBox.Show("Conectado al Arduino en " + puerto.PortName);
                }
                else
                {
                    MessageBox.Show("El puerto ya está abierto");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }


        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = puerto.ReadLine(); // Lee lo que manda Arduino
                int porcentaje = int.Parse(data.Trim());

                // Actualizar interfaz en el hilo principal
                this.Invoke(new MethodInvoker(delegate
                {
                    if (porcentaje >= 0 && porcentaje <= 100)
                    {
                        progressBarNivel.Value = porcentaje;
                        lblPorcentaje.Text = porcentaje.ToString() + " %";
                    }
                }));
            }
            catch { /* Ignora errores de lectura */ }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
