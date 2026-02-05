using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuestTracker.Models;

namespace QuestTracker.Services;

/// <summary>
/// Service for managing quest data and providing quest-related operations
/// </summary>
public class QuestService
{
    private readonly List<Quest> _quests;

    public QuestService()
    {
        _quests = LoadQuestsFromJson();
    }

    /// <summary>
    /// Gets all quests in the database
    /// </summary>
    /// <returns>List of all quests</returns>
    public List<Quest> GetAllQuests()
    {
        return _quests;
    }

    /// <summary>
    /// Searches for quests matching the specified search text
    /// </summary>
    /// <param name="searchText">Text to search for in quest names</param>
    /// <returns>List of quests matching the search criteria</returns>
    public List<Quest> SearchQuests(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _quests;
        }

        var lowerSearchText = searchText.ToLower();
        return _quests
            .Where(quest => quest.name.ToLower().Contains(lowerSearchText))
            .ToList();
    }

    /// <summary>
    /// Gets quest names as strings (for backward compatibility)
    /// </summary>
    /// <returns>List of quest names</returns>
    public List<string> GetQuestNames()
    {
        return _quests.Select(q => q.name).ToList();
    }

    /// <summary>
    /// Gets a quest by its name
    /// </summary>
    /// <param name="questName">Name of the quest</param>
    /// <returns>The quest if found, null otherwise</returns>
    public Quest? GetQuestByName(string questName)
    {
        return _quests.FirstOrDefault(q => q.name == questName);
    }

    /// <summary>
    /// Gets the description for a quest by name
    /// </summary>
    /// <param name="questName">Name of the quest</param>
    /// <returns>Quest description or a default message if not found</returns>
    public string GetQuestDescription(string questName)
    {
        var quest = GetQuestByName(questName);
        return quest?.Description ?? "No additional information available for this quest.";
    }

    /// <summary>
    /// Loads quests from the quests.json file
    /// </summary>
    /// <returns>List of quests loaded from JSON</returns>
    private List<Quest> LoadQuestsFromJson()
    {
        try
        {
            string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quests.json");
            
            if (!File.Exists(jsonPath))
            {
                // Fallback: try current directory
                jsonPath = "quests.json";
                if (!File.Exists(jsonPath))
                {
                    return new List<Quest>();
                }
            }

            string jsonContent = File.ReadAllText(jsonPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            var questData = JsonSerializer.Deserialize<QuestData>(jsonContent, options);
            var quests = questData?.quests ?? new List<Quest>();
            
            // Populate image references for each quest
            PopulateQuestImages(quests);
            
            return quests;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading quests: {ex.Message}");
            return new List<Quest>();
        }
    }

    /// <summary>
    /// Populates the images list for quests based on matching files in the images folder
    /// </summary>
    private void PopulateQuestImages(List<Quest> quests)
    {
        try
        {
            string imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            
            if (!Directory.Exists(imagesPath))
            {
                // Fallback: try current directory
                imagesPath = "images";
                if (!Directory.Exists(imagesPath))
                {
                    return;
                }
            }

            foreach (var quest in quests)
            {
                // Convert quest name to filename format (lowercase with hyphens)
                string baseFileName = quest.name
                    .ToLower()
                    .Replace(":", "")
                    .Replace(" ", "-")
                    .Replace("'", "");

                // Find all matching image files
                var matchingImages = Directory.GetFiles(imagesPath)
                    .Where(file =>
                    {
                        var fileName = Path.GetFileNameWithoutExtension(file).ToLower();
                        return fileName == baseFileName || fileName.StartsWith(baseFileName + "-");
                    })
                    .Select(file => Path.GetFullPath(file))
                    .ToList();

                if (matchingImages.Count > 0)
                {
                    quest.images = matchingImages;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error populating quest images: {ex.Message}");
        }
    }
}

/// <summary>
/// Container for JSON quest data
/// </summary>
internal class QuestData
{
    [JsonPropertyName("quests")]
    public List<Quest> quests { get; set; } = new();
}
