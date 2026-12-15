using BurdaBite.Entidades;
using BurdaBite.Negocio;

namespace BurdaBite.Formularios.Publico;

internal sealed class FormularioConexion : Form
{
    private FormularioConexion(bool administrativa)
    {
        Text = administrativa ? "Conexión SQL administrativa" : "Conexión SQL para pedidos";
        ClientSize = new Size(510, 323);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false;

        var usuario = new TextBox { Dock = DockStyle.Fill, MaxLength = 128, AccessibleName = "Usuario SQL" };
        var clave = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 256,
            AccessibleName = "Contraseña SQL" };
        var estado = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(124, 26, 36) };
        var guardar = new Button { Text = "Probar y guardar", AutoSize = true };
        var cancelar = new Button { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };
        var botones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        botones.Controls.Add(cancelar);
        botones.Controls.Add(guardar);
        var destino = new Label
        {
            Dock = DockStyle.Fill,
            Text = "sql-hpa3-grupo1.database.windows.net\nBurgerBite_Dev\nUsa una cuenta SQL autorizada. Se protege para tu usuario de Windows."
        };
        var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18),
            ColumnCount = 1, RowCount = 7 };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int alto in new[] { 70, 23, 32, 23, 32, 38 })
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, alto));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contenido.Controls.Add(destino, 0, 0);
        contenido.Controls.Add(new Label { Text = "Usuario SQL", AutoSize = true }, 0, 1);
        contenido.Controls.Add(usuario, 0, 2);
        contenido.Controls.Add(new Label { Text = "Contraseña SQL", AutoSize = true }, 0, 3);
        contenido.Controls.Add(clave, 0, 4);
        contenido.Controls.Add(botones, 0, 5);
        contenido.Controls.Add(estado, 0, 6);
        Controls.Add(contenido);
        AcceptButton = guardar;
        CancelButton = cancelar;
        guardar.Click += async (_, _) =>
        {
            contenido.Enabled = false;
            UseWaitCursor = true;
            estado.Text = "Probando acceso a Azure SQL…";
            try
            {
                await ConexionAzure.Guardar(usuario.Text, clave.Text, administrativa);
                if (!IsDisposed) DialogResult = DialogResult.OK;
            }
            catch (ReglaException error) { estado.Text = error.Message; }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException)
            {
                estado.Text = "El acceso respondió, pero Windows no pudo guardar las credenciales protegidas.";
            }
            finally
            {
                if (!IsDisposed)
                {
                    clave.Clear();
                    contenido.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        };
        FormClosing += (_, e) => { if (!contenido.Enabled && DialogResult != DialogResult.OK) e.Cancel = true; };
    }

    public static bool Mostrar(IWin32Window propietario, bool administrativa = false)
    {
        using var dialogo = new FormularioConexion(administrativa);
        return dialogo.ShowDialog(propietario) == DialogResult.OK;
    }
}
