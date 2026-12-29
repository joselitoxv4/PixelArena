using System;
namespace PixelArena
{
	public class Sanador : Personaje
    {
		protected int poderCuracion;

        public Sanador(string n, int v, int a, int d, int c) : base(n, v, a, d)
        {
            poderCuracion = c;
        }

        public void SetCuracion(int nuevaCuracion)
		{
			poderCuracion = nuevaCuracion;
		}
		public int GetCuracion()
		{
			return poderCuracion;
		}
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Poder de curación: {poderCuracion}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre} lanza un golpe de luz y se prepara para curar {poderCuracion}");
        }
    }
}
