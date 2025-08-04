using System;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class FormulaDTO
    {
      
        [DbField]
        [DataMember]
        public string Campos { get; set; }

        [DbField]
        [DataMember]
        public string Formula { get; set; }

        [DbField]
        [DataMember]
        public string Grilla { get; set; }
        [DbField]
        [DataMember]
        public string Resultado { get; set; }
        [DbField]
        [DataMember]
        public string tipo { get; set; }

        [DbField]
        [DataMember]
        public string validacampo { get; set; }

        [DbField]
        [DataMember]
        public string tipo_valid { get; set; }



    }
}
