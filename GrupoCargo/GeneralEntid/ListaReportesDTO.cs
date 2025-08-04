using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class ListaReportesDTO : BaseDTO
    {
        public ListaReportesDTO()
        {
           
        }
        [DbField]
        [DataMember]
        public string Titulo { get; set; }
        [DbField]
        [DataMember]
        public string Reporte { get; set; }
        [DbField]
        [DataMember]
        public DateTime? Fecha { get; set; }
        [DbField]
        [DataMember]
        public int Tipo_Reporte { get; set; }
        [DbField]
        [DataMember]
        public string Usuario { get; set; }
        [DbField]
        [DataMember]
        public Boolean Activo { get; set; }
        [DbField]
        [DataMember]
        public string Opcion_Role { get; set; }

        [DbField]
        [DataMember]
        public int IdOpcionPadre { get; set; }
    }
}