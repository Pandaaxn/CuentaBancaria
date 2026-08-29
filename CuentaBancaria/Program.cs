using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CuentaBancaria
{
    internal class Program
    {
        /// <summary>
        /// DEGH-28-08-26
        /// Esta clase representa el programa principal de la aplicación de cuenta bancaria.
        /// se encarga de interactuar con el usuario y manejar las operaciones de la cuenta bancaria.
        /// tambien de las excepciones que puedan surgir durante la ejecución del programa.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            CuentaaBancaria cuenta = new CuentaaBancaria(12345, "Diane", 1000m);
            List<string> movimientos = new List<string>();
            int retirosRealizados = 0;

            int opc = 0;
            do
            {
                Console.WriteLine("\n---------- MENÚ --------------");
                Console.WriteLine("1. Depositar dinero");
                Console.WriteLine("2. Retirar dinero");
                Console.WriteLine("3. Consultar saldo");
                Console.WriteLine("4. Promedio de retiros");
                Console.WriteLine("5. Ver historial de movimientos");
                Console.WriteLine("6. Acceder posición inválida");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opción: ");

                try
                {
                    opc = int.Parse(Console.ReadLine());

                    switch (opc)
                    {
                        case 1:
                            Console.Write("Monto a depositar: ");
                            decimal montoDep = decimal.Parse(Console.ReadLine());
                            cuenta.Depositar(montoDep);
                            movimientos.Add($"Depósito: {montoDep:C}");
                            break;

                        case 2:
                            Console.Write("Monto a retirar: ");
                            decimal montoRet = decimal.Parse(Console.ReadLine());
                            cuenta.Retirar(montoRet);
                            movimientos.Add($"Retiro: {montoRet:C}");
                            retirosRealizados++;
                            break;

                        case 3:
                            cuenta.ConsultarSaldo();
                            break;

                        case 4:
                            try
                            {
                                decimal promedio = cuenta.Saldo / retirosRealizados;
                                Console.WriteLine($"Promedio de retiros: {promedio:C}");
                            }
                            catch (DivideByZeroException)
                            {
                                Console.WriteLine("No hay retiros registrados. No se puede dividir entre cero.");
                            }
                            break;

                        case 5:
                            Console.WriteLine(" Historial de movimientos:");
                            foreach (var mov in movimientos) Console.WriteLine(mov);
                            break;

                        case 6:
                            try
                            {
                                string[] ultimosMov = new string[5];
                                Console.WriteLine(ultimosMov[10]); 
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Console.WriteLine("Intento de acceder a una posición inválida del arreglo.");
                            }
                            break;

                        case 7:
                            Console.WriteLine(" Saliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine(" Opción no válida.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Se esperaba un número.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine(" Error: Número demasiado grande.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine(" Operación finalizada.");
                }

            } while (opc != 7);
        }
    }
}
