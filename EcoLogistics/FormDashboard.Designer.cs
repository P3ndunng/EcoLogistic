namespace EcoLogistics
{
    partial class FormDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblPendapatan = new System.Windows.Forms.Label();
            this.lblPAktif = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ChartPengiriman = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cbKategori = new System.Windows.Forms.ComboBox();
            this.btnFIlter = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ChartPengiriman)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPendapatan
            // 
            this.lblPendapatan.AutoSize = true;
            this.lblPendapatan.Location = new System.Drawing.Point(59, 46);
            this.lblPendapatan.Name = "lblPendapatan";
            this.lblPendapatan.Size = new System.Drawing.Size(65, 13);
            this.lblPendapatan.TabIndex = 0;
            this.lblPendapatan.Text = "Pendapatan";
            // 
            // lblPAktif
            // 
            this.lblPAktif.AutoSize = true;
            this.lblPAktif.Location = new System.Drawing.Point(59, 81);
            this.lblPAktif.Name = "lblPAktif";
            this.lblPAktif.Size = new System.Drawing.Size(28, 13);
            this.lblPAktif.TabIndex = 1;
            this.lblPAktif.Text = "Aktif";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnFIlter);
            this.groupBox1.Controls.Add(this.cbKategori);
            this.groupBox1.Location = new System.Drawing.Point(62, 134);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter Data";
            // 
            // ChartPengiriman
            // 
            chartArea3.Name = "ChartArea1";
            this.ChartPengiriman.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.ChartPengiriman.Legends.Add(legend3);
            this.ChartPengiriman.Location = new System.Drawing.Point(356, 25);
            this.ChartPengiriman.Name = "ChartPengiriman";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.ChartPengiriman.Series.Add(series3);
            this.ChartPengiriman.Size = new System.Drawing.Size(383, 209);
            this.ChartPengiriman.TabIndex = 3;
            this.ChartPengiriman.Text = "chart1";
            // 
            // cbKategori
            // 
            this.cbKategori.FormattingEnabled = true;
            this.cbKategori.Location = new System.Drawing.Point(6, 28);
            this.cbKategori.Name = "cbKategori";
            this.cbKategori.Size = new System.Drawing.Size(110, 21);
            this.cbKategori.TabIndex = 0;
            // 
            // btnFIlter
            // 
            this.btnFIlter.Location = new System.Drawing.Point(119, 28);
            this.btnFIlter.Name = "btnFIlter";
            this.btnFIlter.Size = new System.Drawing.Size(75, 23);
            this.btnFIlter.TabIndex = 1;
            this.btnFIlter.Text = "Filter";
            this.btnFIlter.UseVisualStyleBackColor = true;
            this.btnFIlter.Click += new System.EventHandler(this.btnFIlter_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ChartPengiriman);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblPAktif);
            this.Controls.Add(this.lblPendapatan);
            this.Name = "FormDashboard";
            this.Text = "Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormDashboard_FormClosed);
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ChartPengiriman)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPendapatan;
        private System.Windows.Forms.Label lblPAktif;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbKategori;
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartPengiriman;
        private System.Windows.Forms.Button btnFIlter;
    }
}