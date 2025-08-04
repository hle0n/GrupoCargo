using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class EspecificacionObjetoDTO : BaseDTO
    {
        public EspecificacionObjetoDTO()
        {
           
        }
        [DbField]
        [DataMember]
        public string column_name { get; set; }
        [DbField]
        [DataMember]
        public int column_id { get; set; }
        [DbField]
        [DataMember]
        public string type_schema { get; set; }
        [DbField]
        [DataMember]
        public string type_name { get; set; }
        [DbField]
        [DataMember]
        public bool is_user_defined { get; set; }
        [DbField]
        [DataMember]
        public bool is_assembly_type { get; set; }
        [DbField]
        [DataMember]
        public short max_length { get; set; }
        [DbField]
        [DataMember]
        public byte precision { get; set; }
        [DbField]
        [DataMember]
        public byte scale { get; set; }
        [DbField]
        [DataMember]
        public bool is_identity { get; set; }
        [DbField]
        [DataMember]
        public Nullable<bool> is_nullable { get; set; }
        [DbField]
        [DataMember]
        public int is_primary_key { get; set; }
    }
}