using System.Runtime.CompilerServices;

namespace tvp_lab1
{
    partial class userinformation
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
            this.infofusername = new System.Windows.Forms.GroupBox();
            this.edemail = new System.Windows.Forms.CheckBox();
            this.edlastname = new System.Windows.Forms.CheckBox();
            this.edname = new System.Windows.Forms.CheckBox();
            this.emailtextbox = new System.Windows.Forms.TextBox();
            this.lastnametextbox = new System.Windows.Forms.TextBox();
            this.nametextbox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.logout = new System.Windows.Forms.Button();
            this.exit = new System.Windows.Forms.Button();
            this.infofusername.SuspendLayout();
            this.SuspendLayout();
            //this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.userinformation_FormClosed);
            // 
            // infofusername
            // 
            this.infofusername.Controls.Add(this.edemail);
            this.infofusername.Controls.Add(this.edlastname);
            this.infofusername.Controls.Add(this.edname);
            this.infofusername.Controls.Add(this.emailtextbox);
            this.infofusername.Controls.Add(this.lastnametextbox);
            this.infofusername.Controls.Add(this.nametextbox);
            this.infofusername.Controls.Add(this.label3);
            this.infofusername.Controls.Add(this.label2);
            this.infofusername.Controls.Add(this.label1);
            this.infofusername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infofusername.Location = new System.Drawing.Point(12, 15);
            this.infofusername.Name = "infofusername";
            this.infofusername.Size = new System.Drawing.Size(458, 187);
            this.infofusername.TabIndex = 0;
            this.infofusername.TabStop = false;
            this.infofusername.Text = "Information of Username";
            this.infofusername.Enter += new System.EventHandler(this.infofusername_Enter);
            // 
            // edemail
            // 
            this.edemail.Appearance = System.Windows.Forms.Appearance.Button;
            this.edemail.AutoSize = true;
            this.edemail.Location = new System.Drawing.Point(371, 128);
            this.edemail.Name = "edemail";
            this.edemail.Size = new System.Drawing.Size(64, 30);
            this.edemail.TabIndex = 7;
            this.edemail.Text = "<-Edit";
            this.edemail.UseVisualStyleBackColor = true;
            this.edemail.CheckedChanged += new System.EventHandler(this.edemail_CheckedChanged);
            // 
            // edlastname
            // 
            this.edlastname.Appearance = System.Windows.Forms.Appearance.Button;
            this.edlastname.AutoSize = true;
            this.edlastname.Location = new System.Drawing.Point(371, 82);
            this.edlastname.Name = "edlastname";
            this.edlastname.Size = new System.Drawing.Size(64, 30);
            this.edlastname.TabIndex = 6;
            this.edlastname.Text = "<-Edit";
            this.edlastname.UseVisualStyleBackColor = true;
            this.edlastname.CheckedChanged += new System.EventHandler(this.edlastname_CheckedChanged);
            // 
            // edname
            // 
            this.edname.Appearance = System.Windows.Forms.Appearance.Button;
            this.edname.AutoSize = true;
            this.edname.Location = new System.Drawing.Point(371, 41);
            this.edname.Name = "edname";
            this.edname.Size = new System.Drawing.Size(64, 30);
            this.edname.TabIndex = 3;
            this.edname.Text = "<-Edit";
            this.edname.UseVisualStyleBackColor = true;
            this.edname.CheckedChanged += new System.EventHandler(this.edname_CheckedChanged);
            // 
            // emailtextbox
            // 
            this.emailtextbox.Cursor = System.Windows.Forms.Cursors.Default;
            this.emailtextbox.Enabled = false;
            this.emailtextbox.Location = new System.Drawing.Point(134, 130);
            this.emailtextbox.Name = "emailtextbox";
            this.emailtextbox.ReadOnly = true;
            this.emailtextbox.Size = new System.Drawing.Size(216, 26);
            this.emailtextbox.TabIndex = 5;
            // 
            // lastnametextbox
            // 
            this.lastnametextbox.Cursor = System.Windows.Forms.Cursors.Default;
            this.lastnametextbox.Enabled = false;
            this.lastnametextbox.Location = new System.Drawing.Point(134, 84);
            this.lastnametextbox.Name = "lastnametextbox";
            this.lastnametextbox.ReadOnly = true;
            this.lastnametextbox.Size = new System.Drawing.Size(216, 26);
            this.lastnametextbox.TabIndex = 4;
            // 
            // nametextbox
            // 
            this.nametextbox.Cursor = System.Windows.Forms.Cursors.Default;
            this.nametextbox.Enabled = false;
            this.nametextbox.Location = new System.Drawing.Point(134, 43);
            this.nametextbox.Name = "nametextbox";
            this.nametextbox.ReadOnly = true;
            this.nametextbox.Size = new System.Drawing.Size(216, 26);
            this.nametextbox.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "e-mail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Last name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name";
            // 
            // logout
            // 
            this.logout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.logout.Location = new System.Drawing.Point(42, 208);
            this.logout.Name = "logout";
            this.logout.Size = new System.Drawing.Size(105, 33);
            this.logout.TabIndex = 1;
            this.logout.Text = "Logout";
            this.logout.UseVisualStyleBackColor = true;
            this.logout.Click += new System.EventHandler(this.logout_Click);
            // 
            // exit
            // 
            this.exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exit.Location = new System.Drawing.Point(327, 208);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(105, 33);
            this.exit.TabIndex = 2;
            this.exit.Text = "Exit";
            this.exit.UseVisualStyleBackColor = true;
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // userinformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 253);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.logout);
            this.Controls.Add(this.infofusername);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "userinformation";
            this.Text = "User Information";
            this.infofusername.ResumeLayout(false);
            this.infofusername.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox infofusername;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button logout;
        private System.Windows.Forms.Button exit;
        private System.Windows.Forms.TextBox emailtextbox;
        private System.Windows.Forms.TextBox lastnametextbox;
        private System.Windows.Forms.TextBox nametextbox;
        private System.Windows.Forms.CheckBox edemail;
        private System.Windows.Forms.CheckBox edlastname;
        private System.Windows.Forms.CheckBox edname;
    }
}