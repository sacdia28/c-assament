namespace RESULT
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
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtprog = new System.Windows.Forms.TextBox();
            this.txtdata = new System.Windows.Forms.TextBox();
            this.txtnetwork = new System.Windows.Forms.TextBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.ldl = new System.Windows.Forms.Label();
            this.ldl2 = new System.Windows.Forms.Label();
            this.ldl3 = new System.Windows.Forms.Label();
            this.ldl4 = new System.Windows.Forms.Label();
            this.lblaverage = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.lblresult = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblgrade = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(70, 42);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(119, 20);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "student name";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.Location = new System.Drawing.Point(70, 111);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(152, 20);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "programing marks";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.Location = new System.Drawing.Point(70, 173);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(137, 20);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "database marks";
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.Location = new System.Drawing.Point(70, 233);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(149, 20);
            this.lbl4.TabIndex = 3;
            this.lbl4.Text = "networking marks";
            // 
            // txtname
            // 
            this.txtname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtname.Location = new System.Drawing.Point(313, 36);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(263, 26);
            this.txtname.TabIndex = 5;
            // 
            // txtprog
            // 
            this.txtprog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtprog.Location = new System.Drawing.Point(313, 105);
            this.txtprog.Name = "txtprog";
            this.txtprog.Size = new System.Drawing.Size(263, 26);
            this.txtprog.TabIndex = 6;
            // 
            // txtdata
            // 
            this.txtdata.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdata.Location = new System.Drawing.Point(313, 173);
            this.txtdata.Name = "txtdata";
            this.txtdata.Size = new System.Drawing.Size(263, 26);
            this.txtdata.TabIndex = 7;
            // 
            // txtnetwork
            // 
            this.txtnetwork.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnetwork.Location = new System.Drawing.Point(313, 233);
            this.txtnetwork.Name = "txtnetwork";
            this.txtnetwork.Size = new System.Drawing.Size(263, 26);
            this.txtnetwork.TabIndex = 8;
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn1.Location = new System.Drawing.Point(376, 279);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(164, 35);
            this.btn1.TabIndex = 9;
            this.btn1.Text = "calculate result";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // ldl
            // 
            this.ldl.AutoSize = true;
            this.ldl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ldl.Location = new System.Drawing.Point(23, 19);
            this.ldl.Name = "ldl";
            this.ldl.Size = new System.Drawing.Size(87, 20);
            this.ldl.TabIndex = 11;
            this.ldl.Text = "total marks";
            // 
            // ldl2
            // 
            this.ldl2.AutoSize = true;
            this.ldl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ldl2.Location = new System.Drawing.Point(23, 63);
            this.ldl2.Name = "ldl2";
            this.ldl2.Size = new System.Drawing.Size(66, 20);
            this.ldl2.TabIndex = 12;
            this.ldl2.Text = "average";
            // 
            // ldl3
            // 
            this.ldl3.AutoSize = true;
            this.ldl3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ldl3.Location = new System.Drawing.Point(23, 112);
            this.ldl3.Name = "ldl3";
            this.ldl3.Size = new System.Drawing.Size(50, 20);
            this.ldl3.TabIndex = 13;
            this.ldl3.Text = "grade";
            // 
            // ldl4
            // 
            this.ldl4.AutoSize = true;
            this.ldl4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ldl4.Location = new System.Drawing.Point(15, 152);
            this.ldl4.Name = "ldl4";
            this.ldl4.Size = new System.Drawing.Size(95, 20);
            this.ldl4.TabIndex = 14;
            this.ldl4.Text = "result ststus";
            this.ldl4.Click += new System.EventHandler(this.label9_Click);
            // 
            // lblaverage
            // 
            this.lblaverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblaverage.Location = new System.Drawing.Point(214, 63);
            this.lblaverage.Name = "lblaverage";
            this.lblaverage.Size = new System.Drawing.Size(275, 34);
            this.lblaverage.TabIndex = 21;
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Location = new System.Drawing.Point(214, 19);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(275, 34);
            this.lbltotal.TabIndex = 22;
            this.lbltotal.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblresult
            // 
            this.lblresult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblresult.Location = new System.Drawing.Point(214, 152);
            this.lblresult.Name = "lblresult";
            this.lblresult.Size = new System.Drawing.Size(275, 34);
            this.lblresult.TabIndex = 23;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.lblgrade);
            this.panel1.Controls.Add(this.ldl);
            this.panel1.Controls.Add(this.lblresult);
            this.panel1.Controls.Add(this.ldl2);
            this.panel1.Controls.Add(this.lblaverage);
            this.panel1.Controls.Add(this.lbltotal);
            this.panel1.Controls.Add(this.ldl3);
            this.panel1.Controls.Add(this.ldl4);
            this.panel1.Location = new System.Drawing.Point(47, 343);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(547, 206);
            this.panel1.TabIndex = 24;
            // 
            // lblgrade
            // 
            this.lblgrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgrade.Location = new System.Drawing.Point(214, 111);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(275, 34);
            this.lblgrade.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 561);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.txtnetwork);
            this.Controls.Add(this.txtdata);
            this.Controls.Add(this.txtprog);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtprog;
        private System.Windows.Forms.TextBox txtdata;
        private System.Windows.Forms.TextBox txtnetwork;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Label ldl;
        private System.Windows.Forms.Label ldl2;
        private System.Windows.Forms.Label ldl3;
        private System.Windows.Forms.Label ldl4;
        private System.Windows.Forms.Label lblaverage;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label lblresult;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblgrade;
    }
}

