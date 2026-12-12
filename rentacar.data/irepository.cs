using System.Collections.Generic;

namespace rentacar.data
{    public interface irepository<t> where t : entity
    {
        List<t> getall();
        t getbyid(int id);
        void add(t item);
        void update(t item);
        void delete(int id);
    }
}
