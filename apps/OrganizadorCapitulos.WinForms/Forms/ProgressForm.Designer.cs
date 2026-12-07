#nullable enable
namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    partial class ProgressForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CleanupTimer();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblProgress = new Label();
            lblFile = new Label();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblProgress.ForeColor = Color.FromArgb(31, 41, 55);
            lblProgress.Location = new Point(20, 20);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(110, 20);
            lblProgress.TabIndex = 1;
            lblProgress.Text = "Procesando...";
            // 
            // lblFile
            // 
            lblFile.AutoSize = true;
            lblFile.Font = new Font("Segoe UI", 9F);
            lblFile.ForeColor = Color.FromArgb(107, 114, 128);
            lblFile.Location = new Point(20, 82);
            lblFile.MaximumSize = new Size(460, 40);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(0, 15);
            lblFile.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(239, 68, 68);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(385, 130);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Visible = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // ProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(500, 175);
            Controls.Add(btnCancel);
            Controls.Add(lblFile);
            Controls.Add(lblProgress);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProgressForm";
            Padding = new Padding(1);
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Progreso";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProgress = null!;
        private Label lblFile = null!;
        private Button btnCancel = null!;
    }
}
