namespace SkipBo.Core;

public record Card
{
    public const int Wild = -1;
    public const int Min = 1;
    public const int Max = 12;
    public int Value { get; init; }
    public static bool IsValidCard(int value) => value == Wild || (value >= Min && value <= Max);

    public Card(int value)
    {
        if (!IsValidCard(value))
        {
            throw new ArgumentOutOfRangeException($"Value must be a wild ({Wild}) or between {Min} and {Max} (both inclusive)");
        }
        Value = value;
    }

    public bool ProvidedCardCanBePlayed(Card card)
    {
        if (Value == Max) return false;
        if (card.Value == Wild) return true;
        return card.Value - Value == 1;
    }

    public override string ToString()
    {
        if (Value == -1) return "SkipBo";
        return Value.ToString();
    }
}