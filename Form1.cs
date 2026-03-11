using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CasoDesarrollado6_6133261Jefferson
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //Validar campos
            if (!ValidarCampos())
                return;

            try
            {
                //Objeto de la clase PromedioProgramacion
                PromedioProgramacion objP = new PromedioProgramacion();

                //Enviando los valores a la clase
                objP.estudiante = txtEstudiante.Text;
                objP.evaluacion1 = int.Parse(txtEva1.Text);
                objP.evaluacion2 = int.Parse(txtEva2.Text);
                objP.evaluacion3 = int.Parse(txtEva3.Text);
                objP.actitudinal = int.Parse(txtActitudinal.Text);

                //Validar que las notas estén entre 0 y 20
                if (!ValidarRangoNotas(objP))
                    return;

                //Calculando el promedio
                double promedio = objP.calculaPromedio();
                string condicion = objP.determinaCondicion();

                //Imprimir en la lista
                ListViewItem fila = new ListViewItem(objP.estudiante);
                fila.SubItems.Add(objP.evaluacion1.ToString());
                fila.SubItems.Add(objP.evaluacion2.ToString());
                fila.SubItems.Add(objP.evaluacion3.ToString());
                fila.SubItems.Add(objP.actitudinal.ToString());
                fila.SubItems.Add(objP.calculaPromedio().ToString("0.00"));
                fila.SubItems.Add(objP.determinaCondicion());
                lvEvaluaciones.Items.Add(fila);

                //Limpiar campos
                LimpiarCampos();

                //Imprimir las estadisticas
                estadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Ingrese el nombre del estudiante", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEva1.Text) ||
                string.IsNullOrWhiteSpace(txtEva2.Text) ||
                string.IsNullOrWhiteSpace(txtEva3.Text) ||
                string.IsNullOrWhiteSpace(txtActitudinal.Text))
            {
                MessageBox.Show("Complete todas las notas", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidarRangoNotas(PromedioProgramacion objP)
        {
            if (objP.evaluacion1 < 0 || objP.evaluacion1 > 20)
            {
                MessageBox.Show("La evaluación 1 debe estar entre 0 y 20", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEva1.Focus();
                return false;
            }

            if (objP.evaluacion2 < 0 || objP.evaluacion2 > 20)
            {
                MessageBox.Show("La evaluación 2 debe estar entre 0 y 20", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEva2.Focus();
                return false;
            }

            if (objP.evaluacion3 < 0 || objP.evaluacion3 > 20)
            {
                MessageBox.Show("La evaluación 3 debe estar entre 0 y 20", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEva3.Focus();
                return false;
            }

            if (objP.actitudinal < 0 || objP.actitudinal > 20)
            {
                MessageBox.Show("La nota actitudinal debe estar entre 0 y 20", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtActitudinal.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtEstudiante.Clear();
            txtEva1.Clear();
            txtEva2.Clear();
            txtEva3.Clear();
            txtActitudinal.Clear();
            txtEstudiante.Focus();
        }

        //Metodo que determina la suma de todos los promedios
        double sumaPromedios()
        {
            double suma = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                suma += double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
            }
            return suma;
        }

        //Metodo que determina cual es el promedio mas alto
        double promedioMasAlto()
        {
            double mayor = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) > mayor)
                {
                    mayor = double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
                }
            }
            return mayor;
        }

        //Metodo que determina cual es el promedio mas bajo
        double promedioMasBajo()
        {
            double menor = double.MaxValue;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) < menor)
                {
                    menor = double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
                }
            }
            return menor;
        }

        //Metodo que determina el total de aprobados
        int totalAprobados()
        {
            int cAprobados = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) >= 12.5)
                {
                    cAprobados++;
                }
            }
            return cAprobados;
        }

        //Metodo que determina el total de desaprobados
        int totalDesaprobados()
        {
            int cDesaprobados = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) < 12.5)
                {
                    cDesaprobados++;
                }
            }
            return cDesaprobados;
        }

        void estadisticas()
        {
            lstEstadisticas.Items.Clear();
            lstEstadisticas.Items.Add("ESTADÍSTICAS GENERALES");
            lstEstadisticas.Items.Add("------------------------");
            lstEstadisticas.Items.Add("Suma de promedios: " + sumaPromedios().ToString("0.00"));
            lstEstadisticas.Items.Add("Promedio más alto: " + promedioMasAlto().ToString("0.00"));
            lstEstadisticas.Items.Add("Promedio más bajo: " + promedioMasBajo().ToString("0.00"));
            lstEstadisticas.Items.Add("Total de aprobados: " + totalAprobados());
            lstEstadisticas.Items.Add("Total de desaprobados: " + totalDesaprobados());
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmProgramacion_Load(object sender, EventArgs e)
        {
            //Configurar ListView
            lvEvaluaciones.View = View.Details;
            lvEvaluaciones.FullRowSelect = true;
            lvEvaluaciones.GridLines = true;
        }
    }
}

