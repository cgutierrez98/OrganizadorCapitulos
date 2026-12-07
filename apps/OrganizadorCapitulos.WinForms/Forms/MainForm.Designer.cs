#nullable enable
using System.ComponentModel;

namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    partial class MainForm
    {
        private IContainer? components;

        private ListView listViewSeries = null!;
        private ColumnHeader columnHeader1 = null!;
        private ColumnHeader columnHeader2 = null!;
        private ColumnHeader columnHeader3 = null!;
        private ColumnHeader columnHeader4 = null!;
        private Button btnCargarCarpetas = null!;
        private Button btnGuardarTodo = null!;
        private Button btnSettings = null!;
        private Button btnMetadata = null!;
        private Button btnAIAnalyze = null!;
        private TableLayoutPanel tableLayoutPanel1 = null!;
        private Panel panel1 = null!;
        private GroupBox groupBoxOpciones = null!;
        private RadioButton radioCambiar = null!;
        private RadioButton radioMantener = null!;
        private Panel panel2 = null!;
        private GroupBox groupBoxDetalles = null!;
        private Button btnGuardar = null!;
        private TextBox txtCapitulo = null!;
        private Label label3 = null!;
        private TextBox txtTemporada = null!;
        private Label label2 = null!;
        private Label label1 = null!;
        private TextBox txtTitulo = null!;
        private ErrorProvider errorProvider = null!;
        private Panel panel3 = null!;
        private Label label4 = null!;
        private TextBox txtTituloEpisodio = null!;
        private Button btnUndo = null!;
        private Button btnRedo = null!;
        private Label lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new Container();
            listViewSeries = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            btnCargarCarpetas = new Button();
            btnGuardarTodo = new Button();
            btnSettings = new Button();
            btnMetadata = new Button();
            btnAIAnalyze = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            groupBoxOpciones = new GroupBox();
            radioCambiar = new RadioButton();
            radioMantener = new RadioButton();
            panel2 = new Panel();
            groupBoxDetalles = new GroupBox();
            btnGuardar = new Button();
            txtCapitulo = new TextBox();
            label3 = new Label();
            txtTemporada = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtTitulo = new TextBox();
            errorProvider = new ErrorProvider(components);
            panel3 = new Panel();
            label4 = new Label();
            txtTituloEpisodio = new TextBox();
            btnUndo = new Button();
            btnRedo = new Button();
            lblStatus = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            groupBoxOpciones.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxDetalles.SuspendLayout();
            ((ISupportInitialize)errorProvider).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // listViewSeries
            // 
            listViewSeries.BackColor = Color.FromArgb(250, 251, 252);
            listViewSeries.BorderStyle = BorderStyle.None;
            listViewSeries.Columns.AddRange([columnHeader1, columnHeader2, columnHeader3, columnHeader4]);
            listViewSeries.Dock = DockStyle.Fill;
            listViewSeries.Font = new Font("Segoe UI", 10F);
            listViewSeries.FullRowSelect = true;
            listViewSeries.GridLines = true;
            listViewSeries.HideSelection = false;
            listViewSeries.Location = new Point(15, 70);
            listViewSeries.Margin = new Padding(15, 10, 15, 10);
            listViewSeries.Name = "listViewSeries";
            listViewSeries.Size = new Size(800, 450);
            listViewSeries.TabIndex = 0;
            listViewSeries.UseCompatibleStateImageBehavior = false;
            listViewSeries.View = View.Details;
            listViewSeries.ColumnClick += ListViewSeries_ColumnClick;
            listViewSeries.SelectedIndexChanged += ListViewSeries_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Nombre del archivo";
            columnHeader1.Width = 350;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Ruta completa";
            columnHeader2.Width = 500;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Título Episodio";
            columnHeader3.Width = 250;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Vista Previa";
            columnHeader4.Width = 350;
            // 
            // btnCargarCarpetas
            // 
            btnCargarCarpetas.Anchor = AnchorStyles.Left;
            btnCargarCarpetas.BackColor = Color.FromArgb(59, 130, 246);
            btnCargarCarpetas.Cursor = Cursors.Hand;
            btnCargarCarpetas.FlatAppearance.BorderSize = 0;
            btnCargarCarpetas.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnCargarCarpetas.FlatStyle = FlatStyle.Flat;
            btnCargarCarpetas.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCargarCarpetas.ForeColor = Color.White;
            btnCargarCarpetas.Location = new Point(15, 12);
            btnCargarCarpetas.Name = "btnCargarCarpetas";
            btnCargarCarpetas.Size = new Size(165, 38);
            btnCargarCarpetas.TabIndex = 1;
            btnCargarCarpetas.Text = "📁 Cargar carpetas";
            btnCargarCarpetas.UseVisualStyleBackColor = false;
            btnCargarCarpetas.Click += BtnCargarCarpetas_Click;
            // 
            // btnAIAnalyze
            // 
            btnAIAnalyze.Anchor = AnchorStyles.Right;
            btnAIAnalyze.BackColor = Color.FromArgb(139, 92, 246);
            btnAIAnalyze.Cursor = Cursors.Hand;
            btnAIAnalyze.FlatAppearance.BorderSize = 0;
            btnAIAnalyze.FlatAppearance.MouseOverBackColor = Color.FromArgb(124, 58, 237);
            btnAIAnalyze.FlatStyle = FlatStyle.Flat;
            btnAIAnalyze.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAIAnalyze.ForeColor = Color.White;
            btnAIAnalyze.Location = new Point(1035, 12);
            btnAIAnalyze.Name = "btnAIAnalyze";
            btnAIAnalyze.Size = new Size(122, 38);
            btnAIAnalyze.TabIndex = 2;
            btnAIAnalyze.Text = "🤖 Analizar IA";
            btnAIAnalyze.UseVisualStyleBackColor = false;
            btnAIAnalyze.Click += BtnAIAnalyze_Click;
            // 
            // btnMetadata
            // 
            btnMetadata.Anchor = AnchorStyles.Right;
            btnMetadata.BackColor = Color.FromArgb(245, 158, 11);
            btnMetadata.Cursor = Cursors.Hand;
            btnMetadata.FlatAppearance.BorderSize = 0;
            btnMetadata.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 119, 6);
            btnMetadata.FlatStyle = FlatStyle.Flat;
            btnMetadata.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnMetadata.ForeColor = Color.White;
            btnMetadata.Location = new Point(1165, 12);
            btnMetadata.Name = "btnMetadata";
            btnMetadata.Size = new Size(142, 38);
            btnMetadata.TabIndex = 3;
            btnMetadata.Text = "🔍 Buscar TMDB";
            btnMetadata.UseVisualStyleBackColor = false;
            btnMetadata.Click += BtnMetadata_Click;
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Right;
            btnSettings.BackColor = Color.FromArgb(107, 114, 128);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(75, 85, 99);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSettings.ForeColor = Color.White;
            btnSettings.Location = new Point(1315, 12);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(105, 38);
            btnSettings.TabIndex = 4;
            btnSettings.Text = "⚙ Config";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Click += BtnSettings_Click;
            // 
            // btnGuardarTodo
            // 
            btnGuardarTodo.Anchor = AnchorStyles.Right;
            btnGuardarTodo.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardarTodo.Cursor = Cursors.Hand;
            btnGuardarTodo.FlatAppearance.BorderSize = 0;
            btnGuardarTodo.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            btnGuardarTodo.FlatStyle = FlatStyle.Flat;
            btnGuardarTodo.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnGuardarTodo.ForeColor = Color.White;
            btnGuardarTodo.Location = new Point(1428, 12);
            btnGuardarTodo.Name = "btnGuardarTodo";
            btnGuardarTodo.Size = new Size(165, 38);
            btnGuardarTodo.TabIndex = 5;
            btnGuardarTodo.Text = "💾 Mover y Renombrar";
            btnGuardarTodo.UseVisualStyleBackColor = false;
            btnGuardarTodo.Click += BtnGuardarTodo_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(listViewSeries, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 2);
            tableLayoutPanel1.Controls.Add(panel3, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Size = new Size(1608, 868);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(groupBoxOpciones);
            panel1.Controls.Add(btnCargarCarpetas);
            panel1.Controls.Add(btnAIAnalyze);
            panel1.Controls.Add(btnMetadata);
            panel1.Controls.Add(btnSettings);
            panel1.Controls.Add(btnGuardarTodo);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(1608, 60);
            panel1.TabIndex = 3;
            // 
            // groupBoxOpciones
            // 
            groupBoxOpciones.Controls.Add(radioCambiar);
            groupBoxOpciones.Controls.Add(radioMantener);
            groupBoxOpciones.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            groupBoxOpciones.ForeColor = Color.FromArgb(55, 65, 81);
            groupBoxOpciones.Location = new Point(450, 5);
            groupBoxOpciones.Name = "groupBoxOpciones";
            groupBoxOpciones.Size = new Size(310, 50);
            groupBoxOpciones.TabIndex = 5;
            groupBoxOpciones.TabStop = false;
            groupBoxOpciones.Text = "Modo de renombrado";
            // 
            // radioCambiar
            // 
            radioCambiar.AutoSize = true;
            radioCambiar.Location = new Point(165, 20);
            radioCambiar.Name = "radioCambiar";
            radioCambiar.Size = new Size(135, 21);
            radioCambiar.TabIndex = 4;
            radioCambiar.Text = "Cambiar estructura";
            radioCambiar.UseVisualStyleBackColor = true;
            radioCambiar.CheckedChanged += RadioCambiar_CheckedChanged;
            // 
            // radioMantener
            // 
            radioMantener.AutoSize = true;
            radioMantener.Checked = true;
            radioMantener.Location = new Point(15, 20);
            radioMantener.Name = "radioMantener";
            radioMantener.Size = new Size(141, 21);
            radioMantener.TabIndex = 3;
            radioMantener.TabStop = true;
            radioMantener.Text = "Mantener estructura";
            radioMantener.UseVisualStyleBackColor = true;
            radioMantener.CheckedChanged += RadioMantener_CheckedChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(groupBoxDetalles);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(15, 678);
            panel2.Margin = new Padding(15, 10, 15, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1578, 130);
            panel2.TabIndex = 4;
            // 
            // groupBoxDetalles
            // 
            groupBoxDetalles.Controls.Add(label4);
            groupBoxDetalles.Controls.Add(txtTituloEpisodio);
            groupBoxDetalles.Controls.Add(btnGuardar);
            groupBoxDetalles.Controls.Add(txtCapitulo);
            groupBoxDetalles.Controls.Add(label3);
            groupBoxDetalles.Controls.Add(txtTemporada);
            groupBoxDetalles.Controls.Add(label2);
            groupBoxDetalles.Controls.Add(label1);
            groupBoxDetalles.Controls.Add(txtTitulo);
            groupBoxDetalles.Dock = DockStyle.Fill;
            groupBoxDetalles.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            groupBoxDetalles.ForeColor = Color.FromArgb(55, 65, 81);
            groupBoxDetalles.Location = new Point(0, 0);
            groupBoxDetalles.Name = "groupBoxDetalles";
            groupBoxDetalles.Size = new Size(1578, 130);
            groupBoxDetalles.TabIndex = 7;
            groupBoxDetalles.TabStop = false;
            groupBoxDetalles.Text = "Detalles del capítulo seleccionado";
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(99, 102, 241);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(79, 70, 229);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(1405, 85);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 36);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "✓ Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // txtCapitulo
            // 
            txtCapitulo.BorderStyle = BorderStyle.FixedSingle;
            txtCapitulo.Font = new Font("Segoe UI", 10F);
            txtCapitulo.Location = new Point(250, 90);
            txtCapitulo.MaxLength = 4;
            txtCapitulo.Name = "txtCapitulo";
            txtCapitulo.Size = new Size(70, 25);
            txtCapitulo.TabIndex = 5;
            txtCapitulo.Text = "1";
            txtCapitulo.KeyPress += TxtNumerico_KeyPress;
            txtCapitulo.TextChanged += DetailField_TextChanged;
            txtCapitulo.Validating += TxtCapitulo_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.ForeColor = Color.FromArgb(75, 85, 99);
            label3.Location = new Point(180, 93);
            label3.Name = "label3";
            label3.Size = new Size(62, 17);
            label3.TabIndex = 4;
            label3.Text = "Capítulo:";
            // 
            // txtTemporada
            // 
            txtTemporada.BorderStyle = BorderStyle.FixedSingle;
            txtTemporada.Font = new Font("Segoe UI", 10F);
            txtTemporada.Location = new Point(100, 90);
            txtTemporada.MaxLength = 3;
            txtTemporada.Name = "txtTemporada";
            txtTemporada.Size = new Size(70, 25);
            txtTemporada.TabIndex = 3;
            txtTemporada.Text = "1";
            txtTemporada.KeyPress += TxtNumerico_KeyPress;
            txtTemporada.TextChanged += DetailField_TextChanged;
            txtTemporada.Validating += TxtTemporada_Validating;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.ForeColor = Color.FromArgb(75, 85, 99);
            label2.Location = new Point(20, 93);
            label2.Name = "label2";
            label2.Size = new Size(78, 17);
            label2.TabIndex = 2;
            label2.Text = "Temporada:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.ForeColor = Color.FromArgb(75, 85, 99);
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(130, 17);
            label1.TabIndex = 1;
            label1.Text = "Nombre de la Serie:";
            // 
            // txtTitulo
            // 
            txtTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            txtTitulo.Font = new Font("Segoe UI", 10F);
            txtTitulo.Location = new Point(160, 27);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(1405, 25);
            txtTitulo.TabIndex = 0;
            txtTitulo.KeyDown += OnClickEnter;
            txtTitulo.TextChanged += DetailField_TextChanged;
            txtTitulo.Validating += TxtTitulo_Validating;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.ForeColor = Color.FromArgb(75, 85, 99);
            label4.Location = new Point(20, 62);
            label4.Name = "label4";
            label4.Size = new Size(125, 17);
            label4.TabIndex = 7;
            label4.Text = "Título del Episodio:";
            // 
            // txtTituloEpisodio
            // 
            txtTituloEpisodio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTituloEpisodio.BorderStyle = BorderStyle.FixedSingle;
            txtTituloEpisodio.Font = new Font("Segoe UI", 10F);
            txtTituloEpisodio.Location = new Point(160, 58);
            txtTituloEpisodio.Name = "txtTituloEpisodio";
            txtTituloEpisodio.Size = new Size(1405, 25);
            txtTituloEpisodio.TabIndex = 8;
            txtTituloEpisodio.KeyDown += OnClickEnter;
            txtTituloEpisodio.TextChanged += DetailField_TextChanged;
            txtTituloEpisodio.Validating += TxtTituloEpisodio_Validating;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(249, 250, 251);
            panel3.Controls.Add(btnUndo);
            panel3.Controls.Add(btnRedo);
            panel3.Controls.Add(lblStatus);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 828);
            panel3.Name = "panel3";
            panel3.Size = new Size(1608, 40);
            panel3.TabIndex = 5;
            // 
            // btnUndo
            // 
            btnUndo.Anchor = AnchorStyles.Left;
            btnUndo.BackColor = Color.FromArgb(229, 231, 235);
            btnUndo.Cursor = Cursors.Hand;
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.Font = new Font("Segoe UI", 9F);
            btnUndo.Location = new Point(20, 4);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(160, 32);
            btnUndo.TabIndex = 0;
            btnUndo.Text = "Deshacer";
            btnUndo.UseVisualStyleBackColor = false;
            btnUndo.Click += BtnUndo_Click;
            // 
            // btnRedo
            // 
            btnRedo.Anchor = AnchorStyles.Left;
            btnRedo.BackColor = Color.FromArgb(229, 231, 235);
            btnRedo.Cursor = Cursors.Hand;
            btnRedo.FlatStyle = FlatStyle.Flat;
            btnRedo.Font = new Font("Segoe UI", 9F);
            btnRedo.Location = new Point(190, 4);
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new Size(160, 32);
            btnRedo.TabIndex = 1;
            btnRedo.Text = "Rehacer";
            btnRedo.UseVisualStyleBackColor = false;
            btnRedo.Click += BtnRedo_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(75, 85, 99);
            lblStatus.Location = new Point(370, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1220, 20);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Listo";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 800);
            Controls.Add(tableLayoutPanel1);
            MinimumSize = new Size(1050, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OrganizadorCapitulos";
            WindowState = FormWindowState.Maximized;
            Resize += MainForm_Resize;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            groupBoxOpciones.ResumeLayout(false);
            groupBoxOpciones.PerformLayout();
            panel2.ResumeLayout(false);
            groupBoxDetalles.ResumeLayout(false);
            groupBoxDetalles.PerformLayout();
            ((ISupportInitialize)errorProvider).EndInit();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
