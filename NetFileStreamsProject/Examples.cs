using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace NetFileStreamsProject
{
    static class Examples
    {
        public static void FileStreamWelcomeExample()
        {
            string fileName = "file01.dat";

            //FileStream fs1 = new FileStream("file_name.dat", FileMode.OpenOrCreate);
            //FileStream fs2 = File.Open(fileName, FileMode.OpenOrCreate);
            //FileStream fs3 = File.OpenWrite(fileName);
            //FileStream fs4 = File.OpenRead(fileName);


            using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
            {
                string text = "Hello World ";
                byte[] buffer = Encoding.UTF8.GetBytes(text);

                fileStream.Write(buffer);
            }

            using (FileStream fileStream = new FileStream(fileName, FileMode.Append))
            {
                string text = "Good By World";
                byte[] buffer = Encoding.UTF8.GetBytes(text);

                fileStream.Write(buffer);
            }

            using (FileStream fileStream = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                int offset = 11;

                fileStream.Seek(offset, SeekOrigin.Begin);
                byte[] save = new byte[fileStream.Length - offset];
                fileStream.Read(save);

                string text = "$$$$$";
                byte[] buffer = Encoding.UTF8.GetBytes(text);

                fileStream.Seek(offset, SeekOrigin.Begin);
                fileStream.Write(buffer);
                fileStream.Write(save);
            }
        }

        public async static void FileStreamTextBufferExample()
        {
            string fileName = "file02.dat";

            using (FileStream fileStream = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                string text = "Hello World!\nHello People!";
                byte[] buffer = Encoding.UTF8.GetBytes(text);

                await fileStream.WriteAsync(buffer);
            }

            using (FileStream fileStream = new FileStream(fileName, FileMode.Open))
            {
                byte[] buffer = new byte[fileStream.Length];
                await fileStream.ReadAsync(buffer);

                string text = Encoding.UTF8.GetString(buffer);
                Console.WriteLine(text);
            }
        }

        public async static void FileStreamBinBufferExample()
        {
            string fileName = "file03.bin";

            using (FileStream fs = new(fileName, FileMode.OpenOrCreate))
            {
                int n = 1234567;
                double x = 1234.5678e-2;
                bool flag = true;
                decimal money = 123456.98M;

                byte[] buffer;

                buffer = BitConverter.GetBytes(n);
                await fs.WriteAsync(buffer);

                buffer = BitConverter.GetBytes(x);
                await fs.WriteAsync(buffer);

                buffer = BitConverter.GetBytes(flag);
                await fs.WriteAsync(buffer);

                buffer = BitConverter.GetBytes((double)money);
                await fs.WriteAsync(buffer);
            }

            using (FileStream fs = new(fileName, FileMode.Open))
            {
                //
                byte[] buffer = new byte[sizeof(int)];
                await fs.ReadAsync(buffer);

                int n = BitConverter.ToInt32(buffer);
                Console.WriteLine(n);

                //
                buffer = new byte[sizeof(double)];
                await fs.ReadAsync(buffer);

                double x = BitConverter.ToDouble(buffer);
                Console.WriteLine(x);

                //
                buffer = new byte[sizeof(bool)];
                await fs.ReadAsync(buffer);

                bool f = BitConverter.ToBoolean(buffer);
                Console.WriteLine(f);

                //
                buffer = new byte[sizeof(double)];
                await fs.ReadAsync(buffer);

                decimal m = (decimal)BitConverter.ToDouble(buffer);
                Console.WriteLine(m);
            }
        }

        public async static void StreamWriterReaderExample()
        {
            string fileName = "file04.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                string text = "Hello World!";
                await writer.WriteLineAsync(text);
                await writer.WriteLineAsync(text);
            }

            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                string text = "Good By World!";
                await writer.WriteAsync(text);
            }


            using (StreamReader reader = new StreamReader(fileName))
            {
                //string text = await reader.ReadToEndAsync();
                //Console.WriteLine(text);

                //string? line = await reader.ReadLineAsync();
                //Console.WriteLine(line);

                string? line;
                while ((line = await reader.ReadLineAsync()) is not null)
                    Console.WriteLine(line);
            }
        }

        public static void BinaryWriteReaderExample()
        {
            string fileName = "file05.bin";


            //using (BinaryWriter writer = new BinaryWriter(new FileStream(fileName, FileMode.OpenOrCreate)))
            using (BinaryWriter writer = new BinaryWriter(File.OpenWrite(fileName)))
            {
                int n = 1234567;
                long l = -23456712345;
                float x = 34.5F;
                double y = 34.098e-3;
                decimal m = 345.78M;
                bool f = true;
                string s = "Hello";

                writer.Write(n);
                writer.Write(l);
                writer.Write(x);
                writer.Write(y);
                writer.Write(m);
                writer.Write(f);
                writer.Write(s);
            }

            using (BinaryReader reader = new BinaryReader(File.OpenRead(fileName)))
            {
                Console.WriteLine(reader.ReadInt32());
                Console.WriteLine(reader.ReadInt64());
                Console.WriteLine(reader.ReadSingle());
                Console.WriteLine(reader.ReadDouble());
                Console.WriteLine(reader.ReadDecimal());
                Console.WriteLine(reader.ReadBoolean());
                Console.WriteLine(reader.ReadString());
            }
        }

        public async static void JsonSerializerExample()
        {
            Employee bob = new Employee()
            {
                Name = "Бобби",
                BirthDate = new DateTime(1997, 7, 21),
                Salary = 123000,
                Married = true,
            };

            var options = new JsonSerializerOptions()
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
            };

            //string bobJson = JsonSerializer.Serialize<Employee>(bob, options);
            //Console.WriteLine(bobJson);

            //Employee? employee = JsonSerializer.Deserialize<Employee>(bobJson);
            //Console.WriteLine(employee);

            using (FileStream fs = File.OpenWrite("bob.json"))
            {
                await JsonSerializer.SerializeAsync(fs, bob, options);
            }

            using (FileStream fs = File.OpenRead("bob.json"))
            {
                Employee? employee = await JsonSerializer.DeserializeAsync<Employee>(fs);
                Console.WriteLine(employee);
            }
        }
    }
}
