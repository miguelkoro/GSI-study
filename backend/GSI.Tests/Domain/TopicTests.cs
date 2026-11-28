
using GSI.Domain.Common;
using GSI.Domain.Entities;

namespace GSI.Tests.Domain;

public class TopicTests
{
    private static readonly Guid BlockId = Guid.NewGuid();

    [Fact]
    public void SetParent_ValidParent_SetsRelationship()
    {
        var parent = new Topic(BlockId, "Tema 1");
        var child = new Topic(BlockId, "Tema 1.1");

        child.SetParent(parent);

        Assert.Equal(parent.Id, child.ParentTopicId);
        Assert.Same(parent, child.ParentTopic);
        Assert.Contains(child, parent.Children);
    }

    [Fact]
    public void SetParent_SameParentTwice_DoesNotDuplicateChild()
    {
        var parent = new Topic(BlockId, "Tema 1");
        var child = new Topic(BlockId, "Tema 1.1");

        child.SetParent(parent);
        child.SetParent(parent);

        Assert.Single(parent.Children);
    }

    [Fact]
    public void SetParent_Itself_ThrowsException()
    {
        var topic = new Topic(BlockId, "Tema 1");

        Assert.Throws<DomainException>(
            () => topic.SetParent(topic));
    }

    [Fact]
    public void SetParent_DifferentBlock_ThrowsException()
    {
        var parent = new Topic(Guid.NewGuid(), "Tema 1");
        var child = new Topic(BlockId, "Tema 2");

        Assert.Throws<DomainException>(
            () => child.SetParent(parent));
    }

    [Fact]
    public void SetParent_Descendant_ThrowsException()
    {
        var root = new Topic(BlockId, "Tema 1");
        var child = new Topic(BlockId, "Tema 1.1");
        var grandchild = new Topic(BlockId, "Tema 1.1.1");

        child.SetParent(root);
        grandchild.SetParent(child);

        Assert.Throws<DomainException>(
            () => root.SetParent(grandchild));
    }

    [Fact]
    public void SetParent_NewParent_RemovesPreviousRelationship()
    {
        var firstParent = new Topic(BlockId, "Tema 1");
        var secondParent = new Topic(BlockId, "Tema 2");
        var child = new Topic(BlockId, "Subtema");

        child.SetParent(firstParent);
        child.SetParent(secondParent);

        Assert.DoesNotContain(child, firstParent.Children);
        Assert.Contains(child, secondParent.Children);
        Assert.Same(secondParent, child.ParentTopic);
    }

    [Fact]
    public void RemoveParent_ExistingParent_RemovesRelationship()
    {
        var parent = new Topic(BlockId, "Tema 1");
        var child = new Topic(BlockId, "Tema 1.1");

        child.SetParent(parent);
        child.RemoveParent();

        Assert.Null(child.ParentTopic);
        Assert.Null(child.ParentTopicId);
        Assert.DoesNotContain(child, parent.Children);
    }

    [Fact]
    public void RemoveParent_WithoutParent_DoesNothing()
    {
        var topic = new Topic(BlockId, "Tema 1");

        topic.RemoveParent();

        Assert.Null(topic.ParentTopic);
        Assert.Null(topic.ParentTopicId);
    }
}
