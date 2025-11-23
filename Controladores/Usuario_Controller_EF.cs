using _02_CRUD.Config;
using _02_CRUD.Modelos;
using Microsoft.EntityFrameworkCore;

namespace _02_CRUD.Controladores
{
    public class Usuario_Controller_EF
    {
        // Obtener todos los usuarios con su rol
        public List<Usuario_Model> obtenerTodos()
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Usuarios
                    .Include(u => u.Rol)
                    .OrderBy(u => u.Apellido_Usuario)
                    .ToList();
            }
        }

        // Obtener usuarios activos
        public List<Usuario_Model> obtenerActivos()
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Usuarios
                    .Include(u => u.Rol)
                    .Where(u => u.Estado == true)
                    .OrderBy(u => u.Nombre_Usuario)
                    .ToList();
            }
        }

        // Obtener un usuario por ID
        public Usuario_Model obtenerPorId(int id)
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefault(u => u.Id_Usuario == id);
            }
        }

        // Insertar nuevo usuario
        public string insertar(Usuario_Model usuario)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(usuario.Nombre_Usuario))
                return "El nombre es requerido";
            if (string.IsNullOrWhiteSpace(usuario.Apellido_Usuario))
                return "El apellido es requerido";
            if (string.IsNullOrWhiteSpace(usuario.Cedula_Usuario))
                return "La cedula es requerida";
            if (string.IsNullOrWhiteSpace(usuario.Correo_Usuario))
                return "El correo es requerido";
            if (string.IsNullOrWhiteSpace(usuario.contasenia))
                return "La contrasenia es requerida";

            using (var context = new sqlServer_dbcontext())
            {
                // Verificar correo duplicado
                if (context.Usuarios.Any(u => u.Correo_Usuario == usuario.Correo_Usuario))
                    return "Ya existe un usuario con ese correo";

                // Verificar cedula duplicada
                if (context.Usuarios.Any(u => u.Cedula_Usuario == usuario.Cedula_Usuario))
                    return "Ya existe un usuario con esa cedula";

                usuario.Fecha_Ingreso = DateTime.Now;
                context.Usuarios.Add(usuario);
                context.SaveChanges();
                return "ok";
            }
        }

        // Actualizar usuario existente
        public string actualizar(Usuario_Model usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre_Usuario))
                return "El nombre es requerido";
            if (string.IsNullOrWhiteSpace(usuario.Apellido_Usuario))
                return "El apellido es requerido";
            if (string.IsNullOrWhiteSpace(usuario.Cedula_Usuario))
                return "La cedula es requerida";
            if (string.IsNullOrWhiteSpace(usuario.Correo_Usuario))
                return "El correo es requerido";

            using (var context = new sqlServer_dbcontext())
            {
                // Verificar duplicados excluyendo el actual
                if (context.Usuarios.Any(u => u.Correo_Usuario == usuario.Correo_Usuario
                                            && u.Id_Usuario != usuario.Id_Usuario))
                    return "Ya existe otro usuario con ese correo";

                if (context.Usuarios.Any(u => u.Cedula_Usuario == usuario.Cedula_Usuario
                                            && u.Id_Usuario != usuario.Id_Usuario))
                    return "Ya existe otro usuario con esa cedula";

                var usuarioExistente = context.Usuarios.Find(usuario.Id_Usuario);
                if (usuarioExistente == null)
                    return "Usuario no encontrado";

                usuarioExistente.Nombre_Usuario = usuario.Nombre_Usuario;
                usuarioExistente.Apellido_Usuario = usuario.Apellido_Usuario;
                usuarioExistente.Cedula_Usuario = usuario.Cedula_Usuario;
                usuarioExistente.Correo_Usuario = usuario.Correo_Usuario;
                usuarioExistente.Estado = usuario.Estado;
                usuarioExistente.Id_Rol = usuario.Id_Rol;

                // Solo actualizar contrasenia si se proporciona una nueva
                if (!string.IsNullOrWhiteSpace(usuario.contasenia))
                    usuarioExistente.contasenia = usuario.contasenia;

                context.SaveChanges();
                return "ok";
            }
        }

        // Eliminar usuario (eliminacion logica)
        public string eliminar(int id)
        {
            using (var context = new sqlServer_dbcontext())
            {
                var usuario = context.Usuarios.Find(id);
                if (usuario == null)
                    return "Usuario no encontrado";

                usuario.Estado = false;
                context.SaveChanges();
                return "ok";
            }
        }

        // Login
        public Usuario_Model login(string correo, string password)
        {
            using (var context = new sqlServer_dbcontext())
            {
                return context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefault(u => u.Correo_Usuario == correo
                                      && u.contasenia == password
                                      && u.Estado == true);
            }
        }
    }
}