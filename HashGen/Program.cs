using BCrypt.Net;

string adminPassword = "admin";
string studentPassword = "123456";

string adminHash = BCrypt.Net.BCrypt.HashPassword(adminPassword);
string studentHash = BCrypt.Net.BCrypt.HashPassword(studentPassword);

Console.WriteLine("Admin password hash (for 'admin'):");
Console.WriteLine(adminHash);
Console.WriteLine();
Console.WriteLine("Student password hash (for '123456'):");
Console.WriteLine(studentHash);