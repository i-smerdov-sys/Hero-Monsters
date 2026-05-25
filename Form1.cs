using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HeroAndMonsters
{
    public enum GameState
    {
        Menu,
        Rules,
        Playing,
        Shop,
        Dead,
        Win
    }

    public partial class Form1 : Form
    {
        Timer timer = new Timer();
        Random rand = new Random();

        Player player;
        Sword sword;

        List<EnemyBase> enemies = new List<EnemyBase>();
        List<Coin> coins = new List<Coin>();
        List<Bullet> bullets = new List<Bullet>();
        List<PowerUp> powerups = new List<PowerUp>();

        bool left, right, up, down, attack;

        int wave;
        int score;

        int hp = 5;

        Boss boss;
        int bossHp;
        int bossMaxHp = 1000;
        bool bossFightStarted = false;

        int damageCooldown = 0;

        int speedLevel = 0;
        int speedCost = 10;

        int swordCost = 25;

        int blinkTimer = 0;
        int swordExtraCount = 0;
        int invincibleTimer = 0;

        GameState state = GameState.Menu;

        Rectangle btnStart = new Rectangle(320, 180, 360, 60);
        Rectangle btnRules = new Rectangle(320, 260, 360, 60);
        Rectangle btnExit = new Rectangle(320, 340, 360, 60);

        Rectangle btnSword = new Rectangle(320, 220, 360, 60);
        Rectangle btnHP = new Rectangle(320, 300, 360, 60);
        Rectangle btnSpeed = new Rectangle(320, 380, 360, 60);
        Rectangle btnNext = new Rectangle(320, 500, 360, 60);

        Rectangle btnMenu = new Rectangle(330, 410, 340, 60);

        public Form1()
        {
            InitializeComponent();

            Width = 1000;
            Height = 700;

            DoubleBuffered = true;
            BackColor = Color.Black;

            player = new Player(100, 100);
            sword = new Sword(player);

            KeyDown += Down;
            KeyUp += Up;
            MouseClick += Click;

            timer.Interval = 16;
            timer.Tick += Update;
            timer.Start();

            EnemyShooter.ShootEvent = (x, y, px, py) =>
            {
                bullets.Add(new Bullet(x, y, px, py));
            };
        }

        void ResetGame()
        {
            boss = null;
            bossFightStarted = false;
            enemies.Clear();
            coins.Clear();
            bullets.Clear();
            powerups.Clear();

            swordExtraCount = 0;
            hp = 5;
            wave = 1;
            score = 10;

            damageCooldown = 0;
            invincibleTimer = 0;

            player.X = 100;
            player.Y = 100;
            player.Speed = 5;

            sword.Length = 70;
            sword.count = 1;
            sword.power = 1;

            speedLevel = 0;
            speedCost = 10;
            swordCost = 25;
        }

        void StartGame()
        {
            ResetGame();
            SpawnWave();
            state = GameState.Playing;
        }

        void SpawnWave()
        {
            enemies.Clear();
            coins.Clear();

            for (int i = 0; i < wave * 3; i++)
                enemies.Add(new EnemyBase(rand.Next(50, 950), rand.Next(50, 650)));

            for (int i = 0; i < wave * 2; i++)
                enemies.Add(new EnemyRunner(rand.Next(50, 950), rand.Next(50, 650)));

            for (int i = 0; i < wave; i++)
                enemies.Add(new EnemyShooter(rand.Next(50, 950), rand.Next(50, 650)));

            for (int i = 0; i < Math.Max(1, wave / 2); i++)
                enemies.Add(new EnemyTank(rand.Next(50, 950), rand.Next(50, 650)));

            for (int i = 0; i < 5; i++)
                coins.Add(new Coin(rand.Next(50, 950), rand.Next(50, 650)));

            for (int i = 0; i < 3; i++)
                powerups.Add(new PowerUp(rand.Next(50, 950), rand.Next(50, 650), rand.Next(0, 3)));
        }

        void Update(object sender, EventArgs e)
        {
            if (state != GameState.Playing)
            {
                Invalidate();
                return;
            }
            //TIMERS
            if (damageCooldown > 0)
                damageCooldown--;

            if (invincibleTimer > 0)
                invincibleTimer--;

            if (invincibleTimer > 0)
                blinkTimer++;
            else
                blinkTimer = 0;

            //PLAYER
            player.Move(left, right, up, down);
            sword.Update(attack);

            //ENEMIES
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Update(player);

                if (enemies[i].Hit(player))
                {
                    enemies.RemoveAt(i);

                    if (damageCooldown <= 0 && invincibleTimer <= 0)
                    {
                        hp--;
                        damageCooldown = 30;

                        if (hp <= 0)
                        {
                            state = GameState.Dead;
                            return;
                        }
                    }

                    continue;
                }

                if (sword.Hit(enemies[i]))
                {
                    enemies.RemoveAt(i);
                    score++;
                }
            }

            //BULLETS
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Update();

                if (bullets[i].Hit(player))
                {
                    bullets.RemoveAt(i);

                    if (damageCooldown <= 0 && invincibleTimer <= 0)
                    {
                        hp--;
                        damageCooldown = 30;

                        if (hp <= 0)
                        {
                            state = GameState.Dead;
                            return;
                        }
                    }
                }
            }

            //COINS
            for (int i = coins.Count - 1; i >= 0; i--)
            {
                if (coins[i].Hit(player))
                {
                    coins.RemoveAt(i);
                    score += 2;
                }
            }

            //POWERUPS
            for (int i = powerups.Count - 1; i >= 0; i--)
            {
                if (powerups[i].Hit(player))
                {
                    var p = powerups[i];

                    if (p.Type == 0)
                    {
                        hp++;
                        if (hp > 5) hp = 5;
                    }
                    else if (p.Type == 1)
                    {
                        player.Speed += 0.5f;
                    }
                    else if (p.Type == 2)
                    {
                        invincibleTimer = 120;
                    }

                    powerups.RemoveAt(i);
                }
            }

            //BOSS
            if (boss != null)
            { 
                boss.Update(player);

                if (sword.Hit(boss))
                    boss.TakeDamage(1);

                if (boss.IsDead())
                {
                    boss = null;
                    bossFightStarted = false;

                    state = GameState.Win;
                    Invalidate();
                    return;
                }
            }

            if (enemies.Count == 0 && boss == null)
            {
                if (wave == 10)
                {
                    bossFightStarted = true;
                    SpawnBoss();
                    state = GameState.Playing;
                }
                else
                {
                    state = GameState.Shop;
                }
            }

            Invalidate();
        }

        void SpawnBoss()
        {
            enemies.Clear();
            coins.Clear();
            bullets.Clear();
            powerups.Clear();

            boss = new Boss(440, 250, bullets, rand);
            bossHp = bossMaxHp;
        }

        void Click(object sender, MouseEventArgs e)
        {
            if (state == GameState.Menu)
            {
                if (btnStart.Contains(e.Location)) StartGame();
                if (btnRules.Contains(e.Location)) state = GameState.Rules;
                if (btnExit.Contains(e.Location)) Application.Exit();
            }
            else if (state == GameState.Rules)
            {
                state = GameState.Menu;
            }
            else if (state == GameState.Shop)
            {
                if (btnSword.Contains(e.Location) && score >= swordCost)
                {
                    if (sword.count < 4)
                    {
                        sword.AddSword();
                        score -= swordCost;
                        swordCost += 25;
                    }
                }

                if (btnHP.Contains(e.Location) && score >= 5)
                {
                    if (hp < 10)
                    {
                        hp++;
                        score -= 5;
                    }
                }

                if (btnSpeed.Contains(e.Location))
                {
                    if (player.Speed >= 15f)
                        return;

                    if (score >= speedCost)
                    {
                        player.Speed += 1f;

                        if (player.Speed > 15f)
                            player.Speed = 15f;

                        score -= speedCost;
                        speedLevel++;
                        speedCost += 5;
                    }
                }

                if (btnNext.Contains(e.Location))
                {
                    wave++;

                    if (wave == 10)
                    {
                        bossFightStarted = true;
                        SpawnBoss();
                        state = GameState.Playing;
                    }
                    else
                    {
                        SpawnWave();
                        state = GameState.Playing;
                    }
                }
            }
            else if (state == GameState.Dead)
            {
                if (btnMenu.Contains(e.Location))
                    state = GameState.Menu;
            }

            else if (state == GameState.Win)
            {
                state = GameState.Menu;
            }
        }

        void Down(object sender, KeyEventArgs e)
        {
            if (state == GameState.Playing)
            {
                if (e.KeyCode == Keys.A) left = true;
                if (e.KeyCode == Keys.D) right = true;
                if (e.KeyCode == Keys.W) up = true;
                if (e.KeyCode == Keys.S) down = true;
                if (e.KeyCode == Keys.Space) attack = true;
            }

            if (state == GameState.Dead && e.KeyCode == Keys.R)
                StartGame();
        }

        void Up(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A) left = false;
            if (e.KeyCode == Keys.D) right = false;
            if (e.KeyCode == Keys.W) up = false;
            if (e.KeyCode == Keys.S) down = false;
            if (e.KeyCode == Keys.Space) attack = false;
        }

        void DrawBtn(Graphics g, Rectangle r, string text)
        {
            g.FillRectangle(Brushes.DimGray, r);
            g.DrawRectangle(Pens.White, r);

            using (Font font = new Font("Arial", 14, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(text, font);
                float x = r.X + (r.Width - textSize.Width) / 2;
                float y = r.Y + (r.Height - textSize.Height) / 2;
                g.DrawString(text, font, Brushes.White, x, y);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

         
            //MENU
            if (state == GameState.Menu)
            {
                g.DrawString("HERO & MONSTERS",
                    new Font("Arial", 20, FontStyle.Bold),
                    Brushes.White, 365, 80);

                DrawBtn(g, btnStart, "START");
                DrawBtn(g, btnRules, "RULES");
                DrawBtn(g, btnExit, "EXIT");
                return;
            }

            //RULES
            if (state == GameState.Rules)
            {
                g.Clear(Color.Black);

                g.DrawString("RULES",
                    new Font("Arial", 30, FontStyle.Bold),
                    Brushes.White, 420, 80);

                g.DrawString("W - MOVE UP", new Font("Arial", 20), Brushes.White, 380, 130);
                g.DrawString("A - MOVE LEFT", new Font("Arial", 20), Brushes.White, 380, 170);
                g.DrawString("S - MOVE DOWN", new Font("Arial", 20), Brushes.White, 380, 210);
                g.DrawString("D - MOVE RIGHT", new Font("Arial", 20), Brushes.White, 380, 250);

                g.DrawString("SPACE - ATTACK (SWORD)",
                    new Font("Arial", 20),
                    Brushes.White,
                    300, 290);

                //POWERUPS

                g.DrawString("POWERUPS:",
                    new Font("Arial", 24, FontStyle.Bold),
                    Brushes.Yellow,
                    390, 330);

                g.DrawString("BLUE = SPEED BOOST",
                    new Font("Arial", 18),
                    Brushes.Blue,
                    350, 370);

                g.DrawString("GREEN = +1 HP",
                    new Font("Arial", 18),
                    Brushes.Green,
                    350, 410);

                g.DrawString("PURPLE = INVINCIBILITY",
                    new Font("Arial", 18),
                    Brushes.Purple,
                    350, 450);

                g.DrawString("CLICK TO GO BACK",
                    new Font("Arial", 14),
                    Brushes.Gray,
                    400, 490);

                return;
            }

            //SHOP
            if (state == GameState.Shop)
            {
                g.DrawString("SHOP",
                    new Font("Arial", 40, FontStyle.Bold),
                    Brushes.White, 425, 80);

                g.DrawString("COINS: " + score,
                    new Font("Arial", 24),
                    Brushes.Yellow, 400, 140);

                DrawBtn(g, btnSword, "NEW SWORD - " + swordCost + " COINS");
                g.DrawString(
                    sword.count + " / 4",
                    new Font("Arial", 14, FontStyle.Bold),
                    Brushes.White,
                    btnSword.Right + 20,
                    btnSword.Y + 18
                );

                DrawBtn(g, btnHP, "HP+1 - 5 COINS");

                g.DrawString(
                    hp + " / 10",
                    new Font("Arial", 14, FontStyle.Bold),
                    Brushes.White,
                    btnHP.Right + 20,
                    btnHP.Y + 18
                );

                DrawBtn(g, btnSpeed, "SPEED+1 - " + speedCost + " COINS");
                g.DrawString(
                    ((int)player.Speed) + " / 15",
                    new Font("Arial", 14, FontStyle.Bold),
                    Brushes.White,
                    btnSpeed.Right + 20,
                    btnSpeed.Y + 18
                );

                DrawBtn(g, btnNext, "NEXT WAVE");

                return;
            }

            //WIN
            if (state == GameState.Win)
            {
                g.Clear(Color.Black);

                g.DrawString("YOU WIN!",
                    new Font("Arial", 48, FontStyle.Bold),
                    Brushes.Gold,
                    340, 200);

                g.DrawString("CLICK TO RETURN MENU",
                    new Font("Arial", 18, FontStyle.Bold),
                    Brushes.White,
                    350, 300);

                return;
            }

            //DEAD
            if (state == GameState.Dead)
            {
                g.DrawString("YOU DIED",
                    new Font("Arial", 42, FontStyle.Bold),
                    Brushes.Red, 355, 250);

                g.DrawString("PRESS R TO RESTART",
                    new Font("Arial", 18, FontStyle.Bold),
                    Brushes.White, 360, 320);

                DrawBtn(g, btnMenu, "MAIN MENU");
                return;
            }

            // PLAYER
            if (invincibleTimer > 0)
            {
                if ((blinkTimer / 5) % 2 == 0)
                    player.Draw(g);
            }
            else
            {
                player.Draw(g);
            }

            sword.Draw(g);

            foreach (var enemy in enemies) enemy.Draw(g);
            foreach (var coin in coins) coin.Draw(g);
            foreach (var bullet in bullets) bullet.Draw(g);
            foreach (var p in powerups) p.Draw(g);

            //UI HP
            for (int i = 0; i < 10; i++)
            {
                int x = 10 + i * 25;
                int y = 10;

                if (i < hp)
                {
                    g.FillEllipse(Brushes.Red, x, y, 18, 18);
                    g.DrawEllipse(Pens.DarkRed, x, y, 18, 18);
                }
                else
                {
                    g.DrawEllipse(Pens.Gray, x, y, 18, 18);
                }
            }

            //SCORE
            g.DrawString("COINS: " + score,
                new Font("Arial", 14),
                Brushes.White, 10, 40);

            //WAVE
            if (state == GameState.Playing)
            {
                g.DrawString("WAVE: " + wave,
                    new Font("Arial", 14),
                    Brushes.White, 10, 70);
            }

            //BOSS
            if (boss != null)
            {
                g.DrawString("BOSS",
                    new Font("Arial", 36, FontStyle.Bold),
                    Brushes.Red,
                    400, 20);

                boss.Draw(g);
            }
            }
        }
    }