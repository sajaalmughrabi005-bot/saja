using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace CarGame
{
    sealed public partial class Game_terrain : Form
    {
        private const int TERRAIN_HEIGHT = 631;
        private const int TERRAIN_WIDTH = 744;
        private const int PLAYER_START_Y = 100;
        private const int LEVEL_INTERVAL = 500;
        private const int MAX_SPEED = 18;
        private const int SPEED_INCREMENT = 2;

        private bool is_resized = false;
        private int terrain_speed = 2;
        private List<PictureBox> my_terrain;
        private List<PictureBox> my_obstacles;
        private int level = 1;
        private int increase_level = 0;
        private bool movement_locked = false;
        private int coins = 0;
        private Random random_location;

        private Button restartButton;
        private ProgressBar fuelBar;
        private float fuel = 100f;
        private bool fuelWarningShown = false;
        private int score = 0;
        private Label scoreLabel;

        private bool gameStarted = false;
        private Button startButton;
        private Label instructionsLabel;
        private Panel startPanel;

        private SoundPlayer coinSound;
        private SoundPlayer crashSound;
        private SoundPlayer gameOverSound;
        private SoundPlayer backgroundMusic;
        private SoundPlayer levelUpSound;
        private SoundPlayer fuelWarningSound;

        private bool musicPlaying = false;

        public Game_terrain()
        {
            InitializeComponent();
            random_location = new Random();
            InitializeSounds();
            InitializeGame();
            this.Activated += Game_terrain_Activated;
        }

        private void Game_terrain_Activated(object sender, EventArgs e)
        {
            this.Focus();
        }

        private void InitializeSounds()
        {
            try
            {
                string backgroundPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\background.wav.wav";
                string coinPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\coin.wav.wav";
                string crashPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\crash.wav";
                string gameOverPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\gameover.wav.mp3";
                string levelUpPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\levelup.wav.wav";
                string fuelWarningPath = @"C:\Users\sajaa\Downloads\Racing_Game_In_C_With_Source_Code\Car Game\Sounds\fuelwarning.wav.mp3";

                if (File.Exists(backgroundPath))
                {
                    backgroundMusic = new SoundPlayer(backgroundPath);
                    backgroundMusic.Load();
                    Console.WriteLine("✅ Loaded background music");
                }
                else
                {
                    Console.WriteLine("❌ Background music not found: " + backgroundPath);
                }

                if (File.Exists(coinPath))
                {
                    coinSound = new SoundPlayer(coinPath);
                    coinSound.Load();
                    Console.WriteLine("✅ Loaded coin sound");
                }
                else
                {
                    Console.WriteLine("❌ Coin sound not found: " + coinPath);
                }

                if (File.Exists(crashPath))
                {
                    crashSound = new SoundPlayer(crashPath);
                    crashSound.Load();
                    Console.WriteLine("✅ Loaded crash sound");
                }
                else
                {
                    Console.WriteLine("❌ Crash sound not found: " + crashPath);
                }

                if (File.Exists(gameOverPath))
                {
                    gameOverSound = new SoundPlayer(gameOverPath);
                    gameOverSound.Load();
                    Console.WriteLine("✅ Loaded game over sound");
                }
                else
                {
                    Console.WriteLine("❌ Game over sound not found: " + gameOverPath);
                }

                if (File.Exists(levelUpPath))
                {
                    levelUpSound = new SoundPlayer(levelUpPath);
                    levelUpSound.Load();
                    Console.WriteLine("✅ Loaded level up sound");
                }
                else
                {
                    Console.WriteLine("❌ Level up sound not found: " + levelUpPath);
                }

                if (File.Exists(fuelWarningPath))
                {
                    fuelWarningSound = new SoundPlayer(fuelWarningPath);
                    fuelWarningSound.Load();
                    Console.WriteLine("✅ Loaded fuel warning sound");
                }
                else
                {
                    Console.WriteLine("❌ Fuel warning sound not found: " + fuelWarningPath);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("💥 Error loading sounds: " + ex.Message);
            }
        }

        private void PlayBackgroundMusic()
        {
            if (musicPlaying && backgroundMusic != null)
            {
                try
                {
                    backgroundMusic.PlayLooping();
                }
                catch
                {
                }
            }
        }

        private void StopBackgroundMusic()
        {
            if (backgroundMusic != null)
            {
                try
                {
                    backgroundMusic.Stop();
                }
                catch
                {
                }
            }
        }

        private void PlayCoinSound()
        {
            if (coinSound != null)
            {
                try
                {
                    coinSound.Play();
                }
                catch
                {
                    SystemSounds.Beep.Play();
                }
            }
            else
            {
                SystemSounds.Beep.Play();
            }
        }

        private void PlayCrashSound()
        {
            if (crashSound != null)
            {
                try
                {
                    crashSound.Play();
                }
                catch
                {
                    SystemSounds.Hand.Play();
                }
            }
            else
            {
                SystemSounds.Hand.Play();
            }
        }

        private void PlayGameOverSound()
        {
            if (gameOverSound != null)
            {
                try
                {
                    gameOverSound.Play();
                }
                catch
                {
                    SystemSounds.Exclamation.Play();
                }
            }
            else
            {
                SystemSounds.Exclamation.Play();
            }
        }

        private void PlayLevelUpSound()
        {
            if (levelUpSound != null)
            {
                try
                {
                    levelUpSound.Play();
                }
                catch
                {
                    SystemSounds.Asterisk.Play();
                }
            }
            else
            {
                SystemSounds.Asterisk.Play();
            }
        }

        private void PlayFuelWarningSound()
        {
            if (fuelWarningSound != null)
            {
                try
                {
                    fuelWarningSound.Play();
                }
                catch
                {
                    SystemSounds.Question.Play();
                }
            }
            else
            {
                SystemSounds.Question.Play();
            }
        }

        private void InitializeGame()
        {
            my_terrain = new List<PictureBox>();

            PictureBox[] terrainBoxes = {
                pictureBox3, pictureBox4, pictureBox5, pictureBox6, pictureBox7,
                pictureBox8, pictureBox9, pictureBox10, pictureBox11, pictureBox12
            };
            my_terrain.AddRange(terrainBoxes);

            player.Location = new Point(
                (TERRAIN_WIDTH / 2) - (player.Width / 2),
                TERRAIN_HEIGHT - player.Height - PLAYER_START_Y
            );

            my_obstacles = new List<PictureBox> { pictureBox15, pictureBox16 };
            SpawnObstacles();

            SpawnCoin();

            label6.Visible = false;

            InitializeRestartButton();
            InitializeFuelSystem();
            InitializeScoreSystem();
            InitializeStartScreen();
        }

        private void SpawnObstacles()
        {
            foreach (var obstacle in my_obstacles)
            {
                obstacle.Location = new Point(
                    random_location.Next(10, TERRAIN_WIDTH - obstacle.Width - 10),
                    random_location.Next(20, TERRAIN_HEIGHT / 2 - 60)
                );
            }
        }

        private void SpawnCoin()
        {
            pictureBox17.Location = new Point(
                random_location.Next(10, TERRAIN_WIDTH - 100),
                random_location.Next(20, TERRAIN_HEIGHT / 2 - 100)
            );
        }

        private void InitializeRestartButton()
        {
            restartButton = new Button();
            restartButton.Text = "Restart Game";
            restartButton.Size = new Size(140, 50);
            restartButton.Location = new Point((TERRAIN_WIDTH - 140) / 2, 450);
            restartButton.BackColor = Color.Green;
            restartButton.ForeColor = Color.White;
            restartButton.Font = new Font("Arial", 12, FontStyle.Bold);
            restartButton.Visible = false;
            restartButton.TabStop = false;
            restartButton.FlatStyle = FlatStyle.Flat;
            restartButton.Click += RestartButton_Click;
            this.Controls.Add(restartButton);
            restartButton.BringToFront();
        }

        private void InitializeFuelSystem()
        {
            fuelBar = new ProgressBar();
            fuelBar.Size = new Size(150, 20);
            fuelBar.Location = new Point(650, 100);
            fuelBar.Minimum = 0;
            fuelBar.Maximum = 100;
            fuelBar.Value = (int)fuel;
            fuelBar.ForeColor = Color.Green;
            this.Controls.Add(fuelBar);

            Label fuelLabel = new Label();
            fuelLabel.Text = "Fuel:";
            fuelLabel.Location = new Point(600, 100);
            fuelLabel.Size = new Size(50, 20);
            fuelLabel.ForeColor = Color.White;
            fuelLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(fuelLabel);
        }

        private void InitializeScoreSystem()
        {
            scoreLabel = new Label();
            scoreLabel.Text = "Score: 0";
            scoreLabel.Location = new Point(650, 130);
            scoreLabel.Size = new Size(100, 20);
            scoreLabel.ForeColor = Color.White;
            scoreLabel.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(scoreLabel);
        }

        private void InitializeStartScreen()
        {
            startPanel = new Panel();
            startPanel.Size = new Size(TERRAIN_WIDTH, TERRAIN_HEIGHT);
            startPanel.Location = new Point(0, 0);
            startPanel.BackColor = Color.FromArgb(200, 0, 0, 0);
            this.Controls.Add(startPanel);
            startPanel.BringToFront();

            Label titleLabel = new Label();
            titleLabel.Text = "Car Racing Game";
            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.Yellow;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point((TERRAIN_WIDTH - titleLabel.Width) / 2, 100);
            startPanel.Controls.Add(titleLabel);

            instructionsLabel = new Label();
            instructionsLabel.Text = "Controls:\n\n" +
                                   "W - Speed Up\n" +
                                   "S - Slow Down\n" +
                                   "A - Move Left\n" +
                                   "D - Move Right\n" +
                                   "R - Restart Game\n" +
                                   "F11 - Toggle Fullscreen\n" +
                                   "M - Toggle Music\n\n" +
                                   "Collect coins for fuel!\n" +
                                   "Avoid running out of fuel!\n" +
                                   "Avoid obstacles!";
            instructionsLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            instructionsLabel.ForeColor = Color.White;
            instructionsLabel.TextAlign = ContentAlignment.MiddleCenter;
            instructionsLabel.Size = new Size(400, 300);
            instructionsLabel.Location = new Point((TERRAIN_WIDTH - 400) / 2, 180);
            startPanel.Controls.Add(instructionsLabel);

            startButton = new Button();
            startButton.Text = "Start Game";
            startButton.Size = new Size(200, 60);
            startButton.Location = new Point((TERRAIN_WIDTH - 200) / 2, 500);
            startButton.BackColor = Color.Green;
            startButton.ForeColor = Color.White;
            startButton.Font = new Font("Arial", 16, FontStyle.Bold);
            startButton.Click += StartButton_Click;
            startPanel.Controls.Add(startButton);

            timer1.Enabled = false;
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void StartGame()
        {
            gameStarted = true;
            timer1.Enabled = true;

            if (startPanel != null)
            {
                this.Controls.Remove(startPanel);
                startPanel.Dispose();
            }

            musicPlaying = true;
            PlayBackgroundMusic();

            this.Focus();
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void RestartGame()
        {
            terrain_speed = 2;
            level = 1;
            increase_level = 0;
            movement_locked = false;
            coins = 0;
            fuel = 100f;
            fuelWarningShown = false;
            score = 0;
            gameStarted = true;

            label6.Visible = false;
            if (restartButton != null)
                restartButton.Visible = false;

            if (fuelBar != null)
            {
                fuelBar.Value = (int)fuel;
                fuelBar.ForeColor = Color.Green;
            }

            if (scoreLabel != null)
                scoreLabel.Text = "Score: 0";

            player.Location = new Point(
                (TERRAIN_WIDTH / 2) - (player.Width / 2),
                TERRAIN_HEIGHT - player.Height - PLAYER_START_Y
            );

            SpawnObstacles();
            SpawnCoin();

            RemoveWarnings();
            timer1.Enabled = true;

            musicPlaying = true;
            PlayBackgroundMusic();

            this.Focus();
        }

        private void RemoveWarnings()
        {
            var controlsToRemove = new List<Control>();
            foreach (Control control in this.Controls)
            {
                if (control.Name == "fuelWarning" || control.Text.Contains("Fuel"))
                {
                    controlsToRemove.Add(control);
                }
            }

            foreach (var control in controlsToRemove)
            {
                this.Controls.Remove(control);
                control.Dispose();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (!gameStarted) return;

            if (is_resized)
            {
                this.Size = new Size(TERRAIN_WIDTH, TERRAIN_HEIGHT);
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;
            }

            is_resized = !is_resized;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!gameStarted) return;

            if (movement_locked) return;

            MoveTerrain(terrain_speed);
            MoveObstacles(terrain_speed);
            MoveCoin();
            CheckCoinCollection();

            UpdateFuel();
            UpdateScore();
            IncreaseDifficulty();
            UpdateGameStats();
        }

        private void MoveTerrain(int speed)
        {
            foreach (var element in my_terrain)
            {
                element.Top += speed;

                if (element.Location.Y > TERRAIN_HEIGHT - element.Height)
                {
                    element.Location = new Point(
                        element.Location.X,
                        element.Location.Y - 650
                    );
                }
            }
        }

        private void MoveObstacles(int speed)
        {
            foreach (var obstacle in my_obstacles)
            {
                obstacle.Top += speed / 2;

                if (obstacle.Top > TERRAIN_HEIGHT - obstacle.Height)
                {
                    obstacle.Location = new Point(
                        random_location.Next(10, TERRAIN_WIDTH - obstacle.Width - 10),
                        50
                    );
                }

                if (player.Bounds.IntersectsWith(obstacle.Bounds))
                {
                    PlayCrashSound();
                    GameOver();
                }
            }
        }

        private void MoveCoin()
        {
            pictureBox17.Top += 2;
            if (pictureBox17.Location.Y > TERRAIN_HEIGHT - pictureBox17.Height)
            {
                SpawnCoin();
            }
        }

        private void CheckCoinCollection()
        {
            if (player.Bounds.IntersectsWith(pictureBox17.Bounds))
            {
                PlayCoinSound();
                coins++;
                fuel = Math.Min(100, fuel + 30);
                if (fuelBar != null)
                    fuelBar.Value = (int)fuel;

                SpawnCoin();
                ShowCoinEffect();
            }
        }

        private void ShowCoinEffect()
        {
            Label coinEffect = new Label();
            coinEffect.Text = "+30 Fuel";
            coinEffect.ForeColor = Color.Gold;
            coinEffect.Font = new Font("Arial", 12, FontStyle.Bold);
            coinEffect.AutoSize = true;
            coinEffect.Location = new Point(player.Location.X, player.Location.Y - 30);
            this.Controls.Add(coinEffect);
            coinEffect.BringToFront();

            Timer effectTimer = new Timer();
            effectTimer.Interval = 1000;
            effectTimer.Tick += (s, e) =>
            {
                this.Controls.Remove(coinEffect);
                coinEffect.Dispose();
                effectTimer.Stop();
            };
            effectTimer.Start();
        }

        private void UpdateFuel()
        {
            if (movement_locked) return;

            fuel -= 0.15f;
            fuel = Math.Max(0, fuel);

            if (fuelBar != null)
                fuelBar.Value = (int)fuel;

            if (fuelBar != null)
            {
                if (fuel < 20)
                {
                    fuelBar.ForeColor = Color.Red;
                    if (!fuelWarningShown)
                    {
                        ShowFuelWarning();
                        PlayFuelWarningSound();
                        fuelWarningShown = true;
                    }
                }
                else if (fuel < 50)
                {
                    fuelBar.ForeColor = Color.Orange;
                }
                else
                {
                    fuelBar.ForeColor = Color.Green;
                }
            }

            if (fuel <= 0)
            {
                PlayGameOverSound();
                GameOver();
                label6.Text = "Out of Fuel!";
            }
        }

        private void ShowFuelWarning()
        {
            Label warningLabel = new Label();
            warningLabel.Text = "Low Fuel Warning!";
            warningLabel.ForeColor = Color.Red;
            warningLabel.BackColor = Color.Yellow;
            warningLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            warningLabel.AutoSize = true;
            warningLabel.Location = new Point((this.Width - warningLabel.Width) / 2, 350);
            warningLabel.Name = "fuelWarning";
            this.Controls.Add(warningLabel);
            warningLabel.BringToFront();

            Timer warningTimer = new Timer();
            warningTimer.Interval = 3000;
            warningTimer.Tick += (s, e) =>
            {
                this.Controls.Remove(warningLabel);
                warningLabel.Dispose();
                warningTimer.Stop();
            };
            warningTimer.Start();
        }

        private void UpdateScore()
        {
            score += level + (terrain_speed / 2);
            if (scoreLabel != null)
                scoreLabel.Text = $"Score: {score}";
        }

        private void IncreaseDifficulty()
        {
            increase_level++;
            if (increase_level == LEVEL_INTERVAL)
            {
                level++;
                increase_level = 0;
                if (terrain_speed < MAX_SPEED)
                    terrain_speed += SPEED_INCREMENT;

                PlayLevelUpSound();
            }
        }

        private void UpdateGameStats()
        {
            label3.Text = level.ToString();
            label5.Text = $"{terrain_speed} km/h";
            label8.Text = coins.ToString();
        }

        private void GameOver()
        {
            movement_locked = true;
            timer1.Enabled = false;
            label6.Visible = true;

            musicPlaying = false;
            StopBackgroundMusic();

            if (restartButton != null)
            {
                restartButton.Visible = true;
                restartButton.BringToFront();
            }

            this.Focus();
        }

        private void Game_terrain_KeyDown(object sender, KeyEventArgs e)
        {
            if (!gameStarted)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                {
                    StartGame();
                }
                return;
            }

            if (e.KeyCode == Keys.R)
            {
                RestartGame();
                return;
            }

            if (e.KeyCode == Keys.F11)
            {
                pictureBox2_Click(null, EventArgs.Empty);
                return;
            }

            if (e.KeyCode == Keys.M)
            {
                ToggleMusic();
                return;
            }

            if (e.KeyCode == Keys.Escape && is_resized)
            {
                pictureBox2_Click(null, EventArgs.Empty);
                return;
            }

            if (movement_locked) return;

            switch (e.KeyCode)
            {
                case Keys.W:
                    if (terrain_speed <= 16)
                        terrain_speed += 2;
                    break;
                case Keys.A:
                    if (player.Location.X > 10)
                        player.Left -= 10;
                    break;
                case Keys.D:
                    if (player.Location.X < TERRAIN_WIDTH - player.Width - 28)
                        player.Left += 10;
                    break;
                case Keys.S:
                    if (terrain_speed > 3 && terrain_speed > level + 3)
                        terrain_speed -= 2;
                    break;
            }
        }

        private void ToggleMusic()
        {
            musicPlaying = !musicPlaying;

            if (musicPlaying)
            {
                PlayBackgroundMusic();
            }
            else
            {
                StopBackgroundMusic();
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            musicPlaying = false;
            StopBackgroundMusic();

            backgroundMusic?.Dispose();
            coinSound?.Dispose();
            crashSound?.Dispose();
            gameOverSound?.Dispose();
            levelUpSound?.Dispose();
            fuelWarningSound?.Dispose();
        }
    }
}