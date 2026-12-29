using System;
namespace PixelArena
{
	public class Mago : Personaje
    {
		protected int mana;
        public Mago(string n, int v, int a, int d, int m) : base(n, v, a, d)
        {
            mana = m;
        }
        public void SetMana(int nuevoMana)
        {
            mana = nuevoMana;
        }
        public int GetMana()
        {
            return mana;
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Mana: {mana}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre} lanza un hechizo usando {mana} de mana");
        }
    }
}
