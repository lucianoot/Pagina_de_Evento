using System;

namespace MauiAppHotel.Models
{
    public class Evento
    {
        // Campos básicos
        public string Nome { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; } = DateTime.Now;
        public DateTime DataFim { get; set; } = DateTime.Now.AddDays(1);

        public int Participantes { get; set; } = 0;
        public double CustoPorParticipante { get; set; } = 0;

        // Duração em dias
        public int Duracao
        {
            get
            {
                TimeSpan ts = DataFim - DataInicio;
                return ts.Days;
            }
        }

        // Cálculo do custo total
        public double CustoTotal
        {
            get
            {
                return Participantes * CustoPorParticipante;
            }
        }
    }
}
