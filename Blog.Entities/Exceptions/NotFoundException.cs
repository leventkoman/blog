using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blog.Entities.Exceptions
{
    public abstract class NotFoundException : Exception
    {
        // if use absctract you must use protected
        protected NotFoundException(string message) : base(message)
        {
                     
        }
    }
}