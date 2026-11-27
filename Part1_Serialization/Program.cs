using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Part1_Serialization
{
    public class Vector
    {
        public string LineColor { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }

        public Vector() { }

        public Vector(string lineColor, double x, double y)
        {
            LineColor = lineColor;
            X = x;
            Y = y;
        }

        public double GetLength() => Math.Sqrt(X * X + Y * Y);

        public void IncreaseBySegment(double segment)
        {
            double len = GetLength();
            if (len == 0) { X += segment; return; }
            double scale = (len + segment) / len;
            X *= scale;
            Y *= scale;
        }

        public string GetInfo() => $"Вектор [{LineColor}, ({X:F2}; {Y:F2}), L={GetLength():F2}]";

        public string ToCustomString() => $"{LineColor}|{X}|{Y}";

        public static Vector FromCustomString(string line)
        {
            string[] parts = line.Split('|');
            return new Vector(parts[0], double.Parse(parts[1]), double.Parse(parts[2]));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Vector[] array = new Vector[]
            {
                new Vector("Червоний", 3, 4),
                new Vector("Синій", 6, 8),
                new Vector("Зелений", 5, 12)
            };

            // 1. Бінарна серіалізація масиву
            using (BinaryWriter bw = new BinaryWriter(File.Open("vectors.bin", FileMode.Create)))
            {
                bw.Write(array.Length);
                foreach (var v in array)
                {
                    bw.Write(v.LineColor);
                    bw.Write(v.X);
                    bw.Write(v.Y);
                }
            }
            Vector[] fromBin;
            using (BinaryReader br = new BinaryReader(File.Open("vectors.bin", FileMode.Open)))
            {
                int count = br.ReadInt32();
                fromBin = new Vector[count];
                for (int i = 0; i < count; i++)
                    fromBin[i] = new Vector(br.ReadString(), br.ReadDouble(), br.ReadDouble());
            }
            Console.WriteLine("Бінарна десеріалізація (масив): " + fromBin[0].GetInfo());

            // 2. Користувацька серіалізація масиву
            string[] customLines = new string[array.Length];
            for (int i = 0; i < array.Length; i++) customLines[i] = array[i].ToCustomString();
            File.WriteAllLines("vectors.custom", customLines, Encoding.UTF8);

            string[] readCustom = File.ReadAllLines("vectors.custom", Encoding.UTF8);
            Vector[] fromCustom = new Vector[readCustom.Length];
            for (int i = 0; i < readCustom.Length; i++) fromCustom[i] = Vector.FromCustomString(readCustom[i]);
            Console.WriteLine("Користувацька десеріалізація (масив): " + fromCustom[1].GetInfo());

            // 3. XML серіалізація масиву
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Vector[]));
            using (FileStream fs = new FileStream("vectors.xml", FileMode.Create))
            {
                xmlSerializer.Serialize(fs, array);
            }
            Vector[] fromXml;
            using (FileStream fs = new FileStream("vectors.xml", FileMode.Open))
            {
                fromXml = (Vector[])xmlSerializer.Deserialize(fs)!;
            }
            Console.WriteLine("XML десеріалізація (масив): " + fromXml[2].GetInfo());

            // 4. JSON серіалізація колекції List<Vector>
            List<Vector> list = new List<Vector>(array);
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("vectors.json", json, Encoding.UTF8);

            List<Vector> fromJson = JsonSerializer.Deserialize<List<Vector>>(File.ReadAllText("vectors.json", Encoding.UTF8))!;
            Console.WriteLine($"JSON десеріалізація (колекція, елементів: {fromJson.Count}): " + fromJson[0].GetInfo());
        }
    }
}
