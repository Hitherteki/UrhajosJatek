using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpaceShooter
{
    public partial class GameCanvas : FrameworkElement
    {
        private const double PlayerWidth = 48;
        private const double PlayerHeight = 56;
        private const double PlayerSpeed = 420;

        private const int MaxStars = 110;
        private const int MaxAsteroids = 10;
        private const int MaxBullets = 15;

        private readonly Random _random = new Random();
        private readonly GameEntities _entities = new GameEntities();
        private readonly HashSet<Key> _keys = new HashSet<Key>();

        private readonly SolidColorBrush _backgroundBrush =
            new SolidColorBrush(Color.FromRgb(10, 5, 24));

        private readonly Typeface _titleTypeface =
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);

        private readonly Typeface _textTypeface =
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

        private readonly SolidColorBrush _panelBrush =
            new SolidColorBrush(Color.FromArgb(190, 12, 8, 30));

        private readonly Pen _panelPen = new Pen(
            new SolidColorBrush(Color.FromArgb(220, 120, 90, 255)),
            2);

        private readonly Pen _accentPen = new Pen(
            new SolidColorBrush(Color.FromRgb(0, 230, 255)),
            3);

        private readonly SolidColorBrush _selectedBrush =
            new SolidColorBrush(Color.FromArgb(70, 0, 230, 255));

        private readonly SolidColorBrush _hoverBrush =
            new SolidColorBrush(Color.FromArgb(40, 120, 90, 255));

        private readonly SolidColorBrush _bulletBrush = Brushes.Lime;

        private readonly SolidColorBrush _asteroidBrush =
            new SolidColorBrush(Color.FromRgb(74, 61, 54));

        private readonly Pen _asteroidPen = new Pen(
            new SolidColorBrush(Color.FromRgb(48, 38, 32)),
            3);

        private readonly SolidColorBrush _starBrush1 =
            new SolidColorBrush(Color.FromArgb(70, 255, 255, 255));

        private readonly SolidColorBrush _starBrush2 =
            new SolidColorBrush(Color.FromArgb(130, 255, 255, 255));

        private readonly SolidColorBrush _starBrush3 =
            new SolidColorBrush(Color.FromArgb(210, 255, 255, 255));

        private readonly FormattedText _introTitle;
        private readonly FormattedText _introNames;
        private readonly FormattedText _introPrompt;

        private readonly FormattedText _menuTitle;
        private readonly FormattedText _menuPlay;
        private readonly FormattedText _menuExit;

        private readonly FormattedText _pauseTitle;
        private readonly FormattedText _pauseResume;
        private readonly FormattedText _pauseExit;

        private ImageSource _shipImage;
        private GameState _state = GameState.Intro;
        private double _lastRenderTime;
        private double _time;
        private bool _renderingAttached;

        private double _playerX;
        private double _playerY;
        private double _playerHealth = 100;
        private double _shootCooldown;
        private double _spawnTimer;
        private int _score;

        private Rect _playButton;
        private Rect _exitButton;
        private Rect _pauseResumeButton;
        private Rect _pauseExitButton;

        private FormattedText _hudText;
        private int _lastHudHealth = -1;
        private int _lastHudScore = -1;

        public GameCanvas()
        {
            Focusable = true;
            ClipToBounds = true;

            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.LowQuality);
            RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

            _introTitle = CreateText("A JÁTÉKOT KÉSZÍTETTE:", 28, Brushes.White, _textTypeface);
            _introNames = CreateText("Bálint Vince & Rezák Kevin", 38, Brushes.Cyan, _titleTypeface);
            _introPrompt = CreateText("NYOMJ LE EGY GOMBOT", 24, Brushes.White, _textTypeface);

            _menuTitle = CreateText("SPACE SHOOTER", 72, Brushes.White, _titleTypeface);
            _menuPlay = CreateText("JÁTÉK", 34, Brushes.White, _textTypeface);
            _menuExit = CreateText("KILÉPÉS", 34, Brushes.White, _textTypeface);

            _pauseTitle = CreateText("SZÜNET", 52, Brushes.White, _titleTypeface);
            _pauseResume = CreateText("FOLYTATÁS", 30, Brushes.White, _textTypeface);
            _pauseExit = CreateText("KILÉPÉS A MENÜBE", 30, Brushes.White, _textTypeface);

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            SizeChanged += OnSizeChanged;
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            MouseLeftButtonDown += OnMouseLeftButtonDown;
            MouseMove += OnMouseMove;
        }

        private FormattedText CreateText(string text, double size, Brush brush, Typeface typeface)
        {
            return new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                typeface,
                size,
                brush,
                1.0);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Focus();
            LoadShip();
            CreateStars();
            StartRendering();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_renderingAttached)
            {
                CompositionTarget.Rendering -= OnRendering;
                _renderingAttached = false;
            }
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (ActualWidth > 0 && ActualHeight > 0)
                CreateStars();
        }

        private void LoadShip()
        {
            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri("pack://application:,,,/Assets/Ships/ship1.png", UriKind.Absolute);
                image.DecodePixelWidth = 96;
                image.EndInit();
                image.Freeze();

                _shipImage = image;
            }
            catch
            {
                _shipImage = null;
            }
        }

        private void StartRendering()
        {
            if (_renderingAttached)
                return;

            _lastRenderTime = DateTime.Now.TimeOfDay.TotalSeconds;

            CompositionTarget.Rendering += OnRendering;
            _renderingAttached = true;
        }

        private void OnRendering(object sender, EventArgs e)
        {
            double now = DateTime.Now.TimeOfDay.TotalSeconds;
            double dt = Math.Min(0.05, now - _lastRenderTime);
            _lastRenderTime = now;

            _time += dt;

            Update(dt);
            InvalidateVisual();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Point position = e.GetPosition(this);

            if (_state == GameState.Menu)
            {
                if (_playButton.Contains(position) || _exitButton.Contains(position))
                    Cursor = Cursors.Hand;
                else
                    Cursor = Cursors.Arrow;
            }
            else if (_state == GameState.Paused)
            {
                if (_pauseResumeButton.Contains(position) || _pauseExitButton.Contains(position))
                    Cursor = Cursors.Hand;
                else
                    Cursor = Cursors.Arrow;
            }
            else
            {
                Cursor = Cursors.Arrow;
            }
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Focus();

            Point position = e.GetPosition(this);

            if (_state == GameState.Intro)
            {
                _state = GameState.Menu;
                return;
            }

            if (_state == GameState.Menu)
            {
                if (_playButton.Contains(position))
                    StartGame();
                else if (_exitButton.Contains(position))
                    Application.Current.Shutdown();

                return;
            }

            if (_state == GameState.Paused)
            {
                if (_pauseResumeButton.Contains(position))
                    _state = GameState.Playing;
                else if (_pauseExitButton.Contains(position))
                    ReturnToMenu();
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (_state == GameState.Intro)
            {
                _state = GameState.Menu;
                return;
            }

            if (_state == GameState.Playing)
            {
                if (e.Key == Key.Escape)
                {
                    _state = GameState.Paused;
                    return;
                }

                _keys.Add(e.Key);
            }
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            _keys.Remove(e.Key);
        }

        private void StartGame()
        {
            _entities.Bullets.Clear();
            _entities.Asteroids.Clear();

            _playerX = ActualWidth / 2 - PlayerWidth / 2;
            _playerY = ActualHeight - 140;
            _playerHealth = 100;
            _shootCooldown = 0;
            _spawnTimer = 0;
            _score = 0;

            _state = GameState.Playing;
        }

        private void ReturnToMenu()
        {
            _entities.Bullets.Clear();
            _entities.Asteroids.Clear();
            _state = GameState.Menu;
        }

        private void CreateStars()
        {
            _entities.Stars.Clear();

            for (int i = 0; i < MaxStars; i++)
            {
                _entities.Stars.Add(new Star
                {
                    X = _random.NextDouble() * ActualWidth,
                    Y = _random.NextDouble() * ActualHeight,
                    Speed = 20 + _random.NextDouble() * 100,
                    Size = 1 + _random.NextDouble() * 1.6,
                    Opacity = _random.Next(3)
                });
            }
        }

        private void Update(double dt)
        {
            foreach (Star star in _entities.Stars)
            {
                star.Y += star.Speed * dt;

                if (star.Y > ActualHeight)
                {
                    star.Y = -4;
                    star.X = _random.NextDouble() * ActualWidth;
                }
            }

            if (_state != GameState.Playing)
                return;

            UpdatePlayer(dt);
            UpdateBullets(dt);
            UpdateAsteroids(dt);
        }

        private void UpdatePlayer(double dt)
        {
            double dx = 0;
            double dy = 0;

            if (IsPressed(Key.A, Key.Left))
                dx--;

            if (IsPressed(Key.D, Key.Right))
                dx++;

            if (IsPressed(Key.W, Key.Up))
                dy--;

            if (IsPressed(Key.S, Key.Down))
                dy++;

            double length = Math.Sqrt(dx * dx + dy * dy);

            if (length > 0)
            {
                dx /= length;
                dy /= length;
            }

            _playerX += dx * PlayerSpeed * dt;
            _playerY += dy * PlayerSpeed * dt;

            _playerX = Math.Max(10, Math.Min(ActualWidth - PlayerWidth - 10, _playerX));
            _playerY = Math.Max(10, Math.Min(ActualHeight - PlayerHeight - 10, _playerY));

            _shootCooldown -= dt;

            if (_keys.Contains(Key.Space) &&
                _shootCooldown <= 0 &&
                _entities.Bullets.Count < MaxBullets)
            {
                _entities.Bullets.Add(new Bullet
                {
                    X = _playerX + PlayerWidth / 2,
                    Y = _playerY,
                    Speed = 900
                });

                _shootCooldown = 0.2;
            }
        }

        private bool IsPressed(Key first, Key second)
        {
            return _keys.Contains(first) || _keys.Contains(second);
        }

        private void UpdateBullets(double dt)
        {
            for (int i = _entities.Bullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = _entities.Bullets[i];
                bullet.Y -= bullet.Speed * dt;

                if (bullet.Y < -30)
                {
                    _entities.Bullets.RemoveAt(i);
                    continue;
                }

                for (int j = _entities.Asteroids.Count - 1; j >= 0; j--)
                {
                    Asteroid asteroid = _entities.Asteroids[j];

                    if (Math.Abs(bullet.X - asteroid.X) < asteroid.Radius &&
                        Math.Abs(bullet.Y - asteroid.Y) < asteroid.Radius)
                    {
                        asteroid.Health--;

                        if (asteroid.Health <= 0)
                        {
                            _score += 50;
                            _entities.Asteroids.RemoveAt(j);
                        }

                        _entities.Bullets.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        private void UpdateAsteroids(double dt)
        {
            _spawnTimer -= dt;

            if (_spawnTimer <= 0 && _entities.Asteroids.Count < MaxAsteroids)
            {
                double radius = _random.Next(22, 44);

                Asteroid asteroid = new Asteroid
                {
                    X = radius + _random.NextDouble() * (ActualWidth - radius * 2),
                    Y = -radius,
                    Radius = radius,
                    Speed = 130 + _random.NextDouble() * 130,
                    Health = 1,
                    Rotation = _random.NextDouble() * Math.PI * 2,
                    RotationSpeed = (_random.NextDouble() - 0.5) * 2.5,
                    Shape = CreateAsteroidShape(radius)
                };

                _entities.Asteroids.Add(asteroid);

                _spawnTimer = 1.1;
            }

            for (int i = _entities.Asteroids.Count - 1; i >= 0; i--)
            {
                Asteroid asteroid = _entities.Asteroids[i];
                asteroid.Y += asteroid.Speed * dt;
                asteroid.Rotation += asteroid.RotationSpeed * dt;

                if (asteroid.Y - asteroid.Radius > ActualHeight)
                {
                    _entities.Asteroids.RemoveAt(i);
                    continue;
                }

                double dx = asteroid.X - (_playerX + PlayerWidth / 2);
                double dy = asteroid.Y - (_playerY + PlayerHeight / 2);

                if (dx * dx + dy * dy < (asteroid.Radius + 20) * (asteroid.Radius + 20))
                {
                    _entities.Asteroids.RemoveAt(i);
                    _playerHealth -= 20;

                    if (_playerHealth <= 0)
                        ReturnToMenu();
                }
            }
        }

        private Geometry CreateAsteroidShape(double radius)
        {
            int points = _random.Next(9, 14);
            StreamGeometry geometry = new StreamGeometry();

            using (StreamGeometryContext context = geometry.Open())
            {
                Point firstPoint = PointAtAngle(0, radius);
                context.BeginFigure(firstPoint, true, true);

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
            double distance = radius * (0.72 + _random.NextDouble() * 0.34);

            return new Point(
                Math.Cos(angle) * distance,
                Math.Sin(angle) * distance);
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(
                _backgroundBrush,
                null,
                new Rect(0, 0, ActualWidth, ActualHeight));

            foreach (Star star in _entities.Stars)
            {
                SolidColorBrush brush;

                if (star.Opacity < 1)
                    brush = _starBrush1;
                else if (star.Opacity < 2)
                    brush = _starBrush2;
                else
                    brush = _starBrush3;

                dc.DrawRectangle(
                    brush,
                    null,
                    new Rect(star.X, star.Y, star.Size, star.Size));
            }

            if (_state == GameState.Intro)
            {
                DrawCentered(_introTitle, ActualHeight / 2 - 55, dc);
                DrawCentered(_introNames, ActualHeight / 2, dc);

                if (Math.Sin(_time * 5) > 0)
                    DrawCentered(_introPrompt, ActualHeight / 2 + 100, dc);

                return;
            }

            if (_state == GameState.Menu)
            {
                DrawMenu(dc);
                return;
            }

            DrawShip(dc);

            foreach (Bullet bullet in _entities.Bullets)
                dc.DrawRectangle(_bulletBrush, null, new Rect(bullet.X - 2, bullet.Y, 4, 22));

            foreach (Asteroid asteroid in _entities.Asteroids)
            {
                TransformGroup transform = new TransformGroup();

                transform.Children.Add(new RotateTransform(
                    asteroid.Rotation * 180 / Math.PI));

                transform.Children.Add(new TranslateTransform(
                    asteroid.X,
                    asteroid.Y));

                dc.PushTransform(transform);

                dc.DrawGeometry(
                    _asteroidBrush,
                    _asteroidPen,
                    asteroid.Shape);

                dc.Pop();
            }

            UpdateHudText();
            dc.DrawText(_hudText, new Point(20, 20));

            if (_state == GameState.Paused)
                DrawPauseMenu(dc);
        }

        private void DrawMenu(DrawingContext dc)
        {
            double panelWidth = Math.Min(640, ActualWidth * 0.7);
            double panelHeight = Math.Min(500, ActualHeight * 0.72);

            double panelX = (ActualWidth - panelWidth) / 2;
            double panelY = (ActualHeight - panelHeight) / 2;

            Rect panel = new Rect(panelX, panelY, panelWidth, panelHeight);

            dc.DrawRectangle(_panelBrush, _panelPen, panel);

            dc.DrawLine(
                _accentPen,
                new Point(panel.X + 35, panel.Y + 125),
                new Point(panel.Right - 35, panel.Y + 125));

            DrawCentered(_menuTitle, panel.Y + 40, dc);

            double buttonWidth = panelWidth - 130;
            double buttonHeight = 80;
            double buttonX = panel.X + 65;

            _playButton = new Rect(
                buttonX,
                panel.Y + 175,
                buttonWidth,
                buttonHeight);

            _exitButton = new Rect(
                buttonX,
                panel.Y + 280,
                buttonWidth,
                buttonHeight);

            Point mousePosition = Mouse.GetPosition(this);

            DrawMenuButton(dc, _playButton, _menuPlay, _playButton.Contains(mousePosition));
            DrawMenuButton(dc, _exitButton, _menuExit, _exitButton.Contains(mousePosition));

        }

        private void DrawMenuButton(DrawingContext dc, Rect bounds, FormattedText text, bool hovered)
        {
            dc.DrawRectangle(
                hovered ? _selectedBrush : _hoverBrush,
                _panelPen,
                bounds);

            if (hovered)
            {
                dc.DrawLine(
                    _accentPen,
                    new Point(bounds.X, bounds.Y),
                    new Point(bounds.X + 28, bounds.Y));

                dc.DrawLine(
                    _accentPen,
                    new Point(bounds.X, bounds.Bottom),
                    new Point(bounds.X + 28, bounds.Bottom));

                dc.DrawLine(
                    _accentPen,
                    new Point(bounds.Right, bounds.Y),
                    new Point(bounds.Right - 28, bounds.Y));

                dc.DrawLine(
                    _accentPen,
                    new Point(bounds.Right, bounds.Bottom),
                    new Point(bounds.Right - 28, bounds.Bottom));
            }

            dc.DrawText(
                text,
                new Point(
                    bounds.X + (bounds.Width - text.Width) / 2,
                    bounds.Y + (bounds.Height - text.Height) / 2));
        }

        private void DrawPauseMenu(DrawingContext dc)
        {
            dc.DrawRectangle(
                new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)),
                null,
                new Rect(0, 0, ActualWidth, ActualHeight));

            double panelWidth = Math.Min(540, ActualWidth * 0.7);
            double panelHeight = 340;

            Rect panel = new Rect(
                (ActualWidth - panelWidth) / 2,
                (ActualHeight - panelHeight) / 2,
                panelWidth,
                panelHeight);

            dc.DrawRectangle(_panelBrush, _panelPen, panel);

            DrawCentered(_pauseTitle, panel.Y + 30, dc);

            dc.DrawLine(
                _accentPen,
                new Point(panel.X + 40, panel.Y + 110),
                new Point(panel.Right - 40, panel.Y + 110));

            _pauseResumeButton = new Rect(
                panel.X + 60,
                panel.Y + 140,
                panelWidth - 120,
                66);

            _pauseExitButton = new Rect(
                panel.X + 60,
                panel.Y + 225,
                panelWidth - 120,
                66);

            Point mousePosition = Mouse.GetPosition(this);

            DrawMenuButton(dc, _pauseResumeButton, _pauseResume, _pauseResumeButton.Contains(mousePosition));
            DrawMenuButton(dc, _pauseExitButton, _pauseExit, _pauseExitButton.Contains(mousePosition));

        }

        private void UpdateHudText()
        {
            int health = (int)_playerHealth;

            if (health == _lastHudHealth && _score == _lastHudScore && _hudText != null)
                return;

            _lastHudHealth = health;
            _lastHudScore = _score;

            _hudText = CreateText(
                "ÉLET: " + health + "   PONT: " + _score,
                22,
                Brushes.White,
                _textTypeface);
        }

        private void DrawShip(DrawingContext dc)
        {
            if (_shipImage != null)
            {
                dc.DrawImage(
                    _shipImage,
                    new Rect(_playerX, _playerY, PlayerWidth, PlayerHeight));

                return;
            }

            dc.DrawRectangle(Brushes.Cyan, null, new Rect(_playerX, _playerY, PlayerWidth, PlayerHeight));
        }

        private void DrawCentered(FormattedText text, double y, DrawingContext dc)
        {
            dc.DrawText(text, new Point((ActualWidth - text.Width) / 2, y));
        }
    }
}