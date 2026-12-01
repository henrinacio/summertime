namespace VehicleManagement.UI.Forms
{
    partial class VehicleEditForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mainLayout = new TableLayoutPanel();
            titleLabel = new Label();
            typeLabel = new Label();
            licensePlateLabel = new Label();
            modelLabel = new Label();
            yearLabel = new Label();
            specificLabel = new Label();
            brandComboBox = new ComboBox();
            typeComboBox = new ComboBox();
            licensePlateTextBox = new TextBox();
            modelTextBox = new TextBox();
            yearNumericUpDown = new NumericUpDown();
            specificNumericUpDown = new NumericUpDown();
            brandLabel = new Label();
            buttonsPanel = new FlowLayoutPanel();
            cancelButton = new Button();
            saveButton = new Button();
            mainLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)yearNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)specificNumericUpDown).BeginInit();
            buttonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 2;
            mainLayout.ColumnStyles.Add(new ColumnStyle());
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(titleLabel, 0, 0);
            mainLayout.Controls.Add(typeLabel, 0, 2);
            mainLayout.Controls.Add(licensePlateLabel, 0, 3);
            mainLayout.Controls.Add(modelLabel, 0, 4);
            mainLayout.Controls.Add(yearLabel, 0, 5);
            mainLayout.Controls.Add(specificLabel, 0, 6);
            mainLayout.Controls.Add(brandComboBox, 1, 1);
            mainLayout.Controls.Add(typeComboBox, 1, 2);
            mainLayout.Controls.Add(licensePlateTextBox, 1, 3);
            mainLayout.Controls.Add(modelTextBox, 1, 4);
            mainLayout.Controls.Add(yearNumericUpDown, 1, 5);
            mainLayout.Controls.Add(specificNumericUpDown, 1, 6);
            mainLayout.Controls.Add(brandLabel, 0, 1);
            mainLayout.Controls.Add(buttonsPanel, 1, 7);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(12, 12);
            mainLayout.Name = "mainLayout";
            mainLayout.RowCount = 8;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(418, 329);
            mainLayout.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            mainLayout.SetColumnSpan(titleLabel, 2);
            titleLabel.Location = new Point(3, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(71, 20);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "titleLabel";
            // 
            // typeLabel
            // 
            typeLabel.Anchor = AnchorStyles.Left;
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(3, 84);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(39, 20);
            typeLabel.TabIndex = 2;
            typeLabel.Text = "Tipo";
            // 
            // licensePlateLabel
            // 
            licensePlateLabel.Anchor = AnchorStyles.Left;
            licensePlateLabel.AutoSize = true;
            licensePlateLabel.Location = new Point(3, 120);
            licensePlateLabel.Name = "licensePlateLabel";
            licensePlateLabel.Size = new Size(44, 20);
            licensePlateLabel.TabIndex = 3;
            licensePlateLabel.Text = "Placa";
            // 
            // modelLabel
            // 
            modelLabel.Anchor = AnchorStyles.Left;
            modelLabel.AutoSize = true;
            modelLabel.Location = new Point(3, 156);
            modelLabel.Name = "modelLabel";
            modelLabel.Size = new Size(61, 20);
            modelLabel.TabIndex = 4;
            modelLabel.Text = "Modelo";
            // 
            // yearLabel
            // 
            yearLabel.Anchor = AnchorStyles.Left;
            yearLabel.AutoSize = true;
            yearLabel.Location = new Point(3, 192);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new Size(36, 20);
            yearLabel.TabIndex = 5;
            yearLabel.Text = "Ano";
            // 
            // specificLabel
            // 
            specificLabel.Anchor = AnchorStyles.Left;
            specificLabel.AutoSize = true;
            specificLabel.Location = new Point(3, 228);
            specificLabel.Name = "specificLabel";
            specificLabel.Size = new Size(95, 20);
            specificLabel.TabIndex = 6;
            specificLabel.Text = "specificLabel";
            // 
            // brandComboBox
            // 
            brandComboBox.Dock = DockStyle.Fill;
            brandComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            brandComboBox.FormattingEnabled = true;
            brandComboBox.Location = new Point(104, 43);
            brandComboBox.Name = "brandComboBox";
            brandComboBox.Size = new Size(311, 28);
            brandComboBox.TabIndex = 7;
            // 
            // typeComboBox
            // 
            typeComboBox.Dock = DockStyle.Fill;
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Location = new Point(104, 79);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(311, 28);
            typeComboBox.TabIndex = 8;
            typeComboBox.SelectedIndexChanged += OnTypeSelectedIndexChanged;
            // 
            // licensePlateTextBox
            // 
            licensePlateTextBox.CharacterCasing = CharacterCasing.Upper;
            licensePlateTextBox.Dock = DockStyle.Fill;
            licensePlateTextBox.Location = new Point(104, 115);
            licensePlateTextBox.MaxLength = 8;
            licensePlateTextBox.Name = "licensePlateTextBox";
            licensePlateTextBox.Size = new Size(311, 27);
            licensePlateTextBox.TabIndex = 9;
            // 
            // modelTextBox
            // 
            modelTextBox.Dock = DockStyle.Fill;
            modelTextBox.Location = new Point(104, 151);
            modelTextBox.MaxLength = 100;
            modelTextBox.Name = "modelTextBox";
            modelTextBox.Size = new Size(311, 27);
            modelTextBox.TabIndex = 10;
            // 
            // yearNumericUpDown
            // 
            yearNumericUpDown.Dock = DockStyle.Fill;
            yearNumericUpDown.Location = new Point(104, 187);
            yearNumericUpDown.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            yearNumericUpDown.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            yearNumericUpDown.Name = "yearNumericUpDown";
            yearNumericUpDown.Size = new Size(311, 27);
            yearNumericUpDown.TabIndex = 11;
            yearNumericUpDown.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            // 
            // specificNumericUpDown
            // 
            specificNumericUpDown.Dock = DockStyle.Fill;
            specificNumericUpDown.Location = new Point(104, 223);
            specificNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            specificNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            specificNumericUpDown.Name = "specificNumericUpDown";
            specificNumericUpDown.Size = new Size(311, 27);
            specificNumericUpDown.TabIndex = 12;
            specificNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // brandLabel
            // 
            brandLabel.Anchor = AnchorStyles.Left;
            brandLabel.AutoSize = true;
            brandLabel.Location = new Point(3, 48);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new Size(50, 20);
            brandLabel.TabIndex = 13;
            brandLabel.Text = "Marca";
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(cancelButton);
            buttonsPanel.Controls.Add(saveButton);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonsPanel.Location = new Point(104, 259);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(311, 67);
            buttonsPanel.TabIndex = 14;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(208, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 30);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "Cancelar";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(102, 3);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 30);
            saveButton.TabIndex = 1;
            saveButton.Text = "Salvar";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += OnSaveButtonClick;
            // 
            // VehicleEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 353);
            Controls.Add(mainLayout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VehicleEditForm";
            Padding = new Padding(12);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VehicleEditForm";
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)yearNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)specificNumericUpDown).EndInit();
            buttonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private Label titleLabel;
        private Label typeLabel;
        private Label licensePlateLabel;
        private Label modelLabel;
        private Label yearLabel;
        private Label specificLabel;
        private ComboBox brandComboBox;
        private ComboBox typeComboBox;
        private TextBox licensePlateTextBox;
        private TextBox modelTextBox;
        private NumericUpDown yearNumericUpDown;
        private NumericUpDown specificNumericUpDown;
        private Label brandLabel;
        private FlowLayoutPanel buttonsPanel;
        private Button cancelButton;
        private Button saveButton;
    }
}