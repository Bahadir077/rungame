using System;
using System.Drawing;
using System.Windows.Forms;

namespace rungame   
{
    public partial class Form1 : Form
    {
        

        Random rnd = new Random();
        int steps = 0;
        int bombSpeed = 10;
        int manSpeed = 20;

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(450, 720);
            this.KeyPreview = true;

            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            timer1.Tick += timer1_Tick;

            NewGame();
        }

        void NewGame()
        {
            steps = 0;
            this.Text = "Addım: 0";

            ResetBomb(pictureBox1, 0);
            ResetBomb(pictureBox2, 300);  

            int y = this.ClientSize.Height - pictureBox3.Height - 10;
            int x = (this.ClientSize.Width - pictureBox3.Width) / 2;
            pictureBox3.Location = new Point(x, y);
            pictureBox4.Location = new Point(x, y);
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;

            timer1.Interval = 30;
            timer1.Start();
        }

        void ResetBomb(PictureBox b, int extraHeight)
        {
            b.Left = rnd.Next(0, this.ClientSize.Width - b.Width);
            b.Top = -b.Height - extraHeight;
        }

        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                int x = pictureBox3.Left - manSpeed;
                if (x < 0) x = 0;                       
                pictureBox3.Left = x;
                pictureBox4.Left = x;
                pictureBox3.Visible = true;
                pictureBox4.Visible = false;
            }
            else if (e.KeyCode == Keys.Right)
            {
                int x = pictureBox4.Left + manSpeed;
                if (x > this.ClientSize.Width - pictureBox4.Width)
                    x = this.ClientSize.Width - pictureBox4.Width;   
                pictureBox3.Left = x;
                pictureBox4.Left = x;
                pictureBox4.Visible = true;
                pictureBox3.Visible = false;
            }
        }

        void Form1_KeyUp(object sender, KeyEventArgs e)
        {
           
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
        }

        void timer1_Tick(object sender, EventArgs e)
        {
            MoveBomb(pictureBox1);
            MoveBomb(pictureBox2);
        }

        void MoveBomb(PictureBox bomb)
        {
            if (!timer1.Enabled) return;

            bomb.Top += bombSpeed;

            
            PictureBox man = null;
            if (pictureBox3.Visible) man = pictureBox3;
            else if (pictureBox4.Visible) man = pictureBox4;

            
            if (man != null && bomb.Bounds.IntersectsWith(man.Bounds))
            {
                GameOver();
                return;
            }

            
            if (bomb.Top > this.ClientSize.Height)
            {
                steps++;
                this.Text = "Addım: " + steps;
                ResetBomb(bomb, 0);
            }
        }

        void GameOver()
        {
            timer1.Stop();

            MessageBox.Show("Oyun bitdi! Sizin nəticə: " + steps, "Məlumat",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult r = MessageBox.Show("Yeni oyun başlasınmı?", "Məlumat",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                NewGame();
            else
                Application.Exit();
        }
    }
}