using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class TablaAdminstrableDTO : BaseDTO
    {
        public TablaAdminstrableDTO()
        {
           
        }
        [DbField]
        [DataMember]
        public string nombreObjeto { get; set; }
        [DbField]
        [DataMember]
        public string nombreTablaMaestra { get; set; }
        [DbField]
        [DataMember]
        public int idObjeto { get; set; }
    }
}