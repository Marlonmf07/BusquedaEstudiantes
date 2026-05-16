using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusquedaEstudiantes
{
    public partial class Form1 : Form
    {
        //Arreglo que almacena los estudiantes 
        Estudiante[] estudiantesArray;
        //Diccionario que almacena los estudiantes usando ID como clave 
        Dictionary<int, Estudiante> estudiantesDict;

        public Form1()
        {
            InitializeComponent();
        }
        //Metodo que genera 100,000 estudiantes y los almacena en ambas estructuras 
        void GenerarEstudiantes()
        {
            estudiantesArray = new Estudiante[100000];
            estudiantesDict = new Dictionary<int, Estudiante>();

            for (int i = 0; i < 100000; i++)
            {
                //Creacion de un estudiante con datos simulados 
                Estudiante e = new Estudiante()
                {
                    ID = i + 1,
                    Nombre = "Estudiante " + (i + 1),
                    Carrera = "Ingeniería"
                };
                //Se almacena en ambas estructuras 
                estudiantesArray[i] = e;
                estudiantesDict[e.ID] = e;
            }
        }
        //Evento del boton buscar 
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            //Verifica que los datos hayan sido generados
            if (estudiantesArray == null || estudiantesDict == null)
            {
                MessageBox.Show("Primero debes generar los estudiantes");
                return;
            }
            int idBuscado;
            //Validación de entrada del usuario
            if (!int.TryParse(txtId.Text, out idBuscado))
            {
                MessageBox.Show("Ingrese un ID válido");
                return;
            }

            Estudiante resultadoArray = null;
            Estudiante resultadoDict = null;

            Stopwatch sw = new Stopwatch();

            // BUSQUEDA EN ARRAY
            sw.Start();

            for (int j = 0; j < 100; j++)
            {
                for (int i = 0; i < estudiantesArray.Length; i++)
                {
                    if (estudiantesArray[i].ID == idBuscado)
                    {
                        resultadoArray = estudiantesArray[i];
                        break;
                    }
                }
            }

            sw.Stop();
            long tiempoArray = sw.ElapsedTicks;

            // BUSQUEDA EN DICTIONARY
            sw.Reset();
            sw.Start();

            for (int j = 0; j < 100; j++)
            {
                estudiantesDict.TryGetValue(idBuscado, out resultadoDict);
            }

            sw.Stop();
            long tiempoDict = sw.ElapsedTicks;

            // MOSTRAR RESULTADOS
            if (resultadoArray != null)
            {
                lblResultado.Text = "Nombre: " + resultadoArray.Nombre +
                                    " | Carrera: " + resultadoArray.Carrera;
            }
            else
            {
                lblResultado.Text = "No encontrado";
            }
            //Mostrar tiempos de ejecución 
            lblArray.Text = "Tiempo Array: " + tiempoArray + " ticks";
            lblDictionary.Text = "Tiempo Dictionary: " + tiempoDict + " ticks";
        }
        //Evento del boton generar
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarEstudiantes();

            MessageBox.Show("Se generaron 100,000 estudiantes correctamente");

            lblResultado.Text = "Sistema listo para búsquedas";
            lblArray.Text = "";
            lblDictionary.Text = "";
        }
    }
}
