using BeNGy.Mac.Services;
using BeNGy.Services.Interfaces;

namespace BeNGy.Mac.Tests;

public class MacKeyCodesTests
{
    public static TheoryData<HotkeyKey> EveryKey =>
        new(Enum.GetValues<HotkeyKey>().Where(k => k != HotkeyKey.None));

    [Theory]
    [MemberData(nameof(EveryKey))]
    public void Every_key_the_settings_offer_has_a_mac_key_code(HotkeyKey key)
    {
        Assert.NotNull(MacKeyCodes.ToKeyCode(key));
    }

    [Fact]
    public void No_two_keys_share_a_key_code()
    {
        var codes = Enum.GetValues<HotkeyKey>().Where(k => k != HotkeyKey.None).Select(MacKeyCodes.ToKeyCode).ToList();
        Assert.Equal(codes.Count, codes.Distinct().Count());
    }

    [Theory]
    [InlineData(HotkeyKey.A, 0x00u)]
    [InlineData(HotkeyKey.B, 0x0Bu)] // the default hotkey's key
    [InlineData(HotkeyKey.D0, 0x1Du)]
    [InlineData(HotkeyKey.F1, 0x7Au)]
    [InlineData(HotkeyKey.Space, 0x31u)]
    [InlineData(HotkeyKey.Up, 0x7Eu)]
    public void Keys_map_to_carbon_kVK_codes(HotkeyKey key, uint expected)
    {
        Assert.Equal(expected, MacKeyCodes.ToKeyCode(key));
    }

    [Fact]
    public void None_has_no_key_code()
    {
        Assert.Null(MacKeyCodes.ToKeyCode(HotkeyKey.None));
    }

    [Theory]
    [InlineData(HotkeyModifiers.None, 0u)]
    [InlineData(HotkeyModifiers.Win, 0x100u)]                             // Command
    [InlineData(HotkeyModifiers.Shift, 0x200u)]
    [InlineData(HotkeyModifiers.Alt, 0x800u)]                             // Option
    [InlineData(HotkeyModifiers.Control, 0x1000u)]
    [InlineData(HotkeyModifiers.Control | HotkeyModifiers.Shift, 0x1200u)] // the default hotkey
    public void Modifiers_map_to_carbon_bits(HotkeyModifiers modifiers, uint expected)
    {
        Assert.Equal(expected, MacKeyCodes.ToCarbonModifiers(modifiers));
    }
}
