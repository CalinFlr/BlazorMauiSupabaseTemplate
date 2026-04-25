using AppName.Domain.Common;
using FluentAssertions;

namespace AppName.Domain.Tests;

// Concrete entity for testing
file class TestEntity : Entity
{
    public static TestEntity Create() => new();
    public static TestEntity CreateWithId(Guid id)
    {
        var entity = new TestEntity();
        entity.Id = id;
        return entity;
    }
}

public class EntityTests
{
    [Fact]
    public void New_Entity_Should_Have_Generated_Id()
    {
        var entity = TestEntity.Create();

        entity.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void New_Entity_Should_Have_CreatedAt_Set()
    {
        var before = DateTimeOffset.UtcNow;
        var entity = TestEntity.Create();
        var after = DateTimeOffset.UtcNow;

        entity.CreatedAt.Should().BeOnOrAfter(before);
        entity.CreatedAt.Should().BeOnOrBefore(after);
    }

    [Fact]
    public void New_Entity_Should_Have_Null_UpdatedAt()
    {
        var entity = TestEntity.Create();

        entity.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Two_Entities_With_Same_Id_Should_Be_Equal()
    {
        var id = Guid.NewGuid();
        var entity1 = TestEntity.CreateWithId(id);
        var entity2 = TestEntity.CreateWithId(id);

        entity1.Should().Be(entity2);
        (entity1 == entity2).Should().BeTrue();
    }

    [Fact]
    public void Two_Entities_With_Different_Id_Should_Not_Be_Equal()
    {
        var entity1 = TestEntity.Create();
        var entity2 = TestEntity.Create();

        entity1.Should().NotBe(entity2);
        (entity1 != entity2).Should().BeTrue();
    }

    [Fact]
    public void Entity_Should_Not_Equal_Null()
    {
        var entity = TestEntity.Create();

        entity.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void Entity_GetHashCode_Should_Be_Based_On_Id()
    {
        var entity = TestEntity.Create();

        entity.GetHashCode().Should().Be(entity.Id.GetHashCode());
    }
}
