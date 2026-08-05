using System;
using System.Collections.Generic;
using System.Text;

namespace Senac.ADS.PPFA.DesignPatternBuider
{
    public class CarroVolkswagenGol : CarroBuilder
    {
        public override void InformarDados()
        {
            carro.Fabricante = "Volkswagen";
            carro.Modelo = "Gol";
            carro.AnoFabricacao = 2022;
            carro.AnoModelo = 2022;
        }
    }
}
