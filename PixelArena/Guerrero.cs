using System;
namespace PixelArena
{
	public class Guerrero : Personaje
	{
        protected int fuerza;
        public Guerrero(string n, int v, int a, int d, int f) : base(n, v, a, d)
        {
            fuerza = f;
        }
        public void SetFuerza(int nuevaFuerza)
        {
            fuerza = nuevaFuerza;
        }
        public int GetFuerza()
        {
            return fuerza;
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Fuerza: {fuerza}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre} da un espadazo con fuerza {fuerza}");
        }
    }
}
