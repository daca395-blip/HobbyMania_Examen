namespace HobbyMania_Examen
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pbDisplay = new System.Windows.Forms.PictureBox();
            this.lblTipus = new System.Windows.Forms.Label();
            this.btnCarregar = new System.Windows.Forms.Button();
            this.btnGris1 = new System.Windows.Forms.Button();
            this.btnSuavitzat1 = new System.Windows.Forms.Button();
            this.btnSegmentacio1 = new System.Windows.Forms.Button();
            this.btnContorn1 = new System.Windows.Forms.Button();
            this.btnAfegir1 = new System.Windows.Forms.Button();
            this.tbCerca1 = new System.Windows.Forms.TextBox();
            this.btnInforme1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDisplay)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(413, 30);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(288, 204);
            this.dataGridView1.TabIndex = 0;
            // 
            // pbDisplay
            // 
            this.pbDisplay.Location = new System.Drawing.Point(27, 30);
            this.pbDisplay.Name = "pbDisplay";
            this.pbDisplay.Size = new System.Drawing.Size(294, 204);
            this.pbDisplay.TabIndex = 1;
            this.pbDisplay.TabStop = false;
            // 
            // lblTipus
            // 
            this.lblTipus.AutoSize = true;
            this.lblTipus.Location = new System.Drawing.Point(262, 341);
            this.lblTipus.Name = "lblTipus";
            this.lblTipus.Size = new System.Drawing.Size(35, 13);
            this.lblTipus.TabIndex = 2;
            this.lblTipus.Text = "label1";
            // 
            // btnCarregar
            // 
            this.btnCarregar.Location = new System.Drawing.Point(27, 268);
            this.btnCarregar.Name = "btnCarregar";
            this.btnCarregar.Size = new System.Drawing.Size(75, 23);
            this.btnCarregar.TabIndex = 3;
            this.btnCarregar.Text = "Carregar";
            this.btnCarregar.UseVisualStyleBackColor = true;
            this.btnCarregar.Click += new System.EventHandler(this.btnCarregar_Click);
            // 
            // btnGris1
            // 
            this.btnGris1.Location = new System.Drawing.Point(139, 268);
            this.btnGris1.Name = "btnGris1";
            this.btnGris1.Size = new System.Drawing.Size(75, 23);
            this.btnGris1.TabIndex = 4;
            this.btnGris1.Text = "Gris";
            this.btnGris1.UseVisualStyleBackColor = true;
            this.btnGris1.Click += new System.EventHandler(this.btnGris1_Click);
            // 
            // btnSuavitzat1
            // 
            this.btnSuavitzat1.Location = new System.Drawing.Point(139, 318);
            this.btnSuavitzat1.Name = "btnSuavitzat1";
            this.btnSuavitzat1.Size = new System.Drawing.Size(75, 23);
            this.btnSuavitzat1.TabIndex = 5;
            this.btnSuavitzat1.Text = "Suavitzat";
            this.btnSuavitzat1.UseVisualStyleBackColor = true;
            this.btnSuavitzat1.Click += new System.EventHandler(this.btnSuavitzat1_Click);
            // 
            // btnSegmentacio1
            // 
            this.btnSegmentacio1.Location = new System.Drawing.Point(139, 372);
            this.btnSegmentacio1.Name = "btnSegmentacio1";
            this.btnSegmentacio1.Size = new System.Drawing.Size(75, 23);
            this.btnSegmentacio1.TabIndex = 6;
            this.btnSegmentacio1.Text = "Segmentacio";
            this.btnSegmentacio1.UseVisualStyleBackColor = true;
            this.btnSegmentacio1.Click += new System.EventHandler(this.btnSegmentacio1_Click);
            // 
            // btnContorn1
            // 
            this.btnContorn1.Location = new System.Drawing.Point(245, 318);
            this.btnContorn1.Name = "btnContorn1";
            this.btnContorn1.Size = new System.Drawing.Size(75, 23);
            this.btnContorn1.TabIndex = 7;
            this.btnContorn1.Text = "Contorn";
            this.btnContorn1.UseVisualStyleBackColor = true;
            this.btnContorn1.Click += new System.EventHandler(this.btnContorn1_Click);
            // 
            // btnAfegir1
            // 
            this.btnAfegir1.Location = new System.Drawing.Point(413, 317);
            this.btnAfegir1.Name = "btnAfegir1";
            this.btnAfegir1.Size = new System.Drawing.Size(75, 23);
            this.btnAfegir1.TabIndex = 8;
            this.btnAfegir1.Text = "Afegir";
            this.btnAfegir1.UseVisualStyleBackColor = true;
            this.btnAfegir1.Click += new System.EventHandler(this.btnAfegir1_Click);
            // 
            // tbCerca1
            // 
            this.tbCerca1.Location = new System.Drawing.Point(507, 320);
            this.tbCerca1.Name = "tbCerca1";
            this.tbCerca1.Size = new System.Drawing.Size(100, 20);
            this.tbCerca1.TabIndex = 9;
            this.tbCerca1.Text = "Filtro";
            this.tbCerca1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbCerca1.TextChanged += new System.EventHandler(this.tbCerca1_TextChanged);
            // 
            // btnInforme1
            // 
            this.btnInforme1.Location = new System.Drawing.Point(626, 317);
            this.btnInforme1.Name = "btnInforme1";
            this.btnInforme1.Size = new System.Drawing.Size(75, 23);
            this.btnInforme1.TabIndex = 10;
            this.btnInforme1.Text = "Informe";
            this.btnInforme1.UseVisualStyleBackColor = true;
            this.btnInforme1.Click += new System.EventHandler(this.btnInforme1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 450);
            this.Controls.Add(this.btnInforme1);
            this.Controls.Add(this.tbCerca1);
            this.Controls.Add(this.btnAfegir1);
            this.Controls.Add(this.btnContorn1);
            this.Controls.Add(this.btnSegmentacio1);
            this.Controls.Add(this.btnSuavitzat1);
            this.Controls.Add(this.btnGris1);
            this.Controls.Add(this.btnCarregar);
            this.Controls.Add(this.lblTipus);
            this.Controls.Add(this.pbDisplay);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Hobby Mania";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDisplay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pbDisplay;
        private System.Windows.Forms.Label lblTipus;
        private System.Windows.Forms.Button btnCarregar;
        private System.Windows.Forms.Button btnGris1;
        private System.Windows.Forms.Button btnSuavitzat1;
        private System.Windows.Forms.Button btnSegmentacio1;
        private System.Windows.Forms.Button btnContorn1;
        private System.Windows.Forms.Button btnAfegir1;
        private System.Windows.Forms.TextBox tbCerca1;
        private System.Windows.Forms.Button btnInforme1;
    }
}