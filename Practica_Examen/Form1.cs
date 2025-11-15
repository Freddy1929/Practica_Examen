using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions; // Para validaciones
using System.Drawing.Drawing2D;     // Para el degradado de fondo
// using Microsoft.Data.SqlClient;  // <-- ¡YA NO LO NECESITAMOS!

namespace Practica_Examen
{
    public partial class Form1 : Form
    {
        // ¡YA NO NECESITAMOS LA CADENA DE CONEXIÓN AQUÍ!
        // Está dentro de PracticaDbContext.cs

        // --- Variables Globales ---
        private List<Persona> listaPersonas = new List<Persona>();
        private Persona personaSeleccionada = null;

        // --- (Toda la sección de PALETA DE COLORES sigue igual) ---
        #region "Paleta de Colores"
        private Color colorFondoPrimario = Color.FromArgb(45, 45, 48);
        private Color colorFondoSecundario = Color.FromArgb(30, 30, 30);
        private Color colorTextoClaro = Color.FromArgb(240, 240, 240);
        private Color colorTextoOscuro = Color.FromArgb(180, 180, 180);
        private Color colorBotonAccion = Color.FromArgb(0, 120, 215);
        private Color colorBotonActualizar = Color.FromArgb(0, 150, 60);
        private Color colorBotonInactivar = Color.FromArgb(200, 40, 40);
        private Color colorBotonSecundario = Color.FromArgb(80, 80, 80);
        private Color colorBotonDeshabilitado = Color.FromArgb(60, 60, 60);
        #endregion

        public Form1()
        {
            InitializeComponent();
        }

        // --- EVENTO LOAD (Se ejecuta al iniciar) ---
        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarEstilos();
            rbMasculino.Checked = true;
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0;
            cmbTipoDoc.Items.Add("Cédula");
            cmbTipoDoc.Items.Add("Pasaporte");
            cmbTipoDoc.Items.Add("RUC");
            cmbTipoDoc.SelectedIndex = 0;
            LimpiarCampos();
            CargarDatosGrid(); // Carga datos desde la BD al iniciar
        }

        #region "Lógica de Datos y Helpers (¡ACTUALIZADOS CON EF CORE!)"

        // --- MÉTODOS DE AYUDA (Helpers) ---
        // (Estos no cambian)
        private string ObtenerSexoSeleccionado()
        {
            if (rbMasculino.Checked) return "Masculino";
            if (rbFemenino.Checked) return "Femenino";
            if (rbOtro.Checked) return "Otro";
            return "Masculino";
        }
        private void SeleccionarSexo(string sexo)
        {
            if (sexo == "Femenino") rbFemenino.Checked = true;
            else if (sexo == "Otro") rbOtro.Checked = true;
            else rbMasculino.Checked = true;
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            cmbTipoDoc.SelectedIndex = 0;
            txtNumeroDoc.Clear();
            rbMasculino.Checked = true;
            cmbEstado.SelectedIndex = 0;
            personaSeleccionada = null;
            btnCrear.Enabled = true;
            btnActualizar.Enabled = false;
            btnInactivar.Enabled = false;
            errorProvider1.Clear();
            txtNombre.Focus();
        }

        // --- MÉTODO CargarDatosGrid (ACTUALIZADO CON EF CORE) ---
        private void CargarDatosGrid()
        {
            try
            {
                // 1. Usamos nuestro DbContext
                using (var db = new PracticaDbContext())
                {
                    // 2. ¡Esta línea reemplaza todo el SQL de SELECT!
                    listaPersonas = db.Personas.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message + "\n\nAsegúrate de que la BD 'Practica_Examen _BD' exista y tenga la tabla 'Personas'.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. El resto sigue igual
            dgvDatos.DataSource = listaPersonas.ToList();
            if (dgvDatos.Columns["Id"] != null)
            {
                dgvDatos.Columns["Id"].Visible = false;
            }
            dgvDatos.Refresh();
        }

        // Método de Validación (No cambia)
        private bool ValidarFormulario()
        {
            errorProvider1.Clear();
            bool esValido = true;
            // (Toda la lógica de validación del ErrorProvider sigue igual)
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { errorProvider1.SetError(txtNombre, "El nombre es obligatorio."); esValido = false; }
            if (string.IsNullOrWhiteSpace(txtCorreo.Text)) { errorProvider1.SetError(txtCorreo, "El correo es obligatorio."); esValido = false; }
            if (string.IsNullOrWhiteSpace(txtTelefono.Text)) { errorProvider1.SetError(txtTelefono, "El teléfono es obligatorio."); esValido = false; }
            else if (!Regex.IsMatch(txtTelefono.Text, @"^\d{7,10}$")) { errorProvider1.SetError(txtTelefono, "El teléfono debe tener entre 7 y 10 dígitos numéricos."); esValido = false; }
            if (string.IsNullOrWhiteSpace(txtNumeroDoc.Text)) { errorProvider1.SetError(txtNumeroDoc, "El número de documento es obligatorio."); esValido = false; }
            else
            {
                string tipoDoc = cmbTipoDoc.Text;
                string numDoc = txtNumeroDoc.Text;
                if (tipoDoc == "Cédula" && !Regex.IsMatch(numDoc, @"^\d{10}$")) { errorProvider1.SetError(txtNumeroDoc, "La Cédula debe tener 10 dígitos numéricos."); esValido = false; }
                else if (tipoDoc == "RUC" && !Regex.IsMatch(numDoc, @"^\d{13}$")) { errorProvider1.SetError(txtNumeroDoc, "El RUC debe tener 13 dígitos numéricos."); esValido = false; }
                else if (tipoDoc == "Pasaporte" && (numDoc.Length < 6 || numDoc.Length > 15)) { errorProvider1.SetError(txtNumeroDoc, "El Pasaporte debe tener entre 6 y 15 caracteres."); esValido = false; }
            }
            return esValido;
        }

        #endregion

        #region "Eventos de Botones y Grid (¡ACTUALIZADOS CON EF CORE!)"

        // Botones Simples (No cambian)
        private void btnNuevo_Click(object sender, EventArgs e) { LimpiarCampos(); }
        private void btnLimpiar_Click(object sender, EventArgs e) { LimpiarCampos(); }
        private void btnSalir_Click(object sender, EventArgs e) { this.Close(); }

        // --- Botón CREAR (ACTUALIZADO CON EF CORE) ---
        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
            {
                MessageBox.Show("Por favor, corrija los errores indicados.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Creamos el objeto Persona (igual que antes)
            Persona nuevaPersona = new Persona
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                TipoDocumento = cmbTipoDoc.Text,
                NumeroDocumento = txtNumeroDoc.Text,
                Sexo = ObtenerSexoSeleccionado(),
                Estado = cmbEstado.Text
            };

            try
            {
                // 2. Usamos el DbContext para guardar
                using (var db = new PracticaDbContext())
                {
                    db.Personas.Add(nuevaPersona); // ¡Reemplaza el INSERT!
                    db.SaveChanges();              // Ejecuta la transacción
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos: " + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Registro creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarDatosGrid();
            LimpiarCampos();
        }

        // --- dgvDatos_CellClick (No cambia) ---
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idPersona = (int)dgvDatos.Rows[e.RowIndex].Cells["Id"].Value;
                // Buscamos en la lista caché (listaPersonas)
                personaSeleccionada = listaPersonas.FirstOrDefault(p => p.Id == idPersona);

                if (personaSeleccionada != null)
                {
                    errorProvider1.Clear();
                    txtNombre.Text = personaSeleccionada.Nombre;
                    txtApellido.Text = personaSeleccionada.Apellido;
                    txtTelefono.Text = personaSeleccionada.Telefono;
                    txtCorreo.Text = personaSeleccionada.Correo;
                    cmbTipoDoc.Text = personaSeleccionada.TipoDocumento;
                    txtNumeroDoc.Text = personaSeleccionada.NumeroDocumento;
                    SeleccionarSexo(personaSeleccionada.Sexo);
                    cmbEstado.Text = personaSeleccionada.Estado;
                    btnCrear.Enabled = false;
                    btnActualizar.Enabled = true;
                    btnInactivar.Enabled = true;
                }
            }
        }

        // --- Botón ACTUALIZAR (ACTUALIZADO CON EF CORE) ---
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (personaSeleccionada == null)
            {
                MessageBox.Show("Debe seleccionar un registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarFormulario())
            {
                MessageBox.Show("Por favor, corrija los errores indicados.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Actualizamos el objeto 'personaSeleccionada' que ya tenemos
                personaSeleccionada.Nombre = txtNombre.Text;
                personaSeleccionada.Apellido = txtApellido.Text;
                personaSeleccionada.Telefono = txtTelefono.Text;
                personaSeleccionada.Correo = txtCorreo.Text;
                personaSeleccionada.TipoDocumento = cmbTipoDoc.Text;
                personaSeleccionada.NumeroDocumento = txtNumeroDoc.Text;
                personaSeleccionada.Sexo = ObtenerSexoSeleccionado();
                personaSeleccionada.Estado = cmbEstado.Text;

                // 2. Usamos el DbContext para actualizar
                using (var db = new PracticaDbContext())
                {
                    db.Personas.Update(personaSeleccionada); // ¡Reemplaza el UPDATE!
                    db.SaveChanges();                        // Ejecuta la transacción
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar en la base de datos: " + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Registro actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarDatosGrid();
            LimpiarCampos();
        }

        // --- Botón INACTIVAR (ACTUALIZADO CON EF CORE) ---
        private void btnInactivar_Click(object sender, EventArgs e)
        {
            if (personaSeleccionada == null)
            {
                MessageBox.Show("Debe seleccionar un registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Actualizamos el objeto
                personaSeleccionada.Estado = "Inactivo";

                // 2. Usamos el DbContext para actualizar
                using (var db = new PracticaDbContext())
                {
                    db.Personas.Update(personaSeleccionada); // ¡Reemplaza el UPDATE!
                    db.SaveChanges();                        // Ejecuta la transacción
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inactivar en la base de datos: " + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Registro inactivado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarDatosGrid();
            LimpiarCampos();
        }

        #endregion

        #region "Configuración de Estilos Visuales (Modo Oscuro)"

        // (Toda esta sección de estilos visuales no cambia. Pégala tal cual.)

        private void ConfigurarEstilos()
        {
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = colorTextoClaro;
            this.BackColor = colorFondoPrimario;
            this.Paint += new PaintEventHandler(Form1_Paint_Gradient);
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            label1.ForeColor = colorTextoClaro;
            label1.BackColor = Color.Transparent;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.ForeColor = colorTextoClaro;
            lblApellido.BackColor = Color.Transparent;
            lblApellido.ForeColor = colorTextoClaro;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.ForeColor = colorTextoClaro;
            lblCorreo.BackColor = Color.Transparent;
            lblCorreo.ForeColor = colorTextoClaro;
            lblTipoDoc.BackColor = Color.Transparent;
            lblTipoDoc.ForeColor = colorTextoClaro;
            lblNumeroDoc.BackColor = Color.Transparent;
            lblNumeroDoc.ForeColor = colorTextoClaro;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.ForeColor = colorTextoClaro;
            groupBoxSexo.BackColor = Color.Transparent;
            groupBoxSexo.ForeColor = colorTextoClaro;
            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.BackColor = Color.FromArgb(60, 60, 60);
                    textBox.ForeColor = colorTextoClaro;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = Color.FromArgb(60, 60, 60);
                    comboBox.ForeColor = colorTextoClaro;
                    comboBox.FlatStyle = FlatStyle.Flat;
                }
                else if (control is RadioButton radioButton)
                {
                    radioButton.ForeColor = colorTextoClaro;
                }
            }
            foreach (Control control in groupBoxSexo.Controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.ForeColor = colorTextoClaro;
                }
            }
            EstilizarBotones();
            EstilizarGrid();
        }
        private void Form1_Paint_Gradient(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                colorFondoPrimario,
                Color.FromArgb(35, 35, 38),
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void EstilizarBotones()
        {
            AplicarEstiloBoton(btnNuevo, colorBotonAccion);
            AplicarEstiloBoton(btnCrear, colorBotonAccion);
            AplicarEstiloBoton(btnLimpiar, colorBotonSecundario);
            AplicarEstiloBoton(btnSalir, colorBotonSecundario);
            AplicarEstiloBoton(btnActualizar, colorBotonActualizar);
            AplicarEstiloBoton(btnInactivar, colorBotonInactivar);
            btnActualizar.EnabledChanged += (s, e) => Boton_EnabledChanged(s, e, colorBotonActualizar);
            btnInactivar.EnabledChanged += (s, e) => Boton_EnabledChanged(s, e, colorBotonInactivar);
        }
        private void AplicarEstiloBoton(Button boton, Color colorFondo)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = colorFondo;
            boton.ForeColor = colorTextoClaro;
            boton.Font = new Font("Segoe UI Semibold", 9.5F);
            boton.Cursor = Cursors.Hand;
            Color colorHover = ControlPaint.Light(colorFondo, 0.10f);
            boton.MouseEnter += (s, e) => { if (boton.Enabled) boton.BackColor = colorHover; };
            boton.MouseLeave += (s, e) => { if (boton.Enabled) boton.BackColor = colorFondo; };
        }
        private void Boton_EnabledChanged(object sender, EventArgs e, Color colorOriginal)
        {
            Button boton = sender as Button;
            if (boton.Enabled) { boton.BackColor = colorOriginal; boton.ForeColor = colorTextoClaro; }
            else { boton.BackColor = colorBotonDeshabilitado; boton.ForeColor = Color.DimGray; }
        }
        private void EstilizarGrid()
        {
            dgvDatos.BorderStyle = BorderStyle.None;
            dgvDatos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvDatos.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvDatos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDatos.DefaultCellStyle.SelectionBackColor = colorBotonAccion;
            dgvDatos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvDatos.BackgroundColor = Color.White;
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.DefaultCellStyle.ForeColor = Color.Black;
            dgvDatos.EnableHeadersVisualStyles = false;
            dgvDatos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDatos.ColumnHeadersDefaultCellStyle.BackColor = colorFondoSecundario;
            dgvDatos.ColumnHeadersDefaultCellStyle.ForeColor = colorTextoClaro;
            dgvDatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvDatos.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
        }
        #endregion
    }
}