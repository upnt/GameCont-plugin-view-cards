using System.Windows;
using GameCont.Plugins;

namespace GameCont.Plugin.CardsView;

public sealed class CardsViewPlugin : IGameView
{
    public string Id => "cards";
    public string Name => "カード";
    public string Glyph => "▭";
    public FrameworkElement Create(IGameViewHost host) => new CardsControl(host);
}
