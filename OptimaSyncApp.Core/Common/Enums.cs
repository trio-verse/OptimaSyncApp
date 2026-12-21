using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Common
{
   public enum ClientType
    {
        Individual,
        Company,
        Government,
        Charity,
        Agency,
    }
    public enum LinksType
    {
        Website,
        Whatsapp,
        Facebook,
        Instagram,
        LinkedIn,
        Other
    }
    public enum ConnectionStages
    {
        Lead,
        Connected,
        MissingInfo,
        Intrested,
        NotIntrested,
        Win,
        Closed
    }
}
