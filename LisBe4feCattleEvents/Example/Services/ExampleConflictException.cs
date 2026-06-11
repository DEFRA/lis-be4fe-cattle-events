namespace LisBe4feCattleEvents.Example.Services;

public sealed class ExampleConflictException(string name, Exception innerException)
    : Exception($"An example record named '{name}' already exists.", innerException);