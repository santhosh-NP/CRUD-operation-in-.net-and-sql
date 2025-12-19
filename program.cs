using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string connStr =
        "Data Source=SANTHOSH-NP;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;";

    static void Main()
    {
        InsertStudent();
        DisplayStudents();
        UpdateStudent();
        DeleteStudent();
    }

    static void InsertStudent()
    {
        using SqlConnection con = new SqlConnection(connStr);
        con.Open();

        SqlCommand cmd = new SqlCommand(
            "INSERT INTO students (name, department, age) VALUES ('Arun','CSE',20)", con);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Student Inserted");
    }

    static void DisplayStudents()
    {
        using SqlConnection con = new SqlConnection(connStr);
        con.Open();

        SqlCommand cmd = new SqlCommand("SELECT * FROM students", con);
        SqlDataReader dr = cmd.ExecuteReader();

        Console.WriteLine("\nID  Name  Dept  Age");
        while (dr.Read())
        {
            Console.WriteLine($"{dr["id"]}  {dr["name"]}  {dr["department"]}  {dr["age"]}");
        }
    }

    static void UpdateStudent()
    {
        using SqlConnection con = new SqlConnection(connStr);
        con.Open();

        SqlCommand cmd = new SqlCommand(
            "UPDATE students SET age = 21 WHERE id = 1", con);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Student Updated");
    }

    static void DeleteStudent()
    {
        using SqlConnection con = new SqlConnection(connStr);
        con.Open();

        SqlCommand cmd = new SqlCommand(
            "DELETE FROM students WHERE id = 1", con);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Student Deleted");
    }
}


sql server database:

USE schooldb;
GO

CREATE TABLE dbo.students (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(100),
    department VARCHAR(50),
    age INT
);
GO

