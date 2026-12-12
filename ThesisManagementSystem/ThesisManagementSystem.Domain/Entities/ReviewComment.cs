
using System.Xml.Linq;

namespace ThesisManagementSystem.Domain.Entities;

public class ReviewComment : BaseEntity
{
       // Non-parameterized constructor
    public ReviewComment() : base(Guid.NewGuid())
    {
    }

    private Guid _progressLogId;
    private Guid _supervisorId;
    private string _text;
    private string _comment;

    public Guid ProgressLogId
    {
        get { return _progressLogId; }
        set { _progressLogId = value; }
    }

    public Guid SupervisorId
    {
        get { return _supervisorId; }
        set { _supervisorId = value; }
    }

    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    public string Comment
    {
        get { return _comment; }
        set { _comment = value; }
    }


    public void CreateComment(Guid progressLogId, Guid supervisorId, string text)
    {
        if (progressLogId == Guid.Empty)
            throw new ArgumentException("ProgressLogId cannot be empty.");

        if (supervisorId == Guid.Empty)
            throw new ArgumentException("SupervisorId cannot be empty.");

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Comment text is required.");

        ProgressLogId = progressLogId;
        SupervisorId = supervisorId;
        Text = text;
    }

    public void UpdateComment(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Comment text is required.");

        Text = text;
    }
}



