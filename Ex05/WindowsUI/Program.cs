
using System.Windows.Forms;
// $G$ SFN-013 (+7) Bonus: UI features.

namespace Ex05.WindowsUI
{
    public class Program
    {
        public static void Main()
        {
            Application.EnableVisualStyles();
            UIManager checkers = new UIManager();
            checkers.RunGame();
        }
    }
}
