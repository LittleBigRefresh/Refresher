namespace Refresher.Core.Helpers;

/// <summary>
/// Supposed to help read and write parts of serialized INI or TOML
/// </summary>
public static class IniHelper
{
    public static string LazilyGetGroupChunk(string serialized, string groupName)
    {
        // Find the group header
        // Should not count brackets which are used as part of property values (ones that appear after = in a line),
        // so we have to check each line individually
        string chunk = "";
        bool isReadingChunk = false;

        string[] serializedLines = serialized.Split('\n');
        foreach (string line in serializedLines)
        {
            if (isReadingChunk)
            {
                int nextHeaderIndex = line.IndexOf('[');
                int nextAssignmentIndex = line.IndexOf('=');
                chunk += '\n'; // re-add newline which was removed by Split()

                // If this line has a bracket before an assignment char, then assume that we've found the next header.
                // Assume that we only have one group with this group name, so finish reading and stop iterating the lines.
                if (nextHeaderIndex >= 0 && (nextAssignmentIndex < 0 || nextHeaderIndex < nextAssignmentIndex))
                {
                    chunk += line[..nextHeaderIndex];
                    isReadingChunk = false;
                    break;
                }
                else
                {
                    chunk += line;
                }
            }
            else
            {
                // Have we found our wanted header?
                int headerIndex = line.IndexOf($"[{groupName}]");
                if (headerIndex >= 0)
                {
                    isReadingChunk = true;
                    chunk += line[headerIndex..];
                }
            }
        }

        return chunk;
    }

    public static string LazilyOverwriteGroupChunk(string serialized, string groupName, string newGroupChunk)
    {
        string oldGroupChunk = LazilyGetGroupChunk(serialized, groupName);
        
        // If the serialized INI already has a group with this name, replace it, else just append to the end
        return string.IsNullOrWhiteSpace(oldGroupChunk)
            ? $"{serialized}\n{newGroupChunk}"
            : serialized.Replace(oldGroupChunk, newGroupChunk + "\n");
    }
}