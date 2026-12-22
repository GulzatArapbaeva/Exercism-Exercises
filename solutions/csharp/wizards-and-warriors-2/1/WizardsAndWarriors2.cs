static class GameMaster
{
    public static string Describe(Character character) => $"You're a level {character.Level} {character.Class} with {character.HitPoints} hit points.";

    public static string Describe(Destination destination) => $"You've arrived at {destination.Name}, which has {destination.Inhabitants} inhabitants.";
    

    public static string Describe(TravelMethod travelMethod) => travelMethod == TravelMethod.Walking ? "You're traveling to your destination by walking." : "You're traveling to your destination on horseback.";

    public static string Describe(Character character, Destination destination, TravelMethod travelMethod)
    {
        string travelWord = "";
        switch(travelMethod)
        {
            case TravelMethod.Walking:
                travelWord = "by walking";
                break;
            case TravelMethod.Horseback:
                travelWord = "on horseback";
                break;
        }

        return $"You're a level {character.Level} Wizard with {character.HitPoints} hit points. You're traveling to your destination {travelWord}. You've arrived at {destination.Name}, which has {destination.Inhabitants} inhabitants.";
    }

    public static string Describe(Character character, Destination destination) => $"You're a level {character.Level} {character.Class} with {character.HitPoints} hit points. You're traveling to your destination by walking. You've arrived at {destination.Name}, which has {destination.Inhabitants} inhabitants.";
}

class Character
{
    public string Class { get; set; }
    public int Level { get; set; }
    public int HitPoints { get; set; }
}

class Destination
{
    public string Name { get; set; }
    public int Inhabitants { get; set; }
}

enum TravelMethod
{
    Walking,
    Horseback
}
