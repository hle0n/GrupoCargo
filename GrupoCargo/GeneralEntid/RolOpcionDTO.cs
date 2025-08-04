using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class RolOpcionDTO : BaseDTO
    {
        public RolOpcionDTO()
        {
           
        }

        [DbField]
        [DataMember]
        public int idRol { get; set; }
        [DbField]
        [DataMember]
        public int idEmpresa { get; set; }
        [DbField]
        [DataMember]
        public int idOpcion { get; set; }
        [DbField]
        [DataMember]
        public bool? crear { get; set; }
        [DbField]
        [DataMember]
        public bool? leer { get; set; }
        [DbField]
        [DataMember]
        public bool? actualizar { get; set; }
        [DbField]
        [DataMember]
        public bool? eliminar { get; set; }
        [DbField]
        [DataMember]
        public string NombreOpcion { get; set; }
        [DbField]
        [DataMember]
        public string URL { get; set; }
        [DbField]
        [DataMember]
        public int orden { get; set; }
        [DbField]
        [DataMember]
        public int idOpcionPadre { get; set; }        
        [DbField]
        [DataMember]
        public bool? Activa { get; set; }
        [DbField]
        [DataMember]
        public string URLImagen { get; set; }
        [DbField]
        [DataMember]
        public string CreatedBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? CreatedDate { get; set; }
        [DbField]
        [DataMember]
        public string UpdatedBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? UpdatedDate { get; set; }
    }
}