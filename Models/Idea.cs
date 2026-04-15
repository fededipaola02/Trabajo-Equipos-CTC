using System;
using System.ComponentModel.DataAnnotations;

namespace CreativeIdeasApp.Models
{
    public class Idea
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El texto de la idea es obligatorio.")]
        [StringLength(2000)]
        public string Texto { get; set; } = string.Empty;

        public DateTime FechaPostulacion { get; set; } = DateTime.Now;

        public bool EsCreativa { get; set; }
        public bool EstaBienPlanteada { get; set; }
        public bool Aprobada { get; set; }

        public int TeamId { get; set; }
        public Team? Team { get; set; }
    }
}
