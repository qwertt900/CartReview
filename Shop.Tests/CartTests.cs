using Shop;
using Xunit;

public sealed class CartTests
{
    [Fact]
    public void Remove_RecalculatesTotal()
    {
        var cart = new Cart();
        cart.Add(1, 120m);
        cart.Add(2, 80m);
        cart.Remove(1);
        Assert.Equal(80m, cart.Total);
    }
    public void Remove(int id)
    {
        if (items.Remove(id))
        {
            Total = items.Values.Sum();
        }
    }
}
