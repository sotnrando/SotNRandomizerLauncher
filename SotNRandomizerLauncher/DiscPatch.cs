using System;
using System.Buffers.Binary;
using System.Threading.Tasks;
using System.IO;
using System.Text;

namespace SotNRandomizerLauncher;

// PPF records address the raw 2352-byte BIN, including sector headers.
// Like error_recalc, fill missing XA checksums even outside patched sectors.
internal static class DiscPatch
{
    private const int SectorSize = 2352;
    private static readonly byte[] Forward = new byte[256], Back = new byte[256];
    private static readonly uint[] Edc = new uint[256];

    static DiscPatch()
    {
        // Same CD-ROM ECC/EDC tables as the randomizer's ecc-edc-recalc-js.
        for (int i = 0; i < 256; i++)
        {
            int next = (i << 1) ^ (i >= 128 ? 0x11d : 0);
            Forward[i] = (byte)next;
            Back[i ^ next] = (byte)i;
            uint crc = (uint)i;
            for (int n = 0; n < 8; n++) crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0u : 0xd8018001u);
            Edc[i] = crc;
        }
    }

    public static void CopyCue(string source, string output, string data, string audio)
    {
        if (!OperatingSystem.IsLinux())
        {
            File.Copy(source, output, true);
            return;
        }
        // The source may have been created on a case-insensitive filesystem.
        string cue = File.ReadAllText(source);
        foreach (string path in new[] { data, audio })
        {
            string name = "\"" + Path.GetFileName(path) + "\"";
            cue = cue.Replace(name, name, StringComparison.OrdinalIgnoreCase);
        }
        File.WriteAllText(output, cue);
    }

    public static void Apply(string bin, string patch, bool skin = false)
    {
        bool hasData = false;
        using (var image = File.Open(bin, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        using (var reader = new BinaryReader(File.OpenRead(patch)))
        {
            var input = reader.BaseStream;
            string magic = Encoding.ASCII.GetString(reader.ReadBytes(5));
            if (magic is not ("PPF10" or "PPF20" or "PPF30")) throw new InvalidDataException("Unknown PPF format.");
            bool wide = magic == "PPF30", undo = false, block = magic == "PPF20";
            input.Position = 56;
            if (block && reader.ReadUInt32() != image.Length) throw new InvalidDataException("PPF image size mismatch.");
            if (wide)
            {
                if (reader.ReadByte() != 0) throw new InvalidDataException("Choose a BIN patch, not a DVD patch.");
                block = reader.ReadByte() != 0;
                undo = reader.ReadByte() != 0;
                reader.ReadByte();
            }
            if (block)
            {
                image.Position = 0x9320;
                byte[] check = new byte[1024];
                image.ReadExactly(check);
                if (!reader.ReadBytes(check.Length).AsSpan().SequenceEqual(check))
                    throw new InvalidDataException("The PPF validation block does not match this game.");
            }
            Span<byte> data = stackalloc byte[255];
            while (input.Position < input.Length)
            {
                long offset = wide ? reader.ReadInt64() : reader.ReadUInt32();
                if ((uint)offset == 0x47454240) break; // optional @BEGIN_FILE_ID.DIZ trailer
                int length = reader.ReadByte();
                if (offset < 0 || offset > image.Length - length) throw new InvalidDataException("Patch record outside the game image.");
                input.ReadExactly(data[..length]);
                image.Position = offset;
                image.Write(data[..length]);
                if (undo) input.ReadExactly(data[..length]);
                if (length != 0) hasData = true;
            }
            if (!hasData) throw new InvalidDataException("The patch contains no records.");
        }
        if (skin) ModdingClient.InstallCustomSkin(bin);
        using var file = File.Open(bin, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        if (file.Length % SectorSize != 0) throw new InvalidDataException("Expected a raw 2352-byte sector BIN.");
        // Skip the PSX system area. Form 2 sectors on the original US disc have
        // empty EDC fields, so limiting correction to PPF records changes the image.
        byte[] buffer = new byte[1024 * SectorSize];
        file.Position = 16 * SectorSize;
        while (file.Position < file.Length)
        {
            int bytes = (int)Math.Min(buffer.Length, file.Length - file.Position);
            file.ReadExactly(buffer.AsSpan(0, bytes));
            Parallel.For(0, bytes / SectorSize, index => Repair(buffer.AsSpan(index * SectorSize, SectorSize)));
            file.Position -= bytes;
            file.Write(buffer, 0, bytes);
        }
    }

    internal static void Repair(Span<byte> sector)
    {
        if (sector[0] != 0 || sector[11] != 0 || sector[1..11].ContainsAnyExcept((byte)255)) return;
        bool xa = sector[15] == 2;
        if (!xa && sector[15] != 1) return;
        bool form2 = xa && (sector[18] & 32) != 0;
        if (xa) sector[16..20].CopyTo(sector[20..]);
        int stop = !xa ? 0x810 : form2 ? 0x92c : 0x818;
        uint crc = 0;
        foreach (byte value in sector[(xa ? 16 : 0)..stop]) crc = (crc >> 8) ^ Edc[(byte)(crc ^ value)];
        BinaryPrimitives.WriteUInt32LittleEndian(sector[stop..], crc);
        if (form2) return;
        uint address = BinaryPrimitives.ReadUInt32LittleEndian(sector[12..]);
        if (xa) sector[12..16].Clear();
        else sector[0x814..0x81c].Clear();
        Parity(sector[12..], 86, 24, 2, 86, sector[0x81c..]);
        Parity(sector[12..], 52, 43, 86, 88, sector[0x8c8..]);
        BinaryPrimitives.WriteUInt32LittleEndian(sector[12..], address);
    }

    private static void Parity(ReadOnlySpan<byte> source, int columns, int rows, int step, int stride, Span<byte> output)
    {
        for (int col = 0; col < columns; col++)
        {
            int index = (col / 2) * step + (col & 1);
            byte a = 0, b = 0;
            for (int row = 0; row < rows; row++)
            {
                byte value = source[index];
                a = Forward[a ^ value];
                b ^= value;
                index = (index + stride) % (columns * rows);
            }
            a = Back[Forward[a] ^ b];
            output[col] = a;
            output[col + columns] = (byte)(a ^ b);
        }
    }
}
