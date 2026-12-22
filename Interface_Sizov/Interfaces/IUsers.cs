using Interface_Sizov.Models;
using System.Collections.Generic;

namespace Interface_Sizov.Interfaces
{
    public interface IUsers
    {
        void All(out List<Users> Users);
    }
}
