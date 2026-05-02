record CreateGameDto(int StockPileSize, int PlayerCount);
record SetNameDto(string? Name);
record JoinGameDto(string JoinCode);
record CreateGameResponse(Guid GameId, string JoinCode, int SeatIndex);
record JoinGameResponse(Guid GameId, string JoinCode, int SeatIndex);
record MeInGameResponse(int SeatIndex);
