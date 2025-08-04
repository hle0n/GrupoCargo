using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class Rol2DTO : BaseDTO
    {
        public Rol2DTO()
        {
           
        }
        [DbField]
        [DataMember]
        public string name{ get; set; }        

       
    }
}