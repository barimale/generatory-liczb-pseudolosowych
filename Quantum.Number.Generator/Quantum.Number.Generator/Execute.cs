using Microsoft.Quantum.Simulation.Simulators;
using QuantumQsharp;

namespace Quantum.Number.Generator
{
    public class Execute
    {
        public static void Main()
        {
            using (var simulator = new QuantumSimulator(randomNumberGeneratorSeed : 42))
            {
                // Call the Q# operation
                for (int i = 0; i < 100; i++)
                {
                    var result = CoinFlip.Run(simulator).Result;

                    Console.WriteLine($"The result of the quantum coin flip is: {result}");
                }
            }
        }
    }
}
