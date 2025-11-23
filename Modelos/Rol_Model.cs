using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _02_CRUD.Modelos
{
    [Table("Roles")]
    public class Rol_Model
    {
        [Key]
        public int Id_Rol { get; set; }

        [Required(ErrorMessage = "El nombre del rol es requerido")]
        [StringLength(50)]
        public string Nombre_Rol { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime Fecha_Creacion { get; set; } = DateTime.Now;

        // Navegacion: Un rol tiene muchos usuarios
        public virtual ICollection<Usuario_Model> Usuarios { get; set; }
    }
}
