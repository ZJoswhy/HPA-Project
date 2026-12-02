using System.Drawing;
using System.Windows.Forms;

namespace GestionFlota.Presentacion
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            tabsPrincipal = new TabControl();
            tabVehiculos = new TabPage();
            dgvVehiculos = new DataGridView();
            panelAccionesVehiculos = new Panel();
            btnActualizar = new Button();
            lblEstado = new Label();
            cboEstado = new ComboBox();
            btnCambiarEstado = new Button();
            btnEliminarVehiculo = new Button();
            tabViajes = new TabPage();
            dgvViajes = new DataGridView();
            panelRegistroViaje = new Panel();
            lblConductor = new Label();
            cboConductor = new ComboBox();
            lblFechaViaje = new Label();
            dtpViaje = new DateTimePicker();
            lblOrigen = new Label();
            txtOrigen = new TextBox();
            lblDestino = new Label();
            txtDestino = new TextBox();
            lblKmInicial = new Label();
            nudKmInicial = new NumericUpDown();
            lblKmFinal = new Label();
            nudKmFinal = new NumericUpDown();
            lblLitros = new Label();
            nudLitros = new NumericUpDown();
            btnRegistrarViaje = new Button();
            panelConsultaViaje = new Panel();
            lblVehiculoViaje = new Label();
            cboVehiculoViaje = new ComboBox();
            lblCodigoViaje = new Label();
            nudCodigoViaje = new NumericUpDown();
            btnBuscarViaje = new Button();
            tabMantenimientos = new TabPage();
            dgvMantenimientos = new DataGridView();
            panelRegistroMantenimiento = new Panel();
            lblFechaMantenimiento = new Label();
            dtpMantenimiento = new DateTimePicker();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblCosto = new Label();
            nudCosto = new NumericUpDown();
            lblKmServicio = new Label();
            nudKmServicio = new NumericUpDown();
            btnRegistrarMantenimiento = new Button();
            panelConsultaMantenimiento = new Panel();
            lblVehiculoMantenimiento = new Label();
            cboVehiculoMantenimiento = new ComboBox();
            tabsPrincipal.SuspendLayout();
            tabVehiculos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            panelAccionesVehiculos.SuspendLayout();
            tabViajes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).BeginInit();
            panelRegistroViaje.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKmInicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKmFinal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLitros).BeginInit();
            panelConsultaViaje.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCodigoViaje).BeginInit();
            tabMantenimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).BeginInit();
            panelRegistroMantenimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKmServicio).BeginInit();
            panelConsultaMantenimiento.SuspendLayout();
            SuspendLayout();
            // 
            // tabsPrincipal
            // 
            tabsPrincipal.Controls.Add(tabVehiculos);
            tabsPrincipal.Controls.Add(tabViajes);
            tabsPrincipal.Controls.Add(tabMantenimientos);
            tabsPrincipal.Dock = DockStyle.Fill;
            tabsPrincipal.Location = new Point(0, 0);
            tabsPrincipal.Name = "tabsPrincipal";
            tabsPrincipal.SelectedIndex = 0;
            tabsPrincipal.Size = new Size(1020, 618);
            tabsPrincipal.TabIndex = 0;
            // 
            // tabVehiculos
            // 
            tabVehiculos.Controls.Add(dgvVehiculos);
            tabVehiculos.Controls.Add(panelAccionesVehiculos);
            tabVehiculos.Location = new Point(4, 24);
            tabVehiculos.Name = "tabVehiculos";
            tabVehiculos.Size = new Size(1012, 590);
            tabVehiculos.TabIndex = 0;
            tabVehiculos.Text = "Vehículos";
            tabVehiculos.UseVisualStyleBackColor = true;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Dock = DockStyle.Fill;
            dgvVehiculos.Location = new Point(0, 49);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(1012, 541);
            dgvVehiculos.TabIndex = 1;
            // 
            // panelAccionesVehiculos
            // 
            panelAccionesVehiculos.Controls.Add(btnActualizar);
            panelAccionesVehiculos.Controls.Add(lblEstado);
            panelAccionesVehiculos.Controls.Add(cboEstado);
            panelAccionesVehiculos.Controls.Add(btnCambiarEstado);
            panelAccionesVehiculos.Controls.Add(btnEliminarVehiculo);
            panelAccionesVehiculos.Dock = DockStyle.Top;
            panelAccionesVehiculos.Location = new Point(0, 0);
            panelAccionesVehiculos.Name = "panelAccionesVehiculos";
            panelAccionesVehiculos.Size = new Size(1012, 49);
            panelAccionesVehiculos.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(12, 10);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(90, 29);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(120, 16);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(83, 15);
            lblEstado.TabIndex = 1;
            lblEstado.Text = "Nuevo estado:";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Activo", "En taller", "De baja" });
            cboEstado.Location = new Point(210, 12);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(130, 23);
            cboEstado.TabIndex = 2;
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Location = new Point(351, 10);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(122, 29);
            btnCambiarEstado.TabIndex = 3;
            btnCambiarEstado.Text = "Cambiar estado";
            btnCambiarEstado.UseVisualStyleBackColor = true;
            btnCambiarEstado.Click += btnCambiarEstado_Click;
            // 
            // btnEliminarVehiculo
            // 
            btnEliminarVehiculo.Location = new Point(485, 10);
            btnEliminarVehiculo.Name = "btnEliminarVehiculo";
            btnEliminarVehiculo.Size = new Size(126, 29);
            btnEliminarVehiculo.TabIndex = 4;
            btnEliminarVehiculo.Text = "Eliminar vehículo";
            btnEliminarVehiculo.UseVisualStyleBackColor = true;
            btnEliminarVehiculo.Click += btnEliminarVehiculo_Click;
            // 
            // tabViajes
            // 
            tabViajes.Controls.Add(dgvViajes);
            tabViajes.Controls.Add(panelRegistroViaje);
            tabViajes.Controls.Add(panelConsultaViaje);
            tabViajes.Location = new Point(4, 24);
            tabViajes.Name = "tabViajes";
            tabViajes.Size = new Size(1012, 590);
            tabViajes.TabIndex = 1;
            tabViajes.Text = "Viajes";
            tabViajes.UseVisualStyleBackColor = true;
            // 
            // dgvViajes
            // 
            dgvViajes.AllowUserToAddRows = false;
            dgvViajes.AllowUserToDeleteRows = false;
            dgvViajes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvViajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvViajes.Dock = DockStyle.Fill;
            dgvViajes.Location = new Point(0, 49);
            dgvViajes.MultiSelect = false;
            dgvViajes.Name = "dgvViajes";
            dgvViajes.ReadOnly = true;
            dgvViajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViajes.Size = new Size(1012, 447);
            dgvViajes.TabIndex = 1;
            // 
            // panelRegistroViaje
            // 
            panelRegistroViaje.Controls.Add(lblConductor);
            panelRegistroViaje.Controls.Add(cboConductor);
            panelRegistroViaje.Controls.Add(lblFechaViaje);
            panelRegistroViaje.Controls.Add(dtpViaje);
            panelRegistroViaje.Controls.Add(lblOrigen);
            panelRegistroViaje.Controls.Add(txtOrigen);
            panelRegistroViaje.Controls.Add(lblDestino);
            panelRegistroViaje.Controls.Add(txtDestino);
            panelRegistroViaje.Controls.Add(lblKmInicial);
            panelRegistroViaje.Controls.Add(nudKmInicial);
            panelRegistroViaje.Controls.Add(lblKmFinal);
            panelRegistroViaje.Controls.Add(nudKmFinal);
            panelRegistroViaje.Controls.Add(lblLitros);
            panelRegistroViaje.Controls.Add(nudLitros);
            panelRegistroViaje.Controls.Add(btnRegistrarViaje);
            panelRegistroViaje.Dock = DockStyle.Bottom;
            panelRegistroViaje.Location = new Point(0, 496);
            panelRegistroViaje.Name = "panelRegistroViaje";
            panelRegistroViaje.Size = new Size(1012, 94);
            panelRegistroViaje.TabIndex = 2;
            // 
            // lblConductor
            // 
            lblConductor.AutoSize = true;
            lblConductor.Location = new Point(12, 12);
            lblConductor.Name = "lblConductor";
            lblConductor.Size = new Size(64, 15);
            lblConductor.TabIndex = 0;
            lblConductor.Text = "Conductor";
            // 
            // cboConductor
            // 
            cboConductor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConductor.FormattingEnabled = true;
            cboConductor.Location = new Point(12, 33);
            cboConductor.Name = "cboConductor";
            cboConductor.Size = new Size(166, 23);
            cboConductor.TabIndex = 1;
            // 
            // lblFechaViaje
            // 
            lblFechaViaje.AutoSize = true;
            lblFechaViaje.Location = new Point(190, 12);
            lblFechaViaje.Name = "lblFechaViaje";
            lblFechaViaje.Size = new Size(38, 15);
            lblFechaViaje.TabIndex = 2;
            lblFechaViaje.Text = "Fecha";
            // 
            // dtpViaje
            // 
            dtpViaje.Format = DateTimePickerFormat.Short;
            dtpViaje.Location = new Point(190, 33);
            dtpViaje.Name = "dtpViaje";
            dtpViaje.Size = new Size(107, 23);
            dtpViaje.TabIndex = 3;
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(309, 12);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 4;
            lblOrigen.Text = "Origen";
            // 
            // txtOrigen
            // 
            txtOrigen.Location = new Point(309, 33);
            txtOrigen.MaxLength = 60;
            txtOrigen.Name = "txtOrigen";
            txtOrigen.Size = new Size(120, 23);
            txtOrigen.TabIndex = 5;
            // 
            // lblDestino
            // 
            lblDestino.AutoSize = true;
            lblDestino.Location = new Point(441, 12);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(47, 15);
            lblDestino.TabIndex = 6;
            lblDestino.Text = "Destino";
            // 
            // txtDestino
            // 
            txtDestino.Location = new Point(441, 33);
            txtDestino.MaxLength = 60;
            txtDestino.Name = "txtDestino";
            txtDestino.Size = new Size(120, 23);
            txtDestino.TabIndex = 7;
            // 
            // lblKmInicial
            // 
            lblKmInicial.AutoSize = true;
            lblKmInicial.Location = new Point(573, 12);
            lblKmInicial.Name = "lblKmInicial";
            lblKmInicial.Size = new Size(59, 15);
            lblKmInicial.TabIndex = 8;
            lblKmInicial.Text = "Km inicial";
            // 
            // nudKmInicial
            // 
            nudKmInicial.Location = new Point(573, 33);
            nudKmInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudKmInicial.Name = "nudKmInicial";
            nudKmInicial.Size = new Size(78, 23);
            nudKmInicial.TabIndex = 9;
            // 
            // lblKmFinal
            // 
            lblKmFinal.AutoSize = true;
            lblKmFinal.Location = new Point(663, 12);
            lblKmFinal.Name = "lblKmFinal";
            lblKmFinal.Size = new Size(51, 15);
            lblKmFinal.TabIndex = 10;
            lblKmFinal.Text = "Km final";
            // 
            // nudKmFinal
            // 
            nudKmFinal.Location = new Point(663, 33);
            nudKmFinal.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudKmFinal.Name = "nudKmFinal";
            nudKmFinal.Size = new Size(78, 23);
            nudKmFinal.TabIndex = 11;
            // 
            // lblLitros
            // 
            lblLitros.AutoSize = true;
            lblLitros.Location = new Point(753, 12);
            lblLitros.Name = "lblLitros";
            lblLitros.Size = new Size(36, 15);
            lblLitros.TabIndex = 12;
            lblLitros.Text = "Litros";
            // 
            // nudLitros
            // 
            nudLitros.DecimalPlaces = 2;
            nudLitros.Location = new Point(753, 33);
            nudLitros.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudLitros.Name = "nudLitros";
            nudLitros.Size = new Size(72, 23);
            nudLitros.TabIndex = 13;
            // 
            // btnRegistrarViaje
            // 
            btnRegistrarViaje.Location = new Point(837, 30);
            btnRegistrarViaje.Name = "btnRegistrarViaje";
            btnRegistrarViaje.Size = new Size(119, 29);
            btnRegistrarViaje.TabIndex = 14;
            btnRegistrarViaje.Text = "Registrar viaje";
            btnRegistrarViaje.UseVisualStyleBackColor = true;
            btnRegistrarViaje.Click += btnRegistrarViaje_Click;
            // 
            // panelConsultaViaje
            // 
            panelConsultaViaje.Controls.Add(lblVehiculoViaje);
            panelConsultaViaje.Controls.Add(cboVehiculoViaje);
            panelConsultaViaje.Controls.Add(lblCodigoViaje);
            panelConsultaViaje.Controls.Add(nudCodigoViaje);
            panelConsultaViaje.Controls.Add(btnBuscarViaje);
            panelConsultaViaje.Dock = DockStyle.Top;
            panelConsultaViaje.Location = new Point(0, 0);
            panelConsultaViaje.Name = "panelConsultaViaje";
            panelConsultaViaje.Size = new Size(1012, 49);
            panelConsultaViaje.TabIndex = 0;
            // 
            // lblVehiculoViaje
            // 
            lblVehiculoViaje.AutoSize = true;
            lblVehiculoViaje.Location = new Point(12, 16);
            lblVehiculoViaje.Name = "lblVehiculoViaje";
            lblVehiculoViaje.Size = new Size(55, 15);
            lblVehiculoViaje.TabIndex = 0;
            lblVehiculoViaje.Text = "Vehículo:";
            // 
            // cboVehiculoViaje
            // 
            cboVehiculoViaje.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehiculoViaje.FormattingEnabled = true;
            cboVehiculoViaje.Location = new Point(76, 12);
            cboVehiculoViaje.Name = "cboVehiculoViaje";
            cboVehiculoViaje.Size = new Size(140, 23);
            cboVehiculoViaje.TabIndex = 1;
            cboVehiculoViaje.SelectedIndexChanged += cboVehiculoViaje_SelectedIndexChanged;
            // 
            // lblCodigoViaje
            // 
            lblCodigoViaje.AutoSize = true;
            lblCodigoViaje.Location = new Point(244, 16);
            lblCodigoViaje.Name = "lblCodigoViaje";
            lblCodigoViaje.Size = new Size(64, 15);
            lblCodigoViaje.TabIndex = 2;
            lblCodigoViaje.Text = "ID de viaje:";
            // 
            // nudCodigoViaje
            // 
            nudCodigoViaje.Location = new Point(322, 12);
            nudCodigoViaje.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudCodigoViaje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCodigoViaje.Name = "nudCodigoViaje";
            nudCodigoViaje.Size = new Size(99, 23);
            nudCodigoViaje.TabIndex = 3;
            nudCodigoViaje.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnBuscarViaje
            // 
            btnBuscarViaje.Location = new Point(433, 10);
            btnBuscarViaje.Name = "btnBuscarViaje";
            btnBuscarViaje.Size = new Size(110, 29);
            btnBuscarViaje.TabIndex = 4;
            btnBuscarViaje.Text = "Buscar por ID";
            btnBuscarViaje.UseVisualStyleBackColor = true;
            btnBuscarViaje.Click += btnBuscarViaje_Click;
            // 
            // tabMantenimientos
            // 
            tabMantenimientos.Controls.Add(dgvMantenimientos);
            tabMantenimientos.Controls.Add(panelRegistroMantenimiento);
            tabMantenimientos.Controls.Add(panelConsultaMantenimiento);
            tabMantenimientos.Location = new Point(4, 24);
            tabMantenimientos.Name = "tabMantenimientos";
            tabMantenimientos.Size = new Size(1012, 590);
            tabMantenimientos.TabIndex = 2;
            tabMantenimientos.Text = "Mantenimientos";
            tabMantenimientos.UseVisualStyleBackColor = true;
            // 
            // dgvMantenimientos
            // 
            dgvMantenimientos.AllowUserToAddRows = false;
            dgvMantenimientos.AllowUserToDeleteRows = false;
            dgvMantenimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMantenimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMantenimientos.Dock = DockStyle.Fill;
            dgvMantenimientos.Location = new Point(0, 49);
            dgvMantenimientos.MultiSelect = false;
            dgvMantenimientos.Name = "dgvMantenimientos";
            dgvMantenimientos.ReadOnly = true;
            dgvMantenimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMantenimientos.Size = new Size(1012, 447);
            dgvMantenimientos.TabIndex = 1;
            // 
            // panelRegistroMantenimiento
            // 
            panelRegistroMantenimiento.Controls.Add(lblFechaMantenimiento);
            panelRegistroMantenimiento.Controls.Add(dtpMantenimiento);
            panelRegistroMantenimiento.Controls.Add(lblTipo);
            panelRegistroMantenimiento.Controls.Add(cboTipo);
            panelRegistroMantenimiento.Controls.Add(lblDescripcion);
            panelRegistroMantenimiento.Controls.Add(txtDescripcion);
            panelRegistroMantenimiento.Controls.Add(lblCosto);
            panelRegistroMantenimiento.Controls.Add(nudCosto);
            panelRegistroMantenimiento.Controls.Add(lblKmServicio);
            panelRegistroMantenimiento.Controls.Add(nudKmServicio);
            panelRegistroMantenimiento.Controls.Add(btnRegistrarMantenimiento);
            panelRegistroMantenimiento.Dock = DockStyle.Bottom;
            panelRegistroMantenimiento.Location = new Point(0, 496);
            panelRegistroMantenimiento.Name = "panelRegistroMantenimiento";
            panelRegistroMantenimiento.Size = new Size(1012, 94);
            panelRegistroMantenimiento.TabIndex = 2;
            // 
            // lblFechaMantenimiento
            // 
            lblFechaMantenimiento.AutoSize = true;
            lblFechaMantenimiento.Location = new Point(12, 12);
            lblFechaMantenimiento.Name = "lblFechaMantenimiento";
            lblFechaMantenimiento.Size = new Size(38, 15);
            lblFechaMantenimiento.TabIndex = 0;
            lblFechaMantenimiento.Text = "Fecha";
            // 
            // dtpMantenimiento
            // 
            dtpMantenimiento.Format = DateTimePickerFormat.Short;
            dtpMantenimiento.Location = new Point(12, 33);
            dtpMantenimiento.Name = "dtpMantenimiento";
            dtpMantenimiento.Size = new Size(107, 23);
            dtpMantenimiento.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(131, 12);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(31, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Preventivo", "Correctivo" });
            cboTipo.Location = new Point(131, 33);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(109, 23);
            cboTipo.TabIndex = 3;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(252, 12);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(252, 33);
            txtDescripcion.MaxLength = 200;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(240, 23);
            txtDescripcion.TabIndex = 5;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(504, 12);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(38, 15);
            lblCosto.TabIndex = 6;
            lblCosto.Text = "Costo";
            // 
            // nudCosto
            // 
            nudCosto.DecimalPlaces = 2;
            nudCosto.Location = new Point(504, 33);
            nudCosto.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            nudCosto.Name = "nudCosto";
            nudCosto.Size = new Size(96, 23);
            nudCosto.TabIndex = 7;
            // 
            // lblKmServicio
            // 
            lblKmServicio.AutoSize = true;
            lblKmServicio.Location = new Point(612, 12);
            lblKmServicio.Name = "lblKmServicio";
            lblKmServicio.Size = new Size(68, 15);
            lblKmServicio.TabIndex = 8;
            lblKmServicio.Text = "Km servicio";
            // 
            // nudKmServicio
            // 
            nudKmServicio.Location = new Point(612, 33);
            nudKmServicio.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudKmServicio.Name = "nudKmServicio";
            nudKmServicio.Size = new Size(94, 23);
            nudKmServicio.TabIndex = 9;
            // 
            // btnRegistrarMantenimiento
            // 
            btnRegistrarMantenimiento.Location = new Point(718, 30);
            btnRegistrarMantenimiento.Name = "btnRegistrarMantenimiento";
            btnRegistrarMantenimiento.Size = new Size(186, 29);
            btnRegistrarMantenimiento.TabIndex = 10;
            btnRegistrarMantenimiento.Text = "Registrar mantenimiento";
            btnRegistrarMantenimiento.UseVisualStyleBackColor = true;
            btnRegistrarMantenimiento.Click += btnRegistrarMantenimiento_Click;
            // 
            // panelConsultaMantenimiento
            // 
            panelConsultaMantenimiento.Controls.Add(lblVehiculoMantenimiento);
            panelConsultaMantenimiento.Controls.Add(cboVehiculoMantenimiento);
            panelConsultaMantenimiento.Dock = DockStyle.Top;
            panelConsultaMantenimiento.Location = new Point(0, 0);
            panelConsultaMantenimiento.Name = "panelConsultaMantenimiento";
            panelConsultaMantenimiento.Size = new Size(1012, 49);
            panelConsultaMantenimiento.TabIndex = 0;
            // 
            // lblVehiculoMantenimiento
            // 
            lblVehiculoMantenimiento.AutoSize = true;
            lblVehiculoMantenimiento.Location = new Point(12, 16);
            lblVehiculoMantenimiento.Name = "lblVehiculoMantenimiento";
            lblVehiculoMantenimiento.Size = new Size(55, 15);
            lblVehiculoMantenimiento.TabIndex = 0;
            lblVehiculoMantenimiento.Text = "Vehículo:";
            // 
            // cboVehiculoMantenimiento
            // 
            cboVehiculoMantenimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVehiculoMantenimiento.FormattingEnabled = true;
            cboVehiculoMantenimiento.Location = new Point(76, 12);
            cboVehiculoMantenimiento.Name = "cboVehiculoMantenimiento";
            cboVehiculoMantenimiento.Size = new Size(140, 23);
            cboVehiculoMantenimiento.TabIndex = 1;
            cboVehiculoMantenimiento.SelectedIndexChanged += cboVehiculoMantenimiento_SelectedIndexChanged;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 618);
            Controls.Add(tabsPrincipal);
            MinimumSize = new Size(1000, 440);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Flota - Cliente";
            Load += FormPrincipal_Load;
            tabsPrincipal.ResumeLayout(false);
            tabVehiculos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            panelAccionesVehiculos.ResumeLayout(false);
            panelAccionesVehiculos.PerformLayout();
            tabViajes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvViajes).EndInit();
            panelRegistroViaje.ResumeLayout(false);
            panelRegistroViaje.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKmInicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKmFinal).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLitros).EndInit();
            panelConsultaViaje.ResumeLayout(false);
            panelConsultaViaje.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCodigoViaje).EndInit();
            tabMantenimientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).EndInit();
            panelRegistroMantenimiento.ResumeLayout(false);
            panelRegistroMantenimiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKmServicio).EndInit();
            panelConsultaMantenimiento.ResumeLayout(false);
            panelConsultaMantenimiento.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabsPrincipal;
        private TabPage tabVehiculos;
        private Panel panelAccionesVehiculos;
        private Button btnActualizar;
        private Label lblEstado;
        private ComboBox cboEstado;
        private Button btnCambiarEstado;
        private Button btnEliminarVehiculo;
        private DataGridView dgvVehiculos;
        private TabPage tabViajes;
        private Panel panelConsultaViaje;
        private Label lblVehiculoViaje;
        private ComboBox cboVehiculoViaje;
        private Label lblCodigoViaje;
        private NumericUpDown nudCodigoViaje;
        private Button btnBuscarViaje;
        private DataGridView dgvViajes;
        private Panel panelRegistroViaje;
        private Label lblConductor;
        private ComboBox cboConductor;
        private Label lblFechaViaje;
        private DateTimePicker dtpViaje;
        private Label lblOrigen;
        private TextBox txtOrigen;
        private Label lblDestino;
        private TextBox txtDestino;
        private Label lblKmInicial;
        private NumericUpDown nudKmInicial;
        private Label lblKmFinal;
        private NumericUpDown nudKmFinal;
        private Label lblLitros;
        private NumericUpDown nudLitros;
        private Button btnRegistrarViaje;
        private TabPage tabMantenimientos;
        private Panel panelConsultaMantenimiento;
        private Label lblVehiculoMantenimiento;
        private ComboBox cboVehiculoMantenimiento;
        private DataGridView dgvMantenimientos;
        private Panel panelRegistroMantenimiento;
        private Label lblFechaMantenimiento;
        private DateTimePicker dtpMantenimiento;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblCosto;
        private NumericUpDown nudCosto;
        private Label lblKmServicio;
        private NumericUpDown nudKmServicio;
        private Button btnRegistrarMantenimiento;
    }
}
