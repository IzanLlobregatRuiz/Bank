using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace Bank
{
    /// <summary>
    /// Bank Account demo class.
    /// </summary>
    public class BankAccount
    {
        private string m_customerName;
        private double m_balance;
        private bool m_frozen = false;

        private BankAccount()
        {
        }

        public BankAccount(string customerName, double balance)
        {
            m_customerName = customerName;
            m_balance = balance;
        }

        public string CustomerName
        {
            get { return m_customerName; }
        }

        public double Balance
        {
            get { return m_balance; }
        }

        public void Debit(double amount)
        {
            if (m_frozen)
            {
                throw new Exception("Account frozen");
            }

            if (amount > m_balance)
            {
                throw new ArgumentOutOfRangeException("amount");
            }

            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount");
            }

            m_balance -= amount; // código intencionadamente incorrecto
        }

        public void Credit(double amount)
        {
            if (m_frozen)
                throw new Exception("Account frozen");

            if (amount < 0)
                throw new ArgumentOutOfRangeException("amount");

            m_balance += amount;
        }

        public void FreezeAccount()
        {
            m_frozen = true;
        }

        public void UnfreezeAccount()
        {
            m_frozen = false;
        }

        public static void Main()
        {
            BankAccount ba = new BankAccount("Mr. Bryan Walton", 11.99);
            ba.Credit(5.77);
            ba.Debit(11.22);
            Console.WriteLine("Current balance is ${0}", ba.Balance);


            Console.WriteLine("============================================");

            Jugador jugador = new Jugador("Ash");
            
            jugador.anyadirOro(12);
            if (jugador.Npc == true)
            {
                jugador.desasignarNPC();
            }
            if (!jugador.Npc)
            {
                Console.WriteLine("No eres un npc!");
                Console.WriteLine("");
                jugador.asignarNPC();
            }
            
            if (jugador.Npc == true)
            {
                Console.WriteLine("Ahora si eres un NPC");
                Console.WriteLine("");
                jugador.desasignarNPC();
                Console.WriteLine("Vuelves a no ser un NPC");
            }



            jugador.quitarVida(12);
            

            Console.WriteLine("Te llamas " + jugador.getNombre());
            Console.WriteLine("Tienes " + jugador.getOro() + " de oro");
            Console.WriteLine("Tienes " + jugador.getVida() + " de vida");






            /* 
            
            -------------------------------------------------------------------------------------------------------------------------------


            DISCLAIMER: Nos hizo muchisima gracia la imagen del perro,
            este mensaje lo pongo mas que nada para que sepas que esto NO se ha hecho con IA

            SEGUNDO DISCLAIMER: Haciendo la tarea, no habia visto que habia un apartado que requería crear una clase de prueba para jugador,
            por eso lo primero que he hecho ha sido crear las excepciones y comentarlas cuando he visto que funcionan, luego he intentado
            crear la clase de prueba pero me daban errores que no he sabido solucionar asi que lo he dejado así que tampoco está tan mal.
            Disculpas.


            -------------------------------------------------------------------------------------------------------------------------------

            CONTROL EXCEPCIONES

            Excepción de oro quitado mayor al oro que tiene el jugador
            <>
            jugador.quitarOro(19999);

            ------

            Excepción de quitar resistencia cuando resistencia ya es 0

            jugador.quitarResistenciaPorParametro = 50;
            jugador.quitarResistencia();


            ------

            Excepción que no permite que se le asigne nombre null

              jugador.cambiarNombre(null);

            ------

            Excepción que no permite que se cree un jugador con el nombre null

             Jugador jugador1 = new Jugador(null);

            ------

            Excepción que no permite que se le quite resistencia a un NPC

            jugador.asignarNPC();

            jugador.quitarResistencia();



            */

        }
    }
}