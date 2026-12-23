namespace MoonwellEditor.MapScript.Tests;

public sealed class TriggerNamesTests
{
    [Fact]
    public void Names_become_identifiers()
    {
        Assert.Equal("gg_unit_hfoo_0001", TriggerNames.Unit("hfoo", 1));
        Assert.Equal("gg_item_ratf_0012", TriggerNames.Item("ratf", 12));
        Assert.Equal("gg_dest_LTlt_0004", TriggerNames.Destructable("LTlt", 4));
        Assert.Equal("gg_rct_Spawn_Point", TriggerNames.Region("Spawn Point"));
        Assert.Equal("gg_cam_Intro", TriggerNames.Camera("Intro"));
        Assert.Equal("gg_trg_Melee_Initialization", TriggerNames.Trigger("Melee Initialization"));
    }

    // World Editor counts the bytes of UTF-8, and drops spaces at the end. The editor before this one had another rule for
    // regions than for triggers, so a trigger used a region's name that the script did not have.
    [Theory]
    [InlineData("Dragon's Lair ", "Dragon_s_Lair")]
    [InlineData("Région", "R__gion")]
    [InlineData("Café", "Caf__")]
    [InlineData("  Lead", "__Lead")]
    [InlineData("100% -> go", "100_____go")]
    [InlineData("东", "___")]
    [InlineData("🐉x", "____x")]
    public void A_name_has_an_underscore_for_each_byte_of_what_a_script_cannot_have(string name, string expected) =>
        Assert.Equal(expected, TriggerNames.Identifier(name));
}
