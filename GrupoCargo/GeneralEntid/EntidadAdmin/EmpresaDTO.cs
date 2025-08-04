using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class EmpresaDTO : BaseDTO
    {
        public EmpresaDTO()
        {

        }

        [DbField]
        [DataMember]
        public int idEmpresa { get; set; }
        [DbField]
        [DataMember]
        public string nombre { get; set; }
        [DbField]
        [DataMember]
        public string nombreConexion { get; set; }
        [DbField]
        [DataMember]
        public string activa { get; set; }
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
