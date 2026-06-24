using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.MobileWeb
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class SiiaAllowAnonymousAttribute : AllowAnonymousAttribute
    {
    }
}
