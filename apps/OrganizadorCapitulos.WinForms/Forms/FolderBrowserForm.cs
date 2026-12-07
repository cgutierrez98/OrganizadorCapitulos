namespace OrganizadorCapitulos.WinForms.UI.Forms
{
    public partial class FolderBrowserForm : Form
    {
        private static readonly EnumerationOptions SubdirEnumerationOptions = new()
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System
        };

        private bool _isSingleSelectionMode;

        public List<string> SelectedFolders { get; } = [];

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool IsSingleSelectionMode
        {
            get => _isSingleSelectionMode;
            set
            {
                _isSingleSelectionMode = value;
                UpdateSelectionStatus();
            }
        }

        public FolderBrowserForm()
        {
            InitializeComponent();
            InitializeTreeView();
            UpdateSelectionStatus();
        }

        private void InitializeTreeView()
        {
            treeViewFolders.CheckBoxes = true;

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    TreeNode driveNode = new(drive.Name) { Tag = drive.Name };
                    treeViewFolders.Nodes.Add(driveNode);
                    LoadSubdirectories(driveNode);
                }
            }
        }

        private void LoadSubdirectories(TreeNode parentNode)
        {
            try
            {
                if (parentNode.Tag is not string path || string.IsNullOrEmpty(path))
                {
                    return;
                }

                parentNode.Nodes.Clear();
                foreach (string directory in Directory.EnumerateDirectories(path, "*", SubdirEnumerationOptions))
                {
                    TreeNode dirNode = new(Path.GetFileName(directory)) { Tag = directory };
                    parentNode.Nodes.Add(dirNode);

                    if (HasAccessibleSubdirectories(directory))
                    {
                        dirNode.Nodes.Add(new TreeNode("..."));
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Ignorar directorios sin acceso
            }
            catch (Exception ex) when (ex is IOException or DirectoryNotFoundException)
            {
                lblStatus.Text = $"No se pudo leer '{parentNode.Text}': {ex.Message}";
            }
        }

        private static bool HasAccessibleSubdirectories(string path)
        {
            try
            {
                return Directory.EnumerateDirectories(path, "*", SubdirEnumerationOptions).Any();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or DirectoryNotFoundException)
            {
                return false;
            }
        }

        private void TreeViewFolders_AfterCheck(object? sender, TreeViewEventArgs e)
        {
            treeViewFolders.AfterCheck -= TreeViewFolders_AfterCheck;

            try
            {
                if (e.Node == null)
                {
                    return;
                }

                if (_isSingleSelectionMode && e.Node.Checked)
                {
                    UncheckOtherNodes(treeViewFolders.Nodes, e.Node);
                    SelectedFolders.Clear();
                }

                string? tag = e.Node.Tag?.ToString();
                if (tag != null)
                {
                    if (e.Node.Checked)
                    {
                        if (!SelectedFolders.Contains(tag, StringComparer.OrdinalIgnoreCase))
                        {
                            SelectedFolders.Add(tag);
                        }
                    }
                    else
                    {
                        SelectedFolders.RemoveAll(f => string.Equals(f, tag, StringComparison.OrdinalIgnoreCase));
                    }
                }

                UpdateSelectionStatus();
            }
            finally
            {
                treeViewFolders.AfterCheck += TreeViewFolders_AfterCheck;
            }
        }

        private void UpdateSelectionStatus()
        {
            if (lblStatus == null)
            {
                return;
            }

            int selectedCount = SelectedFolders.Count;
            lblStatus.Text = _isSingleSelectionMode
                ? (selectedCount > 0 ? "Carpeta seleccionada" : "Ninguna carpeta seleccionada")
                : $"{selectedCount} carpetas seleccionadas";
        }

        private static void UncheckOtherNodes(TreeNodeCollection nodes, TreeNode current)
        {
            foreach (TreeNode node in nodes)
            {
                if (node != current && node.Checked)
                {
                    node.Checked = false;
                }
                UncheckOtherNodes(node.Nodes, current);
            }
        }

        private void TreeViewFolders_BeforeExpand(object? sender, TreeViewCancelEventArgs e)
        {
            if (e.Node != null && e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "...")
            {
                e.Node.Nodes.Clear();
                LoadSubdirectories(e.Node);
            }
        }

        private void BtnAceptar_Click(object? sender, EventArgs e)
        {
            if (SelectedFolders.Count == 0)
            {
                MessageBox.Show("Por favor seleccione al menos una carpeta.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isSingleSelectionMode && SelectedFolders.Count > 1)
            {
                MessageBox.Show("Por favor seleccione solo una carpeta destino.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnExpandAll_Click(object? sender, EventArgs e)
        {
            treeViewFolders.BeginUpdate();
            try
            {
                foreach (TreeNode node in treeViewFolders.Nodes)
                {
                    node.Expand();
                }
            }
            finally
            {
                treeViewFolders.EndUpdate();
            }
        }

        private void BtnCollapseAll_Click(object? sender, EventArgs e)
        {
            treeViewFolders.BeginUpdate();
            try
            {
                treeViewFolders.CollapseAll();
            }
            finally
            {
                treeViewFolders.EndUpdate();
            }
        }
    }
}
