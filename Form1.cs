using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BD_Coppel_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void centro_TrabajoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.centro_TrabajoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this._mi_empresaDataSet);

        }



        private void Form1_Load(object sender, EventArgs e)
        {

            // TODO: esta línea de código carga datos en la tabla '_mi_empresaDataSet.Puesto' Puede moverla o quitarla según sea necesario.
            this.puestoTableAdapter.Fill(this._mi_empresaDataSet.Puesto);
            // TODO: esta línea de código carga datos en la tabla '_mi_empresaDataSet.Empleado' Puede moverla o quitarla según sea necesario.
            this.empleadoTableAdapter.Fill(this._mi_empresaDataSet.Empleado);
            // TODO: esta línea de código carga datos en la tabla '_mi_empresaDataSet.Directivo' Puede moverla o quitarla según sea necesario.
            this.directivoTableAdapter.Fill(this._mi_empresaDataSet.Directivo);
            // TODO: esta línea de código carga datos en la tabla '_mi_empresaDataSet.Centro_Trabajo' Puede moverla o quitarla según sea necesario.
            this.centro_TrabajoTableAdapter.Fill(this._mi_empresaDataSet.Centro_Trabajo);

            conexionbd conexion = new conexionbd();
            conexion.abrir();
            string cadena = "SELECT * FROM Empleado";
            SqlCommand comando = new SqlCommand(cadena, conexion.conectarbd);
            SqlDataAdapter adaptador = new SqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridView1.DataSource = tabla;

            conexionbd conexion1 = new conexionbd();
            conexion.abrir();
            string cadena1 = "SELECT * FROM Directivo";
            SqlCommand comando1 = new SqlCommand(cadena1, conexion.conectarbd);
            SqlDataAdapter adaptador1 = new SqlDataAdapter(comando1);
            DataTable tabla1 = new DataTable();
            adaptador1.Fill(tabla1);
            dataGridView2.DataSource = tabla1;

            conexionbd conexion2 = new conexionbd();
            conexion.abrir();
            string cadena2 = "SELECT * FROM Puesto";
            SqlCommand comando2 = new SqlCommand(cadena2, conexion.conectarbd);
            SqlDataAdapter adaptador2 = new SqlDataAdapter(comando2);
            DataTable tabla2 = new DataTable();
            adaptador2.Fill(tabla2);
            dataGridView4.DataSource = tabla2;

            conexionbd conexion3 = new conexionbd();
            conexion.abrir();
            string cadena3 = "SELECT * FROM Centro_Trabajo";
            SqlCommand comando3 = new SqlCommand(cadena3, conexion.conectarbd);
            SqlDataAdapter adaptador3 = new SqlDataAdapter(comando3);
            DataTable tabla3 = new DataTable();
            adaptador3.Fill(tabla3);
            dataGridView3.DataSource = tabla3;

        }

    }
}
