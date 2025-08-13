namespace WindowsFormsApplication1
{
    partial class Form2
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
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.grpstudentregistration = new System.Windows.Forms.GroupBox();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnregister = new System.Windows.Forms.Button();
            this.grpparentdetail = new System.Windows.Forms.GroupBox();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.txtNIC = new System.Windows.Forms.TextBox();
            this.txtParentName = new System.Windows.Forms.TextBox();
            this.lblcontactnumber = new System.Windows.Forms.Label();
            this.lblnic = new System.Windows.Forms.Label();
            this.lblparentname = new System.Windows.Forms.Label();
            this.grpcontactdetails = new System.Windows.Forms.GroupBox();
            this.txtHomePhone = new System.Windows.Forms.TextBox();
            this.lblhomephone = new System.Windows.Forms.Label();
            this.txtMobilePhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblmobilephone = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.lbladdress = new System.Windows.Forms.Label();
            this.cmbRegNo = new System.Windows.Forms.ComboBox();
            this.grpbasicdetail = new System.Windows.Forms.GroupBox();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lbldateofbirth = new System.Windows.Forms.Label();
            this.lbllastname = new System.Windows.Forms.Label();
            this.lblfirstname = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.lblregno = new System.Windows.Forms.Label();
            this.lblskillsinternational = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.linkexit = new System.Windows.Forms.LinkLabel();
            this.grpstudentregistration.SuspendLayout();
            this.grpparentdetail.SuspendLayout();
            this.grpcontactdetails.SuspendLayout();
            this.grpbasicdetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(49, 42);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(48, 16);
            this.linkLabel1.TabIndex = 0;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Logout";
            this.linkLabel1.UseWaitCursor = true;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);
            // 
            // grpstudentregistration
            // 
            this.grpstudentregistration.Controls.Add(this.btnupdate);
            this.grpstudentregistration.Controls.Add(this.btndelete);
            this.grpstudentregistration.Controls.Add(this.btnclear);
            this.grpstudentregistration.Controls.Add(this.btnregister);
            this.grpstudentregistration.Controls.Add(this.grpparentdetail);
            this.grpstudentregistration.Controls.Add(this.grpcontactdetails);
            this.grpstudentregistration.Controls.Add(this.cmbRegNo);
            this.grpstudentregistration.Controls.Add(this.grpbasicdetail);
            this.grpstudentregistration.Controls.Add(this.lblregno);
            this.grpstudentregistration.Location = new System.Drawing.Point(52, 80);
            this.grpstudentregistration.Name = "grpstudentregistration";
            this.grpstudentregistration.Size = new System.Drawing.Size(1060, 694);
            this.grpstudentregistration.TabIndex = 1;
            this.grpstudentregistration.TabStop = false;
            this.grpstudentregistration.Text = "Student Registration";
            this.grpstudentregistration.UseWaitCursor = true;
            // 
            // btnupdate
            // 
            this.btnupdate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(193, 652);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(86, 31);
            this.btnupdate.TabIndex = 10;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.UseWaitCursor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(833, 651);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(106, 32);
            this.btndelete.TabIndex = 9;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.UseWaitCursor = true;
            this.btndelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(636, 652);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(124, 31);
            this.btnclear.TabIndex = 8;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.UseWaitCursor = true;
            // 
            // btnregister
            // 
            this.btnregister.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnregister.Location = new System.Drawing.Point(23, 652);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(126, 31);
            this.btnregister.TabIndex = 6;
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = true;
            this.btnregister.UseWaitCursor = true;
            this.btnregister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // grpparentdetail
            // 
            this.grpparentdetail.Controls.Add(this.txtContactNo);
            this.grpparentdetail.Controls.Add(this.txtNIC);
            this.grpparentdetail.Controls.Add(this.txtParentName);
            this.grpparentdetail.Controls.Add(this.lblcontactnumber);
            this.grpparentdetail.Controls.Add(this.lblnic);
            this.grpparentdetail.Controls.Add(this.lblparentname);
            this.grpparentdetail.Location = new System.Drawing.Point(23, 493);
            this.grpparentdetail.Name = "grpparentdetail";
            this.grpparentdetail.Size = new System.Drawing.Size(700, 144);
            this.grpparentdetail.TabIndex = 5;
            this.grpparentdetail.TabStop = false;
            this.grpparentdetail.Text = "Parent Detail";
            this.grpparentdetail.UseWaitCursor = true;
            // 
            // txtContactNo
            // 
            this.txtContactNo.Location = new System.Drawing.Point(147, 109);
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(127, 22);
            this.txtContactNo.TabIndex = 5;
            this.txtContactNo.UseWaitCursor = true;
            // 
            // txtNIC
            // 
            this.txtNIC.Location = new System.Drawing.Point(147, 69);
            this.txtNIC.Name = "txtNIC";
            this.txtNIC.Size = new System.Drawing.Size(127, 22);
            this.txtNIC.TabIndex = 4;
            this.txtNIC.UseWaitCursor = true;
            // 
            // txtParentName
            // 
            this.txtParentName.Location = new System.Drawing.Point(147, 40);
            this.txtParentName.Name = "txtParentName";
            this.txtParentName.Size = new System.Drawing.Size(308, 22);
            this.txtParentName.TabIndex = 3;
            this.txtParentName.UseWaitCursor = true;
            // 
            // lblcontactnumber
            // 
            this.lblcontactnumber.AutoSize = true;
            this.lblcontactnumber.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcontactnumber.Location = new System.Drawing.Point(4, 108);
            this.lblcontactnumber.Name = "lblcontactnumber";
            this.lblcontactnumber.Size = new System.Drawing.Size(138, 22);
            this.lblcontactnumber.TabIndex = 2;
            this.lblcontactnumber.Text = "Contact Number";
            this.lblcontactnumber.UseWaitCursor = true;
            // 
            // lblnic
            // 
            this.lblnic.AutoSize = true;
            this.lblnic.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnic.Location = new System.Drawing.Point(43, 68);
            this.lblnic.Name = "lblnic";
            this.lblnic.Size = new System.Drawing.Size(43, 22);
            this.lblnic.TabIndex = 1;
            this.lblnic.Text = "NIC";
            this.lblnic.UseWaitCursor = true;
            // 
            // lblparentname
            // 
            this.lblparentname.AutoSize = true;
            this.lblparentname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblparentname.Location = new System.Drawing.Point(24, 34);
            this.lblparentname.Name = "lblparentname";
            this.lblparentname.Size = new System.Drawing.Size(111, 22);
            this.lblparentname.TabIndex = 0;
            this.lblparentname.Text = "Parent Name";
            this.lblparentname.UseWaitCursor = true;
            // 
            // grpcontactdetails
            // 
            this.grpcontactdetails.Controls.Add(this.txtHomePhone);
            this.grpcontactdetails.Controls.Add(this.lblhomephone);
            this.grpcontactdetails.Controls.Add(this.txtMobilePhone);
            this.grpcontactdetails.Controls.Add(this.txtEmail);
            this.grpcontactdetails.Controls.Add(this.txtAddress);
            this.grpcontactdetails.Controls.Add(this.lblmobilephone);
            this.grpcontactdetails.Controls.Add(this.lblemail);
            this.grpcontactdetails.Controls.Add(this.lbladdress);
            this.grpcontactdetails.Location = new System.Drawing.Point(23, 285);
            this.grpcontactdetails.Name = "grpcontactdetails";
            this.grpcontactdetails.Size = new System.Drawing.Size(692, 180);
            this.grpcontactdetails.TabIndex = 4;
            this.grpcontactdetails.TabStop = false;
            this.grpcontactdetails.Text = "Contact Details";
            this.grpcontactdetails.UseWaitCursor = true;
            // 
            // txtHomePhone
            // 
            this.txtHomePhone.Location = new System.Drawing.Point(492, 131);
            this.txtHomePhone.Name = "txtHomePhone";
            this.txtHomePhone.Size = new System.Drawing.Size(100, 22);
            this.txtHomePhone.TabIndex = 7;
            this.txtHomePhone.UseWaitCursor = true;
            // 
            // lblhomephone
            // 
            this.lblhomephone.AutoSize = true;
            this.lblhomephone.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhomephone.Location = new System.Drawing.Point(360, 131);
            this.lblhomephone.Name = "lblhomephone";
            this.lblhomephone.Size = new System.Drawing.Size(110, 22);
            this.lblhomephone.TabIndex = 6;
            this.lblhomephone.Text = "Home Phone";
            this.lblhomephone.UseWaitCursor = true;
            // 
            // txtMobilePhone
            // 
            this.txtMobilePhone.Location = new System.Drawing.Point(147, 128);
            this.txtMobilePhone.Name = "txtMobilePhone";
            this.txtMobilePhone.Size = new System.Drawing.Size(100, 22);
            this.txtMobilePhone.TabIndex = 5;
            this.txtMobilePhone.UseWaitCursor = true;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(147, 92);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(323, 22);
            this.txtEmail.TabIndex = 4;
            this.txtEmail.UseWaitCursor = true;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(147, 21);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(323, 49);
            this.txtAddress.TabIndex = 3;
            this.txtAddress.UseWaitCursor = true;
            // 
            // lblmobilephone
            // 
            this.lblmobilephone.AutoSize = true;
            this.lblmobilephone.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmobilephone.Location = new System.Drawing.Point(6, 131);
            this.lblmobilephone.Name = "lblmobilephone";
            this.lblmobilephone.Size = new System.Drawing.Size(121, 22);
            this.lblmobilephone.TabIndex = 2;
            this.lblmobilephone.Text = "Mobile Phone";
            this.lblmobilephone.UseWaitCursor = true;
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblemail.Location = new System.Drawing.Point(43, 92);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(57, 22);
            this.lblemail.TabIndex = 1;
            this.lblemail.Text = "Email";
            this.lblemail.UseWaitCursor = true;
            // 
            // lbladdress
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladdress.Location = new System.Drawing.Point(24, 37);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Size = new System.Drawing.Size(76, 22);
            this.lbladdress.TabIndex = 0;
            this.lbladdress.Text = "Address";
            this.lbladdress.UseWaitCursor = true;
            // 
            // cmbRegNo
            // 
            this.cmbRegNo.FormattingEnabled = true;
            this.cmbRegNo.Location = new System.Drawing.Point(211, 31);
            this.cmbRegNo.Name = "cmbRegNo";
            this.cmbRegNo.Size = new System.Drawing.Size(121, 24);
            this.cmbRegNo.TabIndex = 3;
            this.cmbRegNo.UseWaitCursor = true;
            this.cmbRegNo.SelectedIndexChanged += new System.EventHandler(this.cmbRegNo_SelectedIndexChanged);
            // 
            // grpbasicdetail
            // 
            this.grpbasicdetail.Controls.Add(this.dtpDOB);
            this.grpbasicdetail.Controls.Add(this.lbldateofbirth);
            this.grpbasicdetail.Controls.Add(this.lbllastname);
            this.grpbasicdetail.Controls.Add(this.lblfirstname);
            this.grpbasicdetail.Controls.Add(this.lblGender);
            this.grpbasicdetail.Controls.Add(this.label1);
            this.grpbasicdetail.Controls.Add(this.rbFemale);
            this.grpbasicdetail.Controls.Add(this.rbMale);
            this.grpbasicdetail.Controls.Add(this.txtLastName);
            this.grpbasicdetail.Controls.Add(this.txtFirstName);
            this.grpbasicdetail.Controls.Add(this.linkLabel2);
            this.grpbasicdetail.Location = new System.Drawing.Point(23, 61);
            this.grpbasicdetail.Name = "grpbasicdetail";
            this.grpbasicdetail.Size = new System.Drawing.Size(686, 205);
            this.grpbasicdetail.TabIndex = 2;
            this.grpbasicdetail.TabStop = false;
            this.grpbasicdetail.Text = "Basic Detail";
            this.grpbasicdetail.UseWaitCursor = true;
            // 
            // dtpDOB
            // 
            this.dtpDOB.Location = new System.Drawing.Point(188, 130);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(240, 22);
            this.dtpDOB.TabIndex = 18;
            this.dtpDOB.UseWaitCursor = true;
            this.dtpDOB.Value = new System.DateTime(2025, 3, 1, 22, 45, 18, 0);
            // 
            // lbldateofbirth
            // 
            this.lbldateofbirth.AutoSize = true;
            this.lbldateofbirth.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldateofbirth.Location = new System.Drawing.Point(74, 130);
            this.lbldateofbirth.Name = "lbldateofbirth";
            this.lbldateofbirth.Size = new System.Drawing.Size(47, 22);
            this.lbldateofbirth.TabIndex = 17;
            this.lbldateofbirth.Text = "Date";
            this.lbldateofbirth.UseWaitCursor = true;
            // 
            // lbllastname
            // 
            this.lbllastname.AutoSize = true;
            this.lbllastname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllastname.Location = new System.Drawing.Point(74, 85);
            this.lbllastname.Name = "lbllastname";
            this.lbllastname.Size = new System.Drawing.Size(89, 22);
            this.lbllastname.TabIndex = 16;
            this.lbllastname.Text = "Last name";
            this.lbllastname.UseWaitCursor = true;
            // 
            // lblfirstname
            // 
            this.lblfirstname.AutoSize = true;
            this.lblfirstname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfirstname.Location = new System.Drawing.Point(74, 42);
            this.lblfirstname.Name = "lblfirstname";
            this.lblfirstname.Size = new System.Drawing.Size(98, 22);
            this.lblfirstname.TabIndex = 15;
            this.lblfirstname.Text = "First Name";
            this.lblfirstname.UseWaitCursor = true;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(74, 175);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(68, 22);
            this.lblGender.TabIndex = 14;
            this.lblGender.Text = "Gender";
            this.lblGender.UseWaitCursor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(75, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 11;
            this.label1.UseWaitCursor = true;
            // 
            // rbFemale
            // 
            this.rbFemale.AutoSize = true;
            this.rbFemale.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbFemale.Location = new System.Drawing.Point(353, 173);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(89, 26);
            this.rbFemale.TabIndex = 9;
            this.rbFemale.TabStop = true;
            this.rbFemale.Text = "Female";
            this.rbFemale.UseVisualStyleBackColor = true;
            this.rbFemale.UseWaitCursor = true;
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMale.Location = new System.Drawing.Point(188, 173);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(72, 26);
            this.rbMale.TabIndex = 8;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "Male";
            this.rbMale.UseVisualStyleBackColor = true;
            this.rbMale.UseWaitCursor = true;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(188, 85);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(244, 22);
            this.txtLastName.TabIndex = 6;
            this.txtLastName.UseWaitCursor = true;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(188, 41);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(244, 22);
            this.txtFirstName.TabIndex = 5;
            this.txtFirstName.UseWaitCursor = true;
            // 
            // linkLabel2
            // 
            this.linkLabel2.Location = new System.Drawing.Point(0, 0);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(100, 23);
            this.linkLabel2.TabIndex = 19;
            this.linkLabel2.UseWaitCursor = true;
            // 
            // lblregno
            // 
            this.lblregno.AutoSize = true;
            this.lblregno.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblregno.Location = new System.Drawing.Point(107, 30);
            this.lblregno.Name = "lblregno";
            this.lblregno.Size = new System.Drawing.Size(70, 22);
            this.lblregno.TabIndex = 0;
            this.lblregno.Text = "Reg No";
            this.lblregno.UseWaitCursor = true;
            // 
            // lblskillsinternational
            // 
            this.lblskillsinternational.AutoSize = true;
            this.lblskillsinternational.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblskillsinternational.Location = new System.Drawing.Point(381, 9);
            this.lblskillsinternational.Name = "lblskillsinternational";
            this.lblskillsinternational.Size = new System.Drawing.Size(245, 32);
            this.lblskillsinternational.TabIndex = 0;
            this.lblskillsinternational.Text = "Skills International";
            // 
            // linkexit
            // 
            this.linkexit.AutoSize = true;
            this.linkexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkexit.Location = new System.Drawing.Point(1027, 796);
            this.linkexit.Name = "linkexit";
            this.linkexit.Size = new System.Drawing.Size(37, 20);
            this.linkexit.TabIndex = 2;
            this.linkexit.TabStop = true;
            this.linkexit.Text = "Exit";
            this.linkexit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelExit_LinkClicked);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 825);
            this.Controls.Add(this.linkexit);
            this.Controls.Add(this.lblskillsinternational);
            this.Controls.Add(this.grpstudentregistration);
            this.Controls.Add(this.linkLabel1);
            this.Name = "Form2";
            this.Text = "Registration";
            this.grpstudentregistration.ResumeLayout(false);
            this.grpstudentregistration.PerformLayout();
            this.grpparentdetail.ResumeLayout(false);
            this.grpparentdetail.PerformLayout();
            this.grpcontactdetails.ResumeLayout(false);
            this.grpcontactdetails.PerformLayout();
            this.grpbasicdetail.ResumeLayout(false);
            this.grpbasicdetail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.GroupBox grpstudentregistration;
        private System.Windows.Forms.GroupBox grpcontactdetails;
        private System.Windows.Forms.TextBox txtHomePhone;
        private System.Windows.Forms.Label lblhomephone;
        private System.Windows.Forms.TextBox txtMobilePhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblmobilephone;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.ComboBox cmbRegNo;
        private System.Windows.Forms.GroupBox grpbasicdetail;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.Label lblregno;
        private System.Windows.Forms.Label lblskillsinternational;
        private System.Windows.Forms.Label lbldateofbirth;
        private System.Windows.Forms.Label lbllastname;
        private System.Windows.Forms.Label lblfirstname;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.GroupBox grpparentdetail;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.TextBox txtParentName;
        private System.Windows.Forms.Label lblcontactnumber;
        private System.Windows.Forms.Label lblnic;
        private System.Windows.Forms.Label lblparentname;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.LinkLabel linkexit;
    }
}