using System.ComponentModel.DataAnnotations;

namespace ClinicSyncServer.Features.Agenda.Requests
{
    
    public sealed class ListarAgendaQuery
    {
        [Required(ErrorMessage = "Debe indicar la fecha de inicio del rango.")]
        public DateTime? Desde { get; set; }

        [Required(ErrorMessage = "Debe indicar la fecha final del rango.")]
        public DateTime? Hasta { get; set; }

        
        public int? IdEmpleado { get; set; }
        public int? IdPaciente { get; set; }
    }

    
    public sealed class ProximasCitasQuery
    {
        
        [Required(ErrorMessage = "Debe indicar la fecha y hora actual.")]
        public DateTime? Desde { get; set; }

        [Range(1, 50, ErrorMessage = "La cantidad debe estar entre 1 y 50.")]
        public int Cantidad { get; set; } = 4;

        public int? IdEmpleado { get; set; }
    }

    
    public sealed class DisponibilidadQuery
    {
        [Required(ErrorMessage = "Debe seleccionar la fecha y hora de inicio.")]
        public DateTime? FechaInicio { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la fecha y hora final.")]
        public DateTime? FechaFinal { get; set; }

        
        public int? IdEventoExcluir { get; set; }
    }
}