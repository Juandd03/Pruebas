using System;
using System.Collections.Generic;
using System.Text;

namespace Ranking.Clases
{
    public class Equipo
    {
        public const int MAX_JUGADORES = 5;

        public string Nombre { get; set; }
        public string Region { get; set; }  // Puede ser "EU", "AM", "AS"
        public int Puntos { get; set; }
        public int Posicion { get; set; }

        private List<Jugador> jugadores = new List<Jugador>();// Crea lista vacia que solo contiene instancias de Jugador


        public IReadOnlyList<Jugador> Jugadores => jugadores.AsReadOnly(); // Interfaz de solo lectura

        public bool AgregarJugador(Jugador jugador)
        {
            if (jugadores.Count >= MAX_JUGADORES)
                return false;

            jugadores.Add(jugador);
            return true;
        }

        public bool EliminarJugador(string nickname)
        {
            var jugador = jugadores.FirstOrDefault(j => j.Nickname == nickname);
            if (jugador == null) return false;

            jugadores.Remove(jugador);
            return true;
        }

        public Equipo(string nombre, string region, int puntos)
        {
            Nombre = nombre;
            Region = region;
            Puntos = puntos;
        }
    }
}
