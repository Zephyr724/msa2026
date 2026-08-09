using Kiwimpact.Api.Security;

namespace Kiwimpact.UnitTests.Api;

public sealed class FrontendAccountLinkBuilderTests
{
    [Theory]
    [InlineData("https://kiwimpact.nz", true)]
    [InlineData("https://app.kiwimpact.nz/", true)]
    [InlineData("http://kiwimpact.nz", false)]
    [InlineData("https://localhost:8080", false)]
    [InlineData("https://app.example.test", false)]
    [InlineData("https://user@app.kiwimpact.nz", false)]
    [InlineData("https://app.kiwimpact.nz/path", false)]
    [InlineData("https://app.kiwimpact.nz?next=other", false)]
    [InlineData("https://app.kiwimpact.nz#fragment", false)]
    public void ProductionBaseUrlValidationRequiresPublicHttpsOrigin(
        string value,
        bool expected)
    {
        Assert.Equal(
            expected,
            FrontendAccountLinkBuilder.HasValidProductionBaseUrl(value));
    }

    [Fact]
    public void BuildWithoutQuery_DoesNotAppendEmptyQuestionMark()
    {
        var link = FrontendAccountLinkBuilder.Build(
            "https://app.example.test/",
            "/passport");

        Assert.Equal("https://app.example.test/passport", link);
    }

    [Fact]
    public void Build_PercentEncodesReservedTokenCharacters()
    {
        var link = FrontendAccountLinkBuilder.Build(
            "http://localhost:5173/",
            "/confirm-email",
            ("userId", "member-id"),
            ("token", "abc+/="));

        Assert.Equal(
            "http://localhost:5173/confirm-email?userId=member-id&token=abc%2B%2F%3D",
            link);
    }
}
