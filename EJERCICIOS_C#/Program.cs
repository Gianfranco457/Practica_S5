using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIOS_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }
        static void ejer1()
        {
            int cod_desc;
            double precio_p, precio_f, desc = 0;

            Console.Write("Ingrese precio del producto: ");
            precio_p = double.Parse(Console.ReadLine());
            Console.Write("Ingrese codigo de descuento (1.estudiante 2.empleado 3.cliente frecuente): ");
            cod_desc = int.Parse(Console.ReadLine());

            //Descuento por codigo
            if (cod_desc == 1)
            {
                desc = precio_p * 0.10;
            }
            else if (cod_desc == 2)
            {
                desc = precio_p * 0.15;
            }
            else if (cod_desc == 3)
            {
                desc = precio_p * 0.20;
            }
            else
            {
                Console.WriteLine("Codigo Invalido");
            }

            precio_f = precio_p - desc;

            //Descuento si el precio del praducto es mayor a 500
            if (cod_desc == 1 || cod_desc == 2 || cod_desc == 3 && precio_p > 500)
            {
                precio_f = precio_f - (precio_f * 0.05);
            }

            precio_f = Math.Round(precio_f, 2);
            Console.WriteLine("\nEl precio final es: " + precio_f);
        }
        static void ejer2()
        {

            Console.Write("Ingrese una nota (0-20): ");
            int nota = int.Parse(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("ERROR");
            }

            switch (nota)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                    Console.WriteLine("Desaprobado");
                    break;

                case 11:
                case 12:
                case 13:
                    Console.WriteLine("Regular");
                    break;

                case 14:
                case 15:
                case 16:
                case 17:
                    Console.WriteLine("Bueno");
                    break;

                case 18:
                case 19:
                case 20:
                    Console.WriteLine("Excelente");
                    break;
            }

            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par");
            }

            if (nota % 2 != 0 || nota < 11)
            {
                Console.WriteLine("Necesita reforzar");
            }

            double raiz = Math.Sqrt(nota);
            int cubo = nota * nota * nota;

            Console.WriteLine($"raíz cuadrada de {nota} = {raiz:F1}");
            Console.WriteLine("La potencia al cubo de la nota es: " + cubo);
        }
    }
}
