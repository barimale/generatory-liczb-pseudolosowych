using Microsoft.Quantum.Simulation.Core;
using Microsoft.Quantum.Simulation.Simulators;
using QuantumQsharp;

namespace Quantum.Number.Generator.UTs
{
    public class Execute
    {
        [Fact]
        public void Do_The_Test()
        {
            //given
            using var simulator = new QuantumSimulator(randomNumberGeneratorSeed: 42);

            //when
            var result = CoinFlip.Run(simulator).Result;

            //then
            Assert.Equal(Result.Zero, result);
        }
    }
}