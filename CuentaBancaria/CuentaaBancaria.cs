using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CuentaBancaria
{
    /// <summary>
    /// esta clase representa una cuenta
    /// bancaria con funcionalidades básicas como depositar, retirar y consultar saldo.
    /// se utiliza para simular operaciones bancarias en un programa de consola.
    /// </summary>
    internal class CuentaaBancaria
    {
        public int NumeroCuenta { get; set; }
        public string Titular { get; set; }
        public decimal Saldo { get; private set; }

        public CuentaaBancaria(int numeroCuenta, string titular, decimal saldoInicial)
        {
            NumeroCuenta = numeroCuenta;
            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            Saldo += monto;
            Console.WriteLine($" Depósito realizado: {monto:C}. Nuevo saldo: {Saldo:C}");
        }

        public void Retirar(decimal monto)
        {
            if (monto > Saldo)
                Console.WriteLine("No hay suficiente saldo.");
            else
            {
                Saldo -= monto;
                Console.WriteLine($"Retiro realizado: {monto:C}. Nuevo saldo: {Saldo:C}");
            }
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo actual: {Saldo:C}");
        }
    }
}


