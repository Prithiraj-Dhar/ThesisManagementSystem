
namespace ThesisManagementSystem.Domain.Entities;

public class ProjectTag : BaseEntity
{
    public ProjectTag() : base(Guid.NewGuid())
    {
    }

    private string _name = string.Empty;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

  
    public void CreateTag(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tag name is required.");

        Name = name.Trim();
    }

   
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tag name is required.");

        Name = name.Trim();
    }
}
