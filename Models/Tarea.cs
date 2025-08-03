using System.ComponentModel.DataAnnotations;

namespace Gestor_de_Tareas.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo Título es obligatorio.")]
        public string Titulo { get; set; }
        public string? Descripcion {  get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaLimite { get; set; } //Mejor usar datetime que dateonly no está mapeado
        public bool Completada { get; set; }

        // Clave foránea
        [Display(Name = "Etiqueta")] //Cuando haga la vista este atributo aparecerá como Etiqueta en vez de EtiquetaId
        public int? EtiquetaId { get; set; }

        // Propiedad de navegación
        public Etiqueta? Etiqueta { get; set; }
    }
}
