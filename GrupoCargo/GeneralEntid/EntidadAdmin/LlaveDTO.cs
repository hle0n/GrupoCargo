using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class LlaveDTO : BaseDTO
    {
        public LlaveDTO()
        {
           
        }
        [DbField]
        [DataMember]
        public int idTablaTablaAnfitrion { get; set; }
        [DbField]
        [DataMember]
        public int idTablaDestino { get; set; }
        [DbField]
        [DataMember]
        public int idColumnaOrigen { get; set; }
        [DbField]
        [DataMember]
        public int idColumnaDestino { get; set; }
        [DbField]
        [DataMember]
        public string restriccion { get; set; }
        [DbField]
        [DataMember]
        public string tablaOrigen { get; set; }
        [DbField]
        [DataMember]
        public string columnaOrigen { get; set; }
        [DbField]
        [DataMember]
        public string esquemaDestino { get; set; }
        [DbField]
        [DataMember]
        public string tablaDestino { get; set; }
        [DbField]
        [DataMember]
        public string columnaDestino { get; set; }
        [DbField]
        [DataMember]
        public string nombreMostrar { get; set; }
    }
}