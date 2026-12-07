namespace FinalProject;

public partial class Form1 : Form {
    private const int GridCells = 20;   // 20 x 20 grid
    private const int GridMargin = 20;  // space between grid and form edge (in form units/pixels)
    private const int AxisLabelSpace = 30; // extra space on the left and bottom for axis numbers
    private const int AxisLabelStep = 2;   // label every 2 points on the axes

    // Reference to the pools dictionary created in Program.Main
    private readonly Dictionary<int, Pool> objectInstance;

    //objectInstance dictionary is passed to Form1 to access the pools dictionary
    public Form1(Dictionary<int, Pool> objectInstance) {
        InitializeComponent();
        this.objectInstance = objectInstance;

        // Smooth redraws and repaint the grid whenever the form is resized
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    // Calculates the grid's square bounds, centered in the form's client area
    private Rectangle GetGridBounds() {
        int usableWidth = ClientSize.Width - AxisLabelSpace;
        int usableHeight = ClientSize.Height - AxisLabelSpace;
        int available = Math.Min(usableWidth, usableHeight) - GridMargin * 2;
        int cellSize = Math.Max(1, available / GridCells);
        int gridSize = cellSize * GridCells; // whole-pixel cells keep lines crisp

        // Grid is centered in the area left over after reserving room for the axis labels (left and bottom)
        int left = AxisLabelSpace + (usableWidth - gridSize) / 2;
        int top = (usableHeight - gridSize) / 2;
        return new Rectangle(left, top, gridSize, gridSize);
    }

    // Converts a grid coordinate to the center of its cell on screen.
    // The origin (0, 0) is the bottom-left cell, so y increases upward.
    private static PointF CellCenter(Rectangle grid, int cellSize, double x, double y) {
        return new PointF(grid.Left + (float)x * cellSize + cellSize / 2f,
                          grid.Bottom - (float)y * cellSize - cellSize / 2f);
    }

    // Draws the grid and pools on the form
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);

        Rectangle grid = GetGridBounds();
        int cellSize = grid.Width / GridCells;

        e.Graphics.FillRectangle(Brushes.White, grid);

        using Pen pen = new Pen(Color.Black, 1);
        for (int i = 0; i <= GridCells; i++) {
            int x = grid.Left + i * cellSize;
            int y = grid.Top + i * cellSize;
            e.Graphics.DrawLine(pen, x, grid.Top, x, grid.Bottom); // vertical line
            e.Graphics.DrawLine(pen, grid.Left, y, grid.Right, y); // horizontal line
        }

        // Axis numbers every 2 points: x values along the bottom, y values along the left
        using Font axisFont = new Font(Font.FontFamily, Math.Max(7f, cellSize * 0.4f), GraphicsUnit.Pixel);
        for (int i = 0; i < GridCells; i += AxisLabelStep) {
            string label = i.ToString();
            SizeF labelSize = e.Graphics.MeasureString(label, axisFont);
            PointF xCenter = CellCenter(grid, cellSize, i, 0);
            PointF yCenter = CellCenter(grid, cellSize, 0, i);
            e.Graphics.DrawString(label, axisFont, Brushes.Black, xCenter.X - labelSize.Width / 2f, grid.Bottom + 2);
            e.Graphics.DrawString(label, axisFont, Brushes.Black, grid.Left - labelSize.Width - 2, yCenter.Y - labelSize.Height / 2f);
        }

        // Draw a dot in the center of the cell matching each pool's coordinates
        int dotSize = Math.Max(4, cellSize * 4 / 5); // dot scales with the grid

        // Tag font scales with the grid too (pixel units so it matches the cell size)
        using Font tagFont = new Font(Font.FontFamily, Math.Max(7f, cellSize * 0.35f), GraphicsUnit.Pixel);

        using Pen routePen = new Pen(Color.FromArgb(100, Color.Gray), 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        PointF previous = CellCenter(grid, cellSize, 0, 0);
        foreach (Pool pool in objectInstance.Values) {
            PointF next = CellCenter(grid, cellSize, pool.Location.x, pool.Location.y);
            e.Graphics.DrawLine(routePen, previous, next);
            previous = next;
        }

        foreach (Pool pool in objectInstance.Values) {
            PointF center = CellCenter(grid, cellSize, pool.Location.x, pool.Location.y);
            float cx = center.X;
            float cy = center.Y;
            e.Graphics.FillEllipse(Brushes.Blue, cx - dotSize / 2f, cy - dotSize / 2f, dotSize, dotSize);
            SizeF letterSize = e.Graphics.MeasureString(pool.Name, tagFont);
            e.Graphics.DrawString(pool.Name, tagFont, Brushes.White, cx - letterSize.Width / 2f, cy - letterSize.Height / 2f);

            // Tag: coordinates on the first line, temperature with units on the second
            string tag = $"({pool.Location.x}, {pool.Location.y})\n{pool.Temperature.Degree} {pool.Temperature.Scale}";
            SizeF tagSize = e.Graphics.MeasureString(tag, tagFont);

            // Place the tag to the right of the dot; flip to the left if it would run off the grid
            float tagX = cx + dotSize / 2f + 2;
            float tagY = Math.Clamp(cy - tagSize.Height / 2f, grid.Top, grid.Bottom - tagSize.Height);

            // Flip the tag to the left if it would run off the grid or cover another pool's dot
            bool flip = tagX + tagSize.Width > grid.Right;
            RectangleF tagBox = new RectangleF(tagX, tagY, tagSize.Width, tagSize.Height);
            foreach (Pool other in objectInstance.Values) {
                PointF otherCenter = CellCenter(grid, cellSize, other.Location.x, other.Location.y);
                float ox = otherCenter.X;
                float oy = otherCenter.Y;
                if (other != pool && tagBox.IntersectsWith(new RectangleF(ox - dotSize / 2f, oy - dotSize / 2f, dotSize, dotSize))) {
                    flip = true;
                }
            }
            if (flip) {
                tagX = cx - dotSize / 2f - 2 - tagSize.Width;
            }

            e.Graphics.DrawString(tag, tagFont, Brushes.Black, tagX, tagY);
        }
    }
}
