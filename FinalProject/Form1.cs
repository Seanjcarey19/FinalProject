namespace FinalProject;

public partial class Form1 : Form {
    private const int GridCells = 20;   // 20 x 20 grid
    private const int GridMargin = 20;  // space between grid and form edge (in form units/pixels)

    public Form1() {
        InitializeComponent();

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
    }
}
