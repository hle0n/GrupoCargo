using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization;


namespace GrupoCargo.GeneralEntid
{
       [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class ComboDTO : BaseDTO
    {

        [DbField]
        [DataMember]
        public string Valor { get; set; }

        [DbField]
        [DataMember]
        public string Descrip { get; set; }

        [DbField]
        [DataMember]
        public string ntabla { get; set; }
        [DbField]
        [DataMember]
        public string Where { get; set; }
        [DbField]
        [DataMember]
        public string comboID { get; set; }
        [DbField]
        [DataMember]
        public string AliasID { get; set; }
        [DbField]
        [DataMember]
        public bool Condiccion { get; set; }

        [DbField]
        [DataMember]
        public string buscapor { get; set; }

    }
}
