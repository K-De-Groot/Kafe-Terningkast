namespace KafeTerningkast.Shared.Models;

public class GameCollection
{
    private List<BoardGame> boardGames = [
        new BoardGame
        {
            Id = 1, 
            Name = "Root", 
            MinPlayers = 2, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 75, 
            Category = "Strategy", 
            Rating = 4, 
            Description = "A game with several different animal factions where each faction has its own abilities and strategies."
        },
        new BoardGame
        {
            Id = 2, 
            Name = "Hues and Cues", 
            MinPlayers = 3, 
            MaxPlayers = 10, 
            PlayTimeMinutes = 30, 
            Category = "Party", 
            Rating = 6, 
            Description = "Players use one-word and two-word verbal clues to guide others toward a secret color swatch."
        },
        new BoardGame
        {
            Id = 3, 
            Name = "Arcs", 
            MinPlayers = 2, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 90, 
            Category = "Strategy", 
            Rating = 3, 
            Description = "Compete for control of the galaxy with other players, through battles, resource management and clever card play."
        },
        new BoardGame
        {
            Id = 4, 
            Name = "Dominion", 
            MinPlayers = 2, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 30, 
            Category = "Strategy", 
            Rating = 4, 
            Description = "Medieval-themed tabletop game to try and build the best deck, leading to most valuable kingdom."
        },
        new BoardGame
        {
            Id = 5, 
            Name = "Ticket to Ride", 
            MinPlayers = 2, 
            MaxPlayers = 5, 
            PlayTimeMinutes = 45, 
            Category = "Family", 
            Rating = 3, 
            Description = "Cross-country train board game where you collect coloured cards to claim different railway routes."
        },
        new BoardGame
        {
            Id = 6, 
            Name = "Finspan", 
            MinPlayers = 1, 
            MaxPlayers = 5, 
            PlayTimeMinutes = 45, 
            Category = "Strategy", 
            Rating = 5, 
            Description = "Collect different aquatic life across different ocean zones, to score points from different objectives."
        },
        new BoardGame
        {
            Id = 7, 
            Name = "Catan", 
            MinPlayers = 3, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 75, 
            Category = "Strategy", 
            Rating = 2, 
            Description = "Compete with other players to be the dominant force on a newly discovered, uninhabited island."
        },
        new BoardGame
        {
            Id = 8, 
            Name = "Everdell", 
            MinPlayers = 1, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 60, 
            Category = "Strategy", 
            Rating = 5, 
            Description = "Collect resources to play critter and building cards in order to score the most points."
        },
        new BoardGame
        {
            Id = 9, 
            Name = "Scrabble", 
            MinPlayers = 2, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 90, 
            Category = "Word Game", 
            Rating = 2, 
            Description = "Score points by forming words which interlock in a crossword fashion."
        },
        new BoardGame
        {
            Id = 10, 
            Name = "Hey, That's My Fish!", 
            MinPlayers = 2, 
            MaxPlayers = 4, 
            PlayTimeMinutes = 20, 
            Category = "Family", 
            Rating = 2, 
            Description = "Catch as many fish as possible by moving your waddle of penguins."
        },
        new BoardGame
        {
            Id = 11, 
            Name = "Uno", 
            MinPlayers = 2, 
            MaxPlayers = 10, 
            PlayTimeMinutes = 30, 
            Category = "Card Game", 
            Rating = 2, 
            Description = "Empty your hand of cards before the other players in order to win."
        },
        new BoardGame
        {
            Id = 12, 
            Name = "Exploding Kittens", 
            MinPlayers = 2, 
            MaxPlayers = 5, 
            PlayTimeMinutes = 15, 
            Category = "Party", 
            Rating = 3, 
            Description = "Kitty version of Russian Roulette. Try not to draw an exploding kitten and win."
        }
    ];

    public List<BoardGame> BoardGames
    {
        get {return boardGames;}
    }
}