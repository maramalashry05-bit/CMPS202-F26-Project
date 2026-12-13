namespace DBapplication
{
    partial class CarouselStatusForm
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
            this.dgvCarousels = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSetStatus = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarousels)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCarousels
            // 
            this.dgvCarousels.AllowUserToAddRows = false;
            this.dgvCarousels.AllowUserToDeleteRows = false;
            this.dgvCarousels.AllowUserToResizeRows = false;
            this.dgvCarousels.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarousels.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCarousels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarousels.MultiSelect = false;
            this.dgvCarousels.ReadOnly = true;
            this.dgvCarousels.RowHeadersVisible = false;
            this.dgvCarousels.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarousels.Location = new System.Drawing.Point(12, 12);
            this.dgvCarousels.Name = "dgvCarousels";
            this.dgvCarousels.Size = new System.Drawing.Size(736, 460);
            this.dgvCarousels.TabIndex = 0;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 491);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Selected carousel";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(150, 487);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(160, 28);
            this.cmbStatus.TabIndex = 2;
            // 
            // btnSetStatus
            // 
            this.btnSetStatus.UseVisualStyleBackColor = true;
            this.btnSetStatus.Location = new System.Drawing.Point(322, 483);
            this.btnSetStatus.Name = "btnSetStatus";
            this.btnSetStatus.Size = new System.Drawing.Size(150, 36);
            this.btnSetStatus.TabIndex = 3;
            this.btnSetStatus.Text = "Set status";
            this.btnSetStatus.Click += new System.EventHandler(this.btnSetStatus_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(12, 528);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "A carousel under maintenance cannot receive bags.";
            // 
            // CarouselStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnSetStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvCarousels);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CarouselStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Carousel status";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CarouselStatusForm_FormClosing);
            this.Load += new System.EventHandler(this.CarouselStatusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarousels)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCarousels;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSetStatus;
        private System.Windows.Forms.Label lblHint;
    }
}
