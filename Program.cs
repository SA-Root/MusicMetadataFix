using ATL;

var album = "朔望凝待之庭 Where Roads Are Pledged to Cross";

try
{
    var music = Directory.GetFiles(@"F:\tmp\OST32");
    foreach (var f in music)
    {
        var fileName = Path.GetFileName(f);
        var s = fileName.IndexOf(" - ") + 3;
        var e = fileName.IndexOf("[mqms2]");

        var title = fileName[s..e].Trim();
        var artist = fileName[..fileName.IndexOf(" - ")].Trim();

        var track = new Track(f)
        {
            Title = title,
            Year = 2026,
            Artist = artist,
            Album = album
        };
        track.Save();

        Console.WriteLine($"Title: {title}, Artist: {artist}");
    }
}
catch (Exception e)
{
    Console.WriteLine($"{e.Message}");
}