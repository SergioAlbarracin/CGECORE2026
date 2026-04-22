using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons.Identity;

namespace DAL.Data
{
    public class User : CommonsUser
    {
        public override string GetFirstName()
        {
            return "Nombre";
        }

        public override string GetMiddleName()
        {
            return "M";
        }

        public override string GetLastName()
        {
            return "Apellido";
        }

        public override string GetRoleString()
        {
            return "Usuario";
        }

        public override List<IWorkSpace> GetRelatedIWorkSpaces()
        {
            return new List<IWorkSpace>();
        }
    }
}
