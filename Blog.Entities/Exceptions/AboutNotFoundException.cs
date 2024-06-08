using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Blog.Entities.Exceptions
{
       public sealed class AboutNotFoundException : NotFoundException
    {
         public AboutNotFoundException(Guid id) : base($"The about with id: {id} could not found.")
        {
        }
    }
}