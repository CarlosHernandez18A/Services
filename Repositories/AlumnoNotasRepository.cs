using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class AlumnoNotasRepository : IAlumnoNotas
    {
        public List<AlumnoNotas> LoadAlumnoNotas()
        {
            return new List<AlumnoNotas>
            {
                new AlumnoNotas { IdSubject = 1, IdAlumno = 1, Nota = 85 },
                new AlumnoNotas { IdSubject = 2, IdAlumno = 1, Nota = 90 },
                new AlumnoNotas { IdSubject = 1, IdAlumno = 2, Nota = 78 },
                new AlumnoNotas { IdSubject = 2, IdAlumno = 2, Nota = 88 }
            };
        }
    }
}
