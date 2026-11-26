using UnityEngine;

/// <summary>
/// All power-up types in the game.
/// </summary>
public enum PowerUpEffect
{
    SpeedBoost,      // Ball speeds up for duration
    MultiBall,       // Spawns 2 extra balls
    BigPaddle,       // Collecting player's paddle grows
    ShrinkOpponent,  // Opponent's paddle shrinks
    SlowMotion,      // Ball slows down for duration
    GhostBall        // Ball becomes invisible briefly
}

/// <summary>
/// Static helper to get display info for each power-up type.
/// </summary>
public static class PowerUpInfo
{
    public static Color GetColor(PowerUpEffect effect)
    {
        return effect switch
        {
            PowerUpEffect.SpeedBoost     => new Color(1f, 0.3f, 0.1f),   // Orange-red
            PowerUpEffect.MultiBall      => new Color(1f, 1f, 0.1f),     // Yellow
            PowerUpEffect.BigPaddle      => new Color(0.2f, 1f, 0.2f),   // Green
            PowerUpEffect.ShrinkOpponent => new Color(0.8f, 0.2f, 1f),   // Purple
            PowerUpEffect.SlowMotion     => new Color(0.2f, 0.6f, 1f),   // Blue
            PowerUpEffect.GhostBall      => new Color(0.9f, 0.9f, 0.9f), // White/ghost
            _ => Color.white
        };
    }

    public static string GetName(PowerUpEffect effect)
    {
        return effect switch
        {
            PowerUpEffect.SpeedBoost     => "SPEED BOOST",
            PowerUpEffect.MultiBall      => "MULTI-BALL",
            PowerUpEffect.BigPaddle      => "BIG PADDLE",
            PowerUpEffect.ShrinkOpponent => "SHRINK",
            PowerUpEffect.SlowMotion     => "SLOW-MO",
            PowerUpEffect.GhostBall      => "GHOST BALL",
            _ => "UNKNOWN"
        };
    }
}
