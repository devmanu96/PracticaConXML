using Microsoft.VisualBasic;
using BLL;
using System.Text.RegularExpressions;
using System.Net.Http.Headers;

namespace CapasXML
{
    public partial class Form1 : Form
    {
        BLL_Empleado bll_e;
        BLL_Cliente bll_c;
        BLL_Producto bll_p;
        public Form1()
        {
            InitializeComponent();
            bll_e = new BLL_Empleado();
            bll_c = new BLL_Cliente();
            bll_p = new BLL_Producto();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.MultiSelect = false;
            dataGridView2.MultiSelect = false;
            dataGridView3.MultiSelect = false;
            dataGridView4.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Mostrar(dataGridView1, bll_e.Consulta());
            Mostrar(dataGridView2, bll_c.Consulta());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Regex patron = new Regex(@"^[A-Z]{3}\d{3}$");
                string legajo = Interaction.InputBox("Ingresar Legajo");
                if (!patron.IsMatch(legajo)) throw new Exception("Legajo no valido");
                if (bll_e.Existe(legajo)) throw new Exception("El legajo ya existe");
                string nombre = Interaction.InputBox("Ingresar Nombre");
                string apellido = Interaction.InputBox("Ingresar Apellido");

                var nuevo = new object[] { legajo, nombre, apellido };
                bll_e.CrearEmpleado(nuevo);

                Mostrar(dataGridView1, bll_e.Consulta());

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void Mostrar(DataGridView pDGV, object pO)
        {
            pDGV.DataSource = null;
            pDGV.DataSource = pO;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    //bll_e.Eliminar(new object[] { dataGridView1.SelectedRows[0].Cells[0].Value, dataGridView1.SelectedRows[0].Cells[1].Value, dataGridView1.SelectedRows[0].Cells[2].Value });
                    bll_e.Eliminar(dataGridView1.SelectedRows[0].DataBoundItem as object[]);
                    Mostrar(dataGridView1, bll_e.Consulta());
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message); ;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Regex patron = new Regex(@"^\d{2}.\d{3}.\d{3}");
                string dni = Interaction.InputBox("Ingresar DNI Con formateo 99.999.999");
                if (!patron.IsMatch(dni)) throw new Exception($"Formato de DNI invalido {Environment.NewLine}Debe ser 99.999.999");
                string nombre = Interaction.InputBox("Ingresar Nombre");
                string apellido = Interaction.InputBox("Ingresar Apellido");

                var nuevo = new object[] { dni, nombre, apellido };
                bll_c.CrearCliente(nuevo);
                Mostrar(dataGridView2, bll_c.Consulta());
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView2.Rows.Count > 0)
                {
                    bll_c.Eliminar(new object[] { dataGridView2.SelectedRows[0].Cells[0].Value, dataGridView2.SelectedRows[0].Cells[1].Value, dataGridView2.SelectedRows[0].Cells[2].Value });

                    Mostrar(dataGridView2, bll_c.Consulta());
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message); ;
            }
        }
    }
}
