using Shop;
using Xunit;

public sealed class ProductNameTests
{
    [Fact]
    public void Normalize_TrimsOuterSpaces()
    {
        Assert.Equal("Смесь цементная",
            ProductName.Normalize("  Смесь цементная  "));
    }
}
