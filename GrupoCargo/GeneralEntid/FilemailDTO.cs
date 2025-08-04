using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class FilemailDTO
    {
        [DbField]
        [DataMember]
        public string DOCUMEN { get; set; }

        [DbField]
        [DataMember]
        public string NUMERO { get; set; }

        [DbField]
        [DataMember]
        public decimal NUM_ITEM { get; set; }

        [DbField]
        [DataMember]
        public string PARA { get; set; }

        [DbField]
        [DataMember]
        public string COPIA { get; set; }

        [DbField]
        [DataMember]
        public string MENSAJE { get; set; }

        [DbField]
        [DataMember]
        public string OBSERVA { get; set; }

        [DbField]
        [DataMember]
        public string ASUNTO { get; set; }

        [DbField]
        [DataMember]
        public DateTime FECHA { get; set; }

        [DbField]
        [DataMember]
        public Int32 BLOQUEAR { get; set; }

        [DbField]
        [DataMember]
        public string MENS_HTM { get; set; }
        [DbField]
        [DataMember]
        public string EMPRESA { get; set; }
    }
}
