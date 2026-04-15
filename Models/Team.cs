using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CreativeIdeasApp.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del equipo es obligatorio.")]
        [StringLength(50)]
        public string NombreEquipo { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Range(1, 2, ErrorMessage = "El número de integrantes no está permitido (máximo 2).")]
        public int CantidadIntegrantes { get; set; }

        /// <summary>Nombres separados por coma, ej: "Juan, Pedro"</summary>
        [Required(ErrorMessage = "Debe ingresar los nombres de los integrantes.")]
        public string NombresIntegrantes { get; set; } = string.Empty;

        public ICollection<Idea> Ideas { get; set; } = new List<Idea>();
    }
}
