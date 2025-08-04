using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class DOCUMENT:BaseDTO
    {
        [DbField]
        [DataMember]
        public string DOCUMENTO { get; set; }

        [DbField]
        [DataMember]
        public string DOC_DESCRI { get; set; }

    }
}