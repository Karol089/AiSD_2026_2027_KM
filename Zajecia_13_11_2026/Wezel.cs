using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajecia_13_11_2026
{
    internal class Wezel
    {
        private int value;
        private Wezel leftChild;
        private Wezel rightChild;
        private Wezel parent;

        public Wezel(int value)
        {
            this.value = value;
        }

        public int getValue()
        {
            return this.value;
        }

        public Wezel getLeftChild()
        {
            return this.leftChild;
        }

        public Wezel getRightChild()
        {
            return this.rightChild;
        }

        public Wezel getParent()
        {
            return this.parent;
        }

        public void setLeftChild(Wezel wezel)
        {
            this.leftChild = wezel;
        }

        public void setRightChild(Wezel wezel)
        {
            this.rightChild = wezel;
        }

        public void setParent(Wezel wezel)
        {
            this.parent = wezel;
        }

        public Boolean isRoot()
        {
            if(this.getParent() == null)
            {
                return true;
            }
            return false;
        }

        public Boolean isBranch()
        {
            if(!(this.isRoot()) && (this.hasLeftChild() || this.hasRightChild()))
            {
                return true;
            }
            return false;
        }

        public Boolean isLeaf()
        {
            if(!this.isRoot() && !this.hasLeftChild() && !this.hasRightChild())
            {
                return true;
            }
            return false;
        }

        public Boolean hasLeftChild()
        {
            if(this.getLeftChild() == null)
            {
                return false;
            }
            return true;
        }

        public Boolean hasRightChild()
        {
            if (this.getRightChild() == null)
            {
                return false;
            }
            return true;
        }

        public Boolean hasTwoChildren()
        {
            if(this.hasLeftChild() && this.hasRightChild())
            {
                return true;
            }
            return false;
        }

        public Boolean hasOneChild()
        {
            if (this.hasTwoChildren())
            {
                return false;
            }
            if (this.hasLeftChild() || this.hasRightChild())
            {
                return true;
            }
            return false;
        }

        // for consideration
        /*public int findDepth()
        {

        }*/

        public override string ToString()
        {
            return "Value = " + this.value;
        }
    }
}
