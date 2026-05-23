using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tvp_lab1
{
    public partial class userinformation : Form
    {
        authorization parent;
        public userinformation(authorization au)
        {
            //authorization form1 = new authorization();
            //DialogResult result = form1.ShowDialog();
            parent = au;
            InitializeComponent();
            nametextbox.Text = parent.accounts[parent.account][1];
            lastnametextbox.Text = parent.accounts[parent.account][2];
            emailtextbox.Text = parent.accounts[parent.account][3];
        }

        /*private void userinformation_FormClosed(object sender,FormClosedEventArgs e)
        {
            Application.Exit();
        }*/
        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            parent.Show();
            Close();
        }

        private void edname_CheckedChanged(object sender, EventArgs e)
        {
            if (edname.Checked)
            {
                nametextbox.ReadOnly = false;
                nametextbox.Enabled = true;
                nametextbox.Cursor = Cursors.IBeam;
            }
            else
            {
                parent.accounts[parent.account][1] = nametextbox.Text;
                parent.record();
                parent.check();
                nametextbox.ReadOnly = true;
                nametextbox.Enabled = false;
                nametextbox.Cursor = Cursors.Default;
            }
        }

        private void edlastname_CheckedChanged(object sender, EventArgs e)
        {
            if (edlastname.Checked)
            {
                lastnametextbox.ReadOnly = false;
                lastnametextbox.Enabled = true;
                lastnametextbox.Cursor = Cursors.IBeam;
            }
            else
            {
                parent.accounts[parent.account][2] = lastnametextbox.Text;
                parent.record();
                parent.check();
                lastnametextbox.ReadOnly = true;
                lastnametextbox.Enabled = false;
                lastnametextbox.Cursor = Cursors.Default;
            }
        }

        private void edemail_CheckedChanged(object sender, EventArgs e)
        {
            if (edemail.Checked)
            {
                emailtextbox.ReadOnly = false;
                emailtextbox.Enabled = true;
                emailtextbox.Cursor = Cursors.IBeam;
            }
            else
            {
                parent.accounts[parent.account][3] = emailtextbox.Text;
                parent.record();
                parent.check();
                emailtextbox.ReadOnly = true;
                emailtextbox.Enabled = false;
                emailtextbox.Cursor = Cursors.Default;
            }
        }

        private void infofusername_Enter(object sender, EventArgs e)
        {
            infofusername.Text = "Information of " + parent.account;
        }
    }
}