using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260108_InterfacesDemo
{
    public interface IContainer
    {
        double GetItemByPosition(int index);
        int Count { get; }
    }
}
