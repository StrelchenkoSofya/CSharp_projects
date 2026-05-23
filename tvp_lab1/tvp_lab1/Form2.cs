using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace tvp_lab1
{
    public partial class createnewuser : Form
    {
        authorization parent;
        public createnewuser(authorization au)
        {
            parent = au;
            InitializeComponent();
        }
        /*private void createnewuser_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }*/
        /*private void createnewuser_FormClosing(object sender,FormClosingEventArgs e)
        {
            Application.Exit();
        }*/
        private void cancel_Click(object sender, EventArgs e)
        {
            parent.Show();
            Close();
        }

        private void create_Click(object sender, EventArgs e)
        {
            if ((usernametextbox.Text != "") && (passwordtextbox.Text != ""))
            {
                if (parent.accounts.ContainsKey(usernametextbox.Text))
                {
                    MessageBox.Show("Имя уже занято другим пользователем.", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (passwordtextbox.Text != password2textbox.Text)
                    {
                        MessageBox.Show("Пароли не совпадают.", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        List<string> info = new List<string>(4);
                        info.Add(passwordtextbox.Text);
                        info.Add("");
                        info.Add("");
                        info.Add("");
                        parent.accounts.Add(usernametextbox.Text, info);
                        parent.record();
                        parent.check();
                        parent.account = usernametextbox.Text;
                        userinformation ui = new userinformation(parent);
                        ui.Show();
                        Close();
                    }
                }
            }
        }
    }
}
