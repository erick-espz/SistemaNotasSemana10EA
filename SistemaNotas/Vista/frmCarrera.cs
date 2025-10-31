using SistemaNotas.Controladores;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaNotas.Vista
{
    public partial class frmCarrera : Form
    {
       CarreraCotroller Lista = new CarreraCotroller();
        public frmCarrera()
        {
            InitializeComponent();
        }

        private void Listar()
        {
            dgvRegistros.DataSource = null;
            dgvRegistros.DataSource = Lista.GetCarreras();
            dgvRegistros.Refresh();

        }



        private void dgvRegistros_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvRegistros.Rows[e.RowIndex];
                tbNombre.Text = fila.Cells[0].Value.ToString();
                tbCodigo.Text = fila.Cells[1].Value.ToString();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Lista.Agregar(tbNombre.Text, tbCodigo.Text);
            Listar();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Lista.Eliminar(tbCodigo.Text, tbNombre.Text);
            Listar();

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvRegistros.DataSource = null;
            dgvRegistros.DataSource = Lista.GetCarreras(tbDato.Text);
            dgvRegistros.Refresh();

        }
    }
}
