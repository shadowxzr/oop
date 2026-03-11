using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
    // Интерфейс для поливаемых растений
    public interface IWaterable
    {
        void Water(double amount);
    }
}