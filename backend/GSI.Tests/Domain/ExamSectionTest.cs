
using GSI.Domain.Common;
using GSI.Domain.Entities;

namespace GSI.Tests.Domain;

public class ExamSectionTests
{
    [Fact]
    public void AddSection_ValidData_CreatesSection()
    {
        var exam = new Exam("Simulacro GSI A2");

        var section = exam.AddSection(
            "Bloque I",
            "Organización del Estado");

        Assert.NotEqual(Guid.Empty, section.Id);
        Assert.Equal(exam.Id, section.ExamId);
        Assert.Equal("Bloque I", section.Name);
        Assert.Equal("Organización del Estado", section.Description);
        Assert.Equal(0, section.Position);
        Assert.Single(exam.Sections);
    }

    [Fact]
    public void AddSection_WithoutDescription_UsesNull()
    {
        var exam = new Exam("Simulacro");

        var section = exam.AddSection("Bloque I");

        Assert.Null(section.Description);
    }

    [Fact]
    public void AddSection_WithoutPosition_AddsAtEnd()
    {
        var exam = new Exam("Simulacro");

        exam.AddSection("Bloque I");
        exam.AddSection("Bloque II");
        var third = exam.AddSection("Supuestos");

        Assert.Equal(2, third.Position);
    }

    [Fact]
    public void AddSection_AtExistingPosition_ShiftsOtherSections()
    {
        var exam = new Exam("Simulacro");

        var first = exam.AddSection("Bloque I");
        var second = exam.AddSection("Bloque II");
        var third = exam.AddSection("Supuestos");

        var inserted = exam.AddSection("Nuevo bloque", position: 1);

        Assert.Equal(0, first.Position);
        Assert.Equal(1, inserted.Position);
        Assert.Equal(2, second.Position);
        Assert.Equal(3, third.Position);
    }

    [Fact]
    public void AddSection_PositionBeyondEnd_ThrowsDomainException()
    {
        var exam = new Exam("Simulacro");

        exam.AddSection("Bloque I");

        Assert.Throws<DomainException>(
            () => exam.AddSection("Bloque II", position: 2));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddSection_InvalidName_ThrowsDomainException(string name)
    {
        var exam = new Exam("Simulacro");

        Assert.Throws<DomainException>(
            () => exam.AddSection(name));
    }

    [Fact]
    public void AddSection_NegativePosition_ThrowsDomainException()
    {
        var exam = new Exam("Simulacro");

        Assert.Throws<DomainException>(
            () => exam.AddSection("Bloque I", position: -1));
    }

    [Fact]
    public void UpdateSection_ValidData_UpdatesSection()
    {
        var exam = new Exam("Simulacro");
        var section = exam.AddSection("Bloque I");

        exam.UpdateSection(
            section.Id,
            "Parte general",
            "Contenido actualizado");

        Assert.Equal("Parte general", section.Name);
        Assert.Equal("Contenido actualizado", section.Description);
    }

    [Fact]
    public void UpdateSection_EmptyDescription_NormalizesToNull()
    {
        var exam = new Exam("Simulacro");
        var section = exam.AddSection("Bloque I", "Descripción");

        exam.UpdateSection(section.Id, "Bloque I", "  ");

        Assert.Null(section.Description);
    }

    [Fact]
    public void UpdateSection_InvalidId_ThrowsDomainException()
    {
        var exam = new Exam("Simulacro");

        Assert.Throws<DomainException>(
            () => exam.UpdateSection(
                Guid.NewGuid(),
                "Bloque I"));
    }

    [Fact]
    public void RemoveSection_RemovesSectionAndShiftsRemainingSections()
    {
        var exam = new Exam("Simulacro");

        exam.AddSection("Bloque I");
        var second = exam.AddSection("Bloque II");
        var third = exam.AddSection("Supuestos");

        exam.RemoveSection(second.Id);

        Assert.Equal(2, exam.Sections.Count);
        Assert.Equal(0, exam.Sections.Single(s => s.Name == "Bloque I").Position);
        Assert.Equal(1, third.Position);
    }

    [Fact]
    public void RemoveSection_InvalidId_ThrowsDomainException()
    {
        var exam = new Exam("Simulacro");

        Assert.Throws<DomainException>(
            () => exam.RemoveSection(Guid.NewGuid()));
    }

    [Fact]
    public void MoveSection_ToEarlierPosition_ShiftsInterveningSections()
    {
        var exam = new Exam("Simulacro");

        var first = exam.AddSection("Bloque I");
        var second = exam.AddSection("Bloque II");
        var third = exam.AddSection("Supuestos");

        exam.MoveSection(third.Id, 0);

        Assert.Equal(0, third.Position);
        Assert.Equal(1, first.Position);
        Assert.Equal(2, second.Position);
    }

    [Fact]
    public void MoveSection_ToLaterPosition_ShiftsInterveningSections()
    {
        var exam = new Exam("Simulacro");

        var first = exam.AddSection("Bloque I");
        var second = exam.AddSection("Bloque II");
        var third = exam.AddSection("Supuestos");

        exam.MoveSection(first.Id, 2);

        Assert.Equal(0, second.Position);
        Assert.Equal(1, third.Position);
        Assert.Equal(2, first.Position);
    }

    [Fact]
    public void MoveSection_ToSamePosition_DoesNothing()
    {
        var exam = new Exam("Simulacro");

        var section = exam.AddSection("Bloque I");

        exam.MoveSection(section.Id, 0);

        Assert.Equal(0, section.Position);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void MoveSection_InvalidPosition_ThrowsDomainException(
        int position)
    {
        var exam = new Exam("Simulacro");

        exam.AddSection("Bloque I");
        exam.AddSection("Bloque II");

        var section = exam.Sections.First();

        Assert.Throws<DomainException>(
            () => exam.MoveSection(section.Id, position));
    }

    [Fact]
    public void MoveSection_InvalidId_ThrowsDomainException()
    {
        var exam = new Exam("Simulacro");

        exam.AddSection("Bloque I");

        Assert.Throws<DomainException>(
            () => exam.MoveSection(Guid.NewGuid(), 0));
    }
}
