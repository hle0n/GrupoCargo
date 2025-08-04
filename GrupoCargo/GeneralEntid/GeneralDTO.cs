using System;
using System.Runtime.Serialization; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace GrupoCargo.GeneralEntid
{
      [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
   public class GeneralDTO : BaseDTO
    {

        [DbField]
        [DataMember]
        public string parametro { get; set; }
        [DbField]
        [DataMember]
        public string valor { get; set; }
        [DbField]
        [DataMember]
        public  DbType tipo { get; set; }

    }
}
