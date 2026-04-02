namespace aplicatiiClienti
{
    partial class FormMagazin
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
            this.flowInot = new System.Windows.Forms.FlowLayoutPanel();
            this.flowCiclism = new System.Windows.Forms.FlowLayoutPanel();
            this.flowFotbal = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // flowInot
            // 
            this.flowInot.AutoScroll = true;
            this.flowInot.Location = new System.Drawing.Point(46, 39);
            this.flowInot.Name = "flowInot";
            this.flowInot.Size = new System.Drawing.Size(273, 111);
            this.flowInot.TabIndex = 0;
            // 
            // flowCiclism
            // 
            this.flowCiclism.AutoScroll = true;
            this.flowCiclism.Location = new System.Drawing.Point(46, 181);
            this.flowCiclism.Name = "flowCiclism";
            this.flowCiclism.Size = new System.Drawing.Size(273, 111);
            this.flowCiclism.TabIndex = 1;
            // 
            // flowFotbal
            // 
            this.flowFotbal.AutoScroll = true;
            this.flowFotbal.Location = new System.Drawing.Point(46, 327);
            this.flowFotbal.Name = "flowFotbal";
            this.flowFotbal.Size = new System.Drawing.Size(273, 111);
            this.flowFotbal.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Inot";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ciclism";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 308);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Fotbal";
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Location = new System.Drawing.Point(404, 39);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(363, 285);
            this.propertyGrid1.TabIndex = 5;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(404, 356);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(138, 36);
            this.btnAdauga.TabIndex = 6;
            this.btnAdauga.Text = "Adauga echip";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(629, 356);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(138, 36);
            this.btnSterge.TabIndex = 7;
            this.btnSterge.Text = "Sterge echip";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // FormMagazin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.propertyGrid1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.flowFotbal);
            this.Controls.Add(this.flowCiclism);
            this.Controls.Add(this.flowInot);
            this.Name = "FormMagazin";
            this.Text = "FormMagazin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowInot;
        private System.Windows.Forms.FlowLayoutPanel flowCiclism;
        private System.Windows.Forms.FlowLayoutPanel flowFotbal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnSterge;
    }
}