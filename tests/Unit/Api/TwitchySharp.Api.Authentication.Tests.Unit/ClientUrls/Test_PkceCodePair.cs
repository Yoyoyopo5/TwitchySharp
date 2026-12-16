using TwitchySharp.Api.Authentication;

namespace TwitchySharp.Api.Tests.Unit.Authorization;

public class Test_PkceCodePair
{
    [Fact]
    public void FromVerifier_MatchesTwitchDocsExample()
    {
        PkceCodePair pair = PkceCodePair.FromVerifier("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk");
        Assert.Equal("E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM", pair.Challenge);
    }

    [Fact]
    public void Generate_ProducesValidUniquePairs()
    {
        PkceCodePair a = PkceCodePair.Generate();
        PkceCodePair b = PkceCodePair.Generate();

        Assert.Equal(64, a.Verifier.Length);
        Assert.Equal(43, a.Challenge.Length);
        Assert.NotEqual(a.Verifier, b.Verifier);
        Assert.Equal(PkceCodePair.FromVerifier(a.Verifier).Challenge, a.Challenge);
        Assert.All(a.Verifier, c => Assert.True(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~'));
    }

    [Theory]
    [InlineData(43)]
    [InlineData(128)]
    public void Generate_BoundaryLengths_Succeed(int length)
        => Assert.Equal(length, PkceCodePair.Generate(length).Verifier.Length);

    [Theory]
    [InlineData(42)]
    [InlineData(129)]
    public void Generate_OutOfRangeLength_Throws(int length)
        => Assert.Throws<ArgumentOutOfRangeException>(() => PkceCodePair.Generate(length));

    [Fact]
    public void FromVerifier_InvalidCharacters_Throws()
        => Assert.Throws<ArgumentException>(() => PkceCodePair.FromVerifier(new string('a', 42) + "!"));

    [Fact]
    public void FromVerifier_TooShort_Throws()
        => Assert.Throws<ArgumentException>(() => PkceCodePair.FromVerifier("short"));
}
