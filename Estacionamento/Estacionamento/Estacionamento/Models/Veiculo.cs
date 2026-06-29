using Estacionamento.Enums;
using System;

namespace Estacionamento.Models
{
    public abstract class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public TipoVeiculo Tipo { get; protected set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        public abstract decimal ValorPorHora { get; }
        public abstract decimal TaxaAdicional { get; }

        public virtual decimal CalcularValor(DateTime entrada, DateTime saida)
        {
            if (saida < entrada)
                throw new ArgumentException("A hora de saída não pode ser anterior à de entrada.");

            TimeSpan permanencia = saida - entrada;
            double totalMin = permanencia.TotalMinutes;

            if (totalMin <= 15)
                return 0m;

            int horasInteiras = (int)permanencia.TotalHours;
            double minutosResto = totalMin - (horasInteiras * 60);
            int horasCobraveis = horasInteiras + (minutosResto > 0 ? 1 : 0);

            if (horasCobraveis == 0) horasCobraveis = 1;

            return (horasCobraveis * ValorPorHora) + TaxaAdicional;
        }

        public override string ToString() =>
            $"[{Tipo}] {Placa} - {Modelo} ({Cor})";
    }
}
