using ConsoleApp2.Data;
using ConsoleApp2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          



    Menu.MainMenu();

        }


    }
}


//Scaffold-DbContext "DataSource=DESKTOP-003OC60;Database=SQLSCHOOL;IntegratedSecurity=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context SchoolDbContext  -DataAnnotations -UseDatabaseNames -NoPluralize -Force



//            SqlOperation QUERIES

//                SELECT
//    s.fullname,
//    c.class_name,
//    g.grade_score,
//    g.grade_id,
//    g.date_set
//FROM Grades g
//JOIN Students s
//    ON s.student_id = g.student_id
//JOIN(
//    SELECT student_id, MIN(class_id) AS class_id
//    FROM StudentClasses
//    GROUP BY student_id
//) sc
//    ON sc.student_id = g.student_id
//JOIN Classes c
//    ON c.class_id = sc.class_id
//WHERE g.date_set >= DATEADD(MONTH, -1, GETDATE())
//ORDER BY g.date_set DESC;

//            ALTER TABLE Grades
//            ADD grade_numeric INT NULL;

//            UPDATE Grades
//SET grade_numeric =
//    CASE grade_score
//        WHEN 'A' THEN 5
//        WHEN 'B' THEN 4
//        WHEN 'C' THEN 3
//        WHEN 'D' THEN 2
//        WHEN 'E' THEN 1
//        WHEN 'F' THEN 0
//    END;

//            SELECT
//    c.class_name,
//    AVG(g.grade_numeric) AS AverageGrade,
//    MAX(g.grade_numeric)       AS HighestGrade,
//    MIN(g.grade_numeric)       AS LowestGrade
//FROM Grades g
//JOIN(
//    SELECT student_id, MIN(class_id) AS class_id
//    FROM StudentClasses
//    GROUP BY student_id
//) sc ON sc.student_id = g.student_id
//JOIN Classes c ON c.class_id = sc.class_id
//GROUP BY c.class_name
//ORDER BY c.class_name;