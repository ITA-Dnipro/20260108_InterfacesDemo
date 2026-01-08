using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260108_InterfacesDemo
{
    public struct MySecondContainer: IContainer
    {
        private double[] _items;    //= new double[] { 1.1, 2.2, 3.3, 4.4, 5.5 };

        public MySecondContainer(double[] items)
        {
            _items = (double[])items.Clone();
        }

        public int Count
        {
            get
            {
                return _items.Length;
            }
        }

        public double GetItemByPosition(int index)
        {
            // !!! validation of index is omitted for brevity

            return _items[index];
        }
    }
}
