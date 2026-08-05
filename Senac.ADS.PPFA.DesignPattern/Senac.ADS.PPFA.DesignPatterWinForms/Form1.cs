using Senac.ADS.PPFA.DesignPatternBuider;
using Senac.ADS.PPFA.DesignPatternBuilder;
using System.Drawing.Text;

namespace Senac.ADS.PPFA.DesignPatterWinForms
{
    public partial class nome : Form
    {
        public nome()
        {
            InitializeComponent();
        }

        private void btnBuider_Click(object sender, EventArgs e)
        {
            CarroBuilder carroBuilder = new CarroVolkswagenGol();
            carroBuilder.CriarCarro();
            carroBuilder.InformarDados();
            Carro carro = carroBuilder.GetCarro();

            ImprimirCarro(carro);


            carroBuilder = new CarroFordKa();
            carroBuilder.CriarCarro();
            carroBuilder.InformarDados();

            Carro carro2 = carroBuilder.GetCarro();

            ImprimirCarro(carro2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var fluentBuilder = new CarroFluentBuiLder();
            var carro = fluentBuilder.SetAnoFabricacao(2025)
                                     .SetModelo("Tracker")
                                     .SetAnoanoModelo(2026)
                                     .SetFabricante("Chevrolet")
                                     .Build();

            ImprimirCarro(carro);

        }

        private void ImprimirCarro(Carro carro)
        {

            MessageBox.Show($"Carro - modelo: {carro.Modelo}, " +
                $"fabricante: {carro.Fabricante}, " +
                $"ano fabricacao: {carro.AnoFabricacao}, " +
                $"ano Modelo: {carro.AnoModelo}");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var builder = new CarroFluentBuiLder();

            var carro = builder.SetModelo(txtModelo.Text)
                               .SetFabricante(cboFabricante.Text)
                               .SetAnoFabricacao(Convert.ToInt32(txtAnoFabricacao.Text.Substring(1)))
                               .SetAnoanoModelo(Convert.ToInt32(txtAnoModelo.Text.Substring(1)))
                               .Build();

            ImprimirCarro(carro);
        }
    }
}
