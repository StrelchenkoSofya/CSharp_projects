using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace tvp_lab3._2
{
    public partial class MainWindow : Window
    {
        Random rnd;
        DispatcherTimer timer;
        bool win = false;
        bool lose = false;
        int n = 5;
        int c = 0;
        int a1 = 200;
        int a2 = 30;

        public MainWindow()
        {
            InitializeComponent();
            rnd = new Random();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1000);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (c == 0)
            {
                CreateRectangles();
                c++;
            }
            else
            {
                if (grid.Children.Count == 0)
                {
                    timer.Stop();
                    win = true;
                }
                else
                {
                    if (grid.Children.Count == n * 2)
                    {
                        timer.Stop();
                        lose = true;
                    }
                    else
                    {
                        CreateRectangles();
                        c++;
                    }
                }
            }
            if (win)
            {
                MessageBox.Show("Вы выиграли!", "Игра завершена");
            }
            else if (lose)
            {
                MessageBox.Show("Вы проиграли", "Игра завершена");
            }
        }

        private void CreateRectangles()
        {
            Rectangle rect = new Rectangle();
            int a = rnd.Next(2);
            int x = 0;
            int y = 0;
            if (a == 0)
            {
                rect.Width = a1;
                rect.Height = a2;
                x = rnd.Next((int)this.Width - a1 - 20);
                y = rnd.Next((int)this.Height - a2 - 20);
            }
            else if (a == 1)
            {
                rect.Width = a2;
                rect.Height = a1;
                x = rnd.Next((int)this.Width - a2 - 20);
                y = rnd.Next((int)this.Height - a1 - 20);
            }

            rect.Margin = new Thickness(x, y, 0, 0);
            rect.HorizontalAlignment = HorizontalAlignment.Left;
            rect.VerticalAlignment = VerticalAlignment.Top;

            byte r = (byte)rnd.Next(255);
            byte g = (byte)rnd.Next(255);
            byte b = (byte)rnd.Next(255);
            rect.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));

            rect.Stroke = Brushes.Black;
            rect.MouseDown += Rect_MouseDown;
            grid.Children.Add(rect);
        }

        Rect r(Rectangle rect)
        {
            return new Rect(rect.Margin.Left, rect.Margin.Top, rect.Width, rect.Height);
        }
        
        bool check(Rectangle rect)
        {
            for(int i = grid.Children.IndexOf(rect) + 1; i< grid.Children.Count; i++)
            {
                if (r(rect).IntersectsWith(r((Rectangle)grid.Children[i])))
                {
                    return false;
                }
            }
            return true;
        }
        private void Rect_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Rectangle rect = (Rectangle)sender;
            if ((c >= n) && (!lose) && (!win) && (check(rect)))
            {
                grid.Children.Remove(rect);
            }
        }
    }
}
