using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Evento : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CreatedBy { get; set; }

        [DbField]
        [DataMember]
        public DateTime CreatedDate { get; set; }

        [DbField]
        [DataMember]
        public string UpdatedBy { get; set; }

        [DbField]
        [DataMember]
        public DateTime UpdatedDate { get; set; }

        [DbField]
        [DataMember]
        public string Asunto { get; set; }

        [DbField]
        [DataMember]
        public DateTime FechaInicio { get; set; }

        [DbField]
        [DataMember]
        public int HoraInicio { get; set; }

        [DbField]
        [DataMember]
        public int MinutoInicio { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FechaExpiracion { get; set; }

        [DbField]
        [DataMember]
        public int DuracionHora { get; set; }

        [DbField]
        [DataMember]
        public int DuracionMinutos { get; set; }

        [DbField]
        [DataMember]
        public Int32 IdContacto { get; set; }

        [DbField]
        [DataMember]
        public int? IdEventoPeriodico { get; set; }

        [DbField]
        [DataMember]
        public int IdEstadoEvento { get; set; }

        [DbField]
        [DataMember]
        public int EnviaNotificacion { get; set; }

        [DbField]
        [DataMember]
        public int IdTipoActividad { get; set; }

        [DbField]
        [DataMember]
        public int Ubicacion { get; set; }

        [DbField]
        [DataMember]
        public int EnviarRecordatorio { get; set; }

        [DbField]
        [DataMember]
        public int DiasAntes { get; set; }

        [DbField]
        [DataMember]
        public int HorasAntes { get; set; }

        [DbField]
        [DataMember]
        public int MinutosAntes { get; set; }

        [DbField]
        [DataMember]
        public int Descripcion { get; set; }

        [DbField]
        [DataMember]
        public int AsignadoA { get; set; }

        [DbField]
        [DataMember]
        public int? idOportunidad { get; set; }

        [DbField]
        [DataMember]
        public string Razon { get; set; }

        [DbField]
        [DataMember]
        public int IdCompania { get; set; }


    }
}