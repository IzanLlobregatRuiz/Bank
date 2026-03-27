using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Jugador
    {
        private string _nombre;
        private int _vida;
        private double _oro;
        private bool _npc;
        private int _resistencia;

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        public int Vida
        {
            get { return _vida; }
            set { _vida = value; }
        }
        public double Oro
        {
            get { return _oro; }
            set { _oro = value; }
        }
        public bool Npc
        {
            get { return _npc; }
            set { _npc = value; }
        }
        public int Resistencia
        {
            get { return _resistencia; }
            set { _resistencia = value; }
        }


        public Jugador()
        {
            _nombre = "";
            _vida = 0;
            _oro = 0;
            _npc = false;
            _resistencia = 0;
        }
        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new ArgumentNullException();
            }
            _nombre = nombre;

            _vida = 100;
            _oro = 0;
            _npc = false;
            _resistencia = 50;
        }

        public string getNombre()
        {
            return _nombre;
        }

        public int getVida()
        {
            return _vida;
        }

        public double getOro()
        {
            return _oro;
        }

        public bool isNpc()
        {
            return _npc;
        }

        public int getResistencia()
        {
            return _resistencia;
        }

        public void cambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
            {
                throw new ArgumentNullException();
            }
            _nombre = nuevoNombre;
        }

        public void anyadirOro(int cantidad)
        {
            _oro += cantidad;
        }

        public void quitarOro(int cantidad)
        {
            if (cantidad > _oro)
            {
                throw new ArgumentOutOfRangeException("No hay suficiente oro");
            }
            _oro -= cantidad;
        }

        public void asignarNPC()
        {
            _npc = true;
        }

        public void desasignarNPC()
        {
            _npc = false;
        }

        public void anyadirResistencia()
        {
            if (_npc)
            {
                throw new Exception("Error de resistencia, este personaje es un npc");
            }
            _resistencia += 10;
        }

        public void quitarResistencia()
        {
            if (_npc)
            {
                throw new Exception("No se le puede quitar resistencia a un NPC");
            }
            if (_resistencia <= 0)
            {
                throw new Exception("La resistencia es 0 o menor");
            }
            _resistencia -= 10;
        }

        public void quitarResistenciaPorParametro(int exhaust)
        {
            if (_resistencia <= 0)
            {
                throw new Exception("La resistencia es 0 o menor");
            }
            _resistencia -= exhaust;
        }


        public void quitarVida(int daño)
        {
            if (_vida <= 0)
            {
                throw new Exception("La vida es 0 o menor");
            }
            _vida -= daño;
        }

    }
}
