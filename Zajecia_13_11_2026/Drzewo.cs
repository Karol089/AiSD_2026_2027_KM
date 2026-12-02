using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajecia_13_11_2026
{
    internal class Drzewo
    {
        private String name = "Example";
        private Wezel root;
        private int numElem = 0;
        private static int currElem = 0;

        public Drzewo(String name, Wezel root)
        {
            this.name = name;
            this.root = root;
            this.numElem += 1;
        }

        public Drzewo(Wezel root)
        {
            this.root = root;
            this.numElem += 1;
        }

        public Drzewo(String name)
        {
            this.name = name;
        }

        public Drzewo()
        {
        }

        public String getName()
        {
            return this.name;
        }

        public Wezel getRoot()
        {
            return this.root;
        }

        public int getNumElem()
        {
            return this.numElem;
        }

        public void addBST(Wezel wezel)
        {
            if(this.root == null)
            {
                this.root = wezel;
                this.numElem += 1;
                return;
            }

            Wezel temp = root;
            while (true)
            {
                if(wezel.getValue() < temp.getValue())
                {
                    if(temp.getLeftChild() == null)
                    {
                        temp.setLeftChild(wezel);
                        wezel.setParent(temp);
                        break;
                    }
                    temp = temp.getLeftChild();
                } else
                {
                    if(temp.getRightChild() == null)
                    {
                        temp.setRightChild(wezel);
                        wezel.setParent(temp);
                        break;
                    }
                    temp = temp.getRightChild();
                }
            }
            this.numElem += 1;
        }

        public void addBST(int value)
        {
            addBST(new Wezel(value));
        }


        public void rmBST(Wezel unwanted)
        {
            if (unwanted.isRoot())
            {
                this.rmBSTRoot(unwanted); // not yet implemented
            } else if(unwanted.isLeaf())
            {
                this.rmBSTChildFree(unwanted);
            } else if (unwanted.hasOneChild())
            {
                this.rmBSTOneChild(unwanted); // not yet implemented
            } else if (unwanted.hasTwoChildren())
            {
                this.rmBSTTwoChildren(unwanted); // not yet implemented
            }
            this.numElem--;
        }

        private void rmBSTRoot(Wezel unwanted) // to do
        {

        }

        private void rmBSTChildFree(Wezel unwanted)
        {
            if (unwanted.getParent().getLeftChild() == unwanted)
            {
                unwanted.getParent().setLeftChild(null);
                return;
            }
            unwanted.getParent().setRightChild(null);
            unwanted.setParent(null);
            this.numElem -= 1;
            return;
        }

        private void rmBSTOneChild(Wezel unwanted) // to finish
        {
            if (unwanted.hasRightChild())
            {
                Wezel temp = unwanted.getRightChild();
                while (temp.hasLeftChild())
                {
                    temp = temp.getLeftChild();
                }
            } else
            {
                Wezel temp = unwanted.getLeftChild();
                while (temp.hasRightChild())
                {
                    temp = temp.getRightChild();
                }
            }
            
        }

        private void rmBSTTwoChildren(Wezel unwanted) // to do
        {

        }

        public int[] toTab() // Do zrobienia: inOrder, postOrder
        {
            if (this.numElem < 1)
            {
                return new int[0];
            }
            int[] newTab = new int[this.numElem];
            preOrder(this.root, newTab);
            currElem = 0;
            return newTab;
        }

        public void preOrder(Wezel myElem, int[] target)
        {
            target[currElem] = myElem.getValue();
            currElem++;
            if(myElem.getLeftChild() != null)
            {
                preOrder(myElem.getLeftChild(), target);
            }
            if (myElem.getRightChild() != null)
            {
                preOrder(myElem.getRightChild(), target);
            }
        }

        public String giveInfo()
        {
            String output = "Root value = ";
            if (this.root != null)
            {
                output += this.root.getValue();
            } else
            {
                output += "Not set";
            }
            return output + "\nNumber of elements: " + numElem + "\nElements:\n" + this.ToString();
        }

        public override string ToString()
        {
            return String.Join(" ", this.toTab());
        }

    }
}
