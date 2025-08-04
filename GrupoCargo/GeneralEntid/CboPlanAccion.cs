using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CboPlanAccion : BaseDTO
    {
        [DbField]
        [DataMember]
        public string IdPlanAccion { get; set; }

        [DbField]
        [DataMember]
        public string NombrePlanAccion { get; set; }
    }
}