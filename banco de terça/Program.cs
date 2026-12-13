using System;
using System.ComponentModel.Design;
namespace bancoquarto
{
    class Pessoa
    {
        public string Nome;
        public double Moeda;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Pessoa minhaconta = new Pessoa();

            minhaconta.Nome = "pedro";
            minhaconta.Moeda = 79.14;


            Console.WriteLine("usuario : " + minhaconta.Nome);
            Console.WriteLine(minhaconta.Moeda);

            Console.WriteLine("para deposito digite 1, para saque digite 2");
            int opcao = int.Parse(Console.ReadLine());


            if (opcao == 1)
            {
                Console.WriteLine("quanto deseja depositar?");
                double deposito = double.Parse(Console.ReadLine());
                if (deposito <= 10)
                { Console.WriteLine("valor invalido");
                    return;

                }
                minhaconta.Moeda += deposito;
                Console.WriteLine(minhaconta.Moeda);

            }

            else if (opcao == 2)
            {
                Console.WriteLine("quanto deseja sacar?");
                double saque = double.Parse(Console.ReadLine());
                minhaconta.Moeda -= saque;
                Console.WriteLine(minhaconta.Moeda);

                if (saque <= 3)
                    Console.WriteLine("valor insuciente ou invalido");
                return;

            }

            else if (opcao == 3)
                return;
        }
    }
}
