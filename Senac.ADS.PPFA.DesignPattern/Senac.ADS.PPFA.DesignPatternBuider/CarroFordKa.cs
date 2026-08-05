using System;
using System.Collections.Generic;
using System.Text;

namespace Senac.ADS.PPFA.DesignPatternBuider
{
    public class CarroFordKa : CarroBuilder
    {
        public override void InformarDados()
        {
            carro.Fabricante = "Fordn";
            carro.Modelo = "Ka";
            carro.AnoFabricacao = 2025;
            carro.AnoModelo = 2026;
        }
    }
}
