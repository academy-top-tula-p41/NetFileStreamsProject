
// FileStream

using System.Text;

string fileName = "file01.dat";

using(FileStream fileStream = new FileStream(fileName, FileMode.Create))
{
    string text = "Hello World";
    byte[] buffer = Encoding.Default.GetBytes(text);

    fileStream.Write(buffer);
}

