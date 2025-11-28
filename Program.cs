using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GESTION_DE_NOTAS
{
    class Program
    {
        static string[] nombres_estudiante = new string[10];
        //static string[] nombre_materias = new string[7];
        static int[] numero_materias = new int[7];
        static double[,] calificaciones = new double[10,7];
        static int num_estudiantes = 0;
        static int num_materias = 0;



        static void Agregar_Estudiante()
        {
            
            if (num_estudiantes >= nombres_estudiante.Length)
            {
                throw new IndexOutOfRangeException("El sistema esta lleno . Nose puede agragar mas estudiantes");
            }
      
            Console.WriteLine("Ingrese el nombre del estudiante  ");
            string nombre = Console.ReadLine();
            Console.WriteLine("ingrese cantidad de materias ");
            int materias_cantidad;

            while (!int.TryParse(Console.ReadLine(), out materias_cantidad) || materias_cantidad < 0)
            {
                Console.WriteLine("cantidad invalida. Ingrese un numero entero positivo");
            }
            
            double [] notas = new double [materias_cantidad];
            for (int i = 0; i < materias_cantidad; i++)
            {
                Console.Write($"Nota materia {i + 1 }: ");
                notas[i] = double.Parse(Console.ReadLine());

                try
                {
                    if (notas[i] < 0.0 || notas[i] > 5.0) ;
                        
                }
                catch (Exception)
                { Console.WriteLine("Las notas deben estar entre 0.0 y 5.0"); }
            }

            for (int i = 0; i < materias_cantidad; i++)
            {

                calificaciones[num_estudiantes, i] = notas[i];

                nombres_estudiante[num_estudiantes] = nombre;
                numero_materias[num_materias] = materias_cantidad;
                num_estudiantes++;
                num_materias++;
                Console.WriteLine("estudiante agregado");
                Console.Read();
            }
            
        }
        static void EliminarEstudiante()
        {
            Console.Write("\nIngrese el codigo del producto a elminar (0{0}): ", num_estudiantes - 1);
            int codigo;
            while (!int.TryParse(Console.ReadLine(), out codigo) || codigo < 0 || codigo >= num_estudiantes )

            {
                Console.WriteLine("codigo invalido ", num_estudiantes - 1);

            }

            for (int i = codigo; i < num_estudiantes - 1; i++) // desplaza los elementos para eliminar el producto
            {
                nombres_estudiante[i] = nombres_estudiante[i + 1];
                numero_materias[i] = numero_materias[i + 1];

            }

            nombres_estudiante[num_estudiantes - 1] = null;// borar el ultimo producto
            numero_materias[num_materias - 1] = 0;// borrar cantidad ultimo producto
            num_estudiantes--;
            num_materias--;
            Console.WriteLine("producto eliminado exitosamente");

        }


        static void Altualizarnotas()
        {
            Console.Write("\nÍndice del estudiante: ");
            int estudiante = int.Parse(Console.ReadLine());

            if (estudiante < 0 || estudiante >= num_estudiantes)
                throw new Exception("Índice inválido");

            Console.Write("Índice de la materia: ");
            int materia = int.Parse(Console.ReadLine());

            if (materia < 0 || materia >= numero_materias[estudiante])
                throw new Exception("Materia inválida");

            Console.Write("Nueva nota: ");
            int nota = int.Parse(Console.ReadLine());

            if (nota < 0 || nota > 100)
                throw new Exception("Nota inválida (0-100)");

            calificaciones[estudiante, materia] = nota;
            Console.WriteLine("Nota actualizada exitosamente");

        }
        static void MostrarNotas()
        {
            if (num_estudiantes == 0)
                throw new Exception("No hay estudiantes registrados");

            Console.WriteLine("\nLISTADO COMPLETO DE NOTAS");
            for (int i = 0; i < num_estudiantes; i++)
            {
                Console.WriteLine($"\nEstudiante {i}: {nombres_estudiante[i]}");
                Console.Write("Notas: ");
                for (int j = 0; j < numero_materias[i]; j++)
                    Console.Write($"{calificaciones[i, j]} ");
                Console.WriteLine();
            }
        }
        static void MostrarEstudiantes()
        {
            Console.WriteLine("\nESTUDIANTES REGISTRADOS:");
            for (int i = 0; i < num_estudiantes; i++)
                Console.WriteLine($"{i}. {nombres_estudiante[i]} ({numero_materias[i]} materias)");
        }
        static void ConsultarNotaestudiante()
        {
            if (num_estudiantes == 0)
                throw new Exception("No hay estudiantes registrados");

            MostrarEstudiantes();
            Console.Write("\nÍndice del estudiante: ");
            int estudiante = int.Parse(Console.ReadLine());

            if (estudiante < 0 || estudiante >= num_estudiantes)
                throw new Exception("Índice inválido");

            Console.Write("Índice de la materia: ");
            int materia = int.Parse(Console.ReadLine());

            if (materia < 0 || materia >= numero_materias[estudiante])
                throw new Exception("Materia inválida");

            Console.WriteLine($"\nNota: {calificaciones[estudiante, materia]}");
        }

       
        
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Sistema de gestion de notas");
                Console.WriteLine("1.agregar un estudiante");
                Console.WriteLine("2 eliminar un estudiante");
                Console.WriteLine("3 altualizar nota de un estudiante");
                Console.WriteLine("4 mostar notas de todos los estudiantes");
                Console.WriteLine(" 5 consultar nota de un estudiante");
                Console.WriteLine(" 6salir..");
                Console.WriteLine("seleccione una opcion");
                string op = Console.ReadLine();
                Console.Clear();


                try
                {
                    switch (op)
                    {
                        case "1":
                            Agregar_Estudiante();
                            break;
                        case "2":
                            EliminarEstudiante();
                            break;
                        case "3":
                            Altualizarnotas();
                            break;
                        case "4":
                            MostrarNotas();
                            break;
                        case "5":
                            ConsultarNotaestudiante();
                            break;
                        case "6":
                            return; //salalir del programa si selecciona 6
                        default:
                            Console.WriteLine("opcion invalida. intentete de nuevo");
                            break;
                    }
                }
                catch (FormatException) //captura un error si la entrada no puede ser convertida al tipo esperado
                {
                    Console.WriteLine("error entrada invalida.ingrese otra");
                }
                catch (IndexOutOfRangeException) //
                {
                    Console.WriteLine("error : sistema lleno");
                }
                catch (Exception e)
                {

                    Console.WriteLine($"Error inesperado : {e.Message} ");
                }
                finally
                {
                    Console.WriteLine("presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            }


        }
    }
}
