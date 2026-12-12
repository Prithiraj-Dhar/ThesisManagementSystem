
using System.Xml.Linq;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities;

public class Supervisor : User
{
    public Supervisor() : base()
    {
        MaxGroups = 5;
        CurrentGroupCount = 0;
    }
    private readonly List<string> _expertiseTags = new();
    private int _maxGroups;
    private int _currentGroupCount;

    public IReadOnlyList<string> ExpertiseTags
    {
        get { return _expertiseTags.AsReadOnly(); }
    }

    public int MaxGroups
    {
        get { return _maxGroups; }
        set { _maxGroups = value; }
    }

    public int CurrentGroupCount
    {
        get { return _currentGroupCount; }
        set { _currentGroupCount = value; }
    }

    

    public void AddExpertiseTags(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
            throw new ArgumentException("Expertise tag cannot be empty.");

        if (!_expertiseTags.Contains(tag))
        {
            _expertiseTags.Add(tag);
        }
    }

    public bool HasCapacity()
    {
        return MaxGroups > CurrentGroupCount;
    }

    public void AssignGroup()
    {
        if (!HasCapacity())
        {
            throw new InvalidOperationException(
                $"{Name} is already at max capacity ({MaxGroups} groups).");
        }

        CurrentGroupCount++;
    }

    public void ReleaseGroup()
    {
        if (CurrentGroupCount > 0)
        {
            CurrentGroupCount--;
        }
    }

    public void UpdateGroupCount()
    {
        if (CurrentGroupCount <= 0)
            throw new InvalidOperationException("No groups to remove.");

        CurrentGroupCount--;
    }

    public bool UpdateMaxGroups(int maxGroups)
    {
        if (maxGroups <= 0 || maxGroups < CurrentGroupCount)
            return false;

        MaxGroups = maxGroups;
        return true;
    }
}
