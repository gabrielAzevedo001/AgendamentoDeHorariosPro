using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace AgendamentoDeHorariosPro.Models
{
    public class Agenda
    {
        [Key]
        public int Id { get; set; }

        // Chaves estrangeiras explícitas
        public int ProfissionalId { get; set; }
        public int ClienteId { get; set; }

        // Navegações
        [Required]
        public Profissional Profissional { get; set; }
        [Required]
        public Cliente Cliente { get; set; }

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

            // Normaliza para UTC para evitar problemas de comparação/armazenamento
            var utcDataHora = dataHora.ToUniversalTime();
            if (utcDataHora <= DateTime.UtcNow)
                throw new ArgumentException("A data e hora do agendamento devem ser no futuro.", nameof(dataHora));

            return new Agenda
            {
                Profissional = profissional,
                Cliente = cliente,
                DataAgendamento = utcDataHora
            };


        }

        public void Reagendar(DateTime novaDataHora)
        {
            if (Agendado == false)
                throw new InvalidOperationException("Não é possível reagendar um agendamento cancelado.");

            if (Cliente is null || Profissional is null)
                throw new InvalidOperationException("Agendamento inválido: cliente ou profissional inativo(s).");

            if (Cliente.Ativo == false)
                throw new InvalidOperationException("Cliente inativo não pode ser agendado.");

            if (Profissional.Ativo == false)
                throw new InvalidOperationException("Profissional inativo não pode ser agendado.");

            var utcDataHora = novaDataHora.Kind == DateTimeKind.Utc ? novaDataHora : novaDataHora.ToUniversalTime();

            if (utcDataHora <= DateTime.UtcNow)
                throw new ArgumentException("A nova data e hora do agendamento devem ser no futuro.", nameof(novaDataHora));

            DataAgendamento = utcDataHora;
        }

        /// Marca este agendamento como cancelado.
        public void Excluir()
        {
            if (Agendado == false)
                return;

            Agendado = false;
        }
    }
}
