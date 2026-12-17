namespace TurnosApp;

/// <summary>
/// Formulario de inicio de sesión adaptable a cualquier resolución de pantalla,
/// manteniendo centrado su panel al expandirse o maximizarse.
/// </summary>
public class FormLogin : Form
{
    private readonly Panel _panelContenedor = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly Panel _tarjetaLogin = new();
    private readonly ComboBox _cmbRol = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtUsuario = new();
    private readonly TextBox _txtContrasena = new() { UseSystemPasswordChar = true };
    private readonly CheckBox _chkMostrarContrasena = new() { Text = "Mostrar contraseña", AutoSize = true };
    private readonly Button _btnIngresar = new() { Text = "Iniciar Sesión" };
    private readonly Button _btnSalir = new() { Text = "Salir" };

    public UsuarioSistema? UsuarioAutenticado { get; private set; }

    public FormLogin()
    {
        ConfigurarFormulario();
        ConstruirInterfaz();
        CargarRoles();
        SuscribirEventos();
    }

    private void ConfigurarFormulario()
    {
        Text = "Inicio de Sesión - Sistema de Turnos Médicos";
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        Rectangle areaTrabajo = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        int ancho = Math.Clamp((int)(areaTrabajo.Width * 0.36), 440, 580);
        int alto = Math.Clamp((int)(areaTrabajo.Height * 0.48), 360, 460);
        Size = new Size(ancho, alto);
        MinimumSize = new Size(400, 350);
    }

    private void ConstruirInterfaz()
    {
        Panel panelHeader = new()
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.FromArgb(27, 58, 95),
            Padding = new Padding(20, 12, 20, 10)
        };

        Label lblTitulo = new()
        {
            Text = "Acceso al Sistema Clínico",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Top
        };

        Label lblSubtitulo = new()
        {
            Text = "Seleccione su perfil e ingrese sus credenciales",
            ForeColor = Color.FromArgb(205, 222, 242),
            Font = new Font("Segoe UI", 9f),
            AutoSize = true,
            Dock = DockStyle.Bottom
        };

        panelHeader.Controls.Add(lblSubtitulo);
        panelHeader.Controls.Add(lblTitulo);

        _tarjetaLogin.Width = 430;
        _tarjetaLogin.AutoSize = true;
        _tarjetaLogin.MinimumSize = new Size(360, 220);
        _tarjetaLogin.BackColor = Color.White;
        _tarjetaLogin.Padding = new Padding(24, 20, 24, 20);
        _tarjetaLogin.BorderStyle = BorderStyle.FixedSingle;

        TableLayoutPanel tabla = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 5
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 5; i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        tabla.Controls.Add(CrearEtiqueta("Perfil / Rol:"), 0, 0);
        _cmbRol.Dock = DockStyle.Fill;
        _cmbRol.Margin = new Padding(0, 4, 0, 8);
        tabla.Controls.Add(_cmbRol, 1, 0);

        tabla.Controls.Add(CrearEtiqueta("Usuario:"), 0, 1);
        _txtUsuario.Dock = DockStyle.Fill;
        _txtUsuario.Margin = new Padding(0, 4, 0, 8);
        _txtUsuario.PlaceholderText = "Ingrese su usuario";
        tabla.Controls.Add(_txtUsuario, 1, 1);

        tabla.Controls.Add(CrearEtiqueta("Contraseña:"), 0, 2);
        _txtContrasena.Dock = DockStyle.Fill;
        _txtContrasena.Margin = new Padding(0, 4, 0, 6);
        _txtContrasena.PlaceholderText = "Ingrese su contraseña";
        tabla.Controls.Add(_txtContrasena, 1, 2);

        _chkMostrarContrasena.Margin = new Padding(0, 2, 0, 12);
        tabla.Controls.Add(_chkMostrarContrasena, 1, 3);

        FlowLayoutPanel pnlBotones = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(0, 6, 0, 0)
        };

        EstilizarBoton(_btnIngresar, Color.FromArgb(25, 118, 210), Color.White, 130);
        EstilizarBoton(_btnSalir, Color.FromArgb(220, 224, 230), Color.Black, 95);

        pnlBotones.Controls.Add(_btnSalir);
        pnlBotones.Controls.Add(_btnIngresar);

        tabla.SetColumnSpan(pnlBotones, 2);
        tabla.Controls.Add(pnlBotones, 0, 4);

        _tarjetaLogin.Controls.Add(tabla);
        _panelContenedor.Controls.Add(_tarjetaLogin);

        Controls.Add(_panelContenedor);
        Controls.Add(panelHeader);

        AcceptButton = _btnIngresar;
        CancelButton = _btnSalir;
    }

    private void CargarRoles()
    {
        _cmbRol.Items.Add("Administrador");
        _cmbRol.Items.Add("Personal Médico");
        _cmbRol.SelectedIndex = 0;
    }

    private void SuscribirEventos()
    {
        _panelContenedor.Resize += (_, _) => CentrarTarjetaLogin();
        Shown += (_, _) => CentrarTarjetaLogin();
        _cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;
        _chkMostrarContrasena.CheckedChanged += ChkMostrarContrasena_CheckedChanged;
        _btnIngresar.Click += BtnIngresar_Click;
        _btnSalir.Click += BtnSalir_Click;
    }

    private void CentrarTarjetaLogin()
    {
        int x = Math.Max(16, (_panelContenedor.ClientSize.Width - _tarjetaLogin.Width) / 2);
        int y = Math.Max(16, (_panelContenedor.ClientSize.Height - _tarjetaLogin.Height) / 2);
        _tarjetaLogin.Location = new Point(x, y);
    }

    private RolUsuario ObtenerRolSeleccionado()
    {
        return _cmbRol.SelectedIndex == 0 ? RolUsuario.Administrador : RolUsuario.PersonalMedico;
    }

    private void CmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _txtContrasena.Clear();
        _txtUsuario.Focus();
    }

    private void ChkMostrarContrasena_CheckedChanged(object? sender, EventArgs e)
    {
        _txtContrasena.UseSystemPasswordChar = !_chkMostrarContrasena.Checked;
    }

    private void BtnIngresar_Click(object? sender, EventArgs e)
    {
        RolUsuario rol = ObtenerRolSeleccionado();
        UsuarioSistema? usuario = GestorAutenticacion.Autenticar(_txtUsuario.Text, _txtContrasena.Text, rol);

        if (usuario is null)
        {
            MessageBox.Show(
                "Usuario, contraseña o perfil incorrectos. Verifique sus credenciales.",
                "Acceso denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _txtContrasena.Clear();
            _txtContrasena.Focus();
            return;
        }

        UsuarioAutenticado = usuario;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnSalir_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static Label CrearEtiqueta(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 6, 6)
        };
    }

    private static void EstilizarBoton(Button boton, Color fondo, Color texto, int ancho)
    {
        boton.BackColor = fondo;
        boton.ForeColor = texto;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Width = ancho;
        boton.Height = 34;
        boton.Cursor = Cursors.Hand;
        boton.Margin = new Padding(8, 0, 0, 0);
    }
}
