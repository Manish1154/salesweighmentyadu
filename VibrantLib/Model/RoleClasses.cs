using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Model
{
    public class RoleGroup
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int ActionCount { get; set; }
    }

    public class GroupRoleAction
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int ActionID { get; set; }
        public string Menu { get; set; }
        public string Form { get; set; }
        public string Action { get; set; }

    }
}
