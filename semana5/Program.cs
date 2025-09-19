using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace semana5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            for (int i = 3; i > 0 ; i--)//3 2 1
            {//i=-1, 0>0(true); i--
                Console.Clear();//limpiar comnsola
                Console.WriteLine("**"+i+"**");//1 2 3 4
                Console.Beep(900, 600);
                Thread.Sleep(1000);// detiene el proceso por 1 segundo
            }


            //Un programa que pida las notas de n alumnos y muestre: el promedio grupal,
            //el números de aprobados y desaprobados

            Console.WriteLine("Ingrese N° de estudiantes a evaluar: ");
            int numero = int.Parse(Console.ReadLine());//numero = 7
            int aprobados = 0, desaprobados = 0;




            //++ +=2 -- -=
            for (int i = 0; i < numero ; i++)//repetitiva=iterativa
            {//i=3, 3<3(false); i++
               Console.WriteLine("Ingrese Nota: "); //1 2 3
                float nota = float.Parse(Console.ReadLine());//nota =20
                if (nota >= 11.5)
                { //aprobado
                    aprobados++;//aprobados = aprobados + 1; 1+1
                    
                }
                else
                { //desaprobado
                    desaprobados++;
                  
                }
            }
            Console.WriteLine("Aprobados: " + aprobados);
            Console.WriteLine("Desaprobados: " + desaprobados);
            Console.WriteLine("Fin");
        }
    }
}
