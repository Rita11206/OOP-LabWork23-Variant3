namespace GraphApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnPlot = new System.Windows.Forms.Button();
            this.picGraph = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).BeginInit();
            this.SuspendLayout();

            // lblA
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(10, 15);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(71, 13);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "Параметр a:";

            // txtA
            this.txtA.Location = new System.Drawing.Point(85, 12);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(50, 20);
            this.txtA.TabIndex = 1;
            this.txtA.Text = "2";

            // lblB
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(145, 15);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(71, 13);
            this.lblB.TabIndex = 2;
            this.lblB.Text = "Параметр b:";

            // txtB
            this.txtB.Location = new System.Drawing.Point(220, 12);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(50, 20);
            this.txtB.TabIndex = 3;
            this.txtB.Text = "2";

            // btnPlot
            this.btnPlot.Location = new System.Drawing.Point(285, 10);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(130, 23);
            this.btnPlot.TabIndex = 4;
            this.btnPlot.Text = "Побудувати графік";
            this.btnPlot.UseVisualStyleBackColor = true;
            this.btnPlot.Click += new System.EventHandler(this.BtnPlot_Click);

            // picGraph
            this.picGraph.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picGraph.BackColor = System.Drawing.Color.White;
            this.picGraph.Location = new System.Drawing.Point(12, 45);
            this.picGraph.Name = "picGraph";
            this.picGraph.Size = new System.Drawing.Size(760, 500);
            this.picGraph.TabIndex = 5;
            this.picGraph.TabStop = false;
            this.picGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.PicGraph_Paint);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.picGraph);
            this.Controls.Add(this.btnPlot);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblA);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторна робота 23 - Варіант 3";
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.PictureBox picGraph;
    }
}