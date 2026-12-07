namespace FinalProject;

public partial class Form1 : Form {
    private const int GridCells = 20;   // 20 x 20 grid
    private const int GridMargin = 20;  // space between grid and form edge (in form units/pixels)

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
        int available = Math.Min(ClientSize.Width, ClientSize.Height) - GridMargin * 2;
        int cellSize = Math.Max(1, available / GridCells);
        int gridSize = cellSize * GridCells; // whole-pixel cells keep lines crisp

        int left = (ClientSize.Width - gridSize) / 2;
        int top = (ClientSize.Height - gridSize) / 2;
        return new Rectangle(left, top, gridSize, gridSize);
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

        // Draw a dot in the center of the cell matching each pool's coordinates
        int dotSize = Math.Max(4, cellSize * 4 / 5); // dot scales with the grid

        // Tag font scales with the grid too (pixel units so it matches the cell size)
        using Font tagFont = new Font(Font.FontFamily, Math.Max(7f, cellSize * 0.35f), GraphicsUnit.Pixel);

        using Pen routePen = new Pen(Color.FromArgb(100, Color.Gray), 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        PointF previous = new PointF(grid.Left + cellSize / 2f, grid.Top + cellSize / 2f);
        foreach (Pool pool in objectInstance.Values) {
            PointF next = new PointF(grid.Left + (float)pool.Location.x * cellSize + cellSize / 2f, grid.Top + (float)pool.Location.y * cellSize + cellSize / 2f);
            e.Graphics.DrawLine(routePen, previous, next);
            previous = next;
        }

        foreach (Pool pool in objectInstance.Values) {
            float cx = grid.Left + (float)pool.Location.x * cellSize + cellSize / 2f;
            float cy = grid.Top + (float)pool.Location.y * cellSize + cellSize / 2f;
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
                float ox = grid.Left + (float)other.Location.x * cellSize + cellSize / 2f;
                float oy = grid.Top + (float)other.Location.y * cellSize + cellSize / 2f;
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
