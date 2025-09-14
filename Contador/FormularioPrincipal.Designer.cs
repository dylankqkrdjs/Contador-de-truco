namespace Contador
{
    partial class FormularioPrincipal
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
            label1 = new Label();
            button1 = new Button();
            arpapu = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)arpapu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Traditional Arabic", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(168, 30);
            label1.Name = "label1";
            label1.Size = new Size(409, 72);
            label1.TabIndex = 0;
            label1.Text = "Contador de puntos";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(273, 186);
            button1.Name = "button1";
            button1.Size = new Size(194, 73);
            button1.TabIndex = 1;
            button1.Text = "Crear partida";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // arpapu
            // 
            arpapu.Image = Properties.Resources.arpapu;
            arpapu.Location = new Point(12, 428);
            arpapu.Name = "arpapu";
            arpapu.Size = new Size(100, 50);
            arpapu.SizeMode = PictureBoxSizeMode.StretchImage;
            arpapu.TabIndex = 0;
            arpapu.TabStop = false;
            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 490);
            Controls.Add(arpapu);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "FormularioPrincipal";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)arpapu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private PictureBox arpapu;
    }
}
