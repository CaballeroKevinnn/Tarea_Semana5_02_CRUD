using _02_CRUD.Config;
using _02_CRUD.Modelos;

namespace _02_CRUD.Controladores
{
    public class Rol_Controller
    {
        // Obtener todos los roles
        public List<Rol_Model> obtenerTodos()
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Roles.OrderBy(r => r.Nombre_Rol).ToList();
            }
        }

        // Obtener solo roles activos (para ComboBox)
        public List<Rol_Model> obtenerActivos()
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Roles
                    .Where(r => r.Estado == true)
                    .OrderBy(r => r.Nombre_Rol)
                    .ToList();
            }
        }

        // Obtener un rol por ID
        public Rol_Model obtenerPorId(int id)
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Roles.Find(id);
            }
        }

        // Insertar nuevo rol
        public string insertar(Rol_Model rol)
        {
            if (string.IsNullOrWhiteSpace(rol.Nombre_Rol))
                return "El nombre del rol es requerido";

            using (var context = new sqlServer_dbcontext())
            {
                // Verificar si ya existe
                bool existe = context.Roles
                    .Any(r => r.Nombre_Rol.ToLower() == rol.Nombre_Rol.ToLower());

                if (existe)
                    return "Ya existe un rol con ese nombre";

                rol.Fecha_Creacion = DateTime.Now;
                context.Roles.Add(rol);
                context.SaveChanges();
                return "ok";
            }
        }

        // Actualizar rol existente
        public string actualizar(Rol_Model rol)
        {
            if (string.IsNullOrWhiteSpace(rol.Nombre_Rol))
                return "El nombre del rol es requerido";

            using (var context = new sqlServer_dbcontext())
            {
                // Verificar duplicado excluyendo el actual
                bool existe = context.Roles
                    .Any(r => r.Nombre_Rol.ToLower() == rol.Nombre_Rol.ToLower()
                           && r.Id_Rol != rol.Id_Rol);

                if (existe)
                    return "Ya existe otro rol con ese nombre";

                var rolExistente = context.Roles.Find(rol.Id_Rol);
                if (rolExistente == null)
                    return "Rol no encontrado";

                rolExistente.Nombre_Rol = rol.Nombre_Rol;
                rolExistente.Descripcion = rol.Descripcion;
                rolExistente.Estado = rol.Estado;

                context.SaveChanges();
                return "ok";
            }
        }

        // Eliminar rol (eliminacion logica)
        public string eliminar(int id)
        {
            using (var context = new sqlServer_dbcontext())
            {
                var rol = context.Roles.Find(id);
                if (rol == null)
                    return "Rol no encontrado";

                // Verificar si tiene usuarios asignados
                bool tieneUsuarios = context.Usuarios.Any(u => u.Id_Rol == id);
                if (tieneUsuarios)
                    return "No se puede eliminar: hay usuarios asignados a este rol";

                rol.Estado = false;
                context.SaveChanges();
                return "ok";
            }
        }
    }
}
