using Microsoft.VisualBasic.Logging;
using System.ComponentModel.DataAnnotations;
using System.Drawing.Drawing2D;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Isr
{
    public partial class frmIsr : Form
    {
        public frmIsr()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double Excedente = 0;
            double Isr = 0;
            double sueldoneto = 0;
            double cuota = 0;
            double porcentaje = 0;
            double Limite = 0;
            try
            {
              double sueldo = double.Parse(txtSueldo.Text);
                if (sueldo <= 746.04 && sueldo > 0.001)
                {
                    cuota = 0;
                    porcentaje = 0.0192;
                    Limite = 0.001;

                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 746.06 && sueldo <= 6332.05)
                {
                    cuota = 14.32;
                    porcentaje = 0.0640;
                    Limite = 746.06;

                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 6332.06 && sueldo <= 11128.01)
                {
                    cuota = 371.83; 
                    porcentaje = 0.1088;
                    Limite = 6332.06;

                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;

                }
                else if (sueldo > 11128.02 && sueldo <= 12935.82)
                {
                    cuota = 893.63;
                    porcentaje = 0.16;
                    Limite = 11128.02;

                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 12935.83 && sueldo <= 15487.71)
                {
                    cuota = 1318.26;
                    porcentaje = 0.1792;
                    Limite = 12935.83;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 15487.72 && sueldo <= 31236.49)
                {
                    cuota = 1972.12;
                    porcentaje = 0.2136;
                    Limite = 15487.72;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 31236.50 && sueldo <= 49233.00)
                {
                    cuota = 5850.76;
                    porcentaje = 0.2352;
                    Limite = 31236.50;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 49233.01 && sueldo <= 93993.90)
                {
                    cuota = 10837.02;
                    porcentaje = 0.3;
                    Limite = 49233.01;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 93993.91 && sueldo <= 125325.20)
                {
                    cuota = 26177.04;
                    porcentaje = 0.32;
                    Limite = 93993.91;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 125325.21 && sueldo <= 375975.61)
                {
                    cuota = 38243.68;
                    porcentaje = 0.34;
                    Limite = 125325.21;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }
                else if (sueldo > 375975.62)
                {
                    cuota = 142119.38;
                    porcentaje = 0.35;
                    Limite = 375975.62;
                    Excedente = sueldo - Limite;
                    Isr = cuota + (Excedente * porcentaje);
                    sueldoneto = sueldo - Isr;
                }

                MessageBox.Show("Isr Calculado " + Isr.ToString() + "\n" +
                "Sueldo Neto Despues del ISR " + sueldoneto.ToString() + "\n" +
                "Excedente " + Excedente.ToString(),"Calculos Del ISR", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch(Exception ex) 
            {
                MessageBox.Show("Introdusca datos validos" + ex.Message);
            }
        }

        private void txtSueldo_TextChanged(object sender, EventArgs e)
        {
        

        }
    }
}
