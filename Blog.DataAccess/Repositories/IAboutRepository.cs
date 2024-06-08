using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;

namespace Blog.DataAccess.Repositories
{
    public interface IAboutRepository : IGenericRepository<About>
    {
        void CreateOneAbout(About about);
        void UpdateOneAbout(About about);
        void DeleteOneAbout(About about);
    }
}