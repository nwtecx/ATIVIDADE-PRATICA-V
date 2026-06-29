using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Moto : Veiculo
    {
        public override decimal ValorPorHora => 5m;
        public override decimal TaxaAdicional => 0m;

        public Moto()
        {
            Tipo = TipoVeiculo.Moto;
        }
    }
}
