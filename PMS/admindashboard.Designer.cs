namespace PMS
{
    partial class admindashboard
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
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnuserlist = new System.Windows.Forms.Button();
            this.btntrans = new System.Windows.Forms.Button();
            this.btnsupply = new System.Windows.Forms.Button();
            this.btnmquantity = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.OrangeRed;
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(677, 530);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(119, 55);
            this.btnlogout.TabIndex = 11;
            this.btnlogout.Text = "Log Out";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnuserlist
            // 
            this.btnuserlist.BackColor = System.Drawing.Color.Aquamarine;
            this.btnuserlist.Location = new System.Drawing.Point(357, 343);
            this.btnuserlist.Name = "btnuserlist";
            this.btnuserlist.Size = new System.Drawing.Size(111, 38);
            this.btnuserlist.TabIndex = 10;
            this.btnuserlist.Text = "User List";
            this.btnuserlist.UseVisualStyleBackColor = false;
            this.btnuserlist.Click += new System.EventHandler(this.btnuserlist_Click);
            // 
            // btntrans
            // 
            this.btntrans.BackColor = System.Drawing.Color.Aquamarine;
            this.btntrans.Location = new System.Drawing.Point(357, 269);
            this.btntrans.Name = "btntrans";
            this.btntrans.Size = new System.Drawing.Size(111, 38);
            this.btntrans.TabIndex = 9;
            this.btntrans.Text = "Transaction";
            this.btntrans.UseVisualStyleBackColor = false;
            this.btntrans.Click += new System.EventHandler(this.btntrans_Click);
            // 
            // btnsupply
            // 
            this.btnsupply.BackColor = System.Drawing.Color.Aquamarine;
            this.btnsupply.Location = new System.Drawing.Point(357, 195);
            this.btnsupply.Name = "btnsupply";
            this.btnsupply.Size = new System.Drawing.Size(111, 38);
            this.btnsupply.TabIndex = 8;
            this.btnsupply.Text = "Supply Info";
            this.btnsupply.UseVisualStyleBackColor = false;
            this.btnsupply.Click += new System.EventHandler(this.btnsupply_Click);
            // 
            // btnmquantity
            // 
            this.btnmquantity.BackColor = System.Drawing.Color.Aquamarine;
            this.btnmquantity.Location = new System.Drawing.Point(357, 126);
            this.btnmquantity.Name = "btnmquantity";
            this.btnmquantity.Size = new System.Drawing.Size(111, 38);
            this.btnmquantity.TabIndex = 7;
            this.btnmquantity.Text = "Medicine Quantity";
            this.btnmquantity.UseVisualStyleBackColor = false;
            this.btnmquantity.Click += new System.EventHandler(this.btnmquantity_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(277, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(313, 39);
            this.label1.TabIndex = 6;
            this.label1.Text = "Admin DashBoard";
            // 
            // admindashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(843, 616);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnuserlist);
            this.Controls.Add(this.btntrans);
            this.Controls.Add(this.btnsupply);
            this.Controls.Add(this.btnmquantity);
            this.Controls.Add(this.label1);
            this.Name = "admindashboard";
            this.Text = "admindashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnuserlist;
        private System.Windows.Forms.Button btntrans;
        private System.Windows.Forms.Button btnsupply;
        private System.Windows.Forms.Button btnmquantity;
        private System.Windows.Forms.Label label1;
    }
}