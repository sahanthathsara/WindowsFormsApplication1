namespace WindowsFormsApplication1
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
            this.lblskillsinternational = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblpassword = new System.Windows.Forms.Label();
            this.grplogin = new System.Windows.Forms.GroupBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnClick_Clear = new System.Windows.Forms.Button();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.btnClick_Login = new System.Windows.Forms.Button();
            this.btnClick_Exit = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grplogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblskillsinternational
            // 
            this.lblskillsinternational.AutoSize = true;
            this.lblskillsinternational.Location = new System.Drawing.Point(309, 334);
            this.lblskillsinternational.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblskillsinternational.Name = "lblskillsinternational";
            this.lblskillsinternational.Size = new System.Drawing.Size(300, 38);
            this.lblskillsinternational.TabIndex = 0;
            this.lblskillsinternational.Text = "Skills International";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(23, 83);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(110, 25);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username";
            // 
            // lblpassword
            // 
            this.lblpassword.AutoSize = true;
            this.lblpassword.Location = new System.Drawing.Point(27, 152);
            this.lblpassword.Name = "lblpassword";
            this.lblpassword.Size = new System.Drawing.Size(106, 25);
            this.lblpassword.TabIndex = 2;
            this.lblpassword.Text = "Password";
            // 
            // grplogin
            // 
            this.grplogin.Controls.Add(this.txtPassword);
            this.grplogin.Controls.Add(this.btnClick_Clear);
            this.grplogin.Controls.Add(this.txtUsername);
            this.grplogin.Controls.Add(this.btnClick_Login);
            this.grplogin.Controls.Add(this.lblUsername);
            this.grplogin.Controls.Add(this.lblpassword);
            this.grplogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grplogin.Location = new System.Drawing.Point(292, 386);
            this.grplogin.Name = "grplogin";
            this.grplogin.Size = new System.Drawing.Size(609, 319);
            this.grplogin.TabIndex = 3;
            this.grplogin.TabStop = false;
            this.grplogin.Text = "Login";
            this.grplogin.Enter += new System.EventHandler(this.grplogin_Enter);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(239, 149);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(260, 30);
            this.txtPassword.TabIndex = 4;
            // 
            // btnClick_Clear
            // 
            this.btnClick_Clear.BackColor = System.Drawing.Color.Lime;
            this.btnClick_Clear.Location = new System.Drawing.Point(396, 240);
            this.btnClick_Clear.Name = "btnClick_Clear";
            this.btnClick_Clear.Size = new System.Drawing.Size(174, 51);
            this.btnClick_Clear.TabIndex = 5;
            this.btnClick_Clear.Text = "Clear";
            this.btnClick_Clear.UseVisualStyleBackColor = false;
            this.btnClick_Clear.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(239, 83);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(260, 30);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.Text = "  ";
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            // 
            // btnClick_Login
            // 
            this.btnClick_Login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnClick_Login.Location = new System.Drawing.Point(28, 239);
            this.btnClick_Login.Name = "btnClick_Login";
            this.btnClick_Login.Size = new System.Drawing.Size(112, 52);
            this.btnClick_Login.TabIndex = 4;
            this.btnClick_Login.Text = "Login";
            this.btnClick_Login.UseVisualStyleBackColor = false;
            this.btnClick_Login.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnClick_Exit
            // 
            this.btnClick_Exit.BackColor = System.Drawing.Color.Red;
            this.btnClick_Exit.Location = new System.Drawing.Point(207, 711);
            this.btnClick_Exit.Name = "btnClick_Exit";
            this.btnClick_Exit.Size = new System.Drawing.Size(165, 43);
            this.btnClick_Exit.TabIndex = 6;
            this.btnClick_Exit.Text = "Exit";
            this.btnClick_Exit.UseVisualStyleBackColor = false;
            this.btnClick_Exit.Click += new System.EventHandler(this.button3_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.unnamed;
            this.pictureBox1.Location = new System.Drawing.Point(360, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(490, 300);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(20F, 38F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 1055);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnClick_Exit);
            this.Controls.Add(this.grplogin);
            this.Controls.Add(this.lblskillsinternational);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "Form1";
            this.Text = "frmskillinternational";
            this.grplogin.ResumeLayout(false);
            this.grplogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblskillsinternational;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblpassword;
        private System.Windows.Forms.GroupBox grplogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button btnClick_Login;
        private System.Windows.Forms.Button btnClick_Clear;

        private System.Windows.Forms.Button btnClick_Exit;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

