namespace VehicleManagement.UI.Views
{
    partial class BrandsView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            brandsGrid = new DataGridView();
            addButton = new Button();
            nameTextBox = new TextBox();
            topPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            nameLabel = new Label();
            idColumn = new DataGridViewTextBoxColumn();
            nameColumn = new DataGridViewTextBoxColumn();
            editColumn = new DataGridViewButtonColumn();
            deleteColumn = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)brandsGrid).BeginInit();
            topPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // brandsGrid
            // 
            brandsGrid.AllowUserToAddRows = false;
            brandsGrid.AllowUserToDeleteRows = false;
            brandsGrid.AllowUserToResizeRows = false;
            brandsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            brandsGrid.ColumnHeadersHeight = 32;
            brandsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            brandsGrid.Columns.AddRange(new DataGridViewColumn[] { idColumn, nameColumn, editColumn, deleteColumn });
            brandsGrid.Dock = DockStyle.Fill;
            brandsGrid.Location = new Point(0, 60);
            brandsGrid.MultiSelect = false;
            brandsGrid.Name = "brandsGrid";
            brandsGrid.ReadOnly = true;
            brandsGrid.RowHeadersVisible = false;
            brandsGrid.RowHeadersWidth = 51;
            brandsGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            brandsGrid.RowTemplate.Height = 32;
            brandsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            brandsGrid.Size = new Size(700, 390);
            brandsGrid.TabIndex = 2;
            brandsGrid.CellContentClick += OnGridCellContentClick;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Right;
            addButton.AutoSize = true;
            addButton.Location = new Point(580, 6);
            addButton.Margin = new Padding(6);
            addButton.Name = "addButton";
            addButton.Size = new Size(94, 28);
            addButton.TabIndex = 2;
            addButton.Text = "Adicionar";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += OnAddButtonClick;
            // 
            // nameTextBox
            // 
            nameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nameTextBox.Location = new Point(68, 6);
            nameTextBox.Margin = new Padding(6);
            nameTextBox.MaxLength = 100;
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(500, 27);
            nameTextBox.TabIndex = 1;
            nameTextBox.KeyDown += OnNameTextBoxKeyDown;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(tableLayoutPanel1);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(10);
            topPanel.Size = new Size(700, 60);
            topPanel.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(nameLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(nameTextBox, 1, 0);
            tableLayoutPanel1.Controls.Add(addButton, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 10);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(680, 40);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // nameLabel
            // 
            nameLabel.Anchor = AnchorStyles.Left;
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(6, 10);
            nameLabel.Margin = new Padding(6);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(50, 20);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Nome";
            // 
            // idColumn
            // 
            idColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            idColumn.DataPropertyName = "Id";
            idColumn.Frozen = true;
            idColumn.HeaderText = "Código";
            idColumn.MinimumWidth = 6;
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            idColumn.Resizable = DataGridViewTriState.False;
            idColumn.Width = 80;
            // 
            // nameColumn
            // 
            nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nameColumn.DataPropertyName = "Name";
            nameColumn.HeaderText = "Nome";
            nameColumn.MinimumWidth = 6;
            nameColumn.Name = "nameColumn";
            nameColumn.ReadOnly = true;
            // 
            // editColumn
            // 
            editColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            editColumn.HeaderText = "";
            editColumn.MinimumWidth = 6;
            editColumn.Name = "editColumn";
            editColumn.ReadOnly = true;
            editColumn.Resizable = DataGridViewTriState.False;
            editColumn.Text = "Editar";
            editColumn.UseColumnTextForButtonValue = true;
            editColumn.Width = 90;
            // 
            // deleteColumn
            // 
            deleteColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            deleteColumn.HeaderText = "";
            deleteColumn.MinimumWidth = 6;
            deleteColumn.Name = "deleteColumn";
            deleteColumn.ReadOnly = true;
            deleteColumn.Resizable = DataGridViewTriState.False;
            deleteColumn.Text = "Excluir";
            deleteColumn.UseColumnTextForButtonValue = true;
            deleteColumn.Width = 90;
            // 
            // BrandsView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(brandsGrid);
            Controls.Add(topPanel);
            Name = "BrandsView";
            Size = new Size(700, 450);
            ((System.ComponentModel.ISupportInitialize)brandsGrid).EndInit();
            topPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView brandsGrid;
        private Button addButton;
        private TextBox nameTextBox;
        private Panel topPanel;
        private Label nameLabel;
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewButtonColumn editColumn;
        private DataGridViewButtonColumn deleteColumn;
    }
}
