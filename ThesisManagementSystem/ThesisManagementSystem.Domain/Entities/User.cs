
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities;

public class User : BaseEntity
{
    // Parameterless constructor for EF Core
    public User() : base(Guid.NewGuid())
    {

    }
    private string _name;
    private string _email;
    private Role _role;
    private string _passwordHash;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }

    public Role Role
    {
        get { return _role; }
        set { _role = value; }
    }

    public string PasswordHash
    {
        get { return _passwordHash; }
        set { _passwordHash = value; }
    }



    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name can't be empty.");
        }

        Name = name;
    }
}
