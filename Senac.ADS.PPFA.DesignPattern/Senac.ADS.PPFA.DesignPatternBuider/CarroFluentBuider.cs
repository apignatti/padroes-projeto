using Senac.ADS.PPFA.DesignPatternBuider;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senac.ADS.PPFA.DesignPatternBuilder;


public class CarroFluentBuiLder
{
    private string? _fabricante;
    private string? _modelo;
    private int? _anoModelo;
    private int? _anoFabricacao;


    public CarroFluentBuiLder SetFabricante(string fabricante)
    {
        _fabricante = fabricante;
        return this;
    }
    public CarroFluentBuiLder SetModelo(string modelo)
    {
        _modelo = modelo;
        return this;
    }
    public CarroFluentBuiLder SetAnoanoModelo(int anoModelo)
    {
        _anoModelo = anoModelo;
        return this;
    }
    public CarroFluentBuiLder SetAnoFabricacao(int anoFabricacao)
    {
        _anoFabricacao = anoFabricacao;
        return this;
    }

    public Carro Build(){
        var Carro = new Carro(_fabricante!, _modelo!, _anoModelo!.Value, _anoFabricacao!.Value);
        return Carro;
    }
}

