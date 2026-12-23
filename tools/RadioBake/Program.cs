// Render the same frames and block boundaries as the Windows waveOut device.
// Only the build machine needs .NET. macOS decodes the packaged stereo AAC.
using System;
using System.IO;
using System.Diagnostics;
using Moonleaf;

foreach (string input in Directory.GetFiles(args[0], "*", SearchOption.AllDirectories))
{
    if (Path.GetExtension(input) is not (".mid" or ".wav")) continue;
    string target = Path.ChangeExtension(Path.Combine(args[1], Path.GetRelativePath(args[0], input)), ".m4a");
    Directory.CreateDirectory(Path.GetDirectoryName(target));
    string wav = Path.ChangeExtension(target, ".wav");
    var song = new Score(input);
    var orchestra = new Orchestra(song);
    using (var writer = new BinaryWriter(File.Create(wav)))
    {
        int size = checked(song.Frames * 4);
        writer.Write("RIFF"u8);
        writer.Write(size + 36);
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)2);
        writer.Write(Score.Rate);
        writer.Write(Score.Rate * 4);
        writer.Write((short)4);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(size);
        var samples = new short[2400];
        while (orchestra.Position < song.Frames)
        {
            int frames = orchestra.Render(samples, 0.5f);
            writer.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(samples.AsSpan(0, frames * 2)));
        }
    }
    var convert = new ProcessStartInfo("/usr/bin/afconvert") {
        ArgumentList = { "-f", "m4af", "-d", "aac ", "-b", "128000", wav, target }
    };
    using var job = Process.Start(convert);
    job.WaitForExit();
    if (job.ExitCode != 0) throw new IOException("Cannot encode " + input);
    File.Delete(wav);
    Console.WriteLine($"{input}  {song.Frames / (double)Score.Rate:F1}s");
}
