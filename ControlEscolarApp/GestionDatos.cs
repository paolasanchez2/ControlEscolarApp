using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlEscolarApp
{
    internal class GestionDatos
    {
        
        private string[] _alumnos = { "Ana", "Carlos", "Luis", "Elena", "Pedro" };
        private double[,] _calificaciones = {
            { 9.0, 8.5, 9.5 }, { 7.0, 6.5, 8.0 }, { 10.0, 9.0, 9.5 },
            { 8.5, 8.0, 9.0 }, { 6.0, 7.5, 7.0 }
        };

        public string[] Alumnos => _alumnos;
        public double[,] Calificaciones => _calificaciones;

        
        public double ObtenerPromedio(int index)
        {
            if (index < 0 || index >= _alumnos.Length) return 0;
            double suma = 0;
            for (int j = 0; j < _calificaciones.GetLength(1); j++)
                suma += _calificaciones[index, j];
            return suma / _calificaciones.GetLength(1);
        }
    }
}
