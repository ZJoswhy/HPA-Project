using System.Data;
using System.Windows.Forms;
using GestionFlota.Datos;
using GestionFlota.Modelos;
using Microsoft.Data.SqlClient;

namespace GestionFlota.Presentacion
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            cboEstado.SelectedIndex = 0;
            cboTipo.SelectedIndex = 0;
        }

        private void FormPrincipal_Load(object? sender, EventArgs e)
        {
            if (!DesignMode)
                CargarCatalogos();
        }

        private void btnActualizar_Click(object? sender, EventArgs e) => CargarCatalogos();

        private void btnCambiarEstado_Click(object? sender, EventArgs e) => CambiarEstadoVehiculo();

        private void btnEliminarVehiculo_Click(object? sender, EventArgs e) => EliminarVehiculo();

        private void cboVehiculoViaje_SelectedIndexChanged(object? sender, EventArgs e) => CargarViajes();

        private void btnBuscarViaje_Click(object? sender, EventArgs e) => BuscarViajePorId();

        private void btnRegistrarViaje_Click(object? sender, EventArgs e) => RegistrarViaje();

        private void cboVehiculoMantenimiento_SelectedIndexChanged(object? sender, EventArgs e) =>
            CargarMantenimientos();

        private void btnRegistrarMantenimiento_Click(object? sender, EventArgs e) =>
            RegistrarMantenimiento();

        private void CargarCatalogos(string? matViaje = null, string? matMant = null)
        {
            try
            {
                dgvVehiculos.DataSource = VehiculoDAO.Listar();

                cboVehiculoViaje.DisplayMember = "Matricula";
                cboVehiculoViaje.ValueMember = "Matricula";
                cboVehiculoViaje.DataSource = VehiculoDAO.Listar();
                if (matViaje != null) cboVehiculoViaje.SelectedValue = matViaje;

                cboVehiculoMantenimiento.DisplayMember = "Matricula";
                cboVehiculoMantenimiento.ValueMember = "Matricula";
                cboVehiculoMantenimiento.DataSource = VehiculoDAO.Listar();
                if (matMant != null) cboVehiculoMantenimiento.SelectedValue = matMant;

                cboConductor.DisplayMember = "NombreCompleto";
                cboConductor.ValueMember = "Cedula";
                cboConductor.DataSource = ConductorDAO.Listar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void CargarViajes()
        {
            if (cboVehiculoViaje.SelectedValue is not string mat)
            {
                dgvViajes.DataSource = null;
                return;
            }
            try
            {
                dgvViajes.DataSource = ViajeDAO.PorVehiculo(mat);
                if (cboVehiculoViaje.SelectedItem is DataRowView fila)
                {
                    decimal km = Convert.ToDecimal(fila["Km_actual"]);
                    nudKmInicial.Value = km;      // sugiere el km actual como inicio del viaje
                    nudKmFinal.Value = km;
                }
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void CargarMantenimientos()
        {
            if (cboVehiculoMantenimiento.SelectedValue is not string mat)
            {
                dgvMantenimientos.DataSource = null;
                return;
            }
            try
            {
                dgvMantenimientos.DataSource = MantenimientoDAO.PorVehiculo(mat);
                if (cboVehiculoMantenimiento.SelectedItem is DataRowView fila)
                    nudKmServicio.Value = Convert.ToDecimal(fila["Km_actual"]);
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private string? MatriculaSeleccionada() =>
            (dgvVehiculos.CurrentRow?.DataBoundItem as DataRowView)?["Matricula"] as string;

        private void CambiarEstadoVehiculo()
        {
            if (MatriculaSeleccionada() is not string matricula)
            {
                Aviso("Seleccione un vehículo en la tabla.");
                return;
            }

            try
            {
                VehiculoDAO.CambiarEstado(matricula, cboEstado.Text);
                CargarCatalogos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        private void EliminarVehiculo()
        {
            if (MatriculaSeleccionada() is not string matricula)
            {
                Aviso("Seleccione un vehículo en la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(this,
                $"¿Eliminar el vehículo {matricula} del catálogo?",
                "Eliminar vehículo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                VehiculoDAO.Eliminar(matricula);
                CargarCatalogos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        private void BuscarViajePorId()
        {
            try
            {
                int codigo = (int)nudCodigoViaje.Value;
                Viaje? viaje = ViajeDAO.BuscarPorId(codigo);
                if (viaje is null)
                {
                    Aviso($"No se encontró el viaje {codigo}.");
                    return;
                }

                MessageBox.Show(this,
                    $"Vehículo: {viaje.Matricula}\nConductor: {viaje.Cedula}\nFecha: {viaje.Fecha:d}\n" +
                    $"Origen: {viaje.Origen}\nDestino: {viaje.Destino}\n" +
                    $"Km inicial: {viaje.Km_inicial}\nKm final: {viaje.Km_final}\nLitros: {viaje.Litros_consumidos:N2}",
                    $"Viaje {viaje.COD_Viaje}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        private void RegistrarViaje()
        {
            if (cboVehiculoViaje.SelectedValue is not string mat || cboConductor.SelectedValue is not string ced)
            {
                Aviso("Seleccione un vehículo y un conductor.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtOrigen.Text) || string.IsNullOrWhiteSpace(txtDestino.Text))
            {
                Aviso("Escriba el origen y el destino.");
                return;
            }
            if (nudKmFinal.Value < nudKmInicial.Value)
            {
                Aviso("El kilometraje final no puede ser menor que el inicial.");
                return;
            }

            try
            {
                var viaje = new Viaje
                {
                    Matricula = mat,
                    Cedula = ced,
                    Fecha = dtpViaje.Value,
                    Origen = txtOrigen.Text.Trim(),
                    Destino = txtDestino.Text.Trim(),
                    Km_inicial = (int)nudKmInicial.Value,
                    Km_final = (int)nudKmFinal.Value,
                    Litros_consumidos = nudLitros.Value
                };

                int codigo = ViajeDAO.Registrar(viaje);
                MessageBox.Show($"Viaje registrado correctamente (código {codigo}).", "Listo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtOrigen.Clear();
                txtDestino.Clear();
                CargarCatalogos(matViaje: mat);   // refresca también el Km actual del vehículo
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        private void RegistrarMantenimiento()
        {
            if (cboVehiculoMantenimiento.SelectedValue is not string mat)
            {
                Aviso("Seleccione un vehículo.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                Aviso("Escriba la descripción del mantenimiento.");
                return;
            }

            try
            {
                var m = new Mantenimiento
                {
                    Matricula = mat,
                    Fecha = dtpMantenimiento.Value,
                    Tipo = cboTipo.Text,
                    Descripcion = txtDescripcion.Text.Trim(),
                    Costo = nudCosto.Value,
                    Km_servicio = (int)nudKmServicio.Value
                };

                int codigo = MantenimientoDAO.Registrar(m);
                MessageBox.Show($"Mantenimiento registrado correctamente (código {codigo}).", "Listo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtDescripcion.Clear();
                CargarMantenimientos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        private static void Aviso(string texto) =>
            MessageBox.Show(texto, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void MostrarError(Exception ex) =>
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
