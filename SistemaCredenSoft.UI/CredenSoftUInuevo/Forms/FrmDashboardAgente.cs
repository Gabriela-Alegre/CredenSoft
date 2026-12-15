using ModelsEntidades;
using ServicesNegocio;
using System;
using System.Windows.Forms;

namespace CredenSoftUInuevo.Forms
{
    public partial class FrmDashboardAgente : Form
    {
        private readonly SolicitudService _solicitudService = new SolicitudService();
        public FrmDashboardAgente()
        {
            InitializeComponent();

            Load += FrmDashboardAgente_Load;
        }

        // =====================================================
        // CARGA DEL DASHBOARD
        // =====================================================

        private void FrmDashboardAgente_Load(object sender, EventArgs e)
        {
            if (SesionActual.UsuarioLogueado == null)
            {
                MessageBox.Show(
                    "No hay sesión iniciada.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.Close();
                return;
            }
            CargarUltimasSolicitudes();

            lblNombre.Text =
                "Nombre: " +
                SesionActual.UsuarioLogueado.Nombre;

            lblApellido.Text =
                "Apellido: " +
                SesionActual.UsuarioLogueado.Apellido;

            lblRol.Text =
                "Rol: " +
                SesionActual.UsuarioLogueado.Rol.NombreRol;

            lblEstado.Text =
                "Estado: " +
                SesionActual.UsuarioLogueado.Estado;

            lbDNI.Text =
                "DNI: " +
                SesionActual.UsuarioLogueado.Dni;

            lblInfoUsuario.Text =
                $"{SesionActual.UsuarioLogueado.Nombre} " +
                $"{SesionActual.UsuarioLogueado.Apellido} | " +
                $"{SesionActual.UsuarioLogueado.Rol.NombreRol}";

            lblStatus.Text =
                "● Sesión activa | Conexión segura";
            
        }

        private void CargarUltimasSolicitudes()
        {
            if (SesionActual.UsuarioLogueado == null)
            {
                return;
            }

            var ultimasResueltas = _solicitudService
                .ObtenerUltimasCincoResueltasPorUsuario(SesionActual.UsuarioLogueado.IdUsuario)
                .Select(s => new
                {
                    Codigo = s.IdSolicitud,
                    Tipo = s.TipoSolicitud,
                    Estado = s.Estado,
                    Fecha = s.FechaSolicitud.ToString("dd/MM/yyyy")
                })
                .ToList();

            dgvSolicitudes.DataSource = null;
            dgvSolicitudes.DataSource = ultimasResueltas;
            dgvSolicitudes.EnableHeadersVisualStyles = false;
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 33, 46); // Azul oscuro de la barra/menú
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvSolicitudes.ColumnHeadersHeight = 32;

            // Estilo limpio de filas para que combine con el fondo claro
            dgvSolicitudes.BackgroundColor = Color.White;
            dgvSolicitudes.DefaultCellStyle.BackColor = Color.White;
            dgvSolicitudes.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgvSolicitudes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgvSolicitudes.GridColor = Color.FromArgb(220, 224, 228);
        }
        // =====================================================
        // MI CREDENCIAL
        // =====================================================

        private void btnMiCredencial_Click(object sender, EventArgs e)
        {
            FrmMiCredencial frm = new FrmMiCredencial();
            frm.ShowDialog();
        }

        // =====================================================
        // SOLICITUDES
        // =====================================================

        private void btnSolicitudes_Click(object sender, EventArgs e)
        {
            FrmSolicitud frm = new FrmSolicitud(
                SesionActual.UsuarioLogueado.Rol.NombreRol,
        SesionActual.UsuarioLogueado.IdUsuario
                );
            frm.ShowDialog();
            CargarUltimasSolicitudes();
        }

        // =====================================================
        // PERFIL
        // =====================================================

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            FrmPerfil frm = new FrmPerfil();
            frm.ShowDialog();
        }

        // =====================================================
        // CONFIGURACIÓN
        // =====================================================

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            // Solo Administrador Local (IdRol = 2) puede acceder
            if (SesionActual.UsuarioLogueado.IdRol != 2)
            {
                MessageBox.Show(
                    "Acceso denegado: su rol no tiene permisos para ingresar al módulo de Configuración.",
                    "Permiso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return; // no abre nada
            }

            // Si es Local, abre el formulario
            FrmConfiguracion frm = new FrmConfiguracion();
            frm.ShowDialog();
        }


        // =====================================================
        // CERRAR SESIÓN
        // =====================================================

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Desea cerrar sesión?",
                "CredenSoft",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                SesionActual.Logout();

                FrmLogin frm = new FrmLogin();
                frm.Show();

                this.Close();
            }
        }

        
        

        // =====================================================
        // NUEVA SOLICITUD
        // =====================================================

        private void btnNuevaSolicitud_Click(object sender, EventArgs e)
        {
            FrmAltaSolicitud frm = new FrmAltaSolicitud();
            frm.ShowDialog();
            CargarUltimasSolicitudes();
        }

        // =====================================================
        // ACTUALIZAR PERFIL
        // =====================================================

        private void btnActualizarPerfil_Click(object sender, EventArgs e)
        {
            FrmPerfil frm = new FrmPerfil();
            frm.ShowDialog();
        }

        // =====================================================
        // EVENTOS VACÍOS
        // =====================================================

        private void lblMiPaneldeUsuario_Click(object sender, EventArgs e)
        {

        }

        private void dgvSolicitudes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblAccionesRápidas_Click(object sender, EventArgs e)
        {

        }

        private void groupCredencial_Enter(object sender, EventArgs e)
        {

        }

        private void lblFechaVencimiento_Click(object sender, EventArgs e)
        {

        }

        private void FrmDashboardAgente_Load_1(object sender, EventArgs e)
        {

        }
    }
}