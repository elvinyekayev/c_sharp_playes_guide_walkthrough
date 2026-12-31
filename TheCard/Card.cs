namespace TheCard
{
    public class Card
    {
        public CardColor Color { get; set; }
        public CardRank Rank { get; set; }

        public Card(CardColor color, CardRank rank)
        {
            Color = color;
            Rank = rank;
        }

        public bool IsSymbol()
        {
            return Rank
            is CardRank.Dollar
            or CardRank.Percent
            or CardRank.Caret
            or CardRank.Ampersand;
        }

        public bool IsNumber()
        {
            return Rank
            is CardRank.One
            or CardRank.Two
            or CardRank.Three
            or CardRank.Four
            or CardRank.Five
            or CardRank.Six
            or CardRank.Seven
            or CardRank.Eight
            or CardRank.Nine
            or CardRank.Ten;
        }
    }
}
