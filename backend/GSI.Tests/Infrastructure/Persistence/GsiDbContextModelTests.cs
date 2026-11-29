using Microsoft.EntityFrameworkCore.Metadata;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;
using GSI.Domain.Entities;
using GSI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
//using Xunit;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GSI.Tests.Infrastructure.Persistence;

public class GsiDbContextModelTests
{
    [Fact]
    public void Model_ShouldBuildSuccessfully_WithPostgreSqlProvider()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        // Act
        using var context = new GsiDbContext(options);
        var model = context.Model;

        // Assert
        Assert.NotNull(model);

        Assert.NotNull(model.FindEntityType(typeof(Block)));
        Assert.NotNull(model.FindEntityType(typeof(Topic)));
        Assert.NotNull(model.FindEntityType(typeof(Question)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionOption)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionMatchPair)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionBlank)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionBlankAcceptedAnswer)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionTrueFalse)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionOrderingItem)));
        Assert.NotNull(model.FindEntityType(typeof(QuestionSource)));
    }



    [Fact]
    public void Question_ShouldHaveExpectedRelationships()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var question = context.Model.FindEntityType(typeof(Question));
        var trueFalse = context.Model.FindEntityType(typeof(QuestionTrueFalse));

        Assert.NotNull(question);
        Assert.NotNull(trueFalse);

        // Question -> Topic (muchas preguntas pertenecen a un tema).
        Assert.Contains(
            question.GetForeignKeys(),
            fk => fk.PrincipalEntityType.ClrType == typeof(Topic));

        // QuestionTrueFalse -> Question (relación uno a uno con clave compartida).
        var trueFalseForeignKey = Assert.Single(trueFalse.GetForeignKeys());

        Assert.Equal(typeof(Question), trueFalseForeignKey.PrincipalEntityType.ClrType);
        Assert.Equal(
            nameof(QuestionTrueFalse.QuestionId),
            trueFalseForeignKey.Properties.Single().Name);
    }


    [Fact]
    public void QuestionCollections_ShouldUsePrivateBackingFields()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var question = context.Model.FindEntityType(typeof(Question));

        Assert.NotNull(question);

        Assert.Equal(
            "_options",
            question.FindNavigation(nameof(Question.Options))?.FieldInfo?.Name);

        Assert.Equal(
            "_matchPairs",
            question.FindNavigation(nameof(Question.MatchPairs))?.FieldInfo?.Name);

        Assert.Equal(
            "_blanks",
            question.FindNavigation(nameof(Question.Blanks))?.FieldInfo?.Name);

        Assert.Equal(
            "_orderingItems",
            question.FindNavigation(nameof(Question.OrderingItems))?.FieldInfo?.Name);

        Assert.Equal(
            "_sources",
            question.FindNavigation(nameof(Question.Sources))?.FieldInfo?.Name);
    }

    [Fact]
    public void Topic_ShouldHaveUniqueFilteredIndexes()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var topic = context.Model.FindEntityType(typeof(Topic));

        Assert.NotNull(topic);

        var indexes = topic.GetIndexes()
            .Where(index => index.IsUnique)
            .ToList();

        Assert.Contains(indexes, index =>
            index.GetFilter() == "\"ParentTopicId\" IS NULL");

        Assert.Contains(indexes, index =>
            index.GetFilter() == "\"ParentTopicId\" IS NOT NULL");
    }

    [Fact]
    public void QuestionTrueFalse_ShouldUseQuestionIdAsPrimaryKey()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var entity = context.Model.FindEntityType(typeof(QuestionTrueFalse));

        Assert.NotNull(entity);

        var primaryKey = entity.FindPrimaryKey();

        Assert.NotNull(primaryKey);
        Assert.Single(primaryKey.Properties);
        Assert.Equal(
            nameof(QuestionTrueFalse.QuestionId),
            primaryKey.Properties[0].Name);
    }

    [Fact]
    public void QuestionOption_ShouldHaveUniquePositionPerQuestion()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var entity = context.Model.FindEntityType(typeof(QuestionOption));

        Assert.NotNull(entity);

        Assert.Contains(entity.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Select(p => p.Name)
                .SequenceEqual(new[]
                {
                    nameof(QuestionOption.QuestionId),
                    nameof(QuestionOption.Position)
                }));
    }

    [Fact]
    public void Entities_ShouldHaveExpectedCheckConstraints()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var expectedConstraints = new Dictionary<string, string[]>
        {
            ["question_options"] =
            [
                "ck_question_options_position_non_negative"
            ],
            ["question_match_pairs"] =
            [
                "ck_question_match_pairs_position_non_negative"
            ],
            ["question_blanks"] =
            [
                "ck_question_blanks_position_non_negative"
            ],
            ["question_ordering_items"] =
            [
                "ck_question_ordering_items_correct_position_non_negative"
            ],
            ["questions"] =
            [
                "ck_questions_default_points_positive"
            ],
            ["question_sources"] =
            [
                "ck_question_sources_year_positive",
                "ck_question_sources_page_number_positive"
            ]
        };

        foreach (var (tableName, constraintNames) in expectedConstraints)
        {
            var designTimeModel = context.GetService<IDesignTimeModel>().Model;

            var entity = designTimeModel.GetEntityTypes()
                .Single(e => e.GetTableName() == tableName);

            var actualConstraints = entity.GetCheckConstraints()
                .Select(c => c.Name)
                .ToHashSet();

            foreach (var constraintName in constraintNames)
            {
                Assert.Contains(constraintName, actualConstraints);
            }
        }
    }

    [Fact]
    public void QuestionTrueFalse_ShouldHaveCascadeDeleteBehavior()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=gsi_study;Username=gsi_user;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var entity = context.Model.FindEntityType(typeof(QuestionTrueFalse));

        Assert.NotNull(entity);

        var foreignKey = Assert.Single(entity.GetForeignKeys());

        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    /*[Fact]
    public void Model_ShouldDisplayConfiguredIndexes()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql("Host=localhost;Database=gsi_test;Username=test;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var designModel = context
            .GetService<IDesignTimeModel>()
            .Model;

        foreach (var entityType in designModel.GetEntityTypes())
        {
            foreach (var index in entityType.GetIndexes())
            {
                var properties = string.Join(
                    ", ",
                    index.Properties.Select(p => p.Name));

                Console.WriteLine(
                    $"{entityType.GetTableName()}: " +
                    $"[{properties}] - Unique: {index.IsUnique}");
            }
        }
    }*/

    [Fact]
    public void QuestionBlankAcceptedAnswer_ShouldHaveOnlyOneForeignKeyToBlank()
    {
        var options = new DbContextOptionsBuilder<GsiDbContext>()
            .UseNpgsql("Host=localhost;Database=gsi_test;Username=test;Password=test")
            .Options;

        using var context = new GsiDbContext(options);

        var entityType = context.Model
            .FindEntityType(typeof(QuestionBlankAcceptedAnswer));

        Assert.NotNull(entityType);

        var foreignKeys = entityType.GetForeignKeys()
            .Where(fk => fk.PrincipalEntityType.ClrType == typeof(QuestionBlank))
            .ToList();

        var foreignKey = Assert.Single(foreignKeys);

        Assert.Equal(
            nameof(QuestionBlankAcceptedAnswer.BlankId),
            Assert.Single(foreignKey.Properties).Name);

        Assert.Equal(
            nameof(QuestionBlankAcceptedAnswer.Blank),
            foreignKey.DependentToPrincipal?.Name);
    }

}
