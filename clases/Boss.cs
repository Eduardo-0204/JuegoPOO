using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPOO
{
    internal class Boss : Personaje
    {
        private Random rnd = new Random();

        public Boss(string nombre)
            : base(nombre, 150, 40)
        {
        }

        public override int Atacar()
        {
            // Tiene un 20% de probabilidad de hacer un ataque crítico (doble daño)
            if (rnd.Next(1, 6) == 1)
            {
                return Ataque * 2;
            }
            return Ataque;
        }
    }
}
