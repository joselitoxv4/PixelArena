using System;
namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Personaje p1 = new Personaje("Alex", 3, 25, 1);
            Personaje p2 = new Personaje("Rachel", 20, 4, 2);
            Guerrero g1 = new Guerrero("Guille", 100, 18, 12, 25);
            Mago m1 = new Mago("Diana", 70, 24, 6, 40);
            Sanador s1 = new Sanador("Alphem", 80, 10, 8, 30);

            p1.MostrarFicha();
            p2.MostrarFicha();
            g1.MostrarFicha();
            m1.MostrarFicha();
            s1.MostrarFicha();

            p1.Atacar();
            p2.SetVida(p2.GetVida() - p1.GetAtaque());

            p2.Atacar();
            p1.SetVida(p1.GetVida() - p2.GetAtaque());

            g1.Atacar();
            m1.SetVida(m1.GetVida() - g1.GetAtaque());

            m1.Atacar();
            s1.SetVida(s1.GetVida() - m1.GetAtaque());

            s1.Atacar();
            g1.SetVida(g1.GetVida() - s1.GetAtaque());

            p1.MostrarFicha();
            p2.MostrarFicha();
            g1.MostrarFicha();
            m1.MostrarFicha();
            s1.MostrarFicha();
        }
    }
}