using System;
namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Personaje p1 = new Personaje("Alex", 3, 25, 1);
            Personaje p2 = new Personaje("Rachel", 20, 4, 2);

            p1.MostrarFicha();
            p2.MostrarFicha();

            p1.Atacar();
            p2.SetVida(p2.GetVida() - p1.GetAtaque());

            p2.Atacar();
            p1.SetVida(p1.GetVida() - p2.GetAtaque());

            p1.MostrarFicha();
            p2.MostrarFicha();
        }
    }
}