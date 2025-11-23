using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _02_CRUD.Modelos
{
    [Table("Usuarios")]
    public class Usuario_Model
    {
        [Key]
        public int Id_Usuario { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre_Usuario { get; set; }

        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(100)]
        public string Apellido_Usuario { get; set; }

        [Required(ErrorMessage = "La cedula es requerida")]
        [StringLength(20)]
        public string Cedula_Usuario { get; set; }

        public DateTime Fecha_Ingreso { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;

        [Required(ErrorMessage = "La contrasenia es requerida")]
        [StringLength(100)]
        public string contasenia { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [StringLength(100)]
        public string Correo_Usuario { get; set; }

        // Clave foranea hacia Roles
        public int? Id_Rol { get; set; }

        // Navegacion: Un usuario pertenece a un rol
        [ForeignKey("Id_Rol")]
        public virtual Rol_Model Rol { get; set; }

        // Propiedad calculada (no se mapea a la BD)
        [NotMapped]
        public string nombre_completo => $"{Nombre_Usuario} {Apellido_Usuario}";
    }
}
