using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProfile
{
    public string playerName;
    public float bestScore;
}

[Serializable]
public class PlayerProfileCollection
{
    public List<PlayerProfile> profiles = new List<PlayerProfile>();
}