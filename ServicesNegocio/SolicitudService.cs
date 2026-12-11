using DataEF;
using ModelsEntidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServicesNegocio
{
    public class SolicitudService
    {
        // Ya no necesitamos el _context global porque cada método abrirá su propio contexto fresco
        // (Podés borrar el campo privado y el constructor si ningún otro lado lo usa de forma externa)

        public void CrearSolicitud(Solicitud nuevaSolicitud)
        {
            if (nuevaSolicitud == null)
            {
                throw new ArgumentNullException(nameof(nuevaSolicitud));
            }

            if (string.IsNullOrEmpty(nuevaSolicitud.TipoSolicitud))
            {
                throw new Exception("El tipo de solicitud es requerido.");
            }

            nuevaSolicitud.FechaSolicitud = DateTime.Now;

            if (string.IsNullOrWhiteSpace(nuevaSolicitud.Estado))
            {
                nuevaSolicitud.Estado = "Pendiente";
            }

            int idUsuarioAccion = nuevaSolicitud.IdUsuario > 0
                ? nuevaSolicitud.IdUsuario
                : (SesionActual.UsuarioLogueado?.IdUsuario ?? 0);

            using (var context = new CredenSoftContext())
            {
                context.Solicitudes.Add(nuevaSolicitud);
                context.SaveChanges(); // Genera nuevaSolicitud.IdSolicitud en la BD

                if (idUsuarioAccion > 0)
                {
                    context.HistorialEstados.Add(new HistorialEstado
                    {
                        IdSolicitud = nuevaSolicitud.IdSolicitud,
                        IdUsuario = idUsuarioAccion,
                        Estado = nuevaSolicitud.Estado,
                        FechaCambio = DateTime.Now
                    });
                    context.SaveChanges();
                }
            }
        }

        /*  public List<Solicitud> ObtenerTodas()
          {
              using (var context = new CredenSoftContext())
              {
                  return context.Solicitudes
                      .Include(s => s.Usuario)
                      .Include(s => s.ArchivosAdjuntos)
                      .ToList();
              }
          }
          */
        public List<Solicitud> ObtenerTodas()
        {
            using (var context = new CredenSoftContext())
            {
                try
                {
                    return context.Solicitudes
                        .Include(s => s.Usuario)
                        .Include(s => s.ArchivosAdjuntos)
                        .ToList();
                }
                catch (Exception ex)
                {
                    string mensajeReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    throw new Exception("Error al cargar solicitudes: " + mensajeReal, ex);
                }
            }
        }

        /// <summary>
        /// Obtiene una solicitud específica por su ID incluyendo los datos de su Usuario.
        /// </summary>
        public Solicitud ObtenerPorId(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.DetalleAnexoC)
                    .Include(s => s.DetalleAnexoE)
                    .Include(s => s.ArchivosAdjuntos)
                    .FirstOrDefault(s => s.IdSolicitud == idSolicitud);
            }
        }

        /// <summary>
        /// Modifica la descripción o el estado de una solicitud en el sistema.
        /// </summary>
        public void ActualizarEstadoSolicitud(int idSolicitud, string nuevoEstado)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud especificada no existe.");
                }

                solicitud.Descripcion = $"Solicitud {nuevoEstado} el {DateTime.Now:dd/MM/yyyy}";
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Elimina físicamente una solicitud del listado.
        /// </summary>
        public void EliminarSolicitud(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud que intenta eliminar no existe.");
                }

                context.Solicitudes.Remove(solicitud);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Consulta general: Trae todas las solicitudes con los datos del usuario que la pidió.
        /// </summary>
        public List<Solicitud> ObtenerTodasLasSolicitudes()
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .ToList();
            }
        }

        public void Inactivar(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("Solicitud no encontrada.");
                }

                solicitud.Estado = "Inactivo";

                int idUsuarioAccion = SesionActual.UsuarioLogueado?.IdUsuario ?? solicitud.IdUsuario;
                context.HistorialEstados.Add(new HistorialEstado
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = idUsuarioAccion,
                    Estado = "Inactivo",
                    FechaCambio = DateTime.Now
                });

                context.SaveChanges();
            }
        }
        /// <summary>
        /// HU16 / Transición del Admin Local: Cambia el estado de 'Pendiente' a 'Pendiente de revisión'
        /// para que el Administrador Central pueda visualizarlo en su bandeja.
        /// </summary>
       /* public void EnviarARevision(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud no existe.");
                }

                solicitud.Estado = "Pendiente de revisión";

                int idUsuarioAccion = SesionActual.UsuarioLogueado?.IdUsuario ?? solicitud.IdUsuario;
                context.HistorialEstados.Add(new HistorialEstado
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = idUsuarioAccion,
                    Estado = "Pendiente de revisión",
                    FechaCambio = DateTime.Now
                });

                context.SaveChanges();
            }
        } */

        public void EnviarARevision(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud no existe.");
                }

                solicitud.Estado = "Pendiente de revisión";

                int idUsuarioAccion = SesionActual.UsuarioLogueado?.IdUsuario > 0
                    ? SesionActual.UsuarioLogueado.IdUsuario
                    : solicitud.IdUsuario;

                context.HistorialEstados.Add(new HistorialEstado
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = idUsuarioAccion,
                    Estado = "Pendiente de revisión",
                    FechaCambio = DateTime.Now
                });

                try
                {
                    context.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    string detalle = ex.InnerException?.InnerException?.Message
                                     ?? ex.InnerException?.Message
                                     ?? ex.Message;
                    throw new Exception($"Error de BD al guardar historial: {detalle}");
                }
            }
        }

        /// <summary>
        /// Consulta específica: Trae únicamente las solicitudes creadas por un agente en particular.
        /// </summary>
        public List<Solicitud> ObtenerSolicitudesPorUsuario(int idUsuario)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                     .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.IdUsuario == idUsuario)
                    .ToList();
            }
        }
        /// <summary>
        /// Filtra las solicitudes según el DNI del usuario titular.
        /// </summary>
        public List<Solicitud> ObtenerPorDni(string dni)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Where(s => s.Usuario.Dni.Contains(dni))
                    .ToList();
            }
        }

        /// <summary>
        /// Filtra las solicitudes por su estado.
        /// </summary>
        public List<Solicitud> ObtenerPorEstado(string estado)
        {
            using (var context = new CredenSoftContext())
            {
                if (string.IsNullOrEmpty(estado) || estado.Equals("Todos", StringComparison.OrdinalIgnoreCase))
                {
                    return ObtenerTodas();
                }

                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.Estado != null && s.Estado.ToLower() == estado.ToLower())
                    .ToList();
            }
        }
        /// <summary>
        /// Actualiza todos los datos de una solicitud existente.
        /// </summary>
       // 2. UBICÁ TU MÉTODO ACTUALIZAR Y REEMPLAZALO POR ESTE COMPLETO
        public void Actualizar(Solicitud solicitudModificada)
        {
            if (solicitudModificada == null)
            {
                throw new ArgumentNullException(nameof(solicitudModificada),"La solicitud no puede ser nula.");
            }

            using (var context = new CredenSoftContext())
            {
                // Buscamos la entidad existente incluyendo sus archivos adjuntos
                var solicitudExistente = context.Solicitudes
                    .Include(s => s.ArchivosAdjuntos)
                    .FirstOrDefault(s => s.IdSolicitud == solicitudModificada.IdSolicitud);


                // 2. Validación de campos obligatorios principales
                if (solicitudModificada.IdSolicitud <= 0)
                {
                    throw new ArgumentException("El ID de la solicitud no es válido.", nameof(solicitudModificada.IdSolicitud));
                }

                if (string.IsNullOrWhiteSpace(solicitudModificada.Descripcion))
                {
                    throw new ArgumentException("La descripción de la solicitud no puede estar vacía.", nameof(solicitudModificada.Descripcion));
                }

                if (string.IsNullOrWhiteSpace(solicitudModificada.Estado))
                {
                    throw new ArgumentException("El estado de la solicitud es obligatorio.", nameof(solicitudModificada.Estado));
                }

                if (solicitudExistente == null)
                {
                    throw new Exception("No se encontró la solicitud a actualizar.");
                }

                // Actualizamos las propiedades básicas
                solicitudExistente.IdUsuario = solicitudModificada.IdUsuario;
                solicitudExistente.TipoSolicitud = solicitudModificada.TipoSolicitud;
                solicitudExistente.Descripcion = solicitudModificada.Descripcion;
                solicitudExistente.Estado = solicitudModificada.Estado;

                // Gestionamos los archivos adjuntos
                if (solicitudModificada.ArchivosAdjuntos != null && solicitudModificada.ArchivosAdjuntos.Any())
                {
                    var archivoModificado = solicitudModificada.ArchivosAdjuntos.First();
                    var archivoExistente = solicitudExistente.ArchivosAdjuntos.FirstOrDefault();

                    if (archivoExistente != null)
                    {
                        // Actualiza el archivo que ya estaba
                        archivoExistente.RutaArchivo = archivoModificado.RutaArchivo;
                        archivoExistente.NombreArchivo = archivoModificado.NombreArchivo;
                        archivoExistente.TipoDocumento = archivoModificado.TipoDocumento;
                    }
                    else
                    {
                        // Agrega uno nuevo si antes no tenía
                        solicitudExistente.ArchivosAdjuntos.Add(new DocumentoAdjunto
                        {
                            IdSolicitud = solicitudExistente.IdSolicitud,
                            RutaArchivo = archivoModificado.RutaArchivo,
                            NombreArchivo = archivoModificado.NombreArchivo,
                            TipoDocumento = archivoModificado.TipoDocumento
                        });
                    }
                }

                context.SaveChanges();
            }
        }

        /// <summary>
        /// HU17: Aprueba una solicitud en estado 'Pendiente de revisión'.
        /// </summary>
        public void AprobarSolicitud(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud no existe.");
                }
                if (!solicitud.Estado.Equals("Pendiente de revisión", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Solo se pueden aprobar solicitudes que se encuentren en estado 'Pendiente de revisión'.");
                }

                solicitud.Estado = "Aprobado";
                solicitud.MotivoRechazo = null;

                int idUsuarioAccion = SesionActual.UsuarioLogueado?.IdUsuario ?? solicitud.IdUsuario;
                context.HistorialEstados.Add(new HistorialEstado
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = idUsuarioAccion,
                    Estado = "Aprobado",
                    FechaCambio = DateTime.Now
                });

                context.SaveChanges();
            }
        }

        /// <summary>
        /// HU17: Rechaza una solicitud en estado 'Pendiente de revisión' exigiendo un motivo obligatorio.
        /// </summary>
        public void RechazarSolicitud(int idSolicitud, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new Exception("Debe especificar un motivo para rechazar la solicitud.");
            }

            using (var context = new CredenSoftContext())
            {
                var solicitud = context.Solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
                if (solicitud == null)
                {
                    throw new Exception("La solicitud no existe.");
                }
                if (!solicitud.Estado.Equals("Pendiente de revisión", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Solo se pueden rechazar solicitudes que se encuentren en estado 'Pendiente de revisión'.");
                }

                solicitud.Estado = "Rechazado";
                solicitud.MotivoRechazo = motivo.Trim();

                int idUsuarioAccion = SesionActual.UsuarioLogueado?.IdUsuario ?? solicitud.IdUsuario;
                context.HistorialEstados.Add(new HistorialEstado
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdUsuario = idUsuarioAccion,
                    Estado = "Rechazado",
                    FechaCambio = DateTime.Now
                });

                context.SaveChanges();
            }
        }

        /// <summary>
        /// Filtra las solicitudes generales por un rango de fechas (Para Administradores).
        /// </summary>
        public List<Solicitud> ObtenerPorFecha(DateTime desde, DateTime hasta)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.FechaSolicitud >= desde && s.FechaSolicitud <= hasta)
                    .ToList();
            }
        }

        /// <summary>
        /// Filtra las solicitudes de un usuario específico por un rango de fechas (Para Agentes).
        /// </summary>
        public List<Solicitud> ObtenerPorUsuarioYFecha(int idUsuario, DateTime desde, DateTime hasta)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.IdUsuario == idUsuario && s.FechaSolicitud >= desde && s.FechaSolicitud <= hasta)
                    .ToList();
            }
        }



        /// <summary>
        /// HU18: Calcula las estadísticas gerenciales (Totales, Aprobadas, Rechazadas, Pendientes) para el rango de fechas.
        /// </summary>
        public (int total, int aprobadas, int rechazadas, int pendientes) ObtenerEstadisticasGerenciales(DateTime fechaDesde, DateTime fechaHasta)
        {
            // Obtener todas las solicitudes del rango que no estén inactivas
            var solicitudes = ObtenerPorFecha(fechaDesde, fechaHasta)
                .Where(s => s.Estado != null && !s.Estado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                .ToList();

            int aprobadas = solicitudes.Count(s => s.Estado.Equals("Aprobado", StringComparison.OrdinalIgnoreCase));
            int rechazadas = solicitudes.Count(s => s.Estado.Equals("Rechazado", StringComparison.OrdinalIgnoreCase));

            // Contar estrictamente "Pendiente de revisión" (excluyendo cualquier "Pendiente" a secas)
            int pendientes = solicitudes.Count(s => s.Estado.Equals("Pendiente de revisión", StringComparison.OrdinalIgnoreCase));

            // El total debe ser la suma exacta de los estados válidos que audita el Admin Central
            int total = aprobadas + rechazadas + pendientes;

            return (total, aprobadas, rechazadas, pendientes);
        }

        /// <summary>
        /// Obtiene las últimas 5 solicitudes resueltas (Aprobado o Rechazado) de un usuario.
        /// </summary>
        public List<Solicitud> ObtenerUltimasCincoResueltasPorUsuario(int idUsuario)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.IdUsuario == idUsuario &&
                                s.Estado != null &&
                                (s.Estado.ToLower() == "aprobado" || s.Estado.ToLower() == "rechazado"))
                    .OrderByDescending(s => s.FechaSolicitud)
                    .ThenByDescending(s => s.IdSolicitud)
                    .Take(5)
                    .ToList();
            }
        }

        /// <summary>
        /// Obtiene las últimas solicitudes en estado 'Pendiente' ordenadas de la más reciente a la más antigua.
        /// </summary>
        public List<Solicitud> ObtenerUltimasPendientes(int cantidad = 5)
        {
            using (var context = new CredenSoftContext())
            {
                return context.Solicitudes
                    .Include(s => s.Usuario)
                    .Include(s => s.ArchivosAdjuntos)
                    .Where(s => s.Estado != null && s.Estado.ToLower() == "pendiente")
                    .OrderByDescending(s => s.FechaSolicitud)
                    .ThenByDescending(s => s.IdSolicitud)
                    .Take(cantidad)
                    .ToList();
            }
        }

        /// <summary>
        /// Obtiene el último registro de historial_estados de una solicitud con Usuario y Rol.
        /// </summary>
        public HistorialEstado? ObtenerUltimoHistorial(int idSolicitud)
        {
            using (var context = new CredenSoftContext())
            {
                return context.HistorialEstados
                    .Include(h => h.Usuario)
                        .ThenInclude(u => u.Rol)
                    .Where(h => h.IdSolicitud == idSolicitud)
                    .OrderByDescending(h => h.FechaCambio)
                    .ThenByDescending(h => h.IdHistorial)
                    .FirstOrDefault();
            }
        }

    }
}