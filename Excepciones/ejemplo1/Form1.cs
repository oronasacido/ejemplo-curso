using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejemplo1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int resultado;
            //int a, b, r;
            try
            {
                resultado = calcular();
                /*a = int.Parse(textBox1.Text);
                b = int.Parse(textBox2.Text);
                r = a / b;*/
                //lblResultado.Text = "= " + r;
                lblResultado.Text = "= " + resultado;
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Error no reconocido...contactar a tu dev...");
            }
            finally
            {
                //Instrucciones
                //Operaciones sensibles ej: Cerrar una conexion a base de datos
            }
            /*catch (FormatException ex)
            {
                MessageBox.Show("Por favor cargar solo numeros...");                
            }
            catch(DivideByZeroException ex)
            {
                MessageBox.Show("No se puede dividir por cero....");
            }
            */
        }

        private int calcular()
        {
            int a, b, r;
            try
            {
                a = int.Parse(textBox1.Text);
                b = int.Parse(textBox2.Text);
                r = a / b;
                return r;
            }
            catch (Exception ex)
            {
                //guardar registro de error en archivo...
                throw ex;
            }
        }
    }
}
