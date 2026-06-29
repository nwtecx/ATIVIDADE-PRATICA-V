using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Caminhao : Veiculo
    {
        public decimal TaxaCarga { get; set; } = 15m;

        public override decimal ValorPorHora => 18m;
        public override decimal TaxaAdicional => TaxaCarga;

        public Caminhao()
        {
            Tipo = TipoVeiculo.Caminhao;
        }
    }
}
