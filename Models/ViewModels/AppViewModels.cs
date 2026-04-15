using System.ComponentModel.DataAnnotations;

namespace CreativeIdeasApp.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre del equipo es obligatorio.")]
        [StringLength(50)]
        [Display(Name = "Nombre del Equipo")]
        public string NombreEquipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmación de contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cantidad de integrantes es obligatoria.")]
        [Range(1, 2, ErrorMessage = "El número de integrantes no está permitido (máximo 2).")]
        [Display(Name = "Cantidad de Integrantes")]
        public int CantidadIntegrantes { get; set; } = 1;

        [Required(ErrorMessage = "Debe ingresar los nombres de los integrantes.")]
        [Display(Name = "Nombres de los Integrantes (separados por coma)")]
        public string NombresIntegrantes { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [Display(Name = "Usuario / Nombre del Equipo")]
        public string NombreEquipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }

    public class PostIdeaViewModel
    {
        [Required(ErrorMessage = "El texto de la idea es obligatorio.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "La idea debe tener entre 10 y 2000 caracteres.")]
        [Display(Name = "Texto de la Idea")]
        public string Texto { get; set; } = string.Empty;
    }

    public class ValidateIdeaViewModel
    {
        public int IdeaId { get; set; }
        public bool EsCreativa { get; set; }
        public bool EstaBienPlanteada { get; set; }
        public bool Aprobada { get; set; }
    }
}
