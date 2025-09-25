namespace SadDay911
{
    public partial class Form1 : Form
    {
        const int START_SPEED = 5;
        const int TICKS_TO_SPEED_UP = 20;

        Letadlo letadlo = new Letadlo();
        bool real911 = false;

        float notRealTime = 0;
        float realTime = 10; // real 9/11 mode time
        int ticks = 0;

        public Form1()
        {
            InitializeComponent();
            letadlo.Init(plane, START_SPEED);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            real911 = !real911;
            if (real911)
            {
                task.Text = "Cíl: znièit";
                panel1.BackColor = Color.IndianRed;
            } else
            {
                task.Text = "Cíl: nenabourat";
                panel1.BackColor = Color.SkyBlue;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ticks++;
            if(ticks > TICKS_TO_SPEED_UP) { ticks = 0; letadlo.speed++; }

            letadlo.Move();
            TickTheTime();
            
            bool collision1 = letadlo.CheckCollisions(building1);
            bool collision2 = letadlo.CheckCollisions(building2);

            bool isOut = CheckBorders();

            if(collision1 || collision2 || isOut)
            {
                timer1.Stop();
                GameOver();
            }
        }

        private bool CheckBorders()
        {
            if (plane.Location.X < 0
                || plane.Location.Y < 0
                || plane.Location.X + plane.Width > panel1.Width
                || plane.Location.Y + plane.Height > panel1.Height)
            {
                return true;
            }
            return false;
        }

        private void GameOver()
        {
            if(real911)
            {
                if(realTime > 0f)
                {
                    MessageBox.Show("You won! Target down!");
                } else
                {
                    MessageBox.Show("Too late!");
                }
            } else
            {
                string time = notRealTime.ToString("F0");
                MessageBox.Show($"Game over! Target down! Your time was {time} seconds");
            }
        }

        private void TickTheTime()
        {
            if(real911)
            {
                realTime -= timer1.Interval / 1000f;
                UpdateTimeLabel(realTime);
                if (realTime < 0f) { 
                    timer1.Stop();
                    GameOver();
                }
            }
            else
            {
                notRealTime += timer1.Interval / 1000f;
                UpdateTimeLabel(notRealTime);
            }
        }
        
        private void UpdateTimeLabel(float time)
        {
            var minutes = (int)(time / 60f);
            label1.Text = minutes.ToString("D2") + ":" 
                + (((int)time) % 60).ToString("D2");
        }

        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyData)
            {
                case Keys.A:
                    letadlo.ChangeDirection(Direction.Left, -1f, 0f);
                    break;
                case Keys.D:
                    letadlo.ChangeDirection(Direction.Right, 1f, 0f);
                    break;
                case Keys.W:
                    letadlo.ChangeDirection(Direction.Up, 0f, -1f);
                    break;
                case Keys.S:
                    letadlo.ChangeDirection(Direction.Down, 0f, 1f);
                    break;
            }
        }
    }
}
