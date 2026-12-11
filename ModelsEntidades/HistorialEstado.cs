using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModelsEntidades
{
    [Table("historial_estados")]
    public class HistorialEstado
    {
        [Key]
        [Column("id_historial")]
        public int IdHistorial { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Required]
        [Column("estado")]
        [StringLength(50)]
        public string Estado { get; set; }

        [Column("fecha_cambio")]
        public DateTime FechaCambio { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; }

        [ForeignKey("IdSolicitud")]
        public virtual Solicitud Solicitud { get; set; }
    }
}