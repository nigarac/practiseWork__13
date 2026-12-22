using Interface_Sizov.Models;
using System.Collections.Generic;

namespace Interface_Sizov.Interfaces
{
    public interface IMessages
    {
        void All(out List<Messages> Messages);
        void Save(bool Update = false);
        void Delete();
    }
}
