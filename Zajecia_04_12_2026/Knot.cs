using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajecia_04_12_2026
{
    public class Knot
    {
        private int value;
        private Knot next = null;
        private Knot previous = null;

        public Knot(int value)
        {
            this.value = value;
        }

        public int getValue()
        {
            return this.value;
        }

        public Knot getNext()
        {
            return this.next;
        }

        public Knot getPrevious()
        {
            return this.previous;         
        }

        public void setNext(Knot next)
        {
            this.next = next;
        }

        public void setPrevoius(Knot previous)
        {
            this.previous = previous;
        }


        public override string ToString()
        {
            return String.Format("Value: {0}\n", this.value);
        }
    }
}
