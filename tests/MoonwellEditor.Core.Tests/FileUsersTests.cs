using System.Text;
using System.Text.Json;
using Moonwell.MapFiles;
using MoonwellEditor.Files;
using War3Net.Build.Audio;
using War3Net.Build.Extensions;
using War3Net.Build.Info;

namespace MoonwellEditor.Core.Tests;

/// <summary>What of a map names its imported files, and follows them.</summary>
public sealed class FileUsersTests
{
    private const string Icon = @"war3mapImported\BTNSword.blp";

    [Fact]
    public async Task An_object_follows_its_files_in_one_undo()
    {
        using var map = await ScriptedMap.Open();
        await Import(map, (Icon, "icon"), (@"war3mapImported\Ship.mdx", "model"), (@"war3mapImported\Ship_Portrait.mdx", "model"));
        await SetUnit(map, ("uico", Icon), ("umdl", "war3mapImported/Ship.mdl"));

        Assert.Equal(["object h000 Icon - Game Interface"], await Uses(map, Icon));
        Assert.Equal(["object h000 Model File"], await Uses(map, @"war3mapImported\Ship.mdx"));
        Assert.Equal(["object h000 Model File"], await Uses(map, @"war3mapImported\Ship_Portrait.mdx"));

        Assert.Empty(await Move(map, (Icon, @"Icons\BTNBlade.dds"), (@"war3mapImported\Ship.mdx", @"units\Boat.mdx")));

        Assert.Equal((@"Icons\BTNBlade.dds", "units/Boat.mdl"), (await Field(map, "uico"), await Field(map, "umdl")));
        Assert.Equal(["object h000 Icon - Game Interface"], await Uses(map, @"Icons\BTNBlade.dds"));
        await map.Page.Ask("map.undo");
        Assert.Equal((Icon, "war3mapImported/Ship.mdl"), (await Field(map, "uico"), await Field(map, "umdl")));
        await map.Page.Ask("map.redo");
        Assert.Equal((@"Icons\BTNBlade.dds", "units/Boat.mdl"), (await Field(map, "uico"), await Field(map, "umdl")));

        // What it names is gone then: only its user can say what it is to have.
        await map.Page.Ask("imports.remove", new { paths = new[] { @"units\Boat.mdx" } });
        Assert.Equal("units/Boat.mdl", await Field(map, "umdl"));
    }

    [Fact]
    public async Task A_file_for_one_graphics_mode_leaves_its_name_to_the_other()
    {
        using var map = await ScriptedMap.Open();
        await Import(map, (Icon, "icon"), (@"_HD.w3mod\" + Icon, "icon in Reforged"));
        await SetUnit(map, ("uico", Icon));

        Assert.Empty(await Move(map, (@"_HD.w3mod\" + Icon, @"_HD.w3mod\Icons\BTNSword.blp")));
        Assert.Equal(Icon, await Field(map, "uico"));

        Assert.Empty(await Move(map, (Icon, @"Icons\BTNSword.blp")));
        Assert.Equal(@"Icons\BTNSword.blp", await Field(map, "uico"));
    }

    [Fact]
    public async Task A_light_follows_its_model_and_goes_off_without_it()
    {
        const string Other = "we-lights/079d2a69-355a-4d2d-ba0a-fe2ce2e17f10.mdl";
        using var map = await ScriptedMap.Open();
        await map.Page.Ask("light.import", new { kind = "terrain", path = Fixtures.PathOf("we-lights/classic.mdl") });
        await map.Save();
        var path = LightFile.Read(map.OnDisk.Read(LightFile.FileName)!).TerrainModelPath;
        Assert.Equal(["light Light for the terrain"], await Uses(map, path));

        Assert.Empty(await Move(map, (path, @"lights\Evening.mdl")));
        Assert.Equal("", await map.Save());

        Assert.Equal(@"lights\Evening.mdl", LightFile.Read(map.OnDisk.Read(LightFile.FileName)!).TerrainModelPath);
        Assert.Equal(Fixtures.Bytes("we-lights/classic.mdl"), map.OnDisk.Read(@"lights\Evening.mdl"));
        Assert.Null(map.OnDisk.Read(path));
        Assert.Contains(@"SetDayNightModels(""lights\\Evening.mdl""", map.Script);
        Assert.Equal([@"lights\Evening.mdl"], ImportList.Paths(map.OnDisk.Read(ImportList.FileName)));

        await map.Page.Ask("imports.add", new { files = new[] { new { path = @"lights\Evening.mdl", source = Fixtures.PathOf(Other) } }, replace = true });
        await map.Save();
        Assert.Equal(Fixtures.Bytes(Other), map.OnDisk.Read(@"lights\Evening.mdl"));

        await map.Page.Ask("imports.remove", new { paths = new[] { @"lights\Evening.mdl" } });
        Assert.False(await IsOn());
        await map.Save();
        Assert.Null(map.OnDisk.Read(@"lights\Evening.mdl"));
        Assert.Empty(ImportList.Paths(map.OnDisk.Read(ImportList.FileName)));
        await map.Page.Ask("map.undo");
        Assert.True(await IsOn());

        async Task<bool> IsOn() =>
            (await map.Page.Ask("light.lights", new { mode = "sd" })).GetProperty("terrain").GetProperty("own").GetBoolean();
    }

    [Fact]
    public async Task Sounds_and_the_loading_screen_follow_down_to_the_script()
    {
        using var map = await ScriptedMap.Open();
        map.OnDisk.Write(
        [
            (MapSounds.FileName, Written(writer => writer.Write(new MapSounds(MapSoundsFormatVersion.v3)
            {
                Sounds =
                {
                    new Sound { Name = "gg_snd_Horn", FilePath = "war3mapImported/Horn.wav", EaxSetting = "", SoundName = "" },
                    new Sound { Name = "gg_snd_Theme", FilePath = @"war3mapImported\Theme.mp3", EaxSetting = "", SoundName = "", Flags = SoundFlags.Music },
                    new Sound { Name = "gg_snd_Lost", FilePath = @"war3mapImported\Lost.wav", EaxSetting = "", SoundName = "" },
                },
            }))),
            ("war3map.lua", Encoding.UTF8.GetBytes(map.Script + """

                function InitSounds()
                gg_snd_Horn = CreateSound("war3mapImported/Horn.wav", false, false, false, 0, 0, "")
                gg_snd_Theme = "war3mapImported\\Theme.mp3"
                end
                """)),
            (MapInfo.FileName, Changed(map.OnDisk.Read(MapInfo.FileName)!, info => info.LoadingScreenPath = @"war3mapImported\Loading.mdx")),
        ]);
        await map.Reopen();
        await Import(
            map, (@"war3mapImported\Horn.wav", ""), (@"war3mapImported\Theme.mp3", ""), (@"war3mapImported\Lost.wav", ""), (@"war3mapImported\Loading.mdx", ""));

        Assert.Equal(["sound Horn"], await Uses(map, @"war3mapImported\Horn.wav"));
        Assert.Equal(["screen Loading screen"], await Uses(map, @"war3mapImported\Loading.mdx"));

        Assert.Empty(await Move(
            map,
            (@"war3mapImported\Horn.wav", @"Sound\Horn.wav"),
            (@"war3mapImported\Theme.mp3", @"Sound\Theme.mp3"),
            (@"war3mapImported\Lost.wav", @"Sound\Lost.wav"),
            (@"war3mapImported\Loading.mdx", @"Loading.mdx")));
        var note = await map.Save();

        Assert.Contains("gg_snd_Horn = CreateSound(\"Sound/Horn.wav\", false", map.Script);
        Assert.Contains(@"gg_snd_Theme = ""Sound\\Theme.mp3""", map.Script);
        Assert.Contains("gg_snd_Lost", note);
        using var reader = new BinaryReader(new MemoryStream(map.OnDisk.Read(MapSounds.FileName)!));
        Assert.Equal(["Sound/Horn.wav", @"Sound\Theme.mp3", @"Sound\Lost.wav"], reader.ReadMapSounds().Sounds.Select(sound => sound.FilePath));
        Assert.Equal("Loading.mdx", Info(map).LoadingScreenPath);

        await map.Page.Ask("map.undo");
        await map.Save();
        Assert.Contains("gg_snd_Horn = CreateSound(\"war3mapImported/Horn.wav\", false", map.Script);
        Assert.Equal(@"war3mapImported\Loading.mdx", Info(map).LoadingScreenPath);
    }

    [Fact]
    public async Task What_does_not_follow_a_file_is_told()
    {
        using var map = await ScriptedMap.Open();
        map.OnDisk.Write([("war3mapSkin.txt", Encoding.UTF8.GetBytes("[FrameDef]\r\nGOLD=Gold\r\n[CustomSkin]\r\nGoldIcon=war3mapImported\\Hull.blp\r\n"))]);
        await map.Reopen();
        await Import(map, (@"war3mapImported\Hull.blp", "x"), ("Ship.mdx", "\0\0\0war3mapImported\\Hull.tga\0\0\0"), ("readme.txt", "none"));

        Assert.Equal(["file Ship.mdx", "file war3mapSkin.txt"], await Uses(map, @"war3mapImported\Hull.blp"));
        Assert.Empty(await Uses(map, "readme.txt"));
        Assert.Equal(["file Ship.mdx", "file war3mapSkin.txt"], await Move(map, (@"war3mapImported\Hull.blp", @"Textures\Hull.blp")));
        Assert.Empty(await Uses(map, @"Textures\Hull.blp"));
    }

    [InstallFact]
    public async Task Triggers_follow_in_their_values_and_not_in_what_the_user_wrote()
    {
        using var files = TempMap.OfArchive("we-heavy-archive/ObjectEditorTest.w3x");
        using var page = new Page(Page.OfInstall);
        await page.Core.Start();
        await page.Ask("map.open", new { path = files.Map });
        await Import(page, (@"war3mapImported\Fire.mdx", "x"), (@"Units\Human\Footman\Footman.mdx", "x"));
        var trigger = (await page.Ask("triggers.add", new { kind = "trigger", parent = 0 })).GetInt32();
        await page.Ask("triggers.addFunction", new { trigger, place = new { }, kind = "action", name = "AddSpecialEffectLocBJ" });
        await page.Ask("triggers.setPoint", new { trigger, path = "0/p0", x = 0, y = 0 });
        await page.Ask("triggers.setParameter", new { trigger, path = "0/p1", kind = "value", value = @"war3mapImported\Fire.mdl" });
        await page.Ask("triggers.addVariable", new
        {
            parent = 0, variable = new { name = "Fire", type = "string", isArray = false, size = 0, initial = @"war3mapImported\Fire.mdl" },
        });
        await page.Ask("triggers.setHeader", new { comment = "", code = "-- \"war3mapImported\\\\Fire.mdx\"" });
        await page.Ask("map.save");

        var name = (await page.Ask("triggers.trigger", new { id = trigger })).GetProperty("name").GetString();
        Assert.Equal([$"trigger {name}", "variable Fire", "script "], await Uses(page, @"war3mapImported\Fire.mdx"));
        Assert.True((await page.Ask("imports.uses", new { paths = new[] { @"Units\Human\Footman\Footman.mdx" } }))[0].GetProperty("ofGame").GetBoolean());

        Assert.Equal(["script "], await Move(page, (@"war3mapImported\Fire.mdx", @"Flames.mdx")));
        await page.Ask("map.save");
        Assert.Contains("Flames.mdl", Script());
        Assert.DoesNotContain("Fire.mdl", Script());

        // A map whose triggers are not looked at follows as well.
        await page.Ask("map.open", new { path = files.Map });
        Assert.Empty(await Move(page, ("Flames.mdx", @"fx\Flames.mdx")));
        Assert.Equal("", (await page.Ask("map.save")).GetProperty("note").GetString());
        Assert.Contains(@"""fx\\Flames.mdl""", Script());
        await page.Ask("map.undo");
        await page.Ask("map.save");
        Assert.DoesNotContain(@"fx\\", Script());

        string Script() => Encoding.UTF8.GetString(MapStore.Open(files.Map).Read("war3map.lua")!);
    }

    private static Task Import(ScriptedMap map, params (string Path, string Text)[] files) => Import(map.Page, files);

    private static async Task Import(Page page, params (string Path, string Text)[] files)
    {
        var given = new List<object>();
        foreach (var (path, text) in files)
        {
            var bytes = Convert.ToBase64String(Encoding.Latin1.GetBytes(text));
            given.Add(new { path, upload = (await page.Ask("imports.upload", new { bytes })).GetInt32() });
        }

        Assert.Equal(files.Length, (await page.Ask("imports.add", new { files = given })).GetProperty("added").GetArrayLength());
    }

    private static Task<List<string>> Uses(ScriptedMap map, string path) => Uses(map.Page, path);

    private static async Task<List<string>> Uses(Page page, string path) =>
        Shown((await page.Ask("imports.uses", new { paths = new[] { path } }))[0].GetProperty("uses"));

    private static Task<List<string>> Move(ScriptedMap map, params (string Path, string To)[] files) => Move(map.Page, files);

    private static async Task<List<string>> Move(Page page, params (string Path, string To)[] files) => Shown((await page.Ask(
        "imports.move",
        new
        {
            files = files.Select(file => new { path = file.Path, name = file.To.Replace(@"_HD.w3mod\", "", StringComparison.Ordinal) }),
        })).GetProperty("behind"));

    private static List<string> Shown(JsonElement uses) =>
    [
        .. uses.EnumerateArray().Select(use =>
        {
            var (user, name, field) = (Text("user"), Text("name"), Text("field"));
            return user == "object" ? $"{user} {Text("id")} {field}" : $"{user} {name}";

            string Text(string of) => use.GetProperty(of).GetString()!;
        }),
    ];

    private static async Task SetUnit(ScriptedMap map, params (string Field, string Value)[] values)
    {
        Assert.Equal("h000", (await map.Page.Ask("objects.create", new { kind = "unit", baseId = "hfoo", id = "h000" })).GetString());
        await map.Page.Ask("objects.set", new
        {
            kind = "unit", id = "h000", values = values.Select(each => new { field = each.Field, level = 0, value = each.Value }),
        });
    }

    private static async Task<string> Field(ScriptedMap map, string field) =>
        (await map.Page.Ask("objects.object", new { kind = "unit", id = "h000" })).GetProperty("fields").EnumerateArray()
            .Single(each => each.GetProperty("id").GetString() == field).GetProperty("value").GetString()!;

    private static MapInfo Info(ScriptedMap map)
    {
        using var reader = new BinaryReader(new MemoryStream(map.OnDisk.Read(MapInfo.FileName)!));
        return reader.ReadMapInfo();
    }

    private static byte[] Changed(byte[] bytes, Action<MapInfo> change)
    {
        using var reader = new BinaryReader(new MemoryStream(bytes));
        var info = reader.ReadMapInfo();
        change(info);
        return Written(writer => writer.Write(info));
    }

    private static byte[] Written(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream))
        {
            write(writer);
        }

        return stream.ToArray();
    }
}
