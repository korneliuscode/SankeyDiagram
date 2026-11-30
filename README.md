A powerful  and easy to use WPF library for drawing Sankey diagram.

##Usage

* in xaml　　　　　　　　　　　　　　　　`

```xml
<kantCharts:SankeyDiagram Height="355"
            NodeThickness="25"
            NodeGap="5"
            UseNodeLinksPalette="True"
            HighlightOpacity="0.95"
            LoweredOpacity="0.45"
            HighlightBrush="{StaticResource SankeyHighlightBrush}"
            LabelStyle="{StaticResource SankeyLabelStyle}"
            HighlightLabelStyle="{StaticResource SankeyHighlightLabelStyle}"
            Datas="{Binding SankeyDatas}"
            SankeyFlowDirection="{Binding SankeyFlowDirection}"
            ShowLabels="{Binding SankeyShowLabels}"
            HighlightMode="{Binding SankeyHighlightMode}"
            NodeBrushes="{Binding SankeyNodeBrushes}"
            NodeLabels="{Binding SankeyNodeLabels}"
            NodeClick="SankeyNodeClick"
            LinkClick="SankeyLinkClick"
            HighlightNode="{Binding HighlightSankeyNode}"
            HighlightLink="{Binding HighlightSankeyLink}" />
```

* in view model

```c#
var datas = new List<SankeyDataRow>()
{
    new SankeyDataRow("A", "C", 255),
    new SankeyDataRow("A", "D", 355),
    new SankeyDataRow("B", "C", 555),
    new SankeyDataRow("B", "D", 255),
    new SankeyDataRow("B", "E", 1555),
    new SankeyDataRow("C", "H", 155),
    new SankeyDataRow("D", "F", 25),
    new SankeyDataRow("D", "G", 155),
    new SankeyDataRow("D", "H", 15),
    new SankeyDataRow("D", "I", 55),
    new SankeyDataRow("E", "H", 1555),
    new SankeyDataRow("B", "G", 255),
    new SankeyDataRow("A", "E", 95),
    new SankeyDataRow("E", "I", 1555),
    new SankeyDataRow("C", "G", 755),
    new SankeyDataRow("C", "F", 455),
};
```

* labels and clicks

`NodeLabels` maps the name of a node to the text its label shows, so two nodes can read alike while their
names keep them apart; a node without an entry shows its name. A tooltip template reaches that text as
`FromNode.DisplayName` and `ToNode.DisplayName`. `NodeClick` is raised when a
node or its label is clicked, whatever the `HighlightMode`, and names the node in `SankeyNodeClickEventArgs.Name`. `LinkClick` is raised when a link is clicked and names the nodes it flows between in
`SankeyLinkClickEventArgs.From` and `.To`. A label answers a click on its whole box, not only on its letters, and
nodes, labels and links show the hand cursor; a `Background` or `Cursor` in the `LabelStyle` takes the place of these.

* the beauty of data visualization  
  <br />
  ![sankey diagram](https://raw.githubusercontent.com/iou90/SankeyDiagram/master/demo_screenshot.png)



For style or other settings, please see https://github.com/iou90/SankeyDiagram/wiki/Supported-features

For upcoming features,  please see https://github.com/iou90/SankeyDiagram/wiki/What-features-are-being-developed

Demo applications included in the source project.
<br />
<br />
<br />Contact: iou90@outlook.com
