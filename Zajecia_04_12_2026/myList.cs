using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajecia_04_12_2026
{
    public abstract class myList
    {
        private Knot startPoint = null;
        private Knot endPoint = null;
        private int size = 0;

        public myList(Knot startPoint, Knot endPoint = null)
        {
            this.startPoint = startPoint;
            this.endPoint = endPoint == null ? startPoint : endPoint;
            if(this.startPoint == this.endPoint)
            {
                size++;
            } else
            {
                size += 2;
            }
        }

        public abstract Knot findElement(int index);

        public abstract int findIndex(Knot element);

        public abstract void addFirst(Knot element);

        public abstract void addLast(Knot element);

        public abstract void addBefore(int index);

        public abstract void rmElem(Knot element);

        public abstract void rmIndex(int index);

        public int findIndex(int value)
        {
            return findIndex(new Knot(value));
        }

        public void addFirst(int value)
        {
            addFirst(new Knot(value));
        }

        public void addLast(int value)
        {
            addLast(new Knot(value));
        }

        public void addAfter(int index)
        {
            addBefore(index + 1);
        }

        public void rmElem(int value)
        {
            rmElem(new Knot(value));
        }

        // getter & setters

        public Knot getStartPoint()
        {
            return this.startPoint;
        }

        public Knot getEndPoint()
        {
            return this.endPoint;
        }

        public void setStartPoint(Knot startPoint)
        {
            this.startPoint = startPoint;
        }

        public void setEndPoint(Knot endPoint)
        {
            this.endPoint = endPoint;
        }

    }
}
