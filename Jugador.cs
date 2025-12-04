namespace AntiAnemiaRun
{
    public class Jugador
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int VelocityY { get; private set; }
        public bool IsJumping { get; private set; }
        public string Symbol => ConstantesDeJuego.SimboloJugador;

        private readonly int _groundLevel;

        public Jugador(int startX, int groundY)
        {
            X = startX;
            Y = groundY;
            _groundLevel = groundY;
            VelocityY = 0;
            IsJumping = false;
        }

        public void Jump()
        {
            if (!IsJumping)
            {
                IsJumping = true;
                VelocityY = ConstantesDeJuego.SaltoVelocidad;
                Sonidos.Play(800, 100);
            }
        }

        public void UpdatePhysics()
        {
            if (IsJumping)
            {
                Y += VelocityY;
                VelocityY += ConstantesDeJuego.Gravedad;

                if (Y >= _groundLevel)
                {
                    LandOnGround();
                }
            }
        }

        private void LandOnGround()
        {
            Y = _groundLevel;
            VelocityY = 0;
            IsJumping = false;
        }

        public void ResetPosition()
        {
            X = 8;
            Y = _groundLevel;
            VelocityY = 0;
            IsJumping = false;
        }
    }
}
