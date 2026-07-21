using ATL;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicMetadataFix;

internal class QQMusicMetadataFixer
{
    public static void Run()
    {
        Console.WriteLine("Fix QQMusic errornous metadata");

        Console.Write("Album: ");
        var album = Console.ReadLine();

        Console.Write("Year: ");
        if (!int.TryParse(Console.ReadLine(), out var year))
        {
            year = DateTime.Now.Year;
        }

        Console.Write("Folder: ");
        var path = Console.ReadLine().Trim("\"").ToString();

        try
        {
            var music = Directory.GetFiles(path);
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
                    Year = year,
                    Artist = artist,
                    Album = album,
                };
                track.Save();

                Console.WriteLine($"Fixed: {fileName}");
                Console.WriteLine($"\tYear: {year}, Title: {title}, Artist: {artist}");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e.Message}");
        }
    }
}
