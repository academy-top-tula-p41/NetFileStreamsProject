using System.Net.Security;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using MessagePack;

string fileName = "employee.bin";

Employee bob = new Employee()
{
    Name = "Бобби",
    BirthDate = new DateTime(1997, 7, 21),
    Salary = 123000,
    Married = true,
};

byte[] bobBuffer = MessagePackSerializer.Serialize(bob);
using(FileStream fs = File.OpenWrite(fileName))
{
    await fs.WriteAsync(bobBuffer);
}

using(FileStream fs = File.OpenRead(fileName))
{
    byte[] emplBuffer = new byte[fs.Length];
    await fs.ReadAsync(emplBuffer);

    Employee empl = MessagePackSerializer.Deserialize<Employee>(emplBuffer);
    Console.WriteLine(empl);
}

[MessagePackObject(keyAsPropertyName: true)]
class Employee
{
    public string Name { get; set; } = null!;
    public DateTime BirthDate { get; set; }   
    public decimal Salary { get; set; }
    public bool Married { get; set; }

    public override string ToString()
    {
        string married = Married ? "Married" : "Single";
        return $"Name: {Name}, " +
            $"Birth Date: {BirthDate.ToShortDateString()}, " +
            $"Salary: {Salary}, " + married;
    }
}