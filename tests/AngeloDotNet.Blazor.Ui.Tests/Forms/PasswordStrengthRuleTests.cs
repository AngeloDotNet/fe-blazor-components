using AngeloDotNet.Blazor.Ui.Forms;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test della regola di forza della password: livelli ai confini di lunghezza e varietà.
/// </summary>
public sealed class PasswordStrengthRuleTests
{
    [Theory]
    [InlineData(null, "None")]
    [InlineData("", "None")]
    [InlineData("abc", "Weak")]
    [InlineData("abcdefgh", "Weak")]
    [InlineData("abcdefg1", "Fair")]
    [InlineData("abcdefghijk1", "Good")]
    [InlineData("Abcdefg1", "Good")]
    [InlineData("Abcdefghijk1", "Strong")]
    [InlineData("Abc1!defghij", "Strong")]
    public void Level_depends_on_length_and_character_variety(string? password, string expected) =>
        Assert.Equal(expected, PasswordStrengthRule.Evaluate(password).ToString());

    [Fact]
    public void A_long_password_with_one_character_class_is_still_weak() =>
        Assert.Equal(PasswordStrengthRule.Level.Weak, PasswordStrengthRule.Evaluate(new string('a', 30)));
}
