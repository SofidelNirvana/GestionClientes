using GestionClientes.Controllers;
using GestionClientes.Models;

namespace GestionClientes
{
    public partial class Form1 : Form
    {
        private ClienteController _controller;

        public Form1()
        {
            InitializeComponent();
            _controller = new ClienteController();
            this.Load += Form1_Load;
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await CargarTablaAsync();
        }

        private async void btnTransferir_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de UI
            if (!int.TryParse(txtIdOrigen.Text, out int idOrigen) ||
                !int.TryParse(txtIdDestino.Text, out int idDestino) ||
                !decimal.TryParse(txtMonto.Text, out decimal monto))
            {
                MessageBox.Show("Por favor, ingresa IDs y un monto válidos.");
                return;
            }

            btnTransferir.Enabled = false; // Evitar dobles clics
            txtLog.AppendText("Procesando transferencia...\n");

            // Llamada al controlador
            string resultado = await _controller.TransferirSaldo(idOrigen, idDestino, monto);

            txtLog.AppendText(resultado + "\n\n");
            btnTransferir.Enabled = true;

            await CargarTablaAsync(); // Refrescar vista
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdEliminar.Text, out int idCliente))
            {
                MessageBox.Show("Ingresa un ID válido para eliminar.");
                return;
            }

            btnEliminar.Enabled = false;
            txtLog.AppendText("Procesando eliminación...\n");

            string resultado = await _controller.EliminarCliente(idCliente);

            txtLog.AppendText(resultado + "\n\n");
            btnEliminar.Enabled = true;

            await CargarTablaAsync();
        }

        private async void btnRecargar_Click(object sender, EventArgs e)
        {
            await CargarTablaAsync();
        }
        private async Task CargarTablaAsync()
        {
            List<Cliente> clientes = await _controller.ObtenerClientesAsync();
            dgvClientes.DataSource = clientes;

            // Ajuste estético de columnas
            if (dgvClientes.Columns["Saldo"] != null)
            {
                dgvClientes.Columns["Saldo"].DefaultCellStyle.Format = "C2";
            }
        }

        private void txtIdOrigen_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIdDestino_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIdEliminar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
