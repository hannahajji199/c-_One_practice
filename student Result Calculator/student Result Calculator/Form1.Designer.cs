namespace student_Result_Calculator
{
    partial class Form1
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
            this.lblstudentname = new System.Windows.Forms.Label();
            this.lblpromarks = new System.Windows.Forms.Label();
            this.lbldatamarks = new System.Windows.Forms.Label();
            this.lblnetmarks = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtprogmarks = new System.Windows.Forms.TextBox();
            this.txtdatabasemarks = new System.Windows.Forms.TextBox();
            this.txtnetmarks = new System.Windows.Forms.TextBox();
            this.btncalculate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtstatus = new System.Windows.Forms.TextBox();
            this.txtgrade = new System.Windows.Forms.TextBox();
            this.txtAverage = new System.Windows.Forms.TextBox();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.lblstatus = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblAver = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblstudentname
            // 
            this.lblstudentname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstudentname.Location = new System.Drawing.Point(12, 43);
            this.lblstudentname.Name = "lblstudentname";
            this.lblstudentname.Size = new System.Drawing.Size(197, 35);
            this.lblstudentname.TabIndex = 0;
            this.lblstudentname.Text = "Student Name : ";
            // 
            // lblpromarks
            // 
            this.lblpromarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpromarks.Location = new System.Drawing.Point(-1, 115);
            this.lblpromarks.Name = "lblpromarks";
            this.lblpromarks.Size = new System.Drawing.Size(265, 32);
            this.lblpromarks.TabIndex = 1;
            this.lblpromarks.Text = "Programming Marks :";
            // 
            // lbldatamarks
            // 
            this.lbldatamarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldatamarks.Location = new System.Drawing.Point(-1, 168);
            this.lbldatamarks.Name = "lbldatamarks";
            this.lbldatamarks.Size = new System.Drawing.Size(215, 32);
            this.lbldatamarks.TabIndex = 2;
            this.lbldatamarks.Text = "Database Marks :";
            // 
            // lblnetmarks
            // 
            this.lblnetmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnetmarks.Location = new System.Drawing.Point(-1, 230);
            this.lblnetmarks.Name = "lblnetmarks";
            this.lblnetmarks.Size = new System.Drawing.Size(242, 32);
            this.lblnetmarks.TabIndex = 3;
            this.lblnetmarks.Text = "Networking Marks :";
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(313, 43);
            this.txtstudentname.Multiline = true;
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(199, 26);
            this.txtstudentname.TabIndex = 4;
            // 
            // txtprogmarks
            // 
            this.txtprogmarks.Location = new System.Drawing.Point(313, 115);
            this.txtprogmarks.Multiline = true;
            this.txtprogmarks.Name = "txtprogmarks";
            this.txtprogmarks.Size = new System.Drawing.Size(199, 26);
            this.txtprogmarks.TabIndex = 5;
            // 
            // txtdatabasemarks
            // 
            this.txtdatabasemarks.Location = new System.Drawing.Point(313, 174);
            this.txtdatabasemarks.Multiline = true;
            this.txtdatabasemarks.Name = "txtdatabasemarks";
            this.txtdatabasemarks.Size = new System.Drawing.Size(199, 26);
            this.txtdatabasemarks.TabIndex = 6;
            // 
            // txtnetmarks
            // 
            this.txtnetmarks.Location = new System.Drawing.Point(313, 230);
            this.txtnetmarks.Multiline = true;
            this.txtnetmarks.Name = "txtnetmarks";
            this.txtnetmarks.Size = new System.Drawing.Size(199, 26);
            this.txtnetmarks.TabIndex = 7;
            // 
            // btncalculate
            // 
            this.btncalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalculate.Location = new System.Drawing.Point(334, 299);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(233, 64);
            this.btncalculate.TabIndex = 8;
            this.btncalculate.Text = "Calculate Result";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.groupBox1.Controls.Add(this.txtstatus);
            this.groupBox1.Controls.Add(this.txtgrade);
            this.groupBox1.Controls.Add(this.txtAverage);
            this.groupBox1.Controls.Add(this.txttotal);
            this.groupBox1.Controls.Add(this.lblstatus);
            this.groupBox1.Controls.Add(this.lblgrade);
            this.groupBox1.Controls.Add(this.lblAver);
            this.groupBox1.Controls.Add(this.lbltotal);
            this.groupBox1.Location = new System.Drawing.Point(12, 418);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(685, 252);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // txtstatus
            // 
            this.txtstatus.Location = new System.Drawing.Point(245, 213);
            this.txtstatus.Multiline = true;
            this.txtstatus.Name = "txtstatus";
            this.txtstatus.Size = new System.Drawing.Size(199, 26);
            this.txtstatus.TabIndex = 15;
            // 
            // txtgrade
            // 
            this.txtgrade.Location = new System.Drawing.Point(245, 159);
            this.txtgrade.Multiline = true;
            this.txtgrade.Name = "txtgrade";
            this.txtgrade.Size = new System.Drawing.Size(199, 26);
            this.txtgrade.TabIndex = 14;
            // 
            // txtAverage
            // 
            this.txtAverage.Location = new System.Drawing.Point(245, 105);
            this.txtAverage.Multiline = true;
            this.txtAverage.Name = "txtAverage";
            this.txtAverage.Size = new System.Drawing.Size(199, 26);
            this.txtAverage.TabIndex = 13;
            // 
            // txttotal
            // 
            this.txttotal.Location = new System.Drawing.Point(245, 46);
            this.txttotal.Multiline = true;
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(199, 26);
            this.txttotal.TabIndex = 12;
            // 
            // lblstatus
            // 
            this.lblstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(6, 199);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(190, 32);
            this.lblstatus.TabIndex = 11;
            this.lblstatus.Text = "Result Status :";
            // 
            // lblgrade
            // 
            this.lblgrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrade.Location = new System.Drawing.Point(20, 155);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(100, 32);
            this.lblgrade.TabIndex = 10;
            this.lblgrade.Text = "Grade :";
            // 
            // lblAver
            // 
            this.lblAver.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAver.Location = new System.Drawing.Point(25, 99);
            this.lblAver.Name = "lblAver";
            this.lblAver.Size = new System.Drawing.Size(144, 32);
            this.lblAver.TabIndex = 9;
            this.lblAver.Text = "Average :";
            // 
            // lbltotal
            // 
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(33, 42);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(165, 35);
            this.lbltotal.TabIndex = 8;
            this.lbltotal.Text = "Total marks : ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 682);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btncalculate);
            this.Controls.Add(this.txtnetmarks);
            this.Controls.Add(this.txtdatabasemarks);
            this.Controls.Add(this.txtprogmarks);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lblnetmarks);
            this.Controls.Add(this.lbldatamarks);
            this.Controls.Add(this.lblpromarks);
            this.Controls.Add(this.lblstudentname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblstudentname;
        private System.Windows.Forms.Label lblpromarks;
        private System.Windows.Forms.Label lbldatamarks;
        private System.Windows.Forms.Label lblnetmarks;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtprogmarks;
        private System.Windows.Forms.TextBox txtdatabasemarks;
        private System.Windows.Forms.TextBox txtnetmarks;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtstatus;
        private System.Windows.Forms.TextBox txtgrade;
        private System.Windows.Forms.TextBox txtAverage;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblAver;
        private System.Windows.Forms.Label lbltotal;
    }
}

