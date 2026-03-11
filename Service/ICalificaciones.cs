using UniversityMenuApp.Models;

namespace UniversityMenuApp.Service
{
    public interface ICalificaciones
    {
        List<ReporteCalificaciones> NotasPorAlumnoID(int idAlumno);

        List<ReporteCalificaciones> NotasPorAsignaturaID(int idAsignatura);

        double CalcularPromedioPorAlumnoId(int idAlumno);
    }
}