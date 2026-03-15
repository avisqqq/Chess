using ChessEngine.Data;

namespace ChessEngine.Board;

public class ChessBoard
{
    public Piece[] Squares { get; } = new Piece[64];

    public Piece Get(int id) => Squares[id];

    public void Set(int id, Piece piece)
    {
        Squares[id] = piece;
    }

    public void Print()
    {
        for (int i = 0; i < 64; i++)
        {
            if (i % 8 == 0)
                Console.WriteLine();
            var p = Squares[i];
            Console.Write(GetLetter(p));
        }
    }

    public static string GetLetter(Piece p)
    {
        char letter = p.Type switch
        {
            PieceType.None => ' ',
            PieceType.Knight => 'N',
            PieceType.Bishop => 'B',
            PieceType.Queen => 'Q',
            PieceType.Pawn => 'P',
            PieceType.Rook => 'R',
            PieceType.King => 'K'
        };

        if (p.Color == Color.White)
            letter = char.ToUpper(letter);

        return letter.ToString();
    }

    public ChessBoard()
    {
        // clear Squares
        Array.Fill(Squares, new Piece(PieceType.None, Color.White));
        // ROOKS
        Squares[0] = new Piece(PieceType.Rook, Color.Black);
        Squares[7] = new Piece(PieceType.Rook, Color.Black);
        Squares[56] = new Piece(PieceType.Rook, Color.White);
        Squares[63] = new Piece(PieceType.Rook, Color.White);

        // KNIGHTS
        Squares[1] = new Piece(PieceType.Knight, Color.Black);
        Squares[6] = new Piece(PieceType.Knight, Color.Black);
        Squares[57] = new Piece(PieceType.Knight, Color.White);
        Squares[62] = new Piece(PieceType.Knight, Color.White);

        // BISHOPS
        Squares[2] = new Piece(PieceType.Bishop, Color.Black);
        Squares[5] = new Piece(PieceType.Bishop, Color.Black);
        Squares[58] = new Piece(PieceType.Bishop, Color.White);
        Squares[61] = new Piece(PieceType.Bishop, Color.White);

        // QUEENS
        Squares[3] = new Piece(PieceType.Queen, Color.Black);
        Squares[59] = new Piece(PieceType.Queen, Color.White);

        // KINGS
        Squares[4] = new Piece(PieceType.King, Color.Black);
        Squares[60] = new Piece(PieceType.King, Color.White);

        // PAWNS
        for (int i = 8; i < 16; i++)
            Squares[i] = new Piece(PieceType.Pawn, Color.Black);

        for (int i = 48; i < 56; i++)
            Squares[i] = new Piece(PieceType.Pawn, Color.White);
    }
}
