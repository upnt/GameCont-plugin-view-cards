using System.Windows.Controls;
using GameCont.Plugins;

namespace GameCont.Plugin.CardsView;

public partial class CardsControl : UserControl
{
    public CardsControl(IGameViewHost host)
    {
        InitializeComponent();
        DataContext = host;
    }
}
