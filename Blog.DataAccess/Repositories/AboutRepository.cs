using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Entities.Entities;

namespace Blog.DataAccess.Repositories
{
    public class AboutRepository : GenericRepository<About>, IAboutRepository
    {
        public AboutRepository(DataContext context) : base(context)
        {
            
        }

        public void CreateOneAbout(About about)
        {
            throw new NotImplementedException();
        }

        public void DeleteOneAbout(About about)
        {
            throw new NotImplementedException();
        }

        public void UpdateOneAbout(About about)
        {
            throw new NotImplementedException();
        }
    }
}