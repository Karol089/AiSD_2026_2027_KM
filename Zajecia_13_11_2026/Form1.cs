using System.Text.RegularExpressions;

namespace Zajecia_13_11_2026
{
    public partial class Form1 : Form
    {
        private static readonly Regex illegalName = new Regex(@"\s+");
        private static List<Drzewo> MyTrees = new List<Drzewo>();

        public static String TrimName(String name)
        {
            return illegalName.Replace(name, "");
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbChooseTree.DataSource = Form1.MyTrees; // Nie działa, do dokończenia
            cbChooseTree.DisplayMember = "name";

            // Utilities test
            /*Wezel example = new Wezel(5);
            example.setParent(new Wezel(6));
            example.setLeftChild(new Wezel(7));
            example.setRightChild(new Wezel(8));
            rtbDisplay.Text = String.Format(
                "IsRoot: {0}\nIsBranch: {1}\nIsLeaf: {2}\nHasLeftChild: {3}\nHasRightChild: {4}\n",
                example.isRoot(), example.isBranch(), example.isLeaf(), example.hasLeftChild(), example.hasRightChild()
            );*/
        }

        private void btAddTree_Click(object sender, EventArgs e)
        {
            String name = TrimName(tbAddTree.Text);
            if (!(name.Equals("")))
            {
                MyTrees.Add(new Drzewo(name));
                rtbDisplay.Text = "Utworzono nowe drzewo o nazwie " + name;
            }
            else
            {
                rtbDisplay.Text = "Nie można utworzyć drzewa o pustej nazwie.";
            }

        }

        private void btDispTrees_Click(object sender, EventArgs e)
        {
            String text = "";
            foreach(Drzewo tree in MyTrees)
            {
                text += tree.getName() + "\n" + tree.giveInfo() + "\n";
            }
            rtbDisplay.Text = text;
        }



        // Prosty test
        private void btRun_Click(object sender, EventArgs e)
        {
            Wezel myRoot = new Wezel(8);
            Wezel element1 = new Wezel(3);
            Wezel element_last = new Wezel(13);

            Drzewo myTree = new Drzewo(myRoot);
            myTree.addBST(element1);
            myTree.addBST(10);
            myTree.addBST(7);
            myTree.addBST(2);
            myTree.addBST(12);
            myTree.addBST(element_last);
            myTree.rmBST(element_last);

            /*rtbDisplay.Text = myRoot.ToString() + "\nLeft child: " + myRoot.getLeftChild().getValue() + "\nRight child: " + myRoot.getRightChild().getValue() + 
                "\nElements in tree: " + myTree.getNumElem();*/
            rtbDisplay.Text = myTree.giveInfo();
        }     
    }
}
