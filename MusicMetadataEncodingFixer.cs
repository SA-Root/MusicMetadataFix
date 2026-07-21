using ATL;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicMetadataFix;

internal class MusicMetadataEncodingFixer
{
    public static void Run()
    {
        //Console.Write("Folder: ");
        //var path = Console.ReadLine().Trim("\"").ToString();

        //try
        //{
        //    var music = Directory.GetFiles(path);
        //    foreach (var f in music)
        //    {
        //        var fileName = Path.GetFileName(f);
        //        var track = new Track(f);
        //        //track.Save();

        //        var bAlbum = Encoding.Default.GetBytes(track.Album);
        //        var utf8 = Encoding.UTF8.GetString(bAlbum);
        //        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        //        var jis = Encoding.GetEncoding("shift_jis").GetString(bAlbum);

        //        Console.WriteLine($"Fixed: {fileName}");
        //    }
        //}
        //catch (Exception e)
        //{
        //    Console.WriteLine($"{e.Message}");
        //}
    }
}
