using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories;

public class SubjectsRepository : ISubjectRepository
{
    private static readonly List<Subject> subjects = new()
    {
        new Subject
        {
            Id = 1,
            Name = "Programación I",
            TeacherName = "Mario Perez",
            Description = "Fundamentos de programación"
        },
        new Subject
        {
            Id = 2,
            Name = "Base de Datos",
            TeacherName = "Ana Lopez",
            Description = "Diseño y consultas SQL"
        },
        new Subject
        {
            Id = 3,
            Name = "Matemática",
            TeacherName = "Luis Medina",
            Description = "Álgebra y lógica matemática"
        }
    };

    public List<Subject> GetAll()
    {
        return subjects;
    }
}