using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gasolinera
{
    public partial class Form1 : Form
    {

        private int totalClientesAtendidos = 0;

        // Precios por galón según el tipo de combustible
        private const decimal PRECIO_REGULAR = 4.41m;
        private const decimal PRECIO_ESPECIAL = 4.74m;
        private const decimal PRECIO_DIESEL = 4.44m;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar los tipos de vehículo en el ComboBox
            cboTipoVehiculo.Items.Clear();
            cboTipoVehiculo.Items.Add("Sedán");
            cboTipoVehiculo.Items.Add("Camión");
            cboTipoVehiculo.Items.Add("Camioneta");
            cboTipoVehiculo.SelectedIndex = -1;

            // Mostrar la fecha del sistema
            lblFechaSistema.Text = "Fecha del sistema: " + DateTime.Now.ToShortDateString();

            // Mostrar el contador de clientes atendidos
            ActualizarContadorClientes();

            // Al iniciar, deshabilitar los radio de combustible
            // hasta que el usuario elija un tipo de vehículo
            DeshabilitarTodosLosCombustibles();

            txtResultado.Text = "$0.00";
        }

        private void cboTipoVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTipoVehiculo.SelectedIndex == -1)
            {
                DeshabilitarTodosLosCombustibles();
                return;
            }

            string tipoVehiculo = cboTipoVehiculo.SelectedItem.ToString();

            // Primero reiniciamos todo
            DeshabilitarTodosLosCombustibles();
            rbRegular.Checked = false;
            rbEspecial.Checked = false;
            rbDiesel.Checked = false;

            if (tipoVehiculo == "Sedán")
            {
                rbRegular.Enabled = true;
                rbEspecial.Enabled = true;
                rbDiesel.Enabled = false;
            }
            else if (tipoVehiculo == "Camión")
            {
                rbRegular.Enabled = false;
                rbEspecial.Enabled = false;
                rbDiesel.Enabled = true;
            }
            else if (tipoVehiculo == "Camioneta")
            {
                rbRegular.Enabled = true;
                rbEspecial.Enabled = true;
                rbDiesel.Enabled = true;
            }
        }

        private void DeshabilitarTodosLosCombustibles()
        {
            rbRegular.Enabled = false;
            rbEspecial.Enabled = false;
            rbDiesel.Enabled = false;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar que se hayan llenado los datos del cliente
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                cboTipoVehiculo.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete todos los datos del cliente.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que se haya seleccionado un combustible
            if (!rbRegular.Checked && !rbEspecial.Checked && !rbDiesel.Checked)
            {
                MessageBox.Show("Seleccione un tipo de combustible.",
                    "Combustible no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar galones
            decimal galones;
            if (!decimal.TryParse(nudGalones.Value.ToString(), out galones) || galones <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida de galones.",
                    "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Determinar precio según combustible seleccionado (condicional)
            decimal precioGalon = 0;
            if (rbRegular.Checked)
                precioGalon = PRECIO_REGULAR;
            else if (rbEspecial.Checked)
                precioGalon = PRECIO_ESPECIAL;
            else if (rbDiesel.Checked)
                precioGalon = PRECIO_DIESEL;

            decimal total = galones * precioGalon;

            // Mostrar el total
            txtResultado.Text = total.ToString("C2");

            // Sumar un cliente atendido
            totalClientesAtendidos++;
            ActualizarContadorClientes();
        }

        // Método auxiliar: refresca el label de clientes atendidos
        private void ActualizarContadorClientes()
        {
            lblTotalClientes.Text = "Total de clientes atendidos: " + totalClientesAtendidos;
        }

        private void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCorreo.Clear();
            txtMarca.Clear();
            cboTipoVehiculo.SelectedIndex = -1;

            rbRegular.Checked = false;
            rbEspecial.Checked = false;
            rbDiesel.Checked = false;
            DeshabilitarTodosLosCombustibles();

            nudGalones.Value = 0;
            txtResultado.Text = "$0.00";

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
             "¿Desea salir del programa?",
             "Confirmar salida",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
