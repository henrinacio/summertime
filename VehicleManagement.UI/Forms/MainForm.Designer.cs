namespace VehicleManagement.UI.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            brandsButton = new Button();
            menuFlowPanel = new FlowLayoutPanel();
            vehiclesButton = new Button();
            menuPanel = new Panel();
            contentPanel = new Panel();
            menuFlowPanel.SuspendLayout();
            menuPanel.SuspendLayout();
            SuspendLayout();
            // 
            // brandsButton
            // 
            brandsButton.Location = new Point(3, 3);
            brandsButton.Name = "brandsButton";
            brandsButton.Size = new Size(140, 36);
            brandsButton.TabIndex = 1;
            brandsButton.Text = "Marcas";
            brandsButton.UseVisualStyleBackColor = true;
            brandsButton.Click += OnBrandsButtonClick;
            // 
            // menuFlowPanel
            // 
            menuFlowPanel.Anchor = AnchorStyles.None;
            menuFlowPanel.AutoSize = true;
            menuFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            menuFlowPanel.Controls.Add(brandsButton);
            menuFlowPanel.Controls.Add(vehiclesButton);
            menuFlowPanel.Location = new Point(245, 4);
            menuFlowPanel.Name = "menuFlowPanel";
            menuFlowPanel.Size = new Size(292, 42);
            menuFlowPanel.TabIndex = 3;
            menuFlowPanel.WrapContents = false;
            // 
            // vehiclesButton
            // 
            vehiclesButton.Location = new Point(149, 3);
            vehiclesButton.Name = "vehiclesButton";
            vehiclesButton.Size = new Size(140, 36);
            vehiclesButton.TabIndex = 2;
            vehiclesButton.Text = "Veículos";
            vehiclesButton.UseVisualStyleBackColor = true;
            vehiclesButton.Click += OnVehiclesButtonClick;
            // 
            // menuPanel
            // 
            menuPanel.Controls.Add(menuFlowPanel);
            menuPanel.Dock = DockStyle.Top;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(782, 50);
            menuPanel.TabIndex = 2;
            // 
            // contentPanel
            // 
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 50);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(782, 503);
            contentPanel.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(contentPanel);
            Controls.Add(menuPanel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciamento de Veículos";
            menuFlowPanel.ResumeLayout(false);
            menuPanel.ResumeLayout(false);
            menuPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button brandsButton;
        private FlowLayoutPanel menuFlowPanel;
        private Panel menuPanel;
        private Button vehiclesButton;
        private Panel contentPanel;
    }
}
