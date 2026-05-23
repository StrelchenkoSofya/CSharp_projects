using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace tvp_lab3._1
{
    public partial class rect : UserControl
    {
        public int or = 0;
        public int x = 0;
        public int y = 0;
        Color col = new Color();
        Game game;
        int ind = 0;
        int a1 = 200;
        int a2 = 30;

        public rect(Game g)
        {
            InitializeComponent();
            game = g;
            or = game.rand.Next(2);
            if (or == 0)
            {
                x = game.rand.Next(game.w - a1);
                y = game.rand.Next(game.h - a2);
            }
            else if (or == 1)
            {
                x = game.rand.Next(game.w - a2);
                y = game.rand.Next(game.h - a1);
            }
            col = Color.FromArgb((byte)game.rand.Next(255), (byte)game.rand.Next(255), (byte)game.rand.Next(255));
        }
        private void rect_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = this.CreateGraphics();
            Pen p = new Pen(Color.Black, 2);
            Brush b = new SolidBrush(col);
            if(or == 0)
            {
                this.Size = new System.Drawing.Size(a1, a2);
                g.FillRectangle(b, 0, 0, a1, a2);
                g.DrawRectangle(p, 0, 0, a1, a2);
            }
            else if (or == 1)
            {
                this.Size = new System.Drawing.Size(a2, a1);
                g.FillRectangle(b, 0, 0, a2, a1);
                g.DrawRectangle(p, 0, 0, a2, a1);
            }
        }

        private bool check()
        {
            for(int i = game.r.IndexOf(this) + 1; i < game.r.Count; i++)
            {
                if (or == 0)
                {
                    if (game.r[i].or == 0)
                    {
                        if((x > game.r[i].x) && (x < game.r[i].x + a1))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a2))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                        if ((x < game.r[i].x) && (x + a1 > game.r[i].x))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a2))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                    }
                    else if (game.r[i].or == 1)
                    {
                        if ((x > game.r[i].x) && (x < game.r[i].x + a2))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                        if ((x < game.r[i].x) && (x + a1 > game.r[i].x))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                    }
                }
                else if (or == 1)
                {
                    if (game.r[i].or == 0)
                    {
                        if ((x > game.r[i].x) && (x < game.r[i].x + a1))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                        if ((x < game.r[i].x) && (x + a2 > game.r[i].x))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a2 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                    }
                    else if (game.r[i].or == 1)
                    {
                        if ((x > game.r[i].x) && (x < game.r[i].x + a2))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a1 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                        if ((x < game.r[i].x) && (x + a2 > game.r[i].x))
                        {
                            if ((y > game.r[i].y) && (y < game.r[i].y + a1))
                            {
                                return false;
                            }
                            if ((y < game.r[i].y) && (y + a1 > game.r[i].y))
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }
        private void rect_Click(object sender, EventArgs e)
        {
            ind = game.r.IndexOf(this);
            if ((game.c >= game.n) && (!game.lose) && (!game.win) && (check()))
            {
                if (game.Controls.Contains(this))
                {
                    game.r.RemoveAt(ind);
                    game.Controls.Remove(this);
                    this.Dispose();
                }
            }
        }
    }
}
