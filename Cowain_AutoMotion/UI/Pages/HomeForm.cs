using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System.Windows.Forms;

namespace Cowain_AutoMotion.UI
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
