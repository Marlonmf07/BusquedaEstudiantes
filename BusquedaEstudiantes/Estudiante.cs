using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusquedaEstudiantes
{
    //Clase que representa un estudiante
    public class Estudiante
    {
        //Identificador unico del estudiante
        public int ID { get; set; }
        //Nombre del estudiante
        public string Nombre { get; set; }
        //Carrera del estudiante 
        public string Carrera { get; set; }
    }
}
