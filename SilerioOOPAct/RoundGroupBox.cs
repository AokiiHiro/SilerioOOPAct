
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundGroupBox : GroupBox
{
    public int CornerRadius { get; set; } = 15;

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (GraphicsPath path = new GraphicsPath())
        {
            int r = CornerRadius * 2;

            path.AddArc(0, 10, r, r, 180, 90);
            path.AddArc(Width - r - 1, 10, r, r, 270, 90);
            path.AddArc(Width - r - 1, Height - r - 1, r, r, 0, 90);
            path.AddArc(0, Height - r - 1, r, r, 90, 90);
            path.CloseFigure();

            using (Pen pen = new Pen(Color.SteelBlue, 2))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        TextRenderer.DrawText(e.Graphics, Text, Font, new Point(10, 0), ForeColor);
    }
}
