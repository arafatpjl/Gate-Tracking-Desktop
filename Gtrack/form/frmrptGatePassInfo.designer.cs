namespace Gtrack.form
{
    partial class frmrptGatePassInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmrptGatePassInfo));
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkGatePass = new System.Windows.Forms.CheckBox();
            this.cboChallanNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.optBalance = new System.Windows.Forms.RadioButton();
            this.optChallanNo = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnpreview = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.cboPFNo = new System.Windows.Forms.ComboBox();
            this.optDailyShipSum = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.optDailyShip = new System.Windows.Forms.RadioButton();
            this.txtToDate = new System.Windows.Forms.DateTimePicker();
            this.txtFromDate = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chkGatePass);
            this.panel1.Controls.Add(this.cboChallanNo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.optBalance);
            this.panel1.Controls.Add(this.optChallanNo);
            this.panel1.Location = new System.Drawing.Point(8, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(221, 109);
            this.panel1.TabIndex = 180;
            // 
            // chkGatePass
            // 
            this.chkGatePass.AutoSize = true;
            this.chkGatePass.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("chkGatePass.BackgroundImage")));
            this.chkGatePass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGatePass.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkGatePass.Location = new System.Drawing.Point(136, 4);
            this.chkGatePass.Name = "chkGatePass";
            this.chkGatePass.Size = new System.Drawing.Size(91, 19);
            this.chkGatePass.TabIndex = 176;
            this.chkGatePass.Text = "Gate Pass";
            this.chkGatePass.UseVisualStyleBackColor = true;
            // 
            // cboChallanNo
            // 
            this.cboChallanNo.DropDownHeight = 80;
            this.cboChallanNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChallanNo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cboChallanNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboChallanNo.FormattingEnabled = true;
            this.cboChallanNo.IntegralHeight = false;
            this.cboChallanNo.Location = new System.Drawing.Point(16, 72);
            this.cboChallanNo.Name = "cboChallanNo";
            this.cboChallanNo.Size = new System.Drawing.Size(186, 21);
            this.cboChallanNo.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Image = ((System.Drawing.Image)(resources.GetObject("label5.Image")));
            this.label5.Location = new System.Drawing.Point(13, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 18);
            this.label5.TabIndex = 53;
            this.label5.Text = "Challan No  :";
            // 
            // optBalance
            // 
            this.optBalance.AutoSize = true;
            this.optBalance.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optBalance.BackgroundImage")));
            this.optBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optBalance.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optBalance.Location = new System.Drawing.Point(6, 24);
            this.optBalance.Name = "optBalance";
            this.optBalance.Size = new System.Drawing.Size(77, 19);
            this.optBalance.TabIndex = 60;
            this.optBalance.TabStop = true;
            this.optBalance.Text = "Balance";
            this.optBalance.UseVisualStyleBackColor = true;
            // 
            // optChallanNo
            // 
            this.optChallanNo.AutoSize = true;
            this.optChallanNo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optChallanNo.BackgroundImage")));
            this.optChallanNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optChallanNo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optChallanNo.Location = new System.Drawing.Point(6, 3);
            this.optChallanNo.Name = "optChallanNo";
            this.optChallanNo.Size = new System.Drawing.Size(131, 19);
            this.optChallanNo.TabIndex = 0;
            this.optChallanNo.TabStop = true;
            this.optChallanNo.Text = "Challan No Wise";
            this.optChallanNo.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.txtToDate);
            this.panel2.Controls.Add(this.txtFromDate);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(10, 165);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(422, 49);
            this.panel2.TabIndex = 181;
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
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.Location = new System.Drawing.Point(214, 18);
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
            this.label8.Location = new System.Drawing.Point(3, 18);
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
            this.btnpreview.Location = new System.Drawing.Point(120, 228);
            this.btnpreview.Name = "btnpreview";
            this.btnpreview.Size = new System.Drawing.Size(99, 30);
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
            this.btnclose.Location = new System.Drawing.Point(240, 228);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(85, 30);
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
            this.label2.Size = new System.Drawing.Size(442, 48);
            this.label2.TabIndex = 57;
            this.label2.Text = " Report :: Gate Pass Information ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(-1, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(442, 49);
            this.label1.TabIndex = 52;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.cboPFNo);
            this.panel4.Controls.Add(this.optDailyShipSum);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.optDailyShip);
            this.panel4.Location = new System.Drawing.Point(235, 50);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(197, 109);
            this.panel4.TabIndex = 184;
            // 
            // cboPFNo
            // 
            this.cboPFNo.DropDownHeight = 80;
            this.cboPFNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPFNo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cboPFNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPFNo.FormattingEnabled = true;
            this.cboPFNo.IntegralHeight = false;
            this.cboPFNo.Location = new System.Drawing.Point(6, 72);
            this.cboPFNo.Name = "cboPFNo";
            this.cboPFNo.Size = new System.Drawing.Size(186, 21);
            this.cboPFNo.TabIndex = 3;
            // 
            // optDailyShipSum
            // 
            this.optDailyShipSum.AutoSize = true;
            this.optDailyShipSum.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optDailyShipSum.BackgroundImage")));
            this.optDailyShipSum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optDailyShipSum.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optDailyShipSum.Location = new System.Drawing.Point(10, 24);
            this.optDailyShipSum.Name = "optDailyShipSum";
            this.optDailyShipSum.Size = new System.Drawing.Size(206, 19);
            this.optDailyShipSum.TabIndex = 60;
            this.optDailyShipSum.TabStop = true;
            this.optDailyShipSum.Text = "PF Wise Shipment Summary";
            this.optDailyShipSum.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Image = ((System.Drawing.Image)(resources.GetObject("label6.Image")));
            this.label6.Location = new System.Drawing.Point(13, 51);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 18);
            this.label6.TabIndex = 175;
            this.label6.Text = "PF No  :";
            // 
            // optDailyShip
            // 
            this.optDailyShip.AutoSize = true;
            this.optDailyShip.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("optDailyShip.BackgroundImage")));
            this.optDailyShip.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optDailyShip.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.optDailyShip.Location = new System.Drawing.Point(10, 1);
            this.optDailyShip.Name = "optDailyShip";
            this.optDailyShip.Size = new System.Drawing.Size(178, 19);
            this.optDailyShip.TabIndex = 0;
            this.optDailyShip.TabStop = true;
            this.optDailyShip.Text = "PF Wise Daily Shipment";
            this.optDailyShip.UseVisualStyleBackColor = true;
            // 
            // txtToDate
            // 
            this.txtToDate.CustomFormat = "dd-MMM-yyyy";
            this.txtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtToDate.Location = new System.Drawing.Point(256, 13);
            this.txtToDate.Name = "txtToDate";
            this.txtToDate.Size = new System.Drawing.Size(124, 20);
            this.txtToDate.TabIndex = 184;
            // 
            // txtFromDate
            // 
            this.txtFromDate.CustomFormat = "dd-MMM-yyyy";
            this.txtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtFromDate.Location = new System.Drawing.Point(57, 13);
            this.txtFromDate.Name = "txtFromDate";
            this.txtFromDate.Size = new System.Drawing.Size(124, 20);
            this.txtFromDate.TabIndex = 183;
            // 
            // frmrptGatePassInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(436, 268);
            this.ControlBox = false;
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.btnpreview);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmrptGatePassInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmrptGatePassInfoName_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton optChallanNo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Button btnpreview;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton optDailyShip;
        private System.Windows.Forms.RadioButton optDailyShipSum;
        private System.Windows.Forms.RadioButton optBalance;
        private System.Windows.Forms.ComboBox cboChallanNo;
        private System.Windows.Forms.ComboBox cboPFNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkGatePass;
        private System.Windows.Forms.DateTimePicker txtToDate;
        private System.Windows.Forms.DateTimePicker txtFromDate;
    }
}