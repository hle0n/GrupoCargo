using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CboItem : BaseDTO
    {
        [DbField]
        [DataMember]
        public string VALUE { get; set; }

        [DbField]
        [DataMember]
        public string TEXT { get; set; }

    }
}