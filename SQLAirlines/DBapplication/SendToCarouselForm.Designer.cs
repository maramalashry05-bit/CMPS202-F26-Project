namespace DBapplication
{
    partial class SendToCarouselForm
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
            this.grpFlight = new System.Windows.Forms.GroupBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblFlight = new System.Windows.Forms.Label();
            this.cmbFlight = new System.Windows.Forms.ComboBox();
            this.grpBags = new System.Windows.Forms.GroupBox();
            this.dgvBags = new System.Windows.Forms.DataGridView();
            this.grpSend = new System.Windows.Forms.GroupBox();
            this.lblCarousel = new System.Windows.Forms.Label();
            this.cmbCarousel = new System.Windows.Forms.ComboBox();
            this.btnSendSelected = new System.Windows.Forms.Button();
            this.btnSendAll = new System.Windows.Forms.Button();
            this.lblSendHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBags)).BeginInit();
            this.grpFlight.SuspendLayout();
            this.grpBags.SuspendLayout();
            this.grpSend.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFlight
            // 
            this.grpFlight.Controls.Add(this.lblDate);
            this.grpFlight.Controls.Add(this.dtpDate);
            this.grpFlight.Controls.Add(this.lblFlight);
            this.grpFlight.Controls.Add(this.cmbFlight);
            this.grpFlight.Location = new System.Drawing.Point(12, 12);
            this.grpFlight.Name = "grpFlight";
            this.grpFlight.Size = new System.Drawing.Size(1176, 70);
            this.grpFlight.TabIndex = 0;
            this.grpFlight.TabStop = false;
            this.grpFlight.Text = "Arriving flight";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 32);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(65, 28);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 27);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // lblFlight
            // 
            this.lblFlight.AutoSize = true;
            this.lblFlight.Location = new System.Drawing.Point(225, 32);
            this.lblFlight.Name = "lblFlight";
            this.lblFlight.TabIndex = 2;
            this.lblFlight.Text = "Flight";
            // 
            // cmbFlight
            // 
            this.cmbFlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlight.FormattingEnabled = true;
            this.cmbFlight.Location = new System.Drawing.Point(285, 28);
            this.cmbFlight.Name = "cmbFlight";
            this.cmbFlight.Size = new System.Drawing.Size(620, 28);
            this.cmbFlight.TabIndex = 3;
            this.cmbFlight.SelectedIndexChanged += new System.EventHandler(this.cmbFlight_SelectedIndexChanged);
            // 
            // grpBags
            // 
            this.grpBags.Controls.Add(this.dgvBags);
            this.grpBags.Location = new System.Drawing.Point(12, 92);
            this.grpBags.Name = "grpBags";
            this.grpBags.Size = new System.Drawing.Size(1176, 400);
            this.grpBags.TabIndex = 1;
            this.grpBags.TabStop = false;
            this.grpBags.Text = "Bags of this flight";
            // 
            // dgvBags
            // 
            this.dgvBags.AllowUserToAddRows = false;
            this.dgvBags.AllowUserToDeleteRows = false;
            this.dgvBags.AllowUserToResizeRows = false;
            this.dgvBags.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBags.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBags.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBags.MultiSelect = false;
            this.dgvBags.ReadOnly = true;
            this.dgvBags.RowHeadersVisible = false;
            this.dgvBags.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBags.Location = new System.Drawing.Point(12, 28);
            this.dgvBags.Name = "dgvBags";
            this.dgvBags.Size = new System.Drawing.Size(1152, 360);
            this.dgvBags.TabIndex = 0;
            // 
            // grpSend
            // 
            this.grpSend.Controls.Add(this.lblCarousel);
            this.grpSend.Controls.Add(this.cmbCarousel);
            this.grpSend.Controls.Add(this.btnSendSelected);
            this.grpSend.Controls.Add(this.btnSendAll);
            this.grpSend.Controls.Add(this.lblSendHint);
            this.grpSend.Location = new System.Drawing.Point(12, 502);
            this.grpSend.Name = "grpSend";
            this.grpSend.Size = new System.Drawing.Size(1176, 100);
            this.grpSend.TabIndex = 2;
            this.grpSend.TabStop = false;
            this.grpSend.Text = "Send to a carousel";
            // 
            // lblCarousel
            // 
            this.lblCarousel.AutoSize = true;
            this.lblCarousel.Location = new System.Drawing.Point(15, 40);
            this.lblCarousel.Name = "lblCarousel";
            this.lblCarousel.TabIndex = 0;
            this.lblCarousel.Text = "Carousel";
            // 
            // cmbCarousel
            // 
            this.cmbCarousel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCarousel.FormattingEnabled = true;
            this.cmbCarousel.Location = new System.Drawing.Point(100, 36);
            this.cmbCarousel.Name = "cmbCarousel";
            this.cmbCarousel.Size = new System.Drawing.Size(400, 28);
            this.cmbCarousel.TabIndex = 1;
            // 
            // btnSendSelected
            // 
            this.btnSendSelected.UseVisualStyleBackColor = true;
            this.btnSendSelected.Location = new System.Drawing.Point(515, 31);
            this.btnSendSelected.Name = "btnSendSelected";
            this.btnSendSelected.Size = new System.Drawing.Size(190, 38);
            this.btnSendSelected.TabIndex = 2;
            this.btnSendSelected.Text = "Send selected bag";
            this.btnSendSelected.Click += new System.EventHandler(this.btnSendSelected_Click);
            // 
            // btnSendAll
            // 
            this.btnSendAll.UseVisualStyleBackColor = true;
            this.btnSendAll.Location = new System.Drawing.Point(715, 31);
            this.btnSendAll.Name = "btnSendAll";
            this.btnSendAll.Size = new System.Drawing.Size(230, 38);
            this.btnSendAll.TabIndex = 3;
            this.btnSendAll.Text = "Send all waiting bags";
            this.btnSendAll.Click += new System.EventHandler(this.btnSendAll_Click);
            // 
            // lblSendHint
            // 
            this.lblSendHint.AutoSize = true;
            this.lblSendHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSendHint.Location = new System.Drawing.Point(15, 74);
            this.lblSendHint.Name = "lblSendHint";
            this.lblSendHint.TabIndex = 4;
            this.lblSendHint.Text = "Only available carousels in Arrival or Mixed halls are listed.";
            // 
            // SendToCarouselForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 614);
            this.Controls.Add(this.grpSend);
            this.Controls.Add(this.grpBags);
            this.Controls.Add(this.grpFlight);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SendToCarouselForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Send bags to a carousel";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SendToCarouselForm_FormClosing);
            this.Load += new System.EventHandler(this.SendToCarouselForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBags)).EndInit();
            this.grpFlight.ResumeLayout(false);
            this.grpFlight.PerformLayout();
            this.grpBags.ResumeLayout(false);
            this.grpBags.PerformLayout();
            this.grpSend.ResumeLayout(false);
            this.grpSend.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFlight;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblFlight;
        private System.Windows.Forms.ComboBox cmbFlight;
        private System.Windows.Forms.GroupBox grpBags;
        private System.Windows.Forms.DataGridView dgvBags;
        private System.Windows.Forms.GroupBox grpSend;
        private System.Windows.Forms.Label lblCarousel;
        private System.Windows.Forms.ComboBox cmbCarousel;
        private System.Windows.Forms.Button btnSendSelected;
        private System.Windows.Forms.Button btnSendAll;
        private System.Windows.Forms.Label lblSendHint;
    }
}
