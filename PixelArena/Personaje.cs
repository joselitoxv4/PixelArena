using System;
namespace PixelArena
{
    public class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int ataque;
        protected int defensa;
        public Personaje(string n, int v, int a, int d)
        {
            nombre = n;
            vida = v;
            ataque = a;
            defensa = d;
        }
        public void SetNombre(string nuevoNombre)
        {
            nombre = nuevoNombre;
        }
        public string GetNombre()
        {
            return nombre;
        }
        public void SetVida(int nuevaVida)
        {
            vida = nuevaVida;
        }
        public int GetVida()
        {
            return vida;
        }
        public void SetAtaque(int nuevoAtaque)
        {
            ataque = nuevoAtaque;
        }
        public int GetAtaque()
        {
            return ataque;
        }
        public void SetDefensa(int nuevaDefensa)
        {
            defensa = nuevaDefensa;
        }
        public int GetDefensa()
        {
            return defensa;
        }


        public virtual void MostrarFicha()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Vida: {vida}");
            Console.WriteLine($"Ataque: {ataque}");
            Console.WriteLine($"Defensa: {defensa}");
        }

        public virtual void Atacar()
        {
            Console.WriteLine($"{nombre}, va a atacar");
        }
    }
}