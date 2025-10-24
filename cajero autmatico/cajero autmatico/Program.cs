using System;
using System.Collections.Generic;
using System.Linq;

namespace Cajero_automatico
{

    public record Cuenta(string Usuario, int Contrasena, decimal Saldo);

    internal class Program
    {

        private static readonly List<Cuenta> Cuentas = new List<Cuenta>
        {
            new Cuenta("johan", 1234, 1000.00m),
            new Cuenta("maria", 5678, 2500.50m),
            new Cuenta("pedro", 91011, 500.00m),
            new Cuenta("Eduardo", 1213, 3000.75m)
        };


        private static Cuenta _cuentaActual = null!;

        static void Main(string[] args)
        {
            Console.Title = "Cajero Automático QWR";
            Console.WriteLine("=================================================");
            Console.WriteLine(" Buenos días, estás en el cajero del banco QWR. ");
            Console.WriteLine("=================================================");


            if (!AutenticarUsuario())
            {

                return;
            }


            MostrarMenu();

            Console.WriteLine("=================================================");
            Console.WriteLine("Gracias por usar el cajero. ¡Adiós!");
            Console.WriteLine("=================================================");

            Console.WriteLine("Pulse cualquier tecla para finalizar...");
            Console.ReadKey();
        }


        static bool AutenticarUsuario()
        {
            Console.Write("Dime tu nombre de usuario: ");

            string usuarioIngresado = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

            Console.Write("Dime tu contraseña (números): ");

            if (!int.TryParse(Console.ReadLine(), out int contrasenaIngresada))
            {
                Console.WriteLine("ERROR: Contraseña inválida. Debe ser numérica.");
                return false;
            }


            _cuentaActual = Cuentas.FirstOrDefault(c =>
                c.Usuario.Equals(usuarioIngresado, StringComparison.OrdinalIgnoreCase) &&
                c.Contrasena == contrasenaIngresada);

            if (_cuentaActual == null)
            {
                Console.WriteLine("ERROR: Usuario o contraseña incorrectos. Fin de sesión.");
                return false;
            }

            Console.WriteLine($"\n¡Bienvenido/a, {_cuentaActual.Usuario}!");
            return true;
        }


        static void MostrarMenu()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n-------------------------------------------------");
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Retirar dinero");
                Console.WriteLine("3. Depositar dinero");
                Console.WriteLine("4. Salir");
                Console.WriteLine("-------------------------------------------------");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine()?.Trim() ?? string.Empty;

                switch (opcion)
                {
                    case "1":
                        ConsultarSaldo();
                        break;

                    case "2":
                        RealizarRetiro();
                        break;

                    case "3":
                        RealizarDeposito();
                        break;

                    case "4":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción no válida, intente nuevamente.");
                        break;
                }


                if (!salir)
                {
                    Console.WriteLine("\n[Presione cualquier tecla para volver al menú principal...]");
                    Console.ReadKey();
                }
            }
        }


        static void ConsultarSaldo()
        {

            Console.WriteLine($"\nTu saldo actual es: {_cuentaActual.Saldo:C}");
        }


        static void RealizarRetiro()
        {
            Console.Write("\nIngrese la cantidad a retirar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal retirar) && retirar > 0)
            {
                if (retirar <= _cuentaActual.Saldo)
                {

                    int indice = Cuentas.FindIndex(c => c.Usuario == _cuentaActual.Usuario);
                    if (indice != -1)
                    {
                        var nuevaCuenta = _cuentaActual with { Saldo = _cuentaActual.Saldo - retirar };
                        Cuentas[indice] = nuevaCuenta;
                        _cuentaActual = nuevaCuenta; // Actualiza la referencia

                        Console.WriteLine($"\nRetiro exitoso de {retirar:C}. Saldo actual: {_cuentaActual.Saldo:C}");
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: Fondos insuficientes.");
                }
            }
            else
            {
                Console.WriteLine("ERROR: Cantidad inválida. Ingrese un valor positivo.");
            }
        }


        static void RealizarDeposito()
        {
            Console.Write("\nIngrese la cantidad a depositar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal depositar) && depositar > 0)
            {

                int indice = Cuentas.FindIndex(c => c.Usuario == _cuentaActual.Usuario);
                if (indice != -1)
                {

                    var nuevaCuenta = _cuentaActual with { Saldo = _cuentaActual.Saldo + depositar };
                    Cuentas[indice] = nuevaCuenta;
                    _cuentaActual = nuevaCuenta;

                    Console.WriteLine($"\nDepósito exitoso de {depositar:C}. Saldo actual: {_cuentaActual.Saldo:C}");
                }
            }
            else
            {
                Console.WriteLine("ERROR: Cantidad inválida. Ingrese un valor positivo.");
            }
        }
    }
}
