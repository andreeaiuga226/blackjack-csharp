namespace Joc_21
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        ///  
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
            btnStart = new Button();
            btnTrage = new Button();
            btnStai = new Button();
            lblJucator = new Label();
            lblDealer = new Label();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(489, 39);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start Joc";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnTrage
            // 
            btnTrage.Location = new Point(319, 148);
            btnTrage.Name = "btnTrage";
            btnTrage.Size = new Size(155, 29);
            btnTrage.TabIndex = 1;
            btnTrage.Text = "Mai iau o carte";
            btnTrage.UseVisualStyleBackColor = true;
            btnTrage.Click += btnTrage_Click;
            // 
            // btnStai
            // 
            btnStai.Location = new Point(655, 148);
            btnStai.Name = "btnStai";
            btnStai.Size = new Size(94, 29);
            btnStai.TabIndex = 2;
            btnStai.Text = "Stai";
            btnStai.UseVisualStyleBackColor = true;
            btnStai.Click += btnStai_Click;
            // 
            // lblJucator
            // 
            lblJucator.AutoSize = true;
            lblJucator.Location = new Point(643, 373);
            lblJucator.Name = "lblJucator";
            lblJucator.Size = new Size(50, 20);
            lblJucator.TabIndex = 3;
            lblJucator.Text = "label1";
            // 
            // lblDealer
            // 
            lblDealer.AutoSize = true;
            lblDealer.Location = new Point(643, 292);
            lblDealer.Name = "lblDealer";
            lblDealer.Size = new Size(50, 20);
            lblDealer.TabIndex = 4;
            lblDealer.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDealer);
            Controls.Add(lblJucator);
            Controls.Add(btnStai);
            Controls.Add(btnTrage);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnTrage;
        private Button btnStai;
        private Label lblJucator;
        private Label lblDealer;
    }
}
