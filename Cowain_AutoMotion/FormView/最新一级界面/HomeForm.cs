using System.Windows.Forms;
using Cowain_Machine.Flow;

namespace Cowain_Form.FormView
{
    public partial class HomeForm : Form
    {
        public clsMachine pMachine;

        public HomeForm(ref clsMachine pM)
        {
            InitializeComponent();
            pMachine = pM;
        }
    }
}
