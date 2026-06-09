using System;
namespace Cajero;
class Program
{
    class CuentaBancaria
    {
        public string Titular;
        public double Saldo = 5000;

        public CuentaBancaria(string Dueñodelacuenta, double monto) {
            Titular = Dueñodelacuenta;
            Saldo = monto;
        }
        public void ConsultarSaldo() {
            Console.WriteLine($"El saldo actual de {Titular} es: {Saldo}");
        }
        public void Depositar(double monto) {
            if (monto <= 0)
            {
                Console.WriteLine("Monto no valido");
            }
            else
            {
                Saldo += monto;
                Console.WriteLine($"Has depositado {monto}..."); 
            }
        }
        public void Retirar(double monto) {
            if (monto > Saldo) {
                Console.WriteLine("Fondos insuficientes.");
            } else {
                Saldo -= monto;
                Console.WriteLine($"Has retirado {monto}. Saldo restante: {Saldo}");
            }
        }
        static void Main(string[] args)
        {
            CuentaBancaria cuenta = new CuentaBancaria("Juan Pérez", 5000);
            int opcion;
            do {
                Console.Clear();
                Console.WriteLine("Bienvenido al cajero automático.");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion) {
                    case 1:
                        cuenta.ConsultarSaldo();
                        break;
                    case 2:
                        Console.Write("Ingrese el monto a depositar: ");
                        double deposito = double.Parse(Console.ReadLine());
                        cuenta.Depositar(deposito);
                        break;
                    case 3:
                        Console.Write("Ingrese el monto a retirar: ");
                        double retiro = double.Parse(Console.ReadLine());
                        cuenta.Retirar(retiro);
                        break;
                    case 4:
                        Console.WriteLine("Gracias por usar el cajero automático.");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
                if (opcion != 4)
                    Console.WriteLine("\nSeleccione otra opción: ");
            } while (opcion != 4);  
        }
    }
}