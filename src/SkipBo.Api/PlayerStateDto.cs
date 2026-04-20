using SkipBo.Core;

record PlayerDiscardPileDto(Card? TopCard, List<Card> Cards);

record PlayerHandDto(List<Card> Cards);

record PlayerStateDto(
    string Name,
    int StockPileSize,
    Card? StockPileTopCard,
    PlayerDiscardPileDto[] PlayerDiscardPileDtos,
    PlayerHandDto PlayerHandDto,
    bool YourTurn
);