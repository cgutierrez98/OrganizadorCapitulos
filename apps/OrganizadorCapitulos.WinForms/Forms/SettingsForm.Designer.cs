#nullable enable
namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblApiKey = new Label();
            txtApiKey = new TextBox();
            chkShowKey = new CheckBox();
            btnTestConnection = new Button();
            lblTestResult = new Label();
            lnkGetApiKey = new LinkLabel();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblApiKey
            // 
            lblApiKey.AutoSize = true;
            lblApiKey.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblApiKey.Location = new Point(16, 15);
            lblApiKey.Name = "lblApiKey";
            lblApiKey.Size = new Size(118, 17);
            lblApiKey.TabIndex = 0;
            lblApiKey.Text = "API Key de TMDB:";
            // 
            // txtApiKey
            // 
            txtApiKey.Font = new Font("Segoe UI", 9.5F);
            txtApiKey.Location = new Point(16, 38);
            txtApiKey.Name = "txtApiKey";
            txtApiKey.Size = new Size(340, 24);
            txtApiKey.TabIndex = 1;
            txtApiKey.UseSystemPasswordChar = true;
            txtApiKey.TextChanged += TxtApiKey_TextChanged;
            // 
            // chkShowKey
            // 
            chkShowKey.AutoSize = true;
            chkShowKey.Location = new Point(365, 41);
            chkShowKey.Name = "chkShowKey";
            chkShowKey.Size = new Size(68, 19);
            chkShowKey.TabIndex = 2;
            chkShowKey.Text = "Mostrar";
            chkShowKey.UseVisualStyleBackColor = true;
            chkShowKey.CheckedChanged += ChkShowKey_CheckedChanged;
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = Color.FromArgb(59, 130, 246);
            btnTestConnection.Cursor = Cursors.Hand;
            btnTestConnection.FlatAppearance.BorderSize = 0;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.Location = new Point(16, 72);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(130, 30);
            btnTestConnection.TabIndex = 3;
            btnTestConnection.Text = "Probar conexión";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += BtnTestConnection_Click;
            // 
            // lblTestResult
            // 
            lblTestResult.AutoSize = true;
            lblTestResult.Location = new Point(155, 79);
            lblTestResult.MaximumSize = new Size(280, 0);
            lblTestResult.Name = "lblTestResult";
            lblTestResult.Size = new Size(0, 15);
            lblTestResult.TabIndex = 4;
            // 
            // lnkGetApiKey
            // 
            lnkGetApiKey.AutoSize = true;
            lnkGetApiKey.Location = new Point(16, 118);
            lnkGetApiKey.Name = "lnkGetApiKey";
            lnkGetApiKey.Size = new Size(154, 15);
            lnkGetApiKey.TabIndex = 5;
            lnkGetApiKey.TabStop = true;
            lnkGetApiKey.Text = "Obtener API Key en TMDB";
            lnkGetApiKey.LinkClicked += LnkGetApiKey_LinkClicked;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(256, 112);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 32);
            btnSave.TabIndex = 6;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(229, 231, 235);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(348, 112);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // SettingsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(450, 160);
            Controls.Add(lblApiKey);
            Controls.Add(txtApiKey);
            Controls.Add(chkShowKey);
            Controls.Add(btnTestConnection);
            Controls.Add(lblTestResult);
            Controls.Add(lnkGetApiKey);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración de TMDB";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblApiKey = null!;
        private TextBox txtApiKey = null!;
        private CheckBox chkShowKey = null!;
        private Button btnTestConnection = null!;
        private Label lblTestResult = null!;
        private LinkLabel lnkGetApiKey = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
    }
}
