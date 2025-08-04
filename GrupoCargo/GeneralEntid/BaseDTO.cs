using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoCargo.GeneralEntid
{
    public class DbFieldAttribute : Attribute { }
    public class BaseDTO
    {
        /// <summary>
        /// Método que usa las propiedades reflection para volcar los store procedure y manejarlos como entidades 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IEnumerable<string> GetPropertiesWithDbAttribute<T>()
        {
            var allProps = typeof(T).GetProperties();
            var props = allProps.Where(p => Attribute.IsDefined(p, typeof(DbFieldAttribute))).Select(n => n.Name);
            return props.ToList();
        }
    }
}
