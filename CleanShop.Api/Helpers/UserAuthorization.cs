using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Api.Helpers
{
    public class UserAuthorization
    {
        public enum Rols
        {
            Administrador,
            Profesional,
            Other
        }
        public const Rols rol_predeterminado = Rols.Other;
    }
}