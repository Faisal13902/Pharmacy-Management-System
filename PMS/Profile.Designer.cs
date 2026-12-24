namespace PMS
{
    partial class Profile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Profile));
            this.pnlHost = new System.Windows.Forms.Panel();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.lbldate = new System.Windows.Forms.Label();
            this.pnlIdStrip = new System.Windows.Forms.Panel();
            this.button11 = new System.Windows.Forms.Button();
            this.btnshow = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlProfileCard = new System.Windows.Forms.Panel();
            this.pnlTopDivider = new System.Windows.Forms.Panel();
            this.pnlCheckout = new System.Windows.Forms.Panel();
            this.pnlBill = new System.Windows.Forms.Panel();
            this.lblTaxAmount = new System.Windows.Forms.Label();
            this.lblVat = new System.Windows.Forms.Label();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.btnGenerateInvoice = new System.Windows.Forms.Button();
            this.btnWallet = new System.Windows.Forms.Button();
            this.btnCard = new System.Windows.Forms.Button();
            this.btnCash = new System.Windows.Forms.Button();
            this.lblVTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.lblDiscountAmount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblVSubTotal = new System.Windows.Forms.Label();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.lblBillTitle = new System.Windows.Forms.Label();
            this.pnlCustomerDetails = new System.Windows.Forms.Panel();
            this.txtCusPhone = new System.Windows.Forms.TextBox();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.btnRegisterCustomer = new System.Windows.Forms.Button();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.lblCustPhone = new System.Windows.Forms.Label();
            this.lblQuikSelect = new System.Windows.Forms.Label();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.pnlCart = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.dgvCurrentCart = new System.Windows.Forms.DataGridView();
            this.lblCart = new System.Windows.Forms.Label();
            this.pnlSearchMed = new System.Windows.Forms.Panel();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.btnFind = new System.Windows.Forms.Button();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.piclogo = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHost.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.pnlIdStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlProfileCard.SuspendLayout();
            this.pnlCheckout.SuspendLayout();
            this.pnlBill.SuspendLayout();
            this.pnlCustomerDetails.SuspendLayout();
            this.pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentCart)).BeginInit();
            this.pnlSearchMed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHost
            // 
            this.pnlHost.Controls.Add(this.pnlProfile);
            this.pnlHost.Controls.Add(this.pnlCheckout);
            this.pnlHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHost.Location = new System.Drawing.Point(168, 0);
            this.pnlHost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlHost.Name = "pnlHost";
            this.pnlHost.Size = new System.Drawing.Size(657, 543);
            this.pnlHost.TabIndex = 7;
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.lbldate);
            this.pnlProfile.Controls.Add(this.pnlIdStrip);
            this.pnlProfile.Controls.Add(this.label3);
            this.pnlProfile.Controls.Add(this.label2);
            this.pnlProfile.Controls.Add(this.pnlProfileCard);
            this.pnlProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfile.Location = new System.Drawing.Point(0, 0);
            this.pnlProfile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Size = new System.Drawing.Size(657, 543);
            this.pnlProfile.TabIndex = 16;
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.Location = new System.Drawing.Point(529, 43);
            this.lbldate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(35, 13);
            this.lbldate.TabIndex = 5;
            this.lbldate.Text = "label4";
            this.lbldate.Click += new System.EventHandler(this.lbldate_Click);
            // 
            // pnlIdStrip
            // 
            this.pnlIdStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlIdStrip.Controls.Add(this.button11);
            this.pnlIdStrip.Controls.Add(this.btnshow);
            this.pnlIdStrip.Controls.Add(this.label4);
            this.pnlIdStrip.Controls.Add(this.dataGridView1);
            this.pnlIdStrip.Location = new System.Drawing.Point(19, 68);
            this.pnlIdStrip.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlIdStrip.Name = "pnlIdStrip";
            this.pnlIdStrip.Size = new System.Drawing.Size(758, 453);
            this.pnlIdStrip.TabIndex = 0;
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.Teal;
            this.button11.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button11.FlatAppearance.BorderSize = 0;
            this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button11.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button11.ForeColor = System.Drawing.Color.White;
            this.button11.Location = new System.Drawing.Point(482, 379);
            this.button11.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button11.Name = "button11";
            this.button11.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.button11.Size = new System.Drawing.Size(111, 34);
            this.button11.TabIndex = 18;
            this.button11.Text = "Cancel  ";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.button11_Click_1);
            // 
            // btnshow
            // 
            this.btnshow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.btnshow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnshow.FlatAppearance.BorderSize = 0;
            this.btnshow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnshow.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnshow.ForeColor = System.Drawing.Color.White;
            this.btnshow.Location = new System.Drawing.Point(107, 379);
            this.btnshow.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnshow.Name = "btnshow";
            this.btnshow.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnshow.Size = new System.Drawing.Size(150, 34);
            this.btnshow.TabIndex = 16;
            this.btnshow.Text = "Show";
            this.btnshow.UseVisualStyleBackColor = false;
            this.btnshow.Click += new System.EventHandler(this.btnshow_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(16, 36);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(162, 26);
            this.label4.TabIndex = 6;
            this.label4.Text = "Profile Details";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 78);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(625, 283);
            this.dataGridView1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(22, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(162, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Welcome, Pharmacist";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(17, 7);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 36);
            this.label2.TabIndex = 3;
            this.label2.Text = "Profile";
            // 
            // pnlProfileCard
            // 
            this.pnlProfileCard.BackColor = System.Drawing.Color.White;
            this.pnlProfileCard.Controls.Add(this.pnlTopDivider);
            this.pnlProfileCard.Location = new System.Drawing.Point(19, 69);
            this.pnlProfileCard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlProfileCard.Name = "pnlProfileCard";
            this.pnlProfileCard.Size = new System.Drawing.Size(758, 455);
            this.pnlProfileCard.TabIndex = 2;
            // 
            // pnlTopDivider
            // 
            this.pnlTopDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlTopDivider.Location = new System.Drawing.Point(0, 0);
            this.pnlTopDivider.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTopDivider.Name = "pnlTopDivider";
            this.pnlTopDivider.Size = new System.Drawing.Size(758, 8);
            this.pnlTopDivider.TabIndex = 1;
            // 
            // pnlCheckout
            // 
            this.pnlCheckout.Controls.Add(this.pnlBill);
            this.pnlCheckout.Controls.Add(this.pnlCustomerDetails);
            this.pnlCheckout.Controls.Add(this.pnlCart);
            this.pnlCheckout.Controls.Add(this.pnlSearchMed);
            this.pnlCheckout.Controls.Add(this.lblPageTitle);
            this.pnlCheckout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckout.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlCheckout.Name = "pnlCheckout";
            this.pnlCheckout.Size = new System.Drawing.Size(657, 543);
            this.pnlCheckout.TabIndex = 0;
            // 
            // pnlBill
            // 
            this.pnlBill.BackColor = System.Drawing.Color.White;
            this.pnlBill.Controls.Add(this.lblTaxAmount);
            this.pnlBill.Controls.Add(this.lblVat);
            this.pnlBill.Controls.Add(this.btnCancelOrder);
            this.pnlBill.Controls.Add(this.btnPrintReceipt);
            this.pnlBill.Controls.Add(this.btnGenerateInvoice);
            this.pnlBill.Controls.Add(this.btnWallet);
            this.pnlBill.Controls.Add(this.btnCard);
            this.pnlBill.Controls.Add(this.btnCash);
            this.pnlBill.Controls.Add(this.lblVTotalAmount);
            this.pnlBill.Controls.Add(this.lblTotalAmount);
            this.pnlBill.Controls.Add(this.pnlLine);
            this.pnlBill.Controls.Add(this.lblDiscountAmount);
            this.pnlBill.Controls.Add(this.txtDiscount);
            this.pnlBill.Controls.Add(this.lblDiscount);
            this.pnlBill.Controls.Add(this.lblVSubTotal);
            this.pnlBill.Controls.Add(this.lblSubTotal);
            this.pnlBill.Controls.Add(this.lblBillTitle);
            this.pnlBill.Location = new System.Drawing.Point(518, 232);
            this.pnlBill.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlBill.Name = "pnlBill";
            this.pnlBill.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.pnlBill.Size = new System.Drawing.Size(270, 314);
            this.pnlBill.TabIndex = 15;
            // 
            // lblTaxAmount
            // 
            this.lblTaxAmount.AutoSize = true;
            this.lblTaxAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaxAmount.Location = new System.Drawing.Point(184, 96);
            this.lblTaxAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTaxAmount.Name = "lblTaxAmount";
            this.lblTaxAmount.Size = new System.Drawing.Size(76, 17);
            this.lblTaxAmount.TabIndex = 17;
            this.lblTaxAmount.Text = ":        $0.00";
            this.lblTaxAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblVat
            // 
            this.lblVat.AutoSize = true;
            this.lblVat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVat.Location = new System.Drawing.Point(11, 96);
            this.lblVat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(61, 17);
            this.lblVat.TabIndex = 16;
            this.lblVat.Text = "VAT / Tax";
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.BackColor = System.Drawing.Color.White;
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancelOrder.Location = new System.Drawing.Point(139, 264);
            this.btnCancelOrder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(120, 32);
            this.btnCancelOrder.TabIndex = 15;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(122)))), ((int)(((byte)(158)))));
            this.btnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrintReceipt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReceipt.ForeColor = System.Drawing.Color.White;
            this.btnPrintReceipt.Location = new System.Drawing.Point(11, 264);
            this.btnPrintReceipt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(120, 32);
            this.btnPrintReceipt.TabIndex = 14;
            this.btnPrintReceipt.Text = "Print Reciept";
            this.btnPrintReceipt.UseVisualStyleBackColor = false;
            // 
            // btnGenerateInvoice
            // 
            this.btnGenerateInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(158)))), ((int)(((byte)(107)))));
            this.btnGenerateInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGenerateInvoice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateInvoice.ForeColor = System.Drawing.Color.White;
            this.btnGenerateInvoice.Location = new System.Drawing.Point(11, 215);
            this.btnGenerateInvoice.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGenerateInvoice.Name = "btnGenerateInvoice";
            this.btnGenerateInvoice.Size = new System.Drawing.Size(248, 39);
            this.btnGenerateInvoice.TabIndex = 13;
            this.btnGenerateInvoice.Text = "Generate Invoice";
            this.btnGenerateInvoice.UseVisualStyleBackColor = false;
            // 
            // btnWallet
            // 
            this.btnWallet.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnWallet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWallet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnWallet.Location = new System.Drawing.Point(181, 172);
            this.btnWallet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnWallet.Name = "btnWallet";
            this.btnWallet.Size = new System.Drawing.Size(79, 29);
            this.btnWallet.TabIndex = 12;
            this.btnWallet.Text = "Mobile Wallet";
            this.btnWallet.UseVisualStyleBackColor = true;
            // 
            // btnCard
            // 
            this.btnCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCard.ForeColor = System.Drawing.Color.White;
            this.btnCard.Location = new System.Drawing.Point(96, 172);
            this.btnCard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(79, 29);
            this.btnCard.TabIndex = 11;
            this.btnCard.Text = "Card";
            this.btnCard.UseVisualStyleBackColor = false;
            // 
            // btnCash
            // 
            this.btnCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(158)))), ((int)(((byte)(107)))));
            this.btnCash.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Location = new System.Drawing.Point(11, 172);
            this.btnCash.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(79, 29);
            this.btnCash.TabIndex = 10;
            this.btnCash.Text = "Cash";
            this.btnCash.UseVisualStyleBackColor = false;
            // 
            // lblVTotalAmount
            // 
            this.lblVTotalAmount.AutoSize = true;
            this.lblVTotalAmount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVTotalAmount.Location = new System.Drawing.Point(182, 135);
            this.lblVTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVTotalAmount.Name = "lblVTotalAmount";
            this.lblVTotalAmount.Size = new System.Drawing.Size(88, 28);
            this.lblVTotalAmount.TabIndex = 9;
            this.lblVTotalAmount.Text = ":   $0.00";
            this.lblVTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(11, 135);
            this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(141, 28);
            this.lblTotalAmount.TabIndex = 8;
            this.lblTotalAmount.Text = "Total Amount";
            // 
            // pnlLine
            // 
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlLine.Location = new System.Drawing.Point(11, 124);
            this.pnlLine.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(248, 1);
            this.pnlLine.TabIndex = 7;
            // 
            // lblDiscountAmount
            // 
            this.lblDiscountAmount.AutoSize = true;
            this.lblDiscountAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountAmount.Location = new System.Drawing.Point(184, 68);
            this.lblDiscountAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscountAmount.Name = "lblDiscountAmount";
            this.lblDiscountAmount.Size = new System.Drawing.Size(76, 17);
            this.lblDiscountAmount.TabIndex = 6;
            this.lblDiscountAmount.Text = ":        $0.00";
            this.lblDiscountAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscount.Location = new System.Drawing.Point(101, 66);
            this.txtDiscount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(50, 25);
            this.txtDiscount.TabIndex = 4;
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.Location = new System.Drawing.Point(11, 68);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(85, 17);
            this.lblDiscount.TabIndex = 3;
            this.lblDiscount.Text = "Discount (%) ";
            // 
            // lblVSubTotal
            // 
            this.lblVSubTotal.AutoSize = true;
            this.lblVSubTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVSubTotal.Location = new System.Drawing.Point(184, 41);
            this.lblVSubTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVSubTotal.Name = "lblVSubTotal";
            this.lblVSubTotal.Size = new System.Drawing.Size(76, 17);
            this.lblVSubTotal.TabIndex = 2;
            this.lblVSubTotal.Text = ":        $0.00";
            this.lblVSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotal.Location = new System.Drawing.Point(11, 41);
            this.lblSubTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(60, 17);
            this.lblSubTotal.TabIndex = 1;
            this.lblSubTotal.Text = "Subtotal ";
            // 
            // lblBillTitle
            // 
            this.lblBillTitle.AutoSize = true;
            this.lblBillTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBillTitle.Location = new System.Drawing.Point(11, 10);
            this.lblBillTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBillTitle.Name = "lblBillTitle";
            this.lblBillTitle.Size = new System.Drawing.Size(113, 21);
            this.lblBillTitle.TabIndex = 0;
            this.lblBillTitle.Text = "Bill Summery";
            // 
            // pnlCustomerDetails
            // 
            this.pnlCustomerDetails.BackColor = System.Drawing.Color.White;
            this.pnlCustomerDetails.Controls.Add(this.txtCusPhone);
            this.pnlCustomerDetails.Controls.Add(this.txtCustName);
            this.pnlCustomerDetails.Controls.Add(this.btnRegisterCustomer);
            this.pnlCustomerDetails.Controls.Add(this.cmbCustomer);
            this.pnlCustomerDetails.Controls.Add(this.lblCustName);
            this.pnlCustomerDetails.Controls.Add(this.lblCustPhone);
            this.pnlCustomerDetails.Controls.Add(this.lblQuikSelect);
            this.pnlCustomerDetails.Controls.Add(this.lblCustomerTitle);
            this.pnlCustomerDetails.Location = new System.Drawing.Point(518, 41);
            this.pnlCustomerDetails.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlCustomerDetails.Name = "pnlCustomerDetails";
            this.pnlCustomerDetails.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.pnlCustomerDetails.Size = new System.Drawing.Size(270, 177);
            this.pnlCustomerDetails.TabIndex = 14;
            // 
            // txtCusPhone
            // 
            this.txtCusPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCusPhone.Location = new System.Drawing.Point(68, 120);
            this.txtCusPhone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCusPhone.Name = "txtCusPhone";
            this.txtCusPhone.ReadOnly = true;
            this.txtCusPhone.Size = new System.Drawing.Size(192, 25);
            this.txtCusPhone.TabIndex = 0;
            // 
            // txtCustName
            // 
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustName.Location = new System.Drawing.Point(68, 88);
            this.txtCustName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.ReadOnly = true;
            this.txtCustName.Size = new System.Drawing.Size(192, 25);
            this.txtCustName.TabIndex = 6;
            // 
            // btnRegisterCustomer
            // 
            this.btnRegisterCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.btnRegisterCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRegisterCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterCustomer.ForeColor = System.Drawing.Color.White;
            this.btnRegisterCustomer.Location = new System.Drawing.Point(158, 52);
            this.btnRegisterCustomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRegisterCustomer.Name = "btnRegisterCustomer";
            this.btnRegisterCustomer.Size = new System.Drawing.Size(101, 19);
            this.btnRegisterCustomer.TabIndex = 5;
            this.btnRegisterCustomer.Text = "Register Customer +";
            this.btnRegisterCustomer.UseVisualStyleBackColor = false;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(11, 52);
            this.cmbCustomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(140, 23);
            this.cmbCustomer.TabIndex = 4;
            // 
            // lblCustName
            // 
            this.lblCustName.AutoSize = true;
            this.lblCustName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustName.Location = new System.Drawing.Point(11, 91);
            this.lblCustName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(43, 17);
            this.lblCustName.TabIndex = 3;
            this.lblCustName.Text = "Name";
            // 
            // lblCustPhone
            // 
            this.lblCustPhone.AutoSize = true;
            this.lblCustPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustPhone.Location = new System.Drawing.Point(11, 124);
            this.lblCustPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCustPhone.Name = "lblCustPhone";
            this.lblCustPhone.Size = new System.Drawing.Size(44, 17);
            this.lblCustPhone.TabIndex = 2;
            this.lblCustPhone.Text = "Phone";
            // 
            // lblQuikSelect
            // 
            this.lblQuikSelect.AutoSize = true;
            this.lblQuikSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuikSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblQuikSelect.Location = new System.Drawing.Point(11, 34);
            this.lblQuikSelect.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQuikSelect.Name = "lblQuikSelect";
            this.lblQuikSelect.Size = new System.Drawing.Size(116, 15);
            this.lblQuikSelect.TabIndex = 1;
            this.lblQuikSelect.Text = "Quick select/search :";
            // 
            // lblCustomerTitle
            // 
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCustomerTitle.Location = new System.Drawing.Point(11, 10);
            this.lblCustomerTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Size = new System.Drawing.Size(140, 21);
            this.lblCustomerTitle.TabIndex = 0;
            this.lblCustomerTitle.Text = "Customer Details";
            // 
            // pnlCart
            // 
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.Controls.Add(this.btnClearCart);
            this.pnlCart.Controls.Add(this.dgvCurrentCart);
            this.pnlCart.Controls.Add(this.lblCart);
            this.pnlCart.Location = new System.Drawing.Point(11, 245);
            this.pnlCart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.pnlCart.Size = new System.Drawing.Size(495, 301);
            this.pnlCart.TabIndex = 13;
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(376, 10);
            this.btnClearCart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(105, 29);
            this.btnClearCart.TabIndex = 2;
            this.btnClearCart.Text = "Clear Cart";
            this.btnClearCart.UseVisualStyleBackColor = false;
            // 
            // dgvCurrentCart
            // 
            this.dgvCurrentCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrentCart.Location = new System.Drawing.Point(11, 53);
            this.dgvCurrentCart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvCurrentCart.Name = "dgvCurrentCart";
            this.dgvCurrentCart.RowHeadersWidth = 51;
            this.dgvCurrentCart.Size = new System.Drawing.Size(472, 223);
            this.dgvCurrentCart.TabIndex = 1;
            // 
            // lblCart
            // 
            this.lblCart.AutoSize = true;
            this.lblCart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCart.Location = new System.Drawing.Point(11, 10);
            this.lblCart.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCart.Name = "lblCart";
            this.lblCart.Size = new System.Drawing.Size(102, 21);
            this.lblCart.TabIndex = 0;
            this.lblCart.Text = "Current Cart";
            // 
            // pnlSearchMed
            // 
            this.pnlSearchMed.BackColor = System.Drawing.Color.White;
            this.pnlSearchMed.Controls.Add(this.dgvMedicines);
            this.pnlSearchMed.Controls.Add(this.btnFind);
            this.pnlSearchMed.Controls.Add(this.txtSearchMedicine);
            this.pnlSearchMed.Controls.Add(this.lblSearchTitle);
            this.pnlSearchMed.Location = new System.Drawing.Point(11, 41);
            this.pnlSearchMed.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSearchMed.Name = "pnlSearchMed";
            this.pnlSearchMed.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.pnlSearchMed.Size = new System.Drawing.Size(495, 191);
            this.pnlSearchMed.TabIndex = 12;
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Location = new System.Drawing.Point(11, 72);
            this.dgvMedicines.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.RowHeadersWidth = 51;
            this.dgvMedicines.Size = new System.Drawing.Size(472, 110);
            this.dgvMedicines.TabIndex = 4;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(440, 37);
            this.btnFind.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(44, 20);
            this.btnFind.TabIndex = 3;
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = false;
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMedicine.Location = new System.Drawing.Point(11, 37);
            this.txtSearchMedicine.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(436, 25);
            this.txtSearchMedicine.TabIndex = 2;
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSearchTitle.Location = new System.Drawing.Point(11, 10);
            this.lblSearchTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(136, 21);
            this.lblSearchTitle.TabIndex = 1;
            this.lblSearchTitle.Text = "Search Medicine";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblPageTitle.Location = new System.Drawing.Point(11, 6);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(173, 32);
            this.lblPageTitle.TabIndex = 11;
            this.lblPageTitle.Text = "POS Checkout";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.pnlSidebar.Controls.Add(this.piclogo);
            this.pnlSidebar.Controls.Add(this.button1);
            this.pnlSidebar.Controls.Add(this.label1);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(168, 543);
            this.pnlSidebar.TabIndex = 6;
            // 
            // piclogo
            // 
            this.piclogo.ErrorImage = null;
            this.piclogo.Image = ((System.Drawing.Image)(resources.GetObject("piclogo.Image")));
            this.piclogo.Location = new System.Drawing.Point(43, 52);
            this.piclogo.Name = "piclogo";
            this.piclogo.Size = new System.Drawing.Size(64, 64);
            this.piclogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.piclogo.TabIndex = 11;
            this.piclogo.TabStop = false;
            // 
            // button1
            // 
            this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(59)))), ((int)(((byte)(58)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(2, 232);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(161, 35);
            this.button1.TabIndex = 10;
            this.button1.Text = "Profile  ";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(26, 176);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 17);
            this.label1.TabIndex = 9;
            this.label1.Text = "Pharamcist Panel";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(-4, 133);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(172, 49);
            this.lblBrand.TabIndex = 8;
            this.lblBrand.Text = "Deen Pharma";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 506);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(168, 37);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // Profile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 543);
            this.Controls.Add(this.pnlHost);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Profile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Profile";
            this.pnlHost.ResumeLayout(false);
            this.pnlProfile.ResumeLayout(false);
            this.pnlProfile.PerformLayout();
            this.pnlIdStrip.ResumeLayout(false);
            this.pnlIdStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlProfileCard.ResumeLayout(false);
            this.pnlCheckout.ResumeLayout(false);
            this.pnlCheckout.PerformLayout();
            this.pnlBill.ResumeLayout(false);
            this.pnlBill.PerformLayout();
            this.pnlCustomerDetails.ResumeLayout(false);
            this.pnlCustomerDetails.PerformLayout();
            this.pnlCart.ResumeLayout(false);
            this.pnlCart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentCart)).EndInit();
            this.pnlSearchMed.ResumeLayout(false);
            this.pnlSearchMed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHost;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Panel pnlIdStrip;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button btnshow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlProfileCard;
        private System.Windows.Forms.Panel pnlTopDivider;
        private System.Windows.Forms.Panel pnlCheckout;
        private System.Windows.Forms.Panel pnlBill;
        private System.Windows.Forms.Label lblTaxAmount;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Button btnGenerateInvoice;
        private System.Windows.Forms.Button btnWallet;
        private System.Windows.Forms.Button btnCard;
        private System.Windows.Forms.Button btnCash;
        private System.Windows.Forms.Label lblVTotalAmount;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Label lblDiscountAmount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblVSubTotal;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblBillTitle;
        private System.Windows.Forms.Panel pnlCustomerDetails;
        private System.Windows.Forms.TextBox txtCusPhone;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Button btnRegisterCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.Label lblCustPhone;
        private System.Windows.Forms.Label lblQuikSelect;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.DataGridView dgvCurrentCart;
        private System.Windows.Forms.Label lblCart;
        private System.Windows.Forms.Panel pnlSearchMed;
        private System.Windows.Forms.DataGridView dgvMedicines;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox piclogo;
    }
}