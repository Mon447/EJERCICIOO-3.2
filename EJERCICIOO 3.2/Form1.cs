using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InventarioApp
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> inventario = new Dictionary<string, int>();

        public Form1()
        {
            InitializeComponent();

            dgvInventario.ColumnCount = 2;
            dgvInventario.Columns[0].Name = "Codigo";
            dgvInventario.Columns[1].Name = "Cantidad";

            dgvInventario.ReadOnly = true;

            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (inventario.ContainsKey(codigo))
            {
                MessageBox.Show("EL PRODUCTO YA EXISTE.");
                return;
            }

            if (int.TryParse(txtCantidad.Text, out int cantidad))
            {
                inventario[codigo] = cantidad;
                MessageBox.Show("PRODUCTO AGREGADO.");
                ActualizarTabla();
            }
            else
            {
                MessageBox.Show("CANTIDAD INVALIDA.");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (inventario.TryGetValue(codigo, out int cantidad))
            {
                MessageBox.Show($"CANTIDAD DISPONIBLE: {cantidad}");
            }
            else
            {
                MessageBox.Show("PRODUCTO NO ENCONTRADO.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (!inventario.ContainsKey(codigo))
            {
                MessageBox.Show("PRODUCTO NO ENCONTRADO.");
                return;
            }

            if (int.TryParse(txtCantidad.Text, out int nuevaCantidad))
            {
                inventario[codigo] = nuevaCantidad;
                MessageBox.Show("STOCK ACTUALIZADO.");
                ActualizarTabla();
            }
            else
            {
                MessageBox.Show("CANTIDAD INVALIDA.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (inventario.TryGetValue(codigo, out int cantidad) && cantidad == 0)
            {
                inventario.Remove(codigo);
                MessageBox.Show("PRODUCTO ELIMINADO.");
                ActualizarTabla();
            }
            else
            {
                MessageBox.Show("EL PRODUCTO NO ESTA AGOTADO O NO EXISTE.");
            }
        }

        private void ActualizarTabla()
        {
            dgvInventario.Rows.Clear();
            foreach (var item in inventario)
            {
                dgvInventario.Rows.Add(item.Key, item.Value);
            }
        }
    }
}
