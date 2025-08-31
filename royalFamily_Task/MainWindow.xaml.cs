using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace royalFamily_Task
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private royalMember royalFamilyRoot;
        public MainWindow()
        {
            InitializeComponent();
            InitializeFamilyTree();
            DisplayFamilyTree();
        }


        private void InitializeFamilyTree()
        {
            // Monarch
            royalFamilyRoot = new node(new royalMember("King Charles III", new DateOnly(1948, 11, 14)));

            // Children of King Charles III
            var william = new node(new royalMember("William, Prince of Wales", new DateOnly(1982, 6, 21)));
            var harry = new node(new royalMember("Harry, Duke of Sussex", new DateOnly(1984, 9, 15)));
            royalFamilyRoot.AddChild(william);
            royalFamilyRoot.AddChild(harry);

            // Grandchildren of King Charles III (William's Children)
            william.AddChild(new node(new royalMember("Prince George of Wales", new DateOnly(2013, 7, 22))));
            william.AddChild(new node(new royalMember("Princess Charlotte of Wales", new DateOnly(2015, 5, 2))));
            william.AddChild(new node(new royalMember("Prince Louis of Wales", new DateOnly(2018, 4, 23))));

            // Grandchildren of King Charles III (Harry's Children)
            harry.AddChild(new node(new royalMember("Prince Archie of Sussex", new DateOnly(2019, 5, 6))));
            harry.AddChild(new node(new royalMember("Princess Lilibet of Sussex", new DateOnly(2021, 6, 4))));

            // Siblings of King Charles III
            var anne = new node(new royalMember("Anne, Princess Royal", new DateOnly(1950, 8, 15)));
            var andrew = new node(new royalMember("Andrew, Duke of York", new DateOnly(1960, 2, 19)));
            var edward = new node(new royalMember("Edward, Duke of Edinburgh", new DateOnly(1964, 3, 10)));
            // Note: In a real app, you'd handle this differently as they are not descendants for succession.
            // For this visualization, we can add them to a list of siblings, but they won't show in a simple descendant tree view from Charles.

            // Children of Anne
            var peter = new node(new royalMember("Peter Phillips", new DateOnly(1977, 11, 15)));
            var zara = new node(new royalMember("Zara Tindall", new DateOnly(1981, 5, 15)));
            anne.AddChild(peter);
            anne.AddChild(zara);
            peter.AddChild(new node(new royalMember("Savannah Phillips", new DateOnly(2010, 12, 29))));
            peter.AddChild(new node(new royalMember("Isla Phillips", new DateOnly(2012, 3, 29))));
            zara.AddChild(new node(new royalMember("Mia Tindall", new DateOnly(2014, 1, 17))));
            zara.AddChild(new node(new royalMember("Lena Tindall", new DateOnly(2018, 6, 18))));
            zara.AddChild(new node(new royalMember("Lucas Tindall", new DateOnly(2021, 3, 21))));


            // Children of Andrew
            var beatrice = new node(new royalMember("Princess Beatrice", new DateOnly(1988, 8, 8)));
            var eugenie = new node(new royalMember("Princess Eugenie", new DateTime(1990, 3, 23)));
            andrew.AddChild(beatrice);
            andrew.AddChild(eugenie);
            beatrice.AddChild(new node(new royalMember("Sienna Mapelli Mozzi", new DateOnly(2021, 9, 18))));
            eugenie.AddChild(new node(new royalMember("August Brooksbank", new DateOnly(2021, 2, 9))));
            eugenie.AddChild(new node(new royalMember("Ernest Brooksbank", new DateOnly(2023, 5, 30))));


            // Children of Edward
            var louise = new node(new royalMember("Lady Louise Windsor", new DateOnly(2003, 11, 8)));
            var james = new node(new royalMember("James, Earl of Wessex", new DateOnly(2007, 12, 17)));
            edward.AddChild(louise);
            edward.AddChild(james);

            // To represent the full image, we need a root for the previous monarch
            var queenElizabeth = new node(new royalMember("Queen Elizabeth II", new DateOnly(1926, 4, 21), false));
            queenElizabeth.AddChild(royalFamilyRoot); // Charles
            queenElizabeth.AddChild(anne);
            queenElizabeth.AddChild(andrew);
            queenElizabeth.AddChild(edward);

            royalFamilyRoot = queenElizabeth; // Set the root to the top-most person in the image


        }

        private void DisplayFamilyTree()
        {
            MainWindow.Items.Clear();
            if (royalFamilyRoot != null)
            {
                AddNodeToTreeView(royalFamilyRoot, MainWindow);
            }
        }

        private void AddNodeToTreeView(node node, ItemsControl parentItem)
        {
            var treeViewItem = new TreeViewItem
            {
                Header = node.Member,
                IsExpanded = true
            };

            parentItem.Items.Add(treeViewItem);

            foreach (var childNode in node.Children)
            {
                AddNodeToTreeView(childNode, treeViewItem);
            }
        }
    }
}
    }
}