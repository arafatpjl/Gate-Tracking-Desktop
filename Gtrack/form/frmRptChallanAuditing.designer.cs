namespace Gtrack.form
{
    partial class frmRptChallanAuditing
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRptChallanAuditing));
            this.txtEditItem = new System.Windows.Forms.TextBox();
            this.date = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnpreview = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.optsend = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.OptRcvd = new System.Windows.Forms.RadioButton();
            this.OptShort = new System.Windows.Forms.RadioButton();
            this.OptPend = new System.Windows.Forms.RadioButton();
            this.optSdr = new System.Windows.Forms.RadioButton();
            this.optRcvr = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtToDate = new System.Windows.Forms.DateTimePicker();
            this.txtFromDate = new System.Windows.Forms.DateTimePicker();
            this.date.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtEditItem
            // 
            this.txtEditItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEditItem.Location = new System.Drawing.Point(168, 83);
            this.txtEditItem.Name = "txtEditItem";
            this.txtEditItem.Size = new System.Drawing.Size(194, 13);
            this.txtEditItem.TabIndex = 176;
            this.txtEditItem.Visible = false;
            // 
            // date
            // 
            this.date.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("date.BackgroundImage")));
            this.date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.date.Controls.Add(this.txtToDate);
            this.date.Controls.Add(this.txtFromDate);
            this.date.Controls.Add(this.label7);
            this.date.Controls.Add(this.label4);
            this.date.Controls.Add(this.label8);
            this.date.Location = new System.Drawing.Point(6, 159);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(424, 51);
            this.date.TabIndex = 181;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Image = ((System.Drawing.Image)(resources.GetObject("label7.Image")));
            this.label7.Location = new System.Drawing.Point(3, -2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 18);
            this.label7.TabIndex = 58;
            this.label7.Text = "Date  :";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.Location = new System.Drawing.Point(223, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 18);
            this.label4.TabIndex = 55;
            this.label4.Text = "To    :";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Image = ((System.Drawing.Image)(resources.GetObject("label8.Image")));
            this.label8.Location = new System.Drawing.Point(3, 20);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 18);
            this.label8.TabIndex = 54;
            this.label8.Text = "From   :";
            // 
            // btnpreview
            // 
            this.btnpreview.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnpreview.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpreview.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnpreview.Image = ((System.Drawing.Image)(resources.GetObject("btnpreview.Image")));
            this.btnpreview.Location = new System.Drawing.Point(273, 219);
            this.btnpreview.Name = "btnpreview";
            this.btnpreview.Size = new System.Drawing.Size(101, 30);
            this.btnpreview.TabIndex = 2;
            this.btnpreview.Text = "&Preview";
            this.btnpreview.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnpreview.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnpreview.UseVisualStyleBackColor = false;
            this.btnpreview.Click += new System.EventHandler(this.btnpreview_Click);
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnclose.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclose.Image = ((System.Drawing.Image)(resources.GetObject("btnclose.Image")));
            this.btnclose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnclose.Location = new System.Drawing.Point(168, 219);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(85, 30);
            this.btnclose.TabIndex = 3;
            this.btnclose.Text = "   &Close";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Image = ((System.Drawing.Image)(resources.GetObject("label2.Image")));
            this.label2.Location = new System.Drawing.Point(-1, -1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(442, 48);
            this.label2.TabIndex = 57;
            this.label2.Text = "Challan Details";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(1, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(440, 48);
            this.label1.TabIndex = 52;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.optsend);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.OptRcvd);
            this.panel4.Controls.Add(this.OptShort);
            this.panel4.Controls.Add(this.OptPend);
            this.panel4.Location = new System.Drawing.Point(6, 102);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(424, 52);
            this.panel4.TabIndex = 183;
            // 
            // optsend
            // 
            this.optsend.AutoSize = true;
            this.optsend.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optsend.BackgroundImage")));
            this.optsend.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optsend.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optsend.Location = new System.Drawing.Point(209, 17);
            this.optsend.Name = "optsend";
            this.optsend.Size = new System.Drawing.Size(56, 18);
            this.optsend.TabIndex = 60;
            this.optsend.TabStop = true;
            this.optsend.Text = "Send";
            this.optsend.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label9.Image = ((System.Drawing.Image)(resources.GetObject("label9.Image")));
            this.label9.Location = new System.Drawing.Point(0, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 18);
            this.label9.TabIndex = 59;
            this.label9.Text = "Challan Type   :";
            // 
            // OptRcvd
            // 
            this.OptRcvd.AutoSize = true;
            this.OptRcvd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptRcvd.BackgroundImage")));
            this.OptRcvd.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptRcvd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptRcvd.Location = new System.Drawing.Point(298, 17);
            this.OptRcvd.Name = "OptRcvd";
            this.OptRcvd.Size = new System.Drawing.Size(79, 18);
            this.OptRcvd.TabIndex = 2;
            this.OptRcvd.TabStop = true;
            this.OptRcvd.Text = "Received";
            this.OptRcvd.UseVisualStyleBackColor = true;
            // 
            // OptShort
            // 
            this.OptShort.AutoSize = true;
            this.OptShort.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptShort.BackgroundImage")));
            this.OptShort.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptShort.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptShort.Location = new System.Drawing.Point(120, 17);
            this.OptShort.Name = "OptShort";
            this.OptShort.Size = new System.Drawing.Size(60, 18);
            this.OptShort.TabIndex = 1;
            this.OptShort.TabStop = true;
            this.OptShort.Text = "Short";
            this.OptShort.UseVisualStyleBackColor = true;
            // 
            // OptPend
            // 
            this.OptPend.AutoSize = true;
            this.OptPend.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptPend.BackgroundImage")));
            this.OptPend.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptPend.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptPend.Location = new System.Drawing.Point(25, 17);
            this.OptPend.Name = "OptPend";
            this.OptPend.Size = new System.Drawing.Size(75, 18);
            this.OptPend.TabIndex = 0;
            this.OptPend.TabStop = true;
            this.OptPend.Text = "Pending";
            this.OptPend.UseVisualStyleBackColor = true;
            // 
            // optSdr
            // 
            this.optSdr.AutoSize = true;
            this.optSdr.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optSdr.BackgroundImage")));
            this.optSdr.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optSdr.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optSdr.Location = new System.Drawing.Point(67, 17);
            this.optSdr.Name = "optSdr";
            this.optSdr.Size = new System.Drawing.Size(68, 18);
            this.optSdr.TabIndex = 0;
            this.optSdr.TabStop = true;
            this.optSdr.Text = "Sender";
            this.optSdr.UseVisualStyleBackColor = true;
            this.optSdr.Click += new System.EventHandler(this.optSdr_Click);
            // 
            // optRcvr
            // 
            this.optRcvr.AutoSize = true;
            this.optRcvr.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optRcvr.BackgroundImage")));
            this.optRcvr.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optRcvr.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optRcvr.Location = new System.Drawing.Point(187, 17);
            this.optRcvr.Name = "optRcvr";
            this.optRcvr.Size = new System.Drawing.Size(76, 18);
            this.optRcvr.TabIndex = 1;
            this.optRcvr.TabStop = true;
            this.optRcvr.Text = "Receiver";
            this.optRcvr.UseVisualStyleBackColor = true;
            this.optRcvr.Click += new System.EventHandler(this.optRcvr_Click);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 18);
            this.label3.TabIndex = 59;
            this.label3.Text = "Host   :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.optRcvr);
            this.panel1.Controls.Add(this.optSdr);
            this.panel1.Location = new System.Drawing.Point(3, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(427, 51);
            this.panel1.TabIndex = 180;
            // 
            // txtToDate
            // 
            this.txtToDate.CustomFormat = "dd-MMM-yyyy";
            this.txtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtToDate.Location = new System.Drawing.Point(266, 18);
            this.txtToDate.Name = "txtToDate";
            this.txtToDate.Size = new System.Drawing.Size(124, 20);
            this.txtToDate.TabIndex = 184;
            // 
            // txtFromDate
            // 
            this.txtFromDate.CustomFormat = "dd-MMM-yyyy";
            this.txtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtFromDate.Location = new System.Drawing.Point(67, 18);
            this.txtFromDate.Name = "txtFromDate";
            this.txtFromDate.Size = new System.Drawing.Size(124, 20);
            this.txtFromDate.TabIndex = 183;
            // 
            // frmRptChallanAuditing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(436, 259);
            this.ControlBox = false;
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.btnpreview);
            this.Controls.Add(this.date);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtEditItem);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmRptChallanAuditing";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmRptChallanAuditingName_Load);
            this.date.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.TextBox txtEditItem;
        private System.Windows.Forms.Panel date;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Button btnpreview;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton OptRcvd;
        private System.Windows.Forms.RadioButton OptShort;
        private System.Windows.Forms.RadioButton OptPend;
        private System.Windows.Forms.RadioButton optSdr;
        private System.Windows.Forms.RadioButton optRcvr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton optsend;
        private System.Windows.Forms.DateTimePicker txtToDate;
        private System.Windows.Forms.DateTimePicker txtFromDate;
    }
}