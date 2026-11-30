using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpaceShooter
{
    public class GameCanvas : FrameworkElement
    {
        // =========================
        // Beállítások
        // =========================

        private double PlayerWidth = 48;
        private double PlayerHeight = 56;
        private double PlayerSpeed = 420;

        private int MaxStars = 110;
        private int MaxAsteroids = 10;
        private int MaxBullets = 15;

        // =========================
        // Játékállapot
        // =========================

        private Random random = new Random();
        private GameEntities entities = new GameEntities();
        private HashSet<Key> keys = new HashSet<Key>();

        private GameState state = GameState.Intro;

        private double lastRenderTime;
        private double time;
        private bool renderingAttached;

        private double playerX;
        private double playerY;
        private double playerHealth = 100;
        private double shootCooldown;
        private double spawnTimer;
        private int score;

        private Rect playButton;
        private Rect exitButton;
        private Rect pauseResumeButton;
        private Rect pauseExitButton;
        private Rect gameOverMenuButton;

        // =========================
        // Színek, ecsetek, tollak
        // =========================

        private SolidColorBrush backgroundBrush = new SolidColorBrush(Color.FromRgb(10, 5, 24));

        private Typeface titleTypeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);
        private Typeface textTypeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

        private SolidColorBrush panelBrush = new SolidColorBrush(Color.FromArgb(190, 12, 8, 30));
        private Pen panelPen = new Pen(new SolidColorBrush(Color.FromArgb(220, 120, 90, 255)), 2);
        private Pen accentPen = new Pen(new SolidColorBrush(Color.FromRgb(0, 230, 255)), 3);

        private SolidColorBrush selectedBrush = new SolidColorBrush(Color.FromArgb(70, 0, 230, 255));
        private SolidColorBrush hoverBrush = new SolidColorBrush(Color.FromArgb(40, 120, 90, 255));

        private SolidColorBrush bulletBrush = Brushes.Lime;

        private SolidColorBrush asteroidBrush = new SolidColorBrush(Color.FromRgb(74, 61, 54));
        private Pen asteroidPen = new Pen(new SolidColorBrush(Color.FromRgb(48, 38, 32)), 3);

        private SolidColorBrush starBrush1 = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255));
        private SolidColorBrush starBrush2 = new SolidColorBrush(Color.FromArgb(130, 255, 255, 255));
        private SolidColorBrush starBrush3 = new SolidColorBrush(Color.FromArgb(210, 255, 255, 255));

        // =========================
        // Szövegek
        // =========================

        private FormattedText introTitle;
        private FormattedText introNames;
        private FormattedText introPrompt;

        private FormattedText menuTitle;
        private FormattedText menuPlay;
        private FormattedText menuExit;

        private FormattedText pauseTitle;
        private FormattedText pauseResume;
        private FormattedText pauseExit;

        private FormattedText gameOverTitle;
        private FormattedText gameOverScore;
        private FormattedText gameOverMenu;

        private ImageSource shipImage;

        // =========================
        // Indítás
        // =========================
        public GameCanvas()
        {
            Focusable = true;
            ClipToBounds = true;

            CreateTexts();

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            SizeChanged += OnSizeChanged;
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            MouseLeftButtonDown += OnMouseLeftButtonDown;
            MouseMove += OnMouseMove;
        }
        private void CreateTexts()
        {
            introTitle = CreateText("A JÁTÉKOT KÉSZÍTETTE:", 28, Brushes.White, textTypeface);
            introNames = CreateText("Bálint Vince & Rezák Kevin", 38, Brushes.Cyan, titleTypeface);
            introPrompt = CreateText("NYOMJ LE EGY GOMBOT", 24, Brushes.White, textTypeface);

            menuTitle = CreateText("SPACE SHOOTER", 72, Brushes.White, titleTypeface);
            menuPlay = CreateText("JÁTÉK", 34, Brushes.White, textTypeface);
            menuExit = CreateText("KILÉPÉS", 34, Brushes.White, textTypeface);

            pauseTitle = CreateText("SZÜNET", 52, Brushes.White, titleTypeface);
            pauseResume = CreateText("FOLYTATÁS", 30, Brushes.White, textTypeface);
            pauseExit = CreateText("KILÉPÉS A MENÜBE", 30, Brushes.White, textTypeface);

            gameOverTitle = CreateText("JÁTÉK VÉGE", 64, Brushes.Red, titleTypeface);
            gameOverScore = CreateText("PONT: 0", 36, Brushes.White, textTypeface);
            gameOverMenu = CreateText("VISSZA A MENÜBE", 30, Brushes.White, textTypeface);
        }
        private FormattedText CreateText(string text, double size, Brush brush, Typeface typeface)
        {
            return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, size, brush, 1.0);
        }
        // =========================
        // Események
        // =========================
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Focus();
            LoadShip();
            CreateStars();
            StartRendering();
        }
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (renderingAttached)
            {
                CompositionTarget.Rendering -= OnRendering;
                renderingAttached = false;
            }
        }
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (ActualWidth > 0 && ActualHeight > 0)
                CreateStars();
        }
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Point position = e.GetPosition(this);

            if (state == GameState.Menu)
                Cursor = playButton.Contains(position) || exitButton.Contains(position) ? Cursors.Hand : Cursors.Arrow;
            else if (state == GameState.Paused)
                Cursor = pauseResumeButton.Contains(position) || pauseExitButton.Contains(position) ? Cursors.Hand : Cursors.Arrow;
            else if (state == GameState.GameOver)
                Cursor = gameOverMenuButton.Contains(position) ? Cursors.Hand : Cursors.Arrow;
            else
                Cursor = Cursors.Arrow;
        }
        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Focus();

            Point position = e.GetPosition(this);

            if (state == GameState.Intro)
            {
                state = GameState.Menu;
                return;
            }

            if (state == GameState.Menu)
            {
                if (playButton.Contains(position)) StartGame();
                else if (exitButton.Contains(position)) Application.Current.Shutdown();

                return;
            }

            if (state == GameState.Paused)
            {
                if (pauseResumeButton.Contains(position)) state = GameState.Playing;
                else if (pauseExitButton.Contains(position)) ReturnToMenu();

                return;
            }

            if (state == GameState.GameOver && gameOverMenuButton.Contains(position))
                ReturnToMenu();
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (state == GameState.Intro)
            {
                state = GameState.Menu;
                return;
            }

            if (state == GameState.Playing)
            {
                if (e.Key == Key.Escape)
                {
                    state = GameState.Paused;
                    return;
                }

                keys.Add(e.Key);
            }
        }
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            keys.Remove(e.Key);
        }
        // =========================
        // Játék indítása
        // =========================
        private void StartGame()
        {
            entities.Bullets.Clear();
            entities.Asteroids.Clear();

            playerX = ActualWidth / 2 - PlayerWidth / 2;
            playerY = ActualHeight - 140;
            playerHealth = 100;
            shootCooldown = 0;
            spawnTimer = 0;
            score = 0;

            state = GameState.Playing;
        }
        private void ReturnToMenu()
        {
            entities.Bullets.Clear();
            entities.Asteroids.Clear();

            state = GameState.Menu;
        }
        // =========================
        // Háttér
        // =========================
        private void CreateStars()
        {
            entities.Stars.Clear();

            for (int i = 0; i < MaxStars; i++)
            {
                entities.Stars.Add(new Star
                {
                    X = random.NextDouble() * ActualWidth,
                    Y = random.NextDouble() * ActualHeight,
                    Speed = 20 + random.NextDouble() * 100,
                    Size = 1 + random.NextDouble() * 1.6,
                    Opacity = random.Next(3)
                });
            }
        }
        private void UpdateStars(double dt)
        {
            foreach (Star star in entities.Stars)
            {
                star.Y += star.Speed * dt;

                if (star.Y > ActualHeight)
                {
                    star.Y = -4;
                    star.X = random.NextDouble() * ActualWidth;
                }
            }
        }
        // =========================
        // Játék frissítése
        // =========================
        private void StartRendering()
        {
            if (renderingAttached)
                return;

            lastRenderTime = DateTime.Now.TimeOfDay.TotalSeconds;

            CompositionTarget.Rendering += OnRendering;
            renderingAttached = true;
        }
        private void OnRendering(object sender, EventArgs e)
        {
            double now = DateTime.Now.TimeOfDay.TotalSeconds;
            double dt = Math.Min(0.05, now - lastRenderTime);

            lastRenderTime = now;
            time += dt;

            Update(dt);
            InvalidateVisual();
        }
        private void Update(double dt)
        {
            UpdateStars(dt);

            if (state != GameState.Playing)
                return;

            UpdatePlayer(dt);
            UpdateBullets(dt);
            UpdateAsteroids(dt);
        }
        // =========================
        // Játékos
        // =========================
        private void UpdatePlayer(double dt)
        {
            double dx = 0;
            double dy = 0;

            if (keys.Contains(Key.A)) dx--;
            if (keys.Contains(Key.D)) dx++;
            if (keys.Contains(Key.W)) dy--;
            if (keys.Contains(Key.S)) dy++;

            double length = Math.Sqrt(dx * dx + dy * dy);

            if (length > 0)
            {
                dx /= length;
                dy /= length;
            }

            playerX += dx * PlayerSpeed * dt;
            playerY += dy * PlayerSpeed * dt;

            playerX = Math.Max(10, Math.Min(ActualWidth - PlayerWidth - 10, playerX));
            playerY = Math.Max(10, Math.Min(ActualHeight - PlayerHeight - 10, playerY));

            shootCooldown -= dt;

            if (keys.Contains(Key.Space) && shootCooldown <= 0 && entities.Bullets.Count < MaxBullets)
                Shoot();
        }
        // =========================
        // Lövés
        // =========================
        private void Shoot()
        {
            entities.Bullets.Add(new Bullet
            {
                X = playerX + PlayerWidth / 2,
                Y = playerY,
                Speed = 900
            });

            shootCooldown = 0.2;
        }
        private void UpdateBullets(double dt)
        {
            for (int i = entities.Bullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = entities.Bullets[i];
                bullet.Y -= bullet.Speed * dt;

                if (bullet.Y < -30)
                {
                    entities.Bullets.RemoveAt(i);
                    continue;
                }

                CheckBulletHits(bullet, i);
            }
        }
        private void CheckBulletHits(Bullet bullet, int bulletIndex)
        {
            for (int i = entities.Asteroids.Count - 1; i >= 0; i--)
            {
                Asteroid asteroid = entities.Asteroids[i];

                if (Math.Abs(bullet.X - asteroid.X) < asteroid.Radius && Math.Abs(bullet.Y - asteroid.Y) < asteroid.Radius)
                {
                    asteroid.Health--;

                    if (asteroid.Health <= 0)
                    {
                        score += 50;
                        entities.Asteroids.RemoveAt(i);
                    }

                    entities.Bullets.RemoveAt(bulletIndex);
                    break;
                }
            }
        }
        // =========================
        // Aszteroidák
        // =========================
        private void UpdateAsteroids(double dt)
        {
            spawnTimer -= dt;

            if (spawnTimer <= 0 && entities.Asteroids.Count < MaxAsteroids)
            {
                CreateAsteroid();
                spawnTimer = 1.1;
            }

            for (int i = entities.Asteroids.Count - 1; i >= 0; i--)
            {
                Asteroid asteroid = entities.Asteroids[i];

                asteroid.Y += asteroid.Speed * dt;
                asteroid.Rotation += asteroid.RotationSpeed * dt;

                if (asteroid.Y - asteroid.Radius > ActualHeight)
                {
                    entities.Asteroids.RemoveAt(i);
                    continue;
                }

                CheckPlayerHit(asteroid, i);
            }
        }
        private void CreateAsteroid()
        {
            double radius = random.Next(22, 44);

            Asteroid asteroid = new Asteroid
            {
                X = radius + random.NextDouble() * (ActualWidth - radius * 2),
                Y = -radius,
                Radius = radius,
                Speed = 130 + random.NextDouble() * 130,
                Health = 1,
                Rotation = random.NextDouble() * Math.PI * 2,
                RotationSpeed = (random.NextDouble() - 0.5) * 2.5,
                Shape = CreateAsteroidShape(radius)
            };

            entities.Asteroids.Add(asteroid);
        }
        private void CheckPlayerHit(Asteroid asteroid, int asteroidIndex)
        {
            double dx = asteroid.X - (playerX + PlayerWidth / 2);
            double dy = asteroid.Y - (playerY + PlayerHeight / 2);

            if (dx * dx + dy * dy < (asteroid.Radius + 20) * (asteroid.Radius + 20))
            {
                entities.Asteroids.RemoveAt(asteroidIndex);
                playerHealth -= 20;

                if (playerHealth <= 0)
                {
                    state = GameState.GameOver;

                    gameOverScore = CreateText("PONT: " + score, 36, Brushes.White, textTypeface);
                }
            }
        }
        private Geometry CreateAsteroidShape(double radius)
        {
            int points = random.Next(9, 14);
            StreamGeometry geometry = new StreamGeometry();

            using (StreamGeometryContext context = geometry.Open())
            {
                context.BeginFigure(PointAtAngle(0, radius), true, true);

                for (int i = 1; i < points; i++)
                {
                    double angle = i * Math.PI * 2 / points;
                    context.LineTo(PointAtAngle(angle, radius), true, false);
                }
            }

            geometry.Freeze();

            return geometry;
        }
        private Point PointAtAngle(double angle, double radius)
        {
            double distance = radius * (0.72 + random.NextDouble() * 0.34);

            return new Point(Math.Cos(angle) * distance, Math.Sin(angle) * distance);
        }

        // =========================
        // Rajzolás
        // =========================
        protected override void OnRender(DrawingContext dc)
        {
            DrawBackground(dc);
            DrawStars(dc);

            if (state == GameState.Intro)
            {
                DrawIntro(dc);
                return;
            }

            if (state == GameState.Menu)
            {
                DrawMenu(dc);
                return;
            }

            if (state == GameState.GameOver)
            {
                DrawGameOver(dc);
                return;
            }

            DrawShip(dc);
            DrawBullets(dc);
            DrawAsteroids(dc);
            DrawHud(dc);

            if (state == GameState.Paused)
                DrawPauseMenu(dc);
        }
        private void DrawBackground(DrawingContext dc)
        {
            dc.DrawRectangle(backgroundBrush, null, new Rect(0, 0, ActualWidth, ActualHeight));
        }

        private void DrawStars(DrawingContext dc)
        {
            foreach (Star star in entities.Stars)
            {
                SolidColorBrush brush;

                if (star.Opacity < 1) brush = starBrush1;
                else if (star.Opacity < 2) brush = starBrush2;
                else brush = starBrush3;

                dc.DrawRectangle(brush, null, new Rect(star.X, star.Y, star.Size, star.Size));
            }
        }
        private void DrawShip(DrawingContext dc)
        {
            dc.DrawImage(shipImage, new Rect(playerX, playerY, PlayerWidth, PlayerHeight));
        }

        private void DrawBullets(DrawingContext dc)
        {
            foreach (Bullet bullet in entities.Bullets)
                dc.DrawRectangle(bulletBrush, null, new Rect(bullet.X - 2, bullet.Y, 4, 22));
        }

        private void DrawAsteroids(DrawingContext dc)
        {
            foreach (Asteroid asteroid in entities.Asteroids)
            {
                TransformGroup transform = new TransformGroup();

                transform.Children.Add(new RotateTransform(asteroid.Rotation * 180 / Math.PI));
                transform.Children.Add(new TranslateTransform(asteroid.X, asteroid.Y));

                dc.PushTransform(transform);
                dc.DrawGeometry(asteroidBrush, asteroidPen, asteroid.Shape);
                dc.Pop();
            }
        }
        private void DrawHud(DrawingContext dc)
        {
            FormattedText hud = CreateText("ÉLET: " + (int)playerHealth + "   PONT: " + score, 22, Brushes.White, textTypeface);

            dc.DrawText(hud, new Point(20, 20));
        }

        // =========================
        // Menük
        // =========================

        private void DrawIntro(DrawingContext dc)
        {
            DrawCentered(introTitle, ActualHeight / 2 - 55, dc);
            DrawCentered(introNames, ActualHeight / 2, dc);

            if (Math.Sin(time * 5) > 0)
                DrawCentered(introPrompt, ActualHeight / 2 + 100, dc);
        }

        private void DrawMenu(DrawingContext dc)
        {
            double panelWidth = Math.Min(640, ActualWidth * 0.7);
            double panelHeight = Math.Min(500, ActualHeight * 0.72);

            Rect panel = new Rect((ActualWidth - panelWidth) / 2, (ActualHeight - panelHeight) / 2, panelWidth, panelHeight);

            dc.DrawRectangle(panelBrush, panelPen, panel);

            dc.DrawLine(accentPen, new Point(panel.X + 35, panel.Y + 125), new Point(panel.Right - 35, panel.Y + 125));
            DrawCentered(menuTitle, panel.Y + 40, dc);

            double buttonWidth = panelWidth - 130;
            double buttonX = panel.X + 65;

            playButton = new Rect(buttonX, panel.Y + 175, buttonWidth, 80);
            exitButton = new Rect(buttonX, panel.Y + 280, buttonWidth, 80);

            Point mousePosition = Mouse.GetPosition(this);

            DrawMenuButton(dc, playButton, menuPlay, playButton.Contains(mousePosition));
            DrawMenuButton(dc, exitButton, menuExit, exitButton.Contains(mousePosition));
        }

        private void DrawPauseMenu(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), null, new Rect(0, 0, ActualWidth, ActualHeight));

            double panelWidth = Math.Min(540, ActualWidth * 0.7);
            double panelHeight = 340;

            Rect panel = new Rect((ActualWidth - panelWidth) / 2, (ActualHeight - panelHeight) / 2, panelWidth, panelHeight);

            dc.DrawRectangle(panelBrush, panelPen, panel);

            DrawCentered(pauseTitle, panel.Y + 30, dc);

            dc.DrawLine(accentPen, new Point(panel.X + 40, panel.Y + 110), new Point(panel.Right - 40, panel.Y + 110));

            pauseResumeButton = new Rect(panel.X + 60, panel.Y + 140, panelWidth - 120, 66);
            pauseExitButton = new Rect(panel.X + 60, panel.Y + 225, panelWidth - 120, 66);

            Point mousePosition = Mouse.GetPosition(this);

            DrawMenuButton(dc, pauseResumeButton, pauseResume, pauseResumeButton.Contains(mousePosition));
            DrawMenuButton(dc, pauseExitButton, pauseExit, pauseExitButton.Contains(mousePosition));
        }

        private void DrawGameOver(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), null, new Rect(0, 0, ActualWidth, ActualHeight));

            double panelWidth = Math.Min(560, ActualWidth * 0.7);
            double panelHeight = 380;

            Rect panel = new Rect((ActualWidth - panelWidth) / 2, (ActualHeight - panelHeight) / 2, panelWidth, panelHeight);

            dc.DrawRectangle(panelBrush, panelPen, panel);

            DrawCentered(gameOverTitle, panel.Y + 40, dc);
            DrawCentered(gameOverScore, panel.Y + 140, dc);

            gameOverMenuButton = new Rect(panel.X + 60, panel.Y + 230, panelWidth - 120, 70);

            Point mousePosition = Mouse.GetPosition(this);

            DrawMenuButton(dc, gameOverMenuButton, gameOverMenu, gameOverMenuButton.Contains(mousePosition));
        }

        private void DrawMenuButton(DrawingContext dc, Rect bounds, FormattedText text, bool hovered)
        {
            dc.DrawRectangle(hovered ? selectedBrush : hoverBrush, panelPen, bounds);

            if (hovered)
            {
                dc.DrawLine(accentPen, new Point(bounds.X, bounds.Y), new Point(bounds.X + 28, bounds.Y));
                dc.DrawLine(accentPen, new Point(bounds.X, bounds.Bottom), new Point(bounds.X + 28, bounds.Bottom));
                dc.DrawLine(accentPen, new Point(bounds.Right, bounds.Y), new Point(bounds.Right - 28, bounds.Y));
                dc.DrawLine(accentPen, new Point(bounds.Right, bounds.Bottom), new Point(bounds.Right - 28, bounds.Bottom));
            }

            dc.DrawText(text, new Point(bounds.X + (bounds.Width - text.Width) / 2, bounds.Y + (bounds.Height - text.Height) / 2));
        }

        private void DrawCentered(FormattedText text, double y, DrawingContext dc)
        {
            dc.DrawText(text, new Point((ActualWidth - text.Width) / 2, y));
        }

        // =========================
        // Hajó betöltése
        // =========================

        private void LoadShip()
        {
            BitmapImage image = new BitmapImage();

            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri("pack://application:,,,/Assets/Ships/ship1.png");
            image.DecodePixelWidth = 96;
            image.EndInit();
            image.Freeze();

            shipImage = image;
        }
    }
}