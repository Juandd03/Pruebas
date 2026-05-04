using System;
using System.Collections.Generic;
using System.Text;

namespace Ranking.Clases
{
    public class Jugador
    {
        public string Nombre { get; set; }
        public string Pais  { get; set; }
        public string Nickname { get; set; }

        public Jugador(string nickname, string nombre, string pais)
        {
            Nickname = nickname;
            Nombre = nombre;
            Pais = pais;
        }
    }
}

