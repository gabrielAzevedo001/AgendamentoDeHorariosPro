using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace AgendamentoDeHorariosPro.Models
{
    public class Agenda
    {
        [Key]
        public int Id { get; set; }

        // Apenas as chaves estrangeiras
        public int ProfissionalId { get; set; }
        public int ClienteId { get; set; }

        public DateTime DataAgendamento { get; set; }
        public bool Agendado { get; set; } = true;

        public static Agenda CriarAgendamento(Profissional profissional, Cliente cliente, DateTime dataHora, bool agendado)
        {
            if (profissional is null)
                throw new ArgumentNullException(nameof(profissional));
            if (cliente is null)
                throw new ArgumentNullException(nameof(cliente));

            if (cliente.Ativo == false)
                throw new InvalidOperationException("Cliente inativo não pode ser agendado.");

            if (profissional.Ativo == false)
                throw new InvalidOperationException("Profissional inativo não pode ser agendado.");

            var utcDataHora = dataHora.Kind == DateTimeKind.Utc ? dataHora : dataHora.ToUniversalTime();

            if (utcDataHora <= DateTime.UtcNow)
                throw new ArgumentException("A data e hora do agendamento devem ser no futuro.", nameof(dataHora));

            return new Agenda
            {
                ProfissionalId = profissional.Id,
                ClienteId = cliente.Id,
                DataAgendamento = utcDataHora,
                Agendado = true
            };
        }

        public void Reagendar(DateTime novaDataHora)
        {
            if (Agendado == false)
                throw new InvalidOperationException("Não é possível reagendar um agendamento cancelado.");

            var utcDataHora = novaDataHora.Kind == DateTimeKind.Utc ? novaDataHora : novaDataHora.ToUniversalTime();

            if (utcDataHora <= DateTime.UtcNow)
                throw new ArgumentException("A nova data e hora do agendamento devem ser no futuro.", nameof(novaDataHora));

            DataAgendamento = utcDataHora;
        }

        public void Excluir()
        {
            if (Agendado == false)
                return;

            Agendado = false;
        }
    }
}
