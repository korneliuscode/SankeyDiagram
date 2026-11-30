using System.Windows;

namespace kor.Wpf.Controls.Chart
{
    public delegate void SankeyLinkClickEventHandler(object sender, SankeyLinkClickEventArgs e);

    /// <summary>
    /// the link a click hit, by the names of the nodes it flows from and to as the datas give them
    /// </summary>
    public class SankeyLinkClickEventArgs : RoutedEventArgs
    {
        public SankeyLinkClickEventArgs(RoutedEvent routedEvent, object source, string from, string to) : base(routedEvent, source)
        {
            From = from;
            To = to;
        }

        public string From { get; }

        public string To { get; }
    }
}
