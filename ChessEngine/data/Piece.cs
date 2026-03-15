namespace ChessEngine.Data;

public struct Piece
{
    public PieceType Type;
    public Color Color;

    public Piece(PieceType type, Color color)
    {
        Type = type;
        Color = color;
    }

    public bool IsEmpty => Type == PieceType.None;
}
