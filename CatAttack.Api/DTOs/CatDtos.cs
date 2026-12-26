namespace CatAttack.Api.DTOs;

public record StarterCatResponse(int Id, string Name, string Description, string ImagePath);

public record ChooseStarterRequest(int CatTypeId);

public record OwnedCatResponse(int Id, string Name, int Level, string ImagePath);

public record CatStatsResponse(int Health, int Attack, int Defense, int Speed, int Energy);

public record CatCharacterResponse(
    int Id, string Name, string ImagePath, int? Level, string Description, CatStatsResponse Stats,
    int? OwnedCatId = null);
