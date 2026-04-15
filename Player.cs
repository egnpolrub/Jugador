using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Player
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        // Constructor por defecto
        public Jugador()
        {
            this.nombre = "";
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }
        // Constructor con parametro
        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new ArgumentNullException(nameof(nombre), "El nombre no puede ser nulo.");
            }

            this.nombre = nombre;
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }
        // Metodos getters para obtener el valor del atributo.
        public string Nombre
        {
            get { return nombre; }
        }
        public double Oro
        {
            get { return oro; }
        }
        public int Vida
        {
            get { return vida; }
        }
        public bool Npc
        {
            get { return npc; }
        }
        public int Resistencia
        {
            get { return resistencia; }
        }

        // Metodos de la clase ___________________

        // Cambiar nombre
        public void CambiarNombre(string nombre)
        {
            if (nombre == null)
            {
                throw new ArgumentNullException(nameof(nombre), "El nombre no puede ser nulo.");
            }
            this.nombre = nombre;
        }

        // añadir Oro
        public void AyadirOro(int cantidad)
        {
            this.oro += cantidad;
        }

        // Quitar Oro
        public void QuitarOro(int cantidad)
        {
            if (cantidad > oro)
            {
                throw new InvalidOperationException("No tienes suficiente oro para quitar esa cantidad.");
            }
            this.oro -= cantidad;
        }

        // Asignar NPC
        public void AsignarNPC()
        {
            this.npc = true;
        }

        // Eliminar NPC
        public void EliminarNPC()
        {
            this.npc = false;
        }

        // Aumentar resistencia
        public void AumentarResistencia()
        {
            if (this.npc)
            {
                throw new InvalidOperationException("Error de resistencia, este personaje es un NPC.");
            }
            this.resistencia += 10;

        }

        // Quitar resistencia
        public void QuitarResistencia()
        {
            if (this.resistencia <= 0)
            {
                throw new InvalidOperationException("No tienes suficiente resistencia para quitar esa cantidad.");
            }
            this.resistencia -= 10;
        }

        // metodo para quitar vida.
        public void QuitarVida(int cantidad)
        {
            if (cantidad > vida)
            {
                throw new InvalidOperationException("No tienes suficiente vida para quitar esa cantidad.");
            }
            this.vida -= cantidad;
        }
    }
}