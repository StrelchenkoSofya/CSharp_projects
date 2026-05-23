using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace tvp_lab1
{
    public partial class authorization : Form
    {
        public Dictionary<string, List<string>> accounts = new Dictionary<string, List<string>>();
        public string account;
        public void read()
        {
            string fileName = "Accounts.txt";
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                int count_of_acc = Convert.ToInt32(reader.ReadLine());
                for(int q = 0; q < count_of_acc; q++)
                {
                    line = reader.ReadLine();
                    List<string> info = new List<string>(4);
                    string user = "";
                    string inf = "";
                    int f = 0;
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (f == 0)
                        {
                            if (line[i] != ' ')
                            {
                                user += line[i];
                            }
                            else
                            {
                                f = 1;
                            }
                        }
                        else
                        {
                            if (line[i] != ' ')
                            {
                                inf += line[i];
                            }
                            else
                            {
                                if (inf == "-")
                                {
                                    inf = "";
                                }
                                info.Add(inf);
                                inf = "";
                            }
                        }
                    }
                    if (inf == "-")
                    {
                        inf = "";
                    }
                    info.Add(inf);
                    accounts.Add(user, info);
                }
            }
        }

        public void record()
        {
            string fileName = "Accounts.txt";
            using (StreamWriter writer = new StreamWriter(fileName, false))
            {
                writer.WriteLine(Convert.ToString(accounts.Count));
                foreach(var account in accounts)
                {
                    if (account.Value[1] == "")
                    {
                        account.Value[1] = "-";
                    }
                    if (account.Value[2] == "")
                    {
                        account.Value[2] = "-";
                    }
                    if (account.Value[3] == "")
                    {
                        account.Value[3] = "-";
                    }
                    writer.WriteLine(account.Key + " " + account.Value[0] + " " + account.Value[1] + " " + account.Value[2] + " " + account.Value[3]);
                }
            }
        }

        public void check()
        {
            foreach(var account in accounts)
            {
                if (account.Value[1] == "-")
                {
                    account.Value[1] = "";
                }
                if (account.Value[2] == "-")
                {
                    account.Value[2] = "";
                }
                if (account.Value[3] == "-")
                {
                    account.Value[3] = "";
                }
            }
        }
        public authorization()
        {
            InitializeComponent();
            read();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void create_Click(object sender, EventArgs e)
        {
            createnewuser acnu = new createnewuser(this);
            acnu.Show();
            Hide();
            //this.DialogResult = DialogResult.No;
        }

        private void ok_Click(object sender, EventArgs e)
        {
            if (accounts.ContainsKey(textBox1.Text))
            {
                if (accounts[textBox1.Text][0] == textBox2.Text)
                {
                    account = textBox1.Text;
                    userinformation aui = new userinformation(this);
                    aui.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Введен неверный пароль.", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Пользователь не авторизован.", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
