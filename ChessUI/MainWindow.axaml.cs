using ChessEngine.Board;
using ChessEngine.Data;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Layout;
namespace ChessUI;

public partial class MainWindow : Window
{
    ChessBoard board = new ChessBoard();

    public MainWindow()
    {
        InitializeComponent();
        DrawBoard();
        DrawPieces();
    }
    void DrawPieces()
    {
        for (int i = 0; i < 64; i++)
        {
            var piece = board.Squares[i];

            if (piece.Type == PieceType.None)
                continue;

            int rank = i / 8;
            int file = i % 8;

            var text = new TextBlock
            {
                Text = ChessBoard.GetLetter(piece),
                FontSize = 32,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            Grid.SetRow(text, rank);
            Grid.SetColumn(text, file);

            BoardGrid.Children.Add(text);
        }
    }
    void DrawBoard()
    {
        for (int rank = 0; rank < 8; rank++)
        {
            for (int file = 0; file < 8; file++)
            {
                var square = new Border
                {
                    Background = ((rank + file) % 2 == 0)
                        ? Brushes.Beige
                        : Brushes.SaddleBrown
                };

                Grid.SetRow(square, rank);
                Grid.SetColumn(square, file);

                BoardGrid.Children.Add(square);
            }
        }
    }
}
