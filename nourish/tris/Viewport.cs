

// using System.Windows.Forms;

namespace nourish.tris
{
    // public class Control
    // {
    //     
    // }
    // public class ControlCollection
    // {
    //     public void Add(Panel panel, int i, int i1)
    //     {
    //         throw new System.NotImplementedException();
    //     }
    // }
    // public enum DockStyle
    // {
    //     Fill
    // }
    //
    // public enum SizeType
    // {
    //     Absolute
    // }
    // public class RowStyle
    // {
    //     public RowStyle(SizeType absolute, in float rowHeight)
    //     {
    //         throw new System.NotImplementedException();
    //     }
    //
    //     public float Height { get; set; }
    // }
    // public class ColumnStyle
    // {
    //     public ColumnStyle(SizeType absolute, in float colWidth)
    //     {
    //         throw new System.NotImplementedException();
    //     }
    //
    //     public float Width { get; set; }
    // }
    // public class ViewPort
    // {
    //     public int GetIndex(int X, int Y)
    //     {
    //         return ((X * rows) + Y);
    //     }
    //     private int cols = 0;
    //     private int rows = 0;
    //     public PortType type = PortType.Field;
    //     private ConsoleGrid tlp = null;
    //     //public List<Panel> panels = new List<Panel>();
    //     public ViewPort( ConsoleGrid tlp, int cols, int rows, PortType pt)
    //     {
    //         this.tlp = tlp;
    //         this.cols = cols;
    //         this.rows = rows;
    //         this.type = pt;
    //         tlp.Width = cols;
    //         tlp.Height = rows;
    //         buildPanels();
    //         //attachPanels();
    //         //resizePanels();
    //     }
    //     public enum PortType
    //     {
    //         Field,
    //         Preview,
    //         Hold
    //     }
    //
    //     
    //     // private void buildPanels()
    //     // {
    //     //     for (int x = 1; x <= cols; x++)
    //     //     {
    //     //         for (int y = 1; y <= rows; y++)
    //     //         {
    //     //             Panel p = new Panel();
    //     //             p.BackColor = System.Drawing.Color.White;
    //     //             p.Margin = 1;//new System.Windows.Forms.Padding(1);
    //     //             p.Dock = DockStyle.Fill;
    //     //             panels.Add(p);
    //     //         }
    //     //     }
    //     // }
    //     // public void resizePanels()
    //     // {
    //     //     tlp.SuspendLayout();
    //     //     float colWidth = (float)tlp.Width / (float)cols;
    //     //     float rowHeight = (float)tlp.Height / (float)rows;
    //     //
    //     //     for (int x = 1; x <= cols; x++)
    //     //     {
    //     //         tlp.ColumnStyles[x-1].Width = colWidth;
    //     //         for (int y = 1; y <= rows; y++)
    //     //         {
    //     //             // if (x == 1)
    //     //             //     tlp.RowStyles[y-1].Height = rowHeight;
    //     //         }
    //     //     }
    //     //     tlp.ResumeLayout(true);
    //     // }
    //     // private void attachPanels()
    //     // {
    //     //     tlp.SuspendLayout();
    //     //     float colWidth = 99f / (float)cols;
    //     //     float rowHeight = 99f / (float)rows;
    //     //     tlp.ColumnStyles.Clear();
    //     //     tlp.RowStyles.Clear();
    //     //     for (int x = 1; x <= cols; x++)
    //     //     {
    //     //         tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, colWidth));
    //     //         for (int y = 1; y <= rows; y++)
    //     //         {
    //     //             if (x == 1)
    //     //                 tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
    //     //             int index = (((x - 1) * rows) + y) - 1;
    //     //             Panel p = panels[index];
    //     //             tlp.Controls.Add(p, x - 1, y - 1);
    //     //         }
    //     //     }
    //     //     tlp.ResumeLayout(false);
    //     // }
    //     public void clear()
    //     {
    //         tlp.Clear();
    //         // foreach (var panel in panels)
    //         //     panel.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.White);
    //     }
    //
    //     public bool IsVisible
    //     {
    //         get
    //         {
    //             if (this.type == PortType.Field) return true;
    //             return true; //tlp.Parent.Visible;
    //         }
    //     }
    //
    //     internal bool Show()
    //     {
    //         if (this.type != PortType.Field)
    //         {
    //             if (IsVisible) return false;
    //             //tlp.Parent.Visible = true;
    //             return true;
    //         }
    //         return false;
    //     }
    //     internal bool Hide()
    //     {
    //         if (this.type != PortType.Field)
    //         {
    //             if (!IsVisible) return false;
    //             //tlp.Parent.Visible = false;
    //             return true;
    //         }
    //         return false;
    //     }
    // }
}