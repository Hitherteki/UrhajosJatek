using System.Collections.Generic;
using System.Windows.Media;

namespace SpaceShooter
{
    public enum GameState
    {
        Intro,
        Menu,
        Playing,
        Paused
    }

    public sealed class Bullet
    {
        public double X;
        public double Y;
        public double Speed;
    }

    public sealed class Asteroid
    {
        public double X;
        public double Y;
        public double Radius;
        public double Speed;
        public double Health;
        public double Rotation;
        public double RotationSpeed;
        public Geometry Shape;
    }

    public sealed class Star
    {
        public double X;
        public double Y;
        public double Speed;
        public double Size;
        public int Opacity;
    }

    public sealed class GameEntities
    {
        public List<Bullet> Bullets = new List<Bullet>();
        public List<Asteroid> Asteroids = new List<Asteroid>();
        public List<Star> Stars = new List<Star>();
    }
}