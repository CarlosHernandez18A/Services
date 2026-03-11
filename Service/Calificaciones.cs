using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.Service
{
    public class Calificaciones : ICalificaciones
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IAlumnoNotas _alumnoNotasRepository;

        public Calificaciones(
            ISubjectRepository subjectRepository,
            IStudentRepository studentRepository,
            IAlumnoNotas alumnoNotasRepository)
        {
            _subjectRepository = subjectRepository;
            _studentRepository = studentRepository;
            _alumnoNotasRepository = alumnoNotasRepository;
        }

    
        public List<ReporteCalificaciones> NotasPorAlumnoID(int idAlumno)
        {
            var alumnos = _studentRepository.GetAll();
            var materias = _subjectRepository.GetAll();
            var notas = _alumnoNotasRepository.LoadAlumnoNotas();

            var resultado = (
                from nota in notas
                join alumno in alumnos on nota.IdAlumno equals alumno.Id
                join materia in materias on nota.IdSubject equals materia.Id
                where alumno.Id == idAlumno
                select new ReporteCalificaciones
                {
                    Id = alumno.Id,
                    StudentName = alumno.FullName,
                    SubjectName = materia.Name,
                    SubjectDescription = materia.Description,
                    Grade = nota.Nota
                }
            ).ToList();

            return resultado;
        }


       
        public List<ReporteCalificaciones> NotasPorAsignaturaID(int idAsignatura)
        {
            var alumnos = _studentRepository.GetAll();
            var materias = _subjectRepository.GetAll();
            var notas = _alumnoNotasRepository.LoadAlumnoNotas();

            var resultado = (
                from nota in notas
                join alumno in alumnos on nota.IdAlumno equals alumno.Id
                join materia in materias on nota.IdSubject equals materia.Id
                where materia.Id == idAsignatura
                select new ReporteCalificaciones
                {
                    Id = alumno.Id,
                    StudentName = alumno.FullName,
                    SubjectName = materia.Name,
                    SubjectDescription = materia.Description,
                    Grade = nota.Nota
                }
            ).ToList();

            return resultado;
        }


        
        public double CalcularPromedioPorAlumnoId(int idAlumno)
        {
            var notas = _alumnoNotasRepository.LoadAlumnoNotas();

            var promedio = notas
                .Where(n => n.IdAlumno == idAlumno)
                .Average(n => n.Nota);

            return promedio;
        }
    }
}