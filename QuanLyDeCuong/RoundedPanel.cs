using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedPanel : Panel
{
    public int BorderRadius { get; set; } = 20;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = this.ClientRectangle;
        rect.Inflate(-1, -1);

        using (GraphicsPath path = GetRoundPath(rect, BorderRadius))
        {
            this.Region = new Region(path);

            // 🌫️ Nền trắng mờ
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(50, Color.White)))
            {
                e.Graphics.FillPath(brush, path);
            }


            // Viền mờ đẹp
            using (Pen pen = new Pen(Color.FromArgb(180, 255, 255, 255), 1))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    private GraphicsPath GetRoundPath(Rectangle rect, int radius)
    {
        float r = radius;
        GraphicsPath path = new GraphicsPath();
        path.StartFigure();

        path.AddArc(rect.X, rect.Y, r, r, 180, 90);
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);

        path.CloseFigure();
        return path;
    }
}
