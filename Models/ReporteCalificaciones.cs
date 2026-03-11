using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityMenuApp.Models
{
    public class ReporteCalificaciones
    {
       public int Id { get; set; }
        public string StudentName { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public string SubjectDescription { get; set; } = "";

        public int Grade { get; set; }

    }
}
