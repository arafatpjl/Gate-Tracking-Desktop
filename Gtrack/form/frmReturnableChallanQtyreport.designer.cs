namespace Gtrack.form
{
    partial class frmReturnableChallanQtyreport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReturnableChallanQtyreport));
            this.txtEditItem = new System.Windows.Forms.TextBox();
            this.OptNotReturn = new System.Windows.Forms.RadioButton();
            this.OptShort = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtToDate = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtFromDate = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnpreview = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.OptAllQtyReturn = new System.Windows.Forms.RadioButton();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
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
            // OptNotReturn
            // 
            this.OptNotReturn.AutoSize = true;
            this.OptNotReturn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptNotReturn.BackgroundImage")));
            this.OptNotReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptNotReturn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptNotReturn.Location = new System.Drawing.Point(110, 17);
            this.OptNotReturn.Name = "OptNotReturn";
            this.OptNotReturn.Size = new System.Drawing.Size(110, 19);
            this.OptNotReturn.TabIndex = 60;
            this.OptNotReturn.TabStop = true;
            this.OptNotReturn.Text = "Not Returned";
            this.OptNotReturn.UseVisualStyleBackColor = true;
            // 
            // OptShort
            // 
            this.OptShort.AutoSize = true;
            this.OptShort.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptShort.BackgroundImage")));
            this.OptShort.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptShort.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptShort.Location = new System.Drawing.Point(17, 17);
            this.OptShort.Name = "OptShort";
            this.OptShort.Size = new System.Drawing.Size(83, 19);
            this.OptShort.TabIndex = 0;
            this.OptShort.TabStop = true;
            this.OptShort.Text = "Shortage";
            this.OptShort.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.txtToDate);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.txtFromDate);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(6, 102);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(356, 78);
            this.panel2.TabIndex = 181;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.Location = new System.Drawing.Point(238, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 18);
            this.label3.TabIndex = 60;
            this.label3.Text = "To   :";
            // 
            // txtToDate
            // 
            this.txtToDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToDate.Location = new System.Drawing.Point(189, 39);
            this.txtToDate.Name = "txtToDate";
            this.txtToDate.Size = new System.Drawing.Size(158, 20);
            this.txtToDate.TabIndex = 59;
            this.txtToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtToDate.Leave += new System.EventHandler(this.txttodate_Leave);
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Image = ((System.Drawing.Image)(resources.GetObject("label7.Image")));
            this.label7.Location = new System.Drawing.Point(3, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 18);
            this.label7.TabIndex = 58;
            this.label7.Text = "Date  ";
            // 
            // txtFromDate
            // 
            this.txtFromDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFromDate.Location = new System.Drawing.Point(6, 39);
            this.txtFromDate.Name = "txtFromDate";
            this.txtFromDate.Size = new System.Drawing.Size(163, 20);
            this.txtFromDate.TabIndex = 0;
            this.txtFromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFromDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtfromdate_KeyPress);
            this.txtFromDate.Leave += new System.EventHandler(this.txtfromdate_Leave);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Image = ((System.Drawing.Image)(resources.GetObject("label8.Image")));
            this.label8.Location = new System.Drawing.Point(51, 18);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 18);
            this.label8.TabIndex = 54;
            this.label8.Text = "From :";
            // 
            // btnpreview
            // 
            this.btnpreview.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnpreview.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpreview.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnpreview.Image = ((System.Drawing.Image)(resources.GetObject("btnpreview.Image")));
            this.btnpreview.Location = new System.Drawing.Point(239, 194);
            this.btnpreview.Name = "btnpreview";
            this.btnpreview.Size = new System.Drawing.Size(96, 30);
            this.btnpreview.TabIndex = 178;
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
            this.btnclose.Location = new System.Drawing.Point(143, 194);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(84, 30);
            this.btnclose.TabIndex = 174;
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
            this.label2.Size = new System.Drawing.Size(373, 48);
            this.label2.TabIndex = 57;
            this.label2.Text = "Returnable Report";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(3, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 49);
            this.label1.TabIndex = 52;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.OptAllQtyReturn);
            this.panel3.Controls.Add(this.OptNotReturn);
            this.panel3.Controls.Add(this.OptShort);
            this.panel3.Location = new System.Drawing.Point(6, 50);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(356, 49);
            this.panel3.TabIndex = 182;
            // 
            // OptAllQtyReturn
            // 
            this.OptAllQtyReturn.AutoSize = true;
            this.OptAllQtyReturn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OptAllQtyReturn.BackgroundImage")));
            this.OptAllQtyReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptAllQtyReturn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OptAllQtyReturn.Location = new System.Drawing.Point(227, 17);
            this.OptAllQtyReturn.Name = "OptAllQtyReturn";
            this.OptAllQtyReturn.Size = new System.Drawing.Size(112, 19);
            this.OptAllQtyReturn.TabIndex = 61;
            this.OptAllQtyReturn.TabStop = true;
            this.OptAllQtyReturn.Text = "Full Returned";
            this.OptAllQtyReturn.UseVisualStyleBackColor = true;
            // 
            // frmReturnableChallanQtyreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(372, 232);
            this.ControlBox = false;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnpreview);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.txtEditItem);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmReturnableChallanQtyreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmReturnableChallanQtyreportName_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.TextBox txtEditItem;
        private System.Windows.Forms.RadioButton OptShort;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtFromDate;
        private System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Button btnpreview;
        private System.Windows.Forms.RadioButton OptNotReturn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtToDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton OptAllQtyReturn;
    }
}