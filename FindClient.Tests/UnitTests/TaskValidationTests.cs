using Xunit;
using FluentAssertions;

namespace FindClient.Tests.UnitTests;

public class TaskValidationTests
{
    [Theory]
    [InlineData("Valid Title", true)]
    [InlineData("ab", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void TaskTitle_Validation(string? title, bool shouldBeValid)
    {
        var isValid = !string.IsNullOrWhiteSpace(title) && title.Length >= 3;
        isValid.Should().Be(shouldBeValid);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    [InlineData(0, false)]
    [InlineData(6, false)]
    public void Priority_Validation(int priority, bool shouldBeValid)
    {
        var isValid = priority >= 1 && priority <= 5;
        isValid.Should().Be(shouldBeValid);
    }
}
