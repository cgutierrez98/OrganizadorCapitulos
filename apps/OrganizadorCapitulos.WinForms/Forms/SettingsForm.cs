using System.Diagnostics;
using OrganizadorCapitulos.Core.Interfaces.Services;
using OrganizadorCapitulos.Infrastructure.Services;

namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly IMetadataService? _metadataService;
        private readonly bool _hasExistingKey;
        private bool _suppressTextChanged;

        public string? ApiKey { get; private set; }
        public bool ApiKeyChanged { get; private set; }

        public SettingsForm(string currentApiKey)
            : this(null, !string.IsNullOrEmpty(currentApiKey))
        {
            if (!string.IsNullOrEmpty(currentApiKey) && currentApiKey != "********")
            {
                _suppressTextChanged = true;
                txtApiKey.Text = currentApiKey;
                _suppressTextChanged = false;
            }
        }

        public SettingsForm(IMetadataService? metadataService, bool hasExistingKey)
        {
            _metadataService = metadataService;
            _hasExistingKey = hasExistingKey;
            InitializeComponent();

            if (_hasExistingKey)
            {
                txtApiKey.PlaceholderText = "API Key guardada (dejar vacío para mantenerla)";
            }
            else
            {
                txtApiKey.PlaceholderText = "Introduce tu API Key v3 de TMDB...";
            }
        }

        private void TxtApiKey_TextChanged(object? sender, EventArgs e)
        {
            if (!_suppressTextChanged)
            {
                ApiKeyChanged = true;
            }
        }

        private void ChkShowKey_CheckedChanged(object? sender, EventArgs e)
        {
            txtApiKey.UseSystemPasswordChar = !chkShowKey.Checked;
        }

        private async void BtnTestConnection_Click(object? sender, EventArgs e)
        {
            string enteredKey = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(enteredKey) && !(_hasExistingKey && _metadataService?.IsConfigured() == true))
            {
                lblTestResult.ForeColor = Color.FromArgb(220, 38, 38);
                lblTestResult.Text = "Introduce una API Key primero.";
                return;
            }

            btnTestConnection.Enabled = false;
            lblTestResult.ForeColor = Color.FromArgb(75, 85, 99);
            lblTestResult.Text = "Probando conexión...";

            try
            {
                bool ok;
                if (!string.IsNullOrEmpty(enteredKey))
                {
                    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                    var probe = new TmdbMetadataService(client);
                    probe.Configure(enteredKey);
                    ok = await probe.TestConnectionAsync();
                }
                else
                {
                    ok = await _metadataService!.TestConnectionAsync();
                }

                lblTestResult.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
                lblTestResult.Text = ok ? "✓ Conexión correcta con TMDB." : "✕ API Key inválida o sin conexión.";
            }
            catch (Exception ex)
            {
                lblTestResult.ForeColor = Color.FromArgb(220, 38, 38);
                lblTestResult.Text = $"Error: {ex.Message}";
            }
            finally
            {
                btnTestConnection.Enabled = true;
            }
        }

        private void LnkGetApiKey_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.themoviedb.org/settings/api",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el navegador: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string trimmed = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(trimmed) && _hasExistingKey && !ApiKeyChanged)
            {
                ApiKeyChanged = false;
            }
            else
            {
                ApiKey = trimmed;
                ApiKeyChanged = true;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
