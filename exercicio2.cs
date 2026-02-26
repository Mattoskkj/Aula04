using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula04
    {
      public static class Exercicio2
      {
        public static void Executar()
        {
    Console.Write("Informe a temperatura em Celsius (°C): ");
    decimal celsius = decimal.Parse(Console.ReadLine()!);

    // TODO: corrigir o cálculo abaixo (bug)
    //double fahrenheit = 0;
    decimal fahrenheit = celsius * 9/5 + 32;

    Console.WriteLine($"Temperatura em Fahrenheit (°F): {fahrenheit:F2}");
         }
      }

    }