using System.Text.Json;
using System.Text.Encodings.Web;
Console.Write("Введите фамилию и имя: ");
string fullName = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrWhiteSpace(fullName))
{
 Console.WriteLine("ФИО не введено.");
 return;
}

int total = 0;

foreach (char symbol in fullName)
{
 total += symbol;
}

int variant = total % 8 + 1;

Console.WriteLine($"Ваш вариант: №{variant}");


Student student = new Student
{
 Name = "Титенков Михаил",
 Group = "ИСП-252",
 Score = 90
};

JsonSerializerOptions options = new JsonSerializerOptions
{
 WriteIndented = true,
 Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

string json = JsonSerializer.Serialize(student, options);

Console.WriteLine(json);

File.WriteAllText("student.json", json);

Console.WriteLine("Данные сохранены в student.json");


string jsonFromFile = File.ReadAllText("student.json");

Student? loadedStudent = JsonSerializer.Deserialize<Student>(jsonFromFile);

if (loadedStudent != null)
{
 Console.WriteLine($"Имя: {loadedStudent.Name}");
 Console.WriteLine($"Группа: {loadedStudent.Group}");
 Console.WriteLine($"Баллы: {loadedStudent.Score}");
}
else
{
 Console.WriteLine("В файле нет объекта студента.");
}


List<Student> students = new List<Student>
{
 new Student { Name = "Анна", Group = "ИС-21", Score = 90 },
 new Student { Name = "Иван", Group = "ИС-21", Score = 80 },
 new Student { Name = "Олег", Group = "ИС-22", Score = 82 },
 new Student { Name = "Мария", Group = "ИС-22", Score = 88 },
 new Student { Name = "Пётр", Group = "ИС-21", Score = 67 }
};

string studentsJson = JsonSerializer.Serialize(students, options);

File.WriteAllText("students.json", studentsJson);

Console.WriteLine("Список студентов сохранён.");
Console.WriteLine(studentsJson);


string listJson = File.ReadAllText("students.json");

List<Student>? loadedStudents = JsonSerializer.Deserialize<List<Student>>(listJson);

if (loadedStudents == null)
{
 Console.WriteLine("Список не найден в JSON.");
}
else
{
 Console.WriteLine($"Количество студентов: {loadedStudents.Count}");

 foreach (Student oneStudent in loadedStudents)
 {
 Console.WriteLine($"{oneStudent.Name} | {oneStudent.Group} | {oneStudent.Score}");
 }
}


string path = "student.json";

try
{
 string jsonText = File.ReadAllText(path);

 Student? checkedStudent = JsonSerializer.Deserialize<Student>(jsonText);

 if (checkedStudent == null)
 {
 Console.WriteLine("В файле нет объекта студента.");
 }
 else
 {
 Console.WriteLine($"Имя: {checkedStudent.Name}");
 Console.WriteLine($"Группа: {checkedStudent.Group}");
 Console.WriteLine($"Баллы: {checkedStudent.Score}");
 }
}
catch (FileNotFoundException)
{
 Console.WriteLine("Ошибка: файл не найден.");
}
catch (JsonException)
{
 Console.WriteLine("Ошибка: JSON имеет неверный формат.");
}
catch (IOException)
{
 Console.WriteLine("Ошибка чтения файла.");
}


// Самостоятельная задача Г

try
{
 string studentText = File.ReadAllText("student.json");

 Student? studentG = JsonSerializer.Deserialize<Student>(studentText);

 if (studentG != null)
 {
 Console.WriteLine($"Имя: {studentG.Name}");
 Console.WriteLine($"Группа: {studentG.Group}");
 Console.WriteLine($"Баллы: {studentG.Score}");
 }
}
catch (JsonException)
{
 Console.WriteLine("Ошибка: JSON имеет неверный формат.");
}
catch (FileNotFoundException)
{
 Console.WriteLine("Ошибка: файл не найден.");
}


// Индивидуальный вариант 5

Student studentV5 = new Student
{
 Name = "Титенков Михаил",
 Group = "ИСП-252",
 Score = 90
};

string studentV5Json = JsonSerializer.Serialize(studentV5, options);

File.WriteAllText("student.json", studentV5Json);

string studentV5Text = File.ReadAllText("student.json");

Student? restoredStudent = JsonSerializer.Deserialize<Student>(studentV5Text);

if (restoredStudent != null)
{
 Console.WriteLine($"Имя: {restoredStudent.Name}");
 Console.WriteLine($"Группа: {restoredStudent.Group}");
 Console.WriteLine($"Баллы: {restoredStudent.Score}");
}


class Student
{
 public string Name { get; set; } = "";
 public string Group { get; set; } = "";
 public int Score { get; set; }
}