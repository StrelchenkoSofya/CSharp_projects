using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tvp_lab3._1
{
    public partial class Game : UserControl
    {
        public int h = 0;
        public int w = 0;
        public int n = 5;
        public List<rect> r = new List<rect>();
        public bool win = false;
        public bool lose = false;
        public Random rand = new Random();
        public int c = 0;

        public Game()
        {
            InitializeComponent();
            h = this.Height;
            w = this.Width;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (c == 0)
            {
                rect a = new rect(this);
                a.Location = new System.Drawing.Point(a.x, a.y);
                this.Controls.Add(a);
                a.BringToFront();
                r.Add(a);
                this.Invalidate();
                c++;
            }
            else
            {
                if (r.Count == 0)
                {
                    timer1.Stop();
                    win = true;
                }
                else
                {
                    if (r.Count == n * 2)
                    {
                        timer1.Stop();
                        lose = true;
                    }
                    else
                    {
                        rect a = new rect(this);
                        a.Location = new System.Drawing.Point(a.x, a.y);
                        this.Controls.Add(a);
                        a.BringToFront();
                        r.Add(a);
                        this.Invalidate();
                        c++;
                    }
                }
            }
            if (win)
            {
                MessageBox.Show("Вы выиграли!", "Игра завершена", MessageBoxButtons.OK, MessageBoxIcon.None);
            }
            else if (lose)
            {
                MessageBox.Show("Вы проиграли", "Игра завершена", MessageBoxButtons.OK, MessageBoxIcon.None);
            }
        }
    }
}
