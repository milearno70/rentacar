using System.Collections.Generic;
using System.Linq;

namespace rentacar.data
{
    public static class listhelper
    {        public static t findbyid<t>(List<t> items, int id) where t : entity
        {
            return items.FirstOrDefault(x => x.id == id);
        }
    }
}
