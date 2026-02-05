using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace QuestTracker.Models;

/// <summary>
/// Represents a quest in the game
/// </summary>
public class Quest
{
    /// <summary>
    /// The name/title of the quest
    /// </summary>
    [JsonPropertyName("name")]
    public string name { get; set; } = string.Empty;

    /// <summary>
    /// Quest objectives
    /// </summary>
    [JsonPropertyName("objectives")]
    public List<string> objectives { get; set; } = new();

    /// <summary>
    /// Quest dependencies
    /// </summary>
    [JsonPropertyName("dependencies")]
    public List<string> dependencies { get; set; } = new();

    /// <summary>
    /// Quest locations
    /// </summary>
    [JsonPropertyName("locations")]
    public List<string> locations { get; set; } = new();

    /// <summary>
    /// Quest steps
    /// </summary>
    [JsonPropertyName("steps")]
    public List<string> steps { get; set; } = new();

    /// <summary>
    /// Quest rewards
    /// </summary>
    [JsonPropertyName("rewards")]
    public List<string> rewards { get; set; } = new();

    /// <summary>
    /// Quest images
    /// </summary>
    [JsonPropertyName("images")]
    public List<string> images { get; set; } = new();

    /// <summary>
    /// Guide link
    /// </summary>
    [JsonPropertyName("guide_link")]
    public string guide_link { get; set; } = string.Empty;

    /// <summary>
    /// Quest status
    /// </summary>
    [JsonPropertyName("status")]
    public string status { get; set; } = string.Empty;

    /// <summary>
    /// Quest notes
    /// </summary>
    [JsonPropertyName("notes")]
    public string notes { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the quest objectives and context
    /// </summary>
    [JsonIgnore]
    public string Description => GetDescription();

    /// <summary>
    /// The type of quest (e.g., Main, Side, Daily, Weekly, Challenge, Tutorial)
    /// </summary>
    [JsonIgnore]
    public QuestType Type { get; set; }

    /// <summary>
    /// Creates a new Quest instance
    /// </summary>
    public Quest() { }

    /// <summary>
    /// Gets a formatted description of the quest
    /// </summary>
    private string GetDescription()
    {
        var desc = new System.Text.StringBuilder();
        
        if (objectives.Count > 0)
        {
            desc.AppendLine("Objectives:");
            foreach (var obj in objectives)
            {
                desc.AppendLine($"• {obj}");
            }
            desc.AppendLine();
        }
        
        if (locations.Count > 0)
        {
            desc.AppendLine($"Locations: {string.Join(", ", locations)}");
            desc.AppendLine();
        }

        // Rewards are not necessary to show.        
        // if (rewards.Count > 0)
        // {
        //     desc.AppendLine("Rewards:");
        //     foreach (var reward in rewards)
        //     {
        //         desc.AppendLine($"• {reward}");
        //     }
        // }
        
        return desc.ToString().TrimEnd();
    }

    public override string ToString() => name;
}

/// <summary>
/// Types of quests available in the game
/// </summary>
public enum QuestType
{
    Main,
    Side,
    Daily,
    Weekly,
    Challenge,
    Tutorial
}
