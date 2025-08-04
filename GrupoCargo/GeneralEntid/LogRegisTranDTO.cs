using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;
namespace GrupoCargo.GeneralEntid
{
    public class LogRegisTranDTO: BaseDTO
    {
        [DbField]
        [DataMember]
        public string PRINCIPAL { get; set; }
        [DbField]
        [DataMember]
        public string ESTRUC { get; set; }

        [DbField]
        [DataMember]
        public string USUARIO { get; set; }
        [DbField]
        [DataMember]
        public string HORA { get; set; }
        [DbField]
        [DataMember]
        public string FPROC { get; set; }
        [DbField]
        [DataMember]
        public string FSIST { get; set; }
        [DbField]
        [DataMember]
        public string PROCESO { get; set; }

    }
}