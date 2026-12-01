namespace VehicleManagement.UI.Views
{
    partial class VehiclesView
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
            topPanel = new Panel();
            addButton = new Button();
            vehiclesGrid = new DataGridView();
            idColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            brandColumn = new DataGridViewTextBoxColumn();
            modelColumn = new DataGridViewTextBoxColumn();
            yearColumn = new DataGridViewTextBoxColumn();
            licensePlateColumn = new DataGridViewTextBoxColumn();
            editColumn = new DataGridViewButtonColumn();
            deleteColumn = new DataGridViewButtonColumn();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vehiclesGrid).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.Controls.Add(addButton);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(900, 50);
            topPanel.TabIndex = 0;
            // 
            // addButton
            // 
            addButton.AutoSize = true;
            addButton.Dock = DockStyle.Left;
            addButton.Location = new Point(0, 0);
            addButton.Name = "addButton";
            addButton.Size = new Size(171, 50);
            addButton.TabIndex = 0;
            addButton.Text = "Adicionar novo veículo";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += OnAddButtonClick;
            // 
            // vehiclesGrid
            // 
            vehiclesGrid.AllowUserToAddRows = false;
            vehiclesGrid.AllowUserToDeleteRows = false;
            vehiclesGrid.AllowUserToResizeColumns = false;
            vehiclesGrid.AllowUserToResizeRows = false;
            vehiclesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            vehiclesGrid.Columns.AddRange(new DataGridViewColumn[] { idColumn, typeColumn, brandColumn, modelColumn, yearColumn, licensePlateColumn, editColumn, deleteColumn });
            vehiclesGrid.Dock = DockStyle.Fill;
            vehiclesGrid.Location = new Point(0, 50);
            vehiclesGrid.MultiSelect = false;
            vehiclesGrid.Name = "vehiclesGrid";
            vehiclesGrid.ReadOnly = true;
            vehiclesGrid.RowHeadersVisible = false;
            vehiclesGrid.RowHeadersWidth = 51;
            vehiclesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            vehiclesGrid.Size = new Size(900, 450);
            vehiclesGrid.TabIndex = 1;
            vehiclesGrid.CellContentClick += OnGridCellContentClick;
            vehiclesGrid.CellFormatting += OnGridCellFormatting;
            // 
            // idColumn
            // 
            idColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            idColumn.DataPropertyName = "Id";
            idColumn.HeaderText = "Código";
            idColumn.MinimumWidth = 6;
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            idColumn.Resizable = DataGridViewTriState.False;
            idColumn.Width = 70;
            // 
            // typeColumn
            // 
            typeColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            typeColumn.HeaderText = "Tipo";
            typeColumn.MinimumWidth = 6;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            typeColumn.Resizable = DataGridViewTriState.False;
            typeColumn.Width = 125;
            // 
            // brandColumn
            // 
            brandColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            brandColumn.HeaderText = "Marca";
            brandColumn.MinimumWidth = 100;
            brandColumn.Name = "brandColumn";
            brandColumn.ReadOnly = true;
            // 
            // modelColumn
            // 
            modelColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            modelColumn.DataPropertyName = "Model";
            modelColumn.HeaderText = "Modelo";
            modelColumn.MinimumWidth = 100;
            modelColumn.Name = "modelColumn";
            modelColumn.ReadOnly = true;
            // 
            // yearColumn
            // 
            yearColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            yearColumn.DataPropertyName = "Year";
            yearColumn.HeaderText = "Ano";
            yearColumn.MinimumWidth = 6;
            yearColumn.Name = "yearColumn";
            yearColumn.ReadOnly = true;
            yearColumn.Resizable = DataGridViewTriState.False;
            yearColumn.Width = 70;
            // 
            // licensePlateColumn
            // 
            licensePlateColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            licensePlateColumn.DataPropertyName = "LicensePlate";
            licensePlateColumn.HeaderText = "Placa";
            licensePlateColumn.MinimumWidth = 6;
            licensePlateColumn.Name = "licensePlateColumn";
            licensePlateColumn.ReadOnly = true;
            licensePlateColumn.Resizable = DataGridViewTriState.False;
            licensePlateColumn.Width = 125;
            // 
            // editColumn
            // 
            editColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            editColumn.HeaderText = "";
            editColumn.MinimumWidth = 90;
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
            deleteColumn.MinimumWidth = 90;
            deleteColumn.Name = "deleteColumn";
            deleteColumn.ReadOnly = true;
            deleteColumn.Resizable = DataGridViewTriState.False;
            deleteColumn.Text = "Excluir";
            deleteColumn.UseColumnTextForButtonValue = true;
            deleteColumn.Width = 90;
            // 
            // VehiclesView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(vehiclesGrid);
            Controls.Add(topPanel);
            Name = "VehiclesView";
            Size = new Size(900, 500);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)vehiclesGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Button addButton;
        private DataGridView vehiclesGrid;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn brandColumn;
        private DataGridViewTextBoxColumn modelColumn;
        private DataGridViewTextBoxColumn yearColumn;
        private DataGridViewTextBoxColumn licensePlateColumn;
        private DataGridViewButtonColumn editColumn;
        private DataGridViewButtonColumn deleteColumn;
    }
}
