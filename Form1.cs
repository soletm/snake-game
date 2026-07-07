using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

using System.Drawing.Imaging; //pt jpg
using System.IO; // pt stocare a datelor in fisierul txt

namespace Snakes
{
    public partial class Form1 : Form
    {
        private List<Circle> Snake=new List<Circle>();
        private Circle food=new Circle();
        private List<Circle> Walls = new List<Circle>();
        private Image appleImage = Image.FromFile("mar.png");
        private Image goldAppleImage = Image.FromFile("mar_aur.png");
        private bool isPaused = false;


        private Circle specialFood = null;
        private int normalFoodEatenCount = 0;
        private int specialFoodTimer = 0;
        const int SPECIAL_FOOD_TIMEOUT = 100; // TIMPUL PT MARUL DE AUR
                                                            

        

        int maxWidth;
        int maxHeight;
        int score;
        int highScore;

        Random rand=new Random();  //pozitie aleatorie 

        bool goLeft, goRight, goDown, goUp;   //retine directia



        public Form1()
        {
            InitializeComponent();

            new Settings();

            LoadHighScore();
        }


        //APASAREA DIRECTIILOR
        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && Settings.directions !="right") 
            { 
                goLeft= true;
            }
            if (e.KeyCode == Keys.Right && Settings.directions != "left")
            { 
                goRight=true;
            }
            if (e.KeyCode == Keys.Up && Settings.directions != "down")
            {
                goUp=true;
            }
            if(e.KeyCode == Keys.Down && Settings.directions != "up")
            {
                goDown=true;   
            }
            //PAUZA,TASTA P
            if (e.KeyCode == Keys.P)
            {
                TogglePause();
            }


        }



        private void TogglePause()
        {
            if (!isPaused)
            {
                // Pauză
                gameTimer.Stop();
                isPaused = true;
                lblPause.Visible = true;     //face un Label lblPause pe form
                lblPause.Text = "Paused";
                lblPause.ForeColor = Color.Orange;
                lblPause.TextAlign = ContentAlignment.MiddleCenter;
            }
            else
            {
                // Continuare joc
                gameTimer.Start();
                isPaused = false;
                lblPause.Visible = false;
            }
        }




        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }
        }




        private void StartGame(object sender, EventArgs e)
        {
            RestartGame();
        }




        private void TakeSnapShot(object sender, EventArgs e)
        {
            Label caption = new Label();
            caption.Text = "I scored: " + score + "and my Highscore is " + highScore + "on the Snake Game";
            caption.Font=new Font("Ariel",12,FontStyle.Bold);
            caption.ForeColor = Color.Lime;
            caption.AutoSize = false;
            caption.Width = picCanvas.Width;
            caption.Height = 30;
            caption.TextAlign = ContentAlignment.MiddleCenter;
            picCanvas.Controls.Add(caption);

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.FileName = "Snake Game";
            dialog.DefaultExt = "jpg";
            dialog.Filter = "JPG Image File | *.jpg";
            dialog.ValidateNames = true;
            
            if(dialog.ShowDialog()==DialogResult.OK)
            {
                int width=Convert.ToInt32(picCanvas.Width);
                int height=Convert.ToInt32(picCanvas.Height);
                Bitmap bmp=new Bitmap(width,height);
                picCanvas.DrawToBitmap(bmp, new Rectangle(0, 0, width, height));
                bmp.Save(dialog.FileName, ImageFormat.Jpeg);
                picCanvas.Controls.Remove(caption);

            }

        }





        private void GameTimerEvent(object sender, EventArgs e)
        {
            //SETĂM DIRECȚIA
            if (goLeft)
            {
                Settings.directions = "left";
            }
            if (goRight)
            {
                Settings.directions = "right";
            }
            if (goDown)
            {
                Settings.directions = "down";
            }
            if (goUp)
            {
                Settings.directions = "up";
            }
            //sfarsitul directiilor


            for (int i = Snake.Count - 1; i >= 1; i--)
            {
                Snake[i].X = Snake[i - 1].X;     //fiecare bulina preia pozitia bulinei din fata
                Snake[i].Y = Snake[i - 1].Y;
            }

            
            if (Snake.Count > 0)
            {
                // MUTAREA CAPULUI
                switch (Settings.directions)
                {
                    case "left":
                        Snake[0].X--; 
                        break;
                    case "right":
                        Snake[0].X++;
                        break;
                    case "down":
                        Snake[0].Y++;
                        break;
                    case "up":
                        Snake[0].Y--;
                        break;
                }

                // Verificări margini
                if (Snake[0].X < 0)      //iese pe st
                {
                    Snake[0].X = maxWidth;
                }
                if (Snake[0].X > maxWidth)  //iese pe dr
                {
                    Snake[0].X = 0;
                }
                if (Snake[0].Y < 0)    //iese pe sus
                {
                    Snake[0].Y = maxHeight;
                }
                if (Snake[0].Y > maxHeight)    //iese pe jos
                {
                    Snake[0].Y = 0;
                }

                //ZIDURILE
                foreach (var wall in Walls)
                {
                    if (Snake[0].X == wall.X && Snake[0].Y == wall.Y)
                    {
                        GameOver();
                        return; // Oprește cand s-a lovit de zid
                    }
                }


                // MAR ROSU
                if (Snake[0].X == food.X && Snake[0].Y == food.Y)
                {
                    EatFood();
                }


                // MAR GOLD
                if (specialFood != null)
                {
                    if (Snake[0].X == specialFood.X && Snake[0].Y == specialFood.Y)
                    {
                        score += 6;
                        txtScore.Text = "Score: " + score;
                        specialFood = null; // Dispare

                        Circle bonusBody = new Circle { X = Snake[Snake.Count - 1].X, Y = Snake[Snake.Count - 1].Y };
                        Snake.Add(bonusBody); 
                    }
                }

                // TIMPUL MARULUI DE AUR
                if (specialFood != null)
                {
                    specialFoodTimer--;
                    if (specialFoodTimer <= 0)
                    {
                        specialFood = null; // A expirat timpul
                    }
                }

                //LOVIREA DE COADA
                for (int j = 1; j < Snake.Count; j++)
                {
                   
                    if (Snake[0].X == Snake[j].X && Snake[0].Y == Snake[j].Y)
                    {
                        GameOver();
                    }
                }
            }

            picCanvas.Invalidate();
        }





        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas=e.Graphics;

            // LINIILE CASETEI
            Pen gridPen = new Pen(Color.FromArgb(40, 40, 40));
            for (int i = 0; i <= maxWidth; i++)
                canvas.DrawLine(gridPen, i * Settings.Width, 0, i * Settings.Width, picCanvas.Height);
            for (int j = 0; j <= maxHeight; j++)
                canvas.DrawLine(gridPen, 0, j * Settings.Height, picCanvas.Width, j * Settings.Height);


            Brush snakeColor; //culoare sarpe

            for (int i = 0; i < Snake.Count; i++)
            {
                if (i == 0)
                {
                    snakeColor = Brushes.DarkBlue;
                }
                else
                {
                    snakeColor = Brushes.HotPink;
                }

                canvas.FillEllipse(snakeColor, new Rectangle
                    (
                        Snake[i].X*Settings.Width,
                        Snake[i].Y*Settings.Height,
                        Settings.Width, Settings.Height
                    ));
            }


            canvas.DrawImage(appleImage, new Rectangle(
                   food.X * Settings.Width,
                   food.Y * Settings.Height,
                   Settings.Width, Settings.Height));

            if (specialFood != null)
            {
                canvas.DrawImage(goldAppleImage, new Rectangle(
                    specialFood.X * Settings.Width,
                    specialFood.Y * Settings.Height,
                    Settings.Width, Settings.Height));
            }


            //Desenarea zidurilor
            Brush wallColor = Brushes.Gray;
            foreach (var wall in Walls)
            {
                canvas.FillRectangle(wallColor, new Rectangle(
                    wall.X * Settings.Width,
                    wall.Y * Settings.Height,
                    Settings.Width, Settings.Height));
            }
        }

        private void txtScore_Click(object sender, EventArgs e)
        {

        }

        private void txtHighScore_Click(object sender, EventArgs e)
        {

        }

        private void lblPause_Click(object sender, EventArgs e)
        {

        }




        private void RestartGame()
        {
            maxWidth = picCanvas.Width / Settings.Width - 1;
            maxHeight = picCanvas.Height / Settings.Height - 1;

            Snake.Clear();

            startButton.Enabled=false;
            snapButton.Enabled=false;
            score = 0;
            txtScore.Text = "Score: " + score;

            specialFood = null;
            normalFoodEatenCount = 0;
            specialFoodTimer = 0;

            Circle head = new Circle { X = 10, Y = 5 };
            Snake.Add(head); //adaugam capul sarpelui listei 

            for (int i = 0; i < 10; i++)
            {
                Circle body = new Circle();
                Snake.Add(body);
            }


            food = new Circle { X = rand.Next(2, maxWidth), Y = rand.Next(2, maxHeight) };

            Walls.Clear(); // Golește lista de obstacole de la jocul anterior


            // 5 ZIDURI
            for (int i = 0; i < 5; i++)
            {
                Circle wall = new Circle
                {
                    X = rand.Next(5, maxWidth - 5),
                    Y = rand.Next(5, maxHeight - 5)
                };
                // O verificare să nu fie pe șarpe sau măr
                if (!(wall.X == Snake[0].X && wall.Y == Snake[0].Y) && !(wall.X == food.X && wall.Y == food.Y))
                {
                    Walls.Add(wall);
                }
            }

            gameTimer.Start();

        }




        private void EatFood()
        {
            score += 1;

            txtScore.Text = "Score: " + score;

            normalFoodEatenCount++;
            if (normalFoodEatenCount >= 5 && specialFood == null)
            {
                // Generăm mărul special 
                specialFood = new Circle { X = rand.Next(2, maxWidth), Y = rand.Next(2, maxHeight) };
                specialFoodTimer = SPECIAL_FOOD_TIMEOUT; 
                normalFoodEatenCount = 0; 
            }


            Circle body = new Circle
            {
                X = Snake[Snake.Count - 1].X,
                Y = Snake[Snake.Count - 1].Y
            };

            Snake.Add(body);

            food = new Circle { X = rand.Next(2, maxWidth), Y = rand.Next(2, maxHeight) };

        }





        private void GameOver()
        {
            gameTimer.Stop();   
            startButton.Enabled = true;
            snapButton.Enabled = true;

            if(score>highScore)
            {
                highScore = score;

                txtHighScore.Text = "High Score: " + Environment.NewLine + highScore;
                txtHighScore.ForeColor = Color.Maroon;
                txtHighScore.TextAlign=ContentAlignment.MiddleCenter;

                SaveHighScore();   //SALVEAZA SCORUL IN FISIER

            }


        }



        private void SaveHighScore()
        {
            string path = "highscore.txt";

            try
            {
                File.WriteAllText(path, highScore.ToString());
            }
            catch (Exception ex)
            {
          
                MessageBox.Show("Eroare la salvarea scorului maxim: " + ex.Message, "Eroare Salvare");
            }
        }



        private void LoadHighScore()     //PT A PUNE SCORUL MAX DIN FISIEER IN JOC
        {
            string path = "highscore.txt";

            if (File.Exists(path))
            {
                try
                {
                    string scoreText = File.ReadAllText(path);

                    highScore = int.Parse(scoreText);

                    txtHighScore.Text = "High Score: " + Environment.NewLine + highScore;
                }
                catch (Exception ex)
                {
                    highScore = 0;
                    MessageBox.Show("Fișierul High Score este corupt. Scorul a fost resetat.", "Eroare Încărcare");
                }
            }
            else
            {
                highScore = 0;
            }
        }

    }
}
