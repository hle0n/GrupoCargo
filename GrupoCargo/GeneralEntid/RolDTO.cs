using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class RolDTO : BaseDTO
    {
        public RolDTO()
        {
           
        }

        [DbField]
        [DataMember]
        public int idRol { get; set; }
        [DbField]
        [DataMember]
        public string nombre { get; set; }
        [DbField]
        [DataMember]
        public bool? soloConsulta { get; set; }
        [DbField]
        [DataMember]
        public string permisos { get; set; }
        [DbField]
        [DataMember]
        public string createdBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? createdDate { get; set; }
        [DbField]
        [DataMember]
        public string updatedBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? updatedDate { get; set; }
    }
}