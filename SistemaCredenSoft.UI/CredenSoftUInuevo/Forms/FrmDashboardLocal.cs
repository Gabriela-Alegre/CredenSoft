using ModelsEntidades;
using ServicesNegocio;
using System;
using System.Windows.Forms;


namespace CredenSoftUInuevo.Forms
{
    
    public partial class FrmDashboardLocal : Form
    {
        private readonly SolicitudService _solicitudService = new SolicitudService();
        public FrmDashboardLocal()
        {
            InitializeComponent();
            Load += FrmDashboardLocal_Load;
        }

        // =====================================================
        // CARGA DEL DASHBOARD
        // =====================================================
        private void FrmDashboardLocal_Load(object sender, EventArgs e)
        {
            // Verificar sesión activa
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


            // Verificar rol Administrador Local
            if (SesionActual.UsuarioLogueado.IdRol != 2)
            {
                MessageBox.Show(
                    "Acceso denegado.\nEste módulo es exclusivo para Administradores Locales.",
                    "Seguridad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);

                this.Close();
                return;
            }

            CargarUltimasPendientes();

            // Mostrar datos del usuario
            lblRol.Text = "Rol: " + SesionActual.UsuarioLogueado.Rol.NombreRol;
            lblNombre.Text = "Nombre: " + SesionActual.UsuarioLogueado.Nombre + " " + SesionActual.UsuarioLogueado.Apellido;
            lblSede.Text = "Sede: Aeropuerto Local"; // Temporal hasta tener sede en BD
            lblInfoUsuario.Text = $"{SesionActual.UsuarioLogueado.Nombre} {SesionActual.UsuarioLogueado.Apellido} | {SesionActual.UsuarioLogueado.Rol.NombreRol}";
            lblStatus.Text = "● Sesión activa | Conexión segura";
        }

        private void CargarUltimasPendientes()
        {
            var ultimasPendientes = _solicitudService
                .ObtenerUltimasPendientes(5)
                .Select(s => new
                {
                    Codigo = s.IdSolicitud,
                    Titular = s.Usuario != null ? s.Usuario.NombreCompleto : "Sin asignar",
                    Tipo = s.TipoSolicitud,
                    Estado = s.Estado,
                    Fecha = s.FechaSolicitud.ToString("dd/MM/yyyy")
                })
                .ToList();

            dgvSolicitudes.AutoGenerateColumns = true;
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Estilo de encabezado acorde al panel (verde/oscuro del Admin Local)
            dgvSolicitudes.EnableHeadersVisualStyles = false;
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(12, 82, 68);
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSolicitudes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgvSolicitudes.DataSource = null;
            dgvSolicitudes.DataSource = ultimasPendientes;
        }

        // =====================================================
        // CERRAR SESIÓN
        // =====================================================
        private void btnCerrarSesión_Click(object sender, EventArgs e)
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
        // MI PERFIL
        // =====================================================
        private void btnPerfil_Click(object sender, EventArgs e)
        {
            FrmPerfil frm = new FrmPerfil();
            frm.ShowDialog();
        }

        // =====================================================
        // VALIDACIONES
        // =====================================================
        private void btnValidaciones_Click(object sender, EventArgs e)
        {
            FrmValidaciones frm = new FrmValidaciones();
            frm.ShowDialog();
            CargarUltimasPendientes();
        }

        // =====================================================
        // VALIDAR SOLICITUD
        // =====================================================
        private void btnValidarSolicitud_Click(object sender, EventArgs e)
        {
            FrmValidaciones frm = new FrmValidaciones();
            frm.ShowDialog();
            CargarUltimasPendientes();
        }

        // =====================================================
        // CONFIGURACIÓN
        // =====================================================
        private void btnConfiguración_Click(object sender, EventArgs e)
        {
            FrmConfiguracion frm = new FrmConfiguracion();
            frm.ShowDialog(); // no se oculta el Dashboard
        }

        // =====================================================
        // CREDENCIALES
        // =====================================================
        private void btnCredenciales_Click(object sender, EventArgs e)
        {
            FrmCredenciales frm = new FrmCredenciales();
            frm.ShowDialog();
        }

        // =====================================================
        // GENERAR REPORTE
        // =====================================================
        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Funcionalidad en desarrollo.",
                "CredenSoft",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
            CargarUltimasPendientes();
        }

        // =====================================================
        // GESTIÓN DE USUARIOS
        // =====================================================
        private void btnGestiónDeUsuarios_Click(object sender, EventArgs e)
        {
            FrmUsuarios frm = new FrmUsuarios();
            frm.ShowDialog();
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {
        }

        private void FrmDashboardLocal_Load_1(object sender, EventArgs e)
        {

        }

        private void dgvSolicitudes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
