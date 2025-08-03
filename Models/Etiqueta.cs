using System.ComponentModel.DataAnnotations;

namespace Gestor_de_Tareas.Models
{
    public class Etiqueta
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        public string Nombre { get; set; }
    }
}
