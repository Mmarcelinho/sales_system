namespace SalesSystem.WinForms.Forms
{
    partial class MainForm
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
            btnClients = new Button();
            btnProducts = new Button();
            SuspendLayout();
            // 
            // btnClients
            // 
            btnClients.BackColor = SystemColors.Info;
            btnClients.Location = new Point(21, 29);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(280, 91);
            btnClients.TabIndex = 0;
            btnClients.Text = "Clientes";
            btnClients.UseVisualStyleBackColor = false;
            btnClients.Click += btnClients_Click;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = SystemColors.Info;
            btnProducts.Location = new Point(21, 148);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(280, 91);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Produtos";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnProducts);
            Controls.Add(btnClients);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClients;
        private Button btnProducts;
    }
}