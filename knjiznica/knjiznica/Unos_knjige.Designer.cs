namespace knjiznica
{
    partial class Unos_knjige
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
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxNazivknjige = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxImeautora = new System.Windows.Forms.TextBox();
            this.textBoxGodinaizdanja = new System.Windows.Forms.TextBox();
            this.textBoxSBN = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(301, 330);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "Spremi";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(241, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Naziv knjige:";
            // 
            // textBoxNazivknjige
            // 
            this.textBoxNazivknjige.Location = new System.Drawing.Point(348, 113);
            this.textBoxNazivknjige.Name = "textBoxNazivknjige";
            this.textBoxNazivknjige.Size = new System.Drawing.Size(100, 20);
            this.textBoxNazivknjige.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Ime autora:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(244, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Godina izdanja:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(244, 235);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "SBN:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(391, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(399, 235);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 13);
            this.label6.TabIndex = 10;
            // 
            // textBoxImeautora
            // 
            this.textBoxImeautora.Location = new System.Drawing.Point(348, 160);
            this.textBoxImeautora.Name = "textBoxImeautora";
            this.textBoxImeautora.Size = new System.Drawing.Size(100, 20);
            this.textBoxImeautora.TabIndex = 11;
            // 
            // textBoxGodinaizdanja
            // 
            this.textBoxGodinaizdanja.Location = new System.Drawing.Point(350, 200);
            this.textBoxGodinaizdanja.Name = "textBoxGodinaizdanja";
            this.textBoxGodinaizdanja.Size = new System.Drawing.Size(100, 20);
            this.textBoxGodinaizdanja.TabIndex = 12;
            // 
            // textBoxSBN
            // 
            this.textBoxSBN.Location = new System.Drawing.Point(348, 235);
            this.textBoxSBN.Name = "textBoxSBN";
            this.textBoxSBN.Size = new System.Drawing.Size(100, 20);
            this.textBoxSBN.TabIndex = 13;
            this.textBoxSBN.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // Unos_knjige
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxSBN);
            this.Controls.Add(this.textBoxGodinaizdanja);
            this.Controls.Add(this.textBoxImeautora);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxNazivknjige);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Name = "Unos_knjige";
            this.Text = "Unos_knjige";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxNazivknjige;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxImeautora;
        private System.Windows.Forms.TextBox textBoxGodinaizdanja;
        private System.Windows.Forms.TextBox textBoxSBN;
    }
}