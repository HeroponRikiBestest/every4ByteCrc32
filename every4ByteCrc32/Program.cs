
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Globalization;
using System.Data.SqlClient;
using System.Threading;
using System.Text.Json;
//using SabreTools.Hashing;
using System.IO.Hashing;
using System.Text;
using System.Text.Json.Serialization;
using Cysharp.Collections;
using CsvHelper;

public class every4ByteCrc32
{
    //public static NativeMemoryArray<uint> foundHashes { get; set; }

    public static void Main()
    {

        //foundHashes = new NativeMemoryArray<uint>(uint.MaxValue);
        
        int limit = 32;
        var numbers = Enumerable.Range(0, limit).ToList();
        var result = GetCrc32s(numbers);
    }
    
    
    /// <summary>
    /// GetPrimeListWithParallel returns Prime numbers by using Parallel.ForEach
    /// </summary>
    /// <param name="numbers"></param>
    /// <returns></returns>
    private static bool GetCrc32s(IList<int> numbers)
    {
        var crc32Results = new ConcurrentBag<bool>();
        Parallel.ForEach(numbers, number =>
        {
            crc32Results.Add(OneRange(number));
        });
        return true;
    }


    public static bool OneRange(object obj)
    {
        int tempA = (int)obj;
        using (StreamWriter writer = new StreamWriter($"/home/bestest/checkZeroFour/{tempA}.csv", false, Encoding.ASCII, Int32.MaxValue / 2))
        {
            uint array = (uint)tempA*134217728;
            long endA = (long)array + 134217728;
            if (endA > uint.MaxValue)
                endA = uint.MaxValue;
            
            while (array < endA)
            {
                uint hashBytes = Crc32.HashToUInt32(BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(array)));
                writer.WriteLine($"{hashBytes}, {array},");
                array++;
            }
            writer.Flush();
        }
        
        return true;
    }
}