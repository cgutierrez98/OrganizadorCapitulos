using System.ComponentModel;
using System.Globalization;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Application.Services;
using OrganizadorCapitulos.Application.Strategies;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Enums;
using OrganizadorCapitulos.Core.Interfaces.Commands;
using OrganizadorCapitulos.Core.Interfaces.Services;
using OrganizadorCapitulos.Core.Interfaces.Strategies;
using OrganizadorCapitulos.Infrastructure.Services;
using OrganizadorCapitulos.WinForms.UI.Comparers;

namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    public partial class MainForm : Form
    {
        private static readonly string[] ColumnTitles =
        [
            "Nombre del archivo",
            "Ruta completa",
            "Título Episodio",
            "Vista Previa"
        ];

        private readonly FileOrganizerService _fileOrganizerService;
        private readonly RenameStrategyFactory _strategyFactory;
        private readonly CommandManager _commandManager;
        private readonly IMetadataService _metadataService;
        private readonly IAIService _aiService;
        private readonly ISettingsService _settingsService;
        private readonly IFilenameParser _filenameParser;

        private IRenameStrategy _currentStrategy;
        private SortOrder _lastSortOrder = SortOrder.None;
        private int _lastColumnSorted = -1;
        private bool _suppressFieldEvents;

        public MainForm(
            FileOrganizerService fileOrganizerService,
            RenameStrategyFactory strategyFactory,
            CommandManager commandManager,
            IMetadataService metadataService,
            IAIService aiService,
            ISettingsService settingsService,
            IFilenameParser filenameParser)
        {
            _fileOrganizerService = fileOrganizerService;
            _strategyFactory = strategyFactory;
            _commandManager = commandManager;
            _metadataService = metadataService;
            _aiService = aiService;
            _settingsService = settingsService;
            _filenameParser = filenameParser;

            InitializeComponent();
            TryLoadApplicationIcon();
            MainForm_Resize(this, EventArgs.Empty);

            _currentStrategy = _strategyFactory.CreateStrategy(RenameMode.Maintain);
            UpdateUIState();
            UpdateStatus("Listo para trabajar...");
        }

        private void TryLoadApplicationIcon()
        {
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Logo.ico");
            if (File.Exists(iconPath))
            {
                try
                {
                    Icon = new Icon(iconPath);
                }
                catch (Exception ex) when (ex is IOException or ArgumentException)
                {
                    // Ignore invalid icon file
                }
            }
        }

        private void UpdateUIState()
        {
            btnGuardar.Enabled = listViewSeries.SelectedItems.Count > 0;
            btnGuardarTodo.Enabled = listViewSeries.Items.Count > 0;
            btnMetadata.Enabled = listViewSeries.Items.Count > 0;
            btnAIAnalyze.Enabled = listViewSeries.Items.Count > 0;
            btnUndo.Enabled = _commandManager.CanUndo;
            btnRedo.Enabled = _commandManager.CanRedo;

            btnUndo.Text = _commandManager.CanUndo ? "Deshacer" : "Deshacer";
            btnRedo.Text = _commandManager.CanRedo ? "Rehacer" : "Rehacer";
        }

        private void UpdateStatus(string message)
        {
            if (IsDisposed)
            {
                return;
            }

            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(() => UpdateStatus(message));
                return;
            }

            lblStatus.Text = message;
        }

        #region Business Logic Methods

        private async Task RenombrarCapituloAsync()
        {
            if (listViewSeries.SelectedItems.Count == 0)
            {
                return;
            }

            if (!ValidateChildren(ValidationConstraints.Enabled))
            {
                return;
            }

            if (!int.TryParse(txtTemporada.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int temporada) ||
                !int.TryParse(txtCapitulo.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int capitulo))
            {
                MessageBox.Show("Datos numéricos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem selectedItem = listViewSeries.SelectedItems[0];
            string originalFilePath = selectedItem.SubItems[1].Text;

            if (!File.Exists(originalFilePath))
            {
                MessageBox.Show("El archivo ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var chapterInfo = new ChapterInfo
            {
                Season = temporada,
                Chapter = capitulo,
                Title = txtTitulo.Text.Trim(),
                EpisodeTitle = txtTituloEpisodio.Text.Trim()
            };

            try
            {
                string nuevoFilePath = await _fileOrganizerService.RenameFileAsync(
                    originalFilePath,
                    chapterInfo,
                    _currentStrategy);

                string nuevoNombre = Path.GetFileName(nuevoFilePath);
                selectedItem.Text = nuevoNombre;
                selectedItem.SubItems[1].Text = nuevoFilePath;
                selectedItem.SubItems[2].Text = chapterInfo.EpisodeTitle;
                selectedItem.Tag = new ChapterInfo
                {
                    Season = temporada,
                    Chapter = capitulo,
                    Title = chapterInfo.Title,
                    EpisodeTitle = chapterInfo.EpisodeTitle
                };

                UpdatePreview(selectedItem);
                UpdateStatus($"Renombrado a: {nuevoNombre}");

                _suppressFieldEvents = true;
                txtCapitulo.Text = chapterInfo.Chapter.ToString(CultureInfo.InvariantCulture);
                _suppressFieldEvents = false;

                SeleccionarSiguienteItem(selectedItem.Index);

                txtTitulo.Focus();
                txtTitulo.SelectAll();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Conflicto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateUIState();
        }

        private async Task GuardarTodoAsync()
        {
            if (listViewSeries.Items.Count == 0)
            {
                MessageBox.Show("No hay archivos para guardar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? carpetaDestino = SeleccionarCarpeta();
            if (string.IsNullOrEmpty(carpetaDestino))
            {
                return;
            }

            var sourcePaths = listViewSeries.Items.Cast<ListViewItem>()
                .Select(item => item.SubItems[1].Text)
                .ToList();

            using var cts = new CancellationTokenSource();
            using var progressForm = new ProgressForm();
            progressForm.AttachCancellation(cts);
            progressForm.Show(this);

            try
            {
                IReadOnlyList<(string OldPath, string NewPath)> movedPaths =
                    await _fileOrganizerService.MoveFilesAsync(
                        sourcePaths,
                        carpetaDestino,
                        progressForm.CreateProgress(),
                        cts.Token);

                ApplyPathUpdatesToListView(movedPaths);

                UpdateStatus($"Movidos {movedPaths.Count} archivo(s) a: {carpetaDestino}");
                MessageBox.Show("Operación completada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                UpdateStatus("Movimiento de archivos cancelado (cambios revertidos).");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus($"Error al mover archivos: {ex.Message}");
            }

            UpdateUIState();
        }

        private async Task CargarCarpetasAsync()
        {
            using var folderBrowser = new FolderBrowserForm();
            if (folderBrowser.ShowDialog(this) != DialogResult.OK || folderBrowser.SelectedFolders.Count == 0)
            {
                return;
            }

            _settingsService.SaveLastFolder(folderBrowser.SelectedFolders[0]);

            listViewSeries.Items.Clear();
            UpdateStatus("Cargando archivos de video...");

            using var cts = new CancellationTokenSource();
            using var progressForm = new ProgressForm();
            progressForm.AttachCancellation(cts);
            progressForm.Show(this);

            try
            {
                IProgress<ProgressReport> progress = progressForm.CreateProgress();
                List<string> files = await _fileOrganizerService.LoadVideoFilesAsync(
                    folderBrowser.SelectedFolders,
                    progress,
                    cts.Token);

                int totalFiles = files.Count;
                int processedFiles = 0;

                listViewSeries.BeginUpdate();
                try
                {
                    foreach (string file in files)
                    {
                        cts.Token.ThrowIfCancellationRequested();
                        processedFiles++;
                        string fileName = Path.GetFileName(file);
                        progress.Report(new ProgressReport(processedFiles, totalFiles, fileName, "Cargando lista..."));

                        ChapterInfo? parsed = _filenameParser.Parse(fileName);
                        var item = new ListViewItem(fileName)
                        {
                            Tag = parsed
                        };
                        item.SubItems.Add(file);
                        item.SubItems.Add(parsed?.EpisodeTitle ?? string.Empty);
                        item.SubItems.Add(string.Empty);

                        listViewSeries.Items.Add(item);
                        UpdatePreview(item);
                    }
                }
                finally
                {
                    listViewSeries.EndUpdate();
                }

                UpdateStatus($"Carga completada: {listViewSeries.Items.Count} archivos encontrados");
                MessageBox.Show(
                    $"Se cargaron {listViewSeries.Items.Count} archivos de video.",
                    "Carga completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                UpdateStatus("Carga de carpetas cancelada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar archivos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateUIState();
        }

        #endregion

        #region Helper Methods

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            if (panel1 == null || groupBoxOpciones == null || btnCargarCarpetas == null || btnAIAnalyze == null)
            {
                return;
            }

            int leftBound = btnCargarCarpetas.Right + 10;
            int rightBound = btnAIAnalyze.Left - 10;
            int availableWidth = rightBound - leftBound;
            if (availableWidth >= groupBoxOpciones.Width)
            {
                int centeredX = leftBound + (availableWidth - groupBoxOpciones.Width) / 2;
                groupBoxOpciones.Location = new Point(centeredX, groupBoxOpciones.Location.Y);
            }
            else
            {
                groupBoxOpciones.Location = new Point(leftBound, groupBoxOpciones.Location.Y);
            }

            if (listViewSeries != null && listViewSeries.Columns.Count >= 4)
            {
                int w = listViewSeries.ClientSize.Width;
                if (w <= 0)
                {
                    return;
                }

                int col1 = Math.Max(180, (int)(w * 0.25));
                int col2 = Math.Max(260, (int)(w * 0.35));
                int col3 = Math.Max(160, (int)(w * 0.18));
                int col4 = Math.Max(180, w - (col1 + col2 + col3));

                listViewSeries.Columns[0].Width = col1;
                listViewSeries.Columns[1].Width = col2;
                listViewSeries.Columns[2].Width = col3;
                listViewSeries.Columns[3].Width = col4;
            }
        }

        private void SeleccionarSiguienteItem(int currentIndex)
        {
            listViewSeries.SelectedItems.Clear();

            if (currentIndex < listViewSeries.Items.Count - 1)
            {
                ListViewItem nextItem = listViewSeries.Items[currentIndex + 1];
                nextItem.Selected = true;
                nextItem.Focused = true;
                listViewSeries.EnsureVisible(currentIndex + 1);

                if (radioCambiar.Checked && string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    txtTitulo.Text = Path.GetFileNameWithoutExtension(nextItem.Text);
                }
            }
            else
            {
                btnGuardar.Enabled = false;
            }
        }

        private void UpdateColumnHeaders(int sortedColumn)
        {
            for (int i = 0; i < listViewSeries.Columns.Count && i < ColumnTitles.Length; i++)
            {
                ColumnHeader column = listViewSeries.Columns[i];
                column.Text = i == sortedColumn
                    ? $"{ColumnTitles[i]} {(_lastSortOrder == SortOrder.Ascending ? "↑" : "↓")}"
                    : ColumnTitles[i];
            }
        }

        private string? SeleccionarCarpeta()
        {
            using var folderBrowser = new FolderBrowserForm
            {
                Text = "Selecciona Carpeta Destino",
                IsSingleSelectionMode = true
            };

            if (folderBrowser.ShowDialog(this) == DialogResult.OK && folderBrowser.SelectedFolders.Count > 0)
            {
                return folderBrowser.SelectedFolders[0];
            }

            return null;
        }

        private void UpdatePreview(ListViewItem item)
        {
            while (item.SubItems.Count < 4)
            {
                item.SubItems.Add(string.Empty);
            }

            string originalFilePath = item.SubItems[1].Text;
            ChapterInfo? parsed = item.Tag as ChapterInfo ?? _filenameParser.Parse(item.Text);

            int season = parsed?.Season > 0 ? parsed.Season : 1;
            int episode = parsed?.Chapter > 0 ? parsed.Chapter : 1;
            string title = !string.IsNullOrWhiteSpace(txtTitulo.Text)
                ? txtTitulo.Text.Trim()
                : (parsed?.Title ?? string.Empty);
            string episodeTitle = !string.IsNullOrWhiteSpace(item.SubItems[2].Text)
                ? item.SubItems[2].Text
                : (parsed?.EpisodeTitle ?? string.Empty);

            if (item.Selected)
            {
                if (int.TryParse(txtTemporada.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) && s > 0)
                {
                    season = s;
                }
                if (int.TryParse(txtCapitulo.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int c) && c > 0)
                {
                    episode = c;
                }
                title = txtTitulo.Text.Trim();
                episodeTitle = txtTituloEpisodio.Text.Trim();
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                item.SubItems[3].Text = "(Introduce nombre de serie)";
                return;
            }

            var chapterInfo = new ChapterInfo
            {
                Season = season,
                Chapter = episode,
                Title = title,
                EpisodeTitle = episodeTitle
            };

            try
            {
                item.SubItems[3].Text = _fileOrganizerService.PreviewRename(originalFilePath, chapterInfo, _currentStrategy);
            }
            catch
            {
                item.SubItems[3].Text = "Error en vista previa";
            }
        }

        private void ApplyPathUpdatesToListView(IReadOnlyList<(string OldPath, string NewPath)> affectedPaths)
        {
            foreach (var (oldPath, newPath) in affectedPaths)
            {
                foreach (ListViewItem item in listViewSeries.Items)
                {
                    if (string.Equals(item.SubItems[1].Text, oldPath, StringComparison.OrdinalIgnoreCase))
                    {
                        item.Text = Path.GetFileName(newPath);
                        item.SubItems[1].Text = newPath;
                        UpdatePreview(item);
                        break;
                    }
                }
            }
        }

        private async Task<SeriesSearchResult?> ShowSeriesSearchDialogAsync(string initialQuery)
        {
            using var dialog = new Form
            {
                Text = "Buscar serie en TMDB",
                Size = new Size(560, 420),
                MinimumSize = new Size(460, 340),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.Sizable,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };

            var txtQuery = new TextBox
            {
                Text = initialQuery,
                Location = new Point(15, 15),
                Size = new Size(415, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var btnSearch = new Button
            {
                Text = "Buscar",
                Location = new Point(440, 13),
                Size = new Size(90, 29),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.FlatAppearance.BorderSize = 0;

            var lstResults = new ListBox
            {
                Location = new Point(15, 52),
                Size = new Size(515, 270),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            var btnSelect = new Button
            {
                Text = "Seleccionar",
                DialogResult = DialogResult.OK,
                Location = new Point(340, 334),
                Size = new Size(95, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnSelect.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Location = new Point(442, 334),
                Size = new Size(88, 32),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(229, 231, 235),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            List<SeriesSearchResult> currentResults = [];

            async Task RunSearchAsync()
            {
                string query = txtQuery.Text.Trim();
                if (string.IsNullOrEmpty(query))
                {
                    return;
                }

                btnSearch.Enabled = false;
                lstResults.Items.Clear();
                lstResults.Items.Add("Buscando...");

                currentResults = await _metadataService.SearchSeriesAsync(query);
                lstResults.Items.Clear();

                if (currentResults.Count == 0)
                {
                    lstResults.Items.Add("No se encontraron resultados.");
                    btnSelect.Enabled = false;
                }
                else
                {
                    foreach (SeriesSearchResult res in currentResults)
                    {
                        string year = res.FirstAirDate.Length >= 4 ? res.FirstAirDate[..4] : "N/A";
                        lstResults.Items.Add($"{res.Name} ({year}) — {res.OriginalName}");
                    }
                    lstResults.SelectedIndex = 0;
                    btnSelect.Enabled = true;
                }

                btnSearch.Enabled = true;
            }

            btnSearch.Click += async (_, _) => await RunSearchAsync();
            txtQuery.KeyDown += async (_, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.Handled = true;
                    args.SuppressKeyPress = true;
                    await RunSearchAsync();
                }
            };
            lstResults.SelectedIndexChanged += (_, _) =>
            {
                btnSelect.Enabled = lstResults.SelectedIndex >= 0 && lstResults.SelectedIndex < currentResults.Count;
            };
            lstResults.DoubleClick += (_, _) =>
            {
                if (btnSelect.Enabled)
                {
                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                }
            };

            dialog.Controls.AddRange([txtQuery, btnSearch, lstResults, btnSelect, btnCancel]);
            dialog.CancelButton = btnCancel;
            dialog.Shown += async (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(txtQuery.Text))
                {
                    await RunSearchAsync();
                }
            };

            if (dialog.ShowDialog(this) == DialogResult.OK &&
                lstResults.SelectedIndex >= 0 &&
                lstResults.SelectedIndex < currentResults.Count)
            {
                return currentResults[lstResults.SelectedIndex];
            }

            return null;
        }

        #endregion

        #region Validation Methods

        private void TxtNumerico_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtTemporada_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTemporada.Text) ||
                !int.TryParse(txtTemporada.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int temp) ||
                temp <= 0)
            {
                errorProvider.SetError(txtTemporada, "Ingrese un número de temporada válido (mayor que 0)");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtTemporada, string.Empty);
            }
        }

        private void TxtCapitulo_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCapitulo.Text) ||
                !int.TryParse(txtCapitulo.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int cap) ||
                cap <= 0)
            {
                errorProvider.SetError(txtCapitulo, "Ingrese un número de capítulo válido (mayor que 0)");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtCapitulo, string.Empty);
            }
        }

        private void TxtTitulo_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider.SetError(txtTitulo, "El nombre de la serie no puede estar vacío");
                e.Cancel = true;
            }
            else if (txtTitulo.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                errorProvider.SetError(txtTitulo, "El título contiene caracteres no válidos para un nombre de archivo");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtTitulo, string.Empty);
            }
        }

        private void TxtTituloEpisodio_Validating(object? sender, CancelEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTituloEpisodio.Text) &&
                txtTituloEpisodio.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                errorProvider.SetError(txtTituloEpisodio, "El título contiene caracteres no válidos para un nombre de archivo");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtTituloEpisodio, string.Empty);
            }
        }

        private void DetailField_TextChanged(object? sender, EventArgs e)
        {
            if (_suppressFieldEvents || listViewSeries.SelectedItems.Count == 0)
            {
                return;
            }

            UpdatePreview(listViewSeries.SelectedItems[0]);
        }

        #endregion

        #region Event Handlers

        private void ListViewSeries_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listViewSeries.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listViewSeries.SelectedItems[0];
                ChapterInfo? info = selectedItem.Tag as ChapterInfo ?? _filenameParser.Parse(selectedItem.Text);

                _suppressFieldEvents = true;
                try
                {
                    if (info != null)
                    {
                        if (!string.IsNullOrWhiteSpace(info.Title) && string.IsNullOrWhiteSpace(txtTitulo.Text))
                        {
                            txtTitulo.Text = info.Title;
                        }
                        if (info.Season > 0)
                        {
                            txtTemporada.Text = info.Season.ToString(CultureInfo.InvariantCulture);
                        }
                        if (info.Chapter > 0)
                        {
                            txtCapitulo.Text = info.Chapter.ToString(CultureInfo.InvariantCulture);
                        }
                    }

                    string episodeTitle = !string.IsNullOrWhiteSpace(selectedItem.SubItems[2].Text)
                        ? selectedItem.SubItems[2].Text
                        : (info?.EpisodeTitle ?? string.Empty);
                    txtTituloEpisodio.Text = episodeTitle;
                }
                finally
                {
                    _suppressFieldEvents = false;
                }

                UpdatePreview(selectedItem);
            }

            UpdateUIState();
        }

        private void ListViewSeries_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (e.Column == _lastColumnSorted)
            {
                _lastSortOrder = _lastSortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                _lastSortOrder = SortOrder.Ascending;
                _lastColumnSorted = e.Column;
            }

            listViewSeries.ListViewItemSorter = new ListViewItemComparer(e.Column, _lastSortOrder);
            listViewSeries.Sort();
            UpdateColumnHeaders(e.Column);
        }

        private void RadioMantener_CheckedChanged(object? sender, EventArgs e)
        {
            if (radioMantener.Checked)
            {
                _currentStrategy = _strategyFactory.CreateStrategy(RenameMode.Maintain);
                UpdateStatus("Modo: Mantener estructura - El número de capítulo se incrementará automáticamente");
                foreach (ListViewItem item in listViewSeries.Items)
                {
                    UpdatePreview(item);
                }
            }
        }

        private void RadioCambiar_CheckedChanged(object? sender, EventArgs e)
        {
            if (radioCambiar.Checked)
            {
                _currentStrategy = _strategyFactory.CreateStrategy(RenameMode.Change);
                UpdateStatus("Modo: Cambiar estructura - El número de capítulo se mantendrá igual");
                foreach (ListViewItem item in listViewSeries.Items)
                {
                    UpdatePreview(item);
                }
            }
        }

        private async void BtnGuardar_Click(object? sender, EventArgs e)
        {
            await RenombrarCapituloAsync();
        }

        private async void OnClickEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                await RenombrarCapituloAsync();
            }
        }

        private async void BtnGuardarTodo_Click(object? sender, EventArgs e)
        {
            await GuardarTodoAsync();
        }

        private async void BtnCargarCarpetas_Click(object? sender, EventArgs e)
        {
            await CargarCarpetasAsync();
        }

        private async void BtnUndo_Click(object? sender, EventArgs e)
        {
            try
            {
                IFileOperationCommand? command = await _commandManager.UndoAsync();
                if (command != null)
                {
                    ApplyPathUpdatesToListView(command.AffectedPaths);
                    UpdateStatus($"Deshecho: {command.Description}");
                }
                UpdateUIState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al deshacer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnRedo_Click(object? sender, EventArgs e)
        {
            try
            {
                IFileOperationCommand? command = await _commandManager.RedoAsync();
                if (command != null)
                {
                    ApplyPathUpdatesToListView(command.AffectedPaths);
                    UpdateStatus($"Rehecho: {command.Description}");
                }
                UpdateUIState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al rehacer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm(_metadataService, _metadataService.IsConfigured());
            if (settingsForm.ShowDialog(this) == DialogResult.OK && settingsForm.ApiKeyChanged)
            {
                string newKey = settingsForm.ApiKey ?? string.Empty;
                _metadataService.Configure(newKey);
                _settingsService.SaveTmdbApiKey(newKey);
                UpdateStatus(string.IsNullOrWhiteSpace(newKey)
                    ? "API Key de TMDB eliminada."
                    : "API Key de TMDB guardada y cifrada.");
            }
        }

        private async void BtnMetadata_Click(object? sender, EventArgs e)
        {
            if (!_metadataService.IsConfigured())
            {
                MessageBox.Show("Por favor configura la API Key de TMDB primero.", "Configuración requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BtnSettings_Click(sender, e);
                if (!_metadataService.IsConfigured())
                {
                    return;
                }
            }

            if (listViewSeries.Items.Count == 0)
            {
                MessageBox.Show("Carga archivos primero.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string initialQuery = !string.IsNullOrWhiteSpace(txtTitulo.Text)
                ? txtTitulo.Text.Trim()
                : (_filenameParser.Parse(listViewSeries.Items[0].Text)?.Title
                   ?? Path.GetFileNameWithoutExtension(listViewSeries.Items[0].Text));

            SeriesSearchResult? selectedSeries = await ShowSeriesSearchDialogAsync(initialQuery);
            if (selectedSeries == null)
            {
                return;
            }

            _suppressFieldEvents = true;
            txtTitulo.Text = selectedSeries.Name;
            _suppressFieldEvents = false;
            UpdateStatus($"Serie seleccionada: {selectedSeries.Name}");

            using var cts = new CancellationTokenSource();
            using var progressForm = new ProgressForm();
            progressForm.AttachCancellation(cts);
            progressForm.Show(this);

            int matched = 0;
            try
            {
                int total = listViewSeries.Items.Count;
                int current = 0;

                foreach (ListViewItem item in listViewSeries.Items)
                {
                    cts.Token.ThrowIfCancellationRequested();
                    current++;
                    string filename = item.Text;
                    progressForm.UpdateProgress(current, total, filename);

                    ChapterInfo? info = item.Tag as ChapterInfo ?? _filenameParser.Parse(filename);
                    string? epTitle = null;
                    int season = info?.Season ?? 0;
                    int episode = info?.Chapter ?? 0;

                    if (season > 0 && episode > 0)
                    {
                        epTitle = await _metadataService.GetEpisodeTitleAsync(selectedSeries.Id, season, episode, cts.Token);
                    }
                    else if (!string.IsNullOrWhiteSpace(info?.EpisodeTitle))
                    {
                        var found = await _metadataService.FindEpisodeByTitleAsync(selectedSeries.Id, info.EpisodeTitle, cts.Token);
                        if (found.HasValue)
                        {
                            season = found.Value.season;
                            episode = found.Value.episode;
                            epTitle = found.Value.title;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(epTitle))
                    {
                        matched++;
                        item.Tag = new ChapterInfo
                        {
                            Season = season > 0 ? season : 1,
                            Chapter = episode > 0 ? episode : 1,
                            Title = selectedSeries.Name,
                            EpisodeTitle = epTitle
                        };
                        while (item.SubItems.Count < 4)
                        {
                            item.SubItems.Add(string.Empty);
                        }
                        item.SubItems[2].Text = epTitle;
                    }

                    UpdatePreview(item);
                }

                UpdateStatus($"Metadatos TMDB completados ({matched}/{total} episodios encontrados).");
            }
            catch (OperationCanceledException)
            {
                UpdateStatus("Búsqueda en TMDB cancelada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar TMDB: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnAIAnalyze_Click(object? sender, EventArgs e)
        {
            if (listViewSeries.Items.Count == 0)
            {
                MessageBox.Show("Carga archivos primero.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool usingPython = _aiService is PythonAIService py && py.IsPythonAvailable();
            UpdateStatus(usingPython ? "Analizando con Python IA..." : "Analizando con parser local (Regex)...");

            using var cts = new CancellationTokenSource();
            using var progressForm = new ProgressForm();
            progressForm.AttachCancellation(cts);
            progressForm.Show(this);

            try
            {
                int total = listViewSeries.Items.Count;
                int current = 0;
                int detected = 0;

                foreach (ListViewItem item in listViewSeries.Items)
                {
                    cts.Token.ThrowIfCancellationRequested();
                    current++;
                    string filename = item.Text;
                    progressForm.UpdateProgress(current, total, $"Analizando: {filename}");

                    ChapterInfo? info = await _aiService.AnalyzeFilenameAsync(filename, cts.Token);
                    if (info != null)
                    {
                        detected++;
                        item.Tag = info;
                        while (item.SubItems.Count < 4)
                        {
                            item.SubItems.Add(string.Empty);
                        }
                        item.SubItems[2].Text = info.EpisodeTitle;

                        if (current == 1 && !string.IsNullOrWhiteSpace(info.Title) && string.IsNullOrWhiteSpace(txtTitulo.Text))
                        {
                            _suppressFieldEvents = true;
                            txtTitulo.Text = info.Title;
                            _suppressFieldEvents = false;
                        }
                    }

                    UpdatePreview(item);
                }

                string engine = usingPython ? "Python IA" : "Regex local";
                UpdateStatus($"Análisis completado ({engine}): {detected}/{total} archivos detectados.");
            }
            catch (OperationCanceledException)
            {
                UpdateStatus("Análisis cancelado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante el análisis: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
