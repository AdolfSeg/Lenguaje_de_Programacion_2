using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

        }

        private void puestoDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void empleadoDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void directivoDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void centro_TrabajoDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
