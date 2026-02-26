using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula04
{
    public class exercicio3
    {
        public static void Executar()
        {
        Console.Write("Distância total da viagem (km): ");
        decimal distanciaKm = decimal.Parse(Console.ReadLine()!);

        Console.Write("Consumo do veículo (km/L): ");
        decimal consumoKmPorLitro = decimal.Parse(Console.ReadLine()!);

        Console.Write("Preço do combustível (R$/L): ");
        decimal precoLitro = decimal.Parse(Console.ReadLine()!);

        // Cálculos corretos

        decimal litrosNecessarios = distanciaKm / consumoKmPorLitro;
        decimal custoTotal = litrosNecessarios * precoLitro;
        decimal custoPorKm = custoTotal / distanciaKm;
    

      //  Console.WriteLine(" Resumo da Viagem");
        Console.WriteLine($"Litros necessários: {litrosNecessarios} L");
        Console.WriteLine($"Custo total: R$ {custoTotal}");
        Console.WriteLine($"Custo por km: R$ {custoPorKm}");
       }
    }
}