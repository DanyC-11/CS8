using System;
namespace CS8
{
  class Program
    {
        static void Main(string[] args)
        {
            // Daniela Cordova Caloca 331-07
            // Sesion 25: Introduccion a la recursividad 
            // 26 / nov / 2026

            int producto = 1;
            int i = 4;
            while(i >= 1)
            {
                producto *= i;
                i--;
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo.
            // Recursivo: Que se defina a si mismo un numero indefinido de veces.
            // Funcion recursiva: Funcion que se contiene a si misma.
            // Sintaxis: Funcion recursiva
            /*
            tipo_de_dato_devuelto identificador_funcion(parametros)
            {
                Bloque de instrucciones
                return idenrificador_funcion(argumentos);
            }
            */
            // Ejemplo 1: Funcion recursiva
            int Factorial(int n)
            {
                if(n == 1)
                {
                    return 1;
                }
                else
                {
                    return n * Factorial(n - 1);
                }
               Console.WriteLine($"Factorial: {Factorial(4)}");
            }


            // Daniela Cordova Caloca 331-07
            // Sesion 26: Funciones recursivas 
            // 2 / dic / 2026

            int m = 8;
            // Definicion
            int FuncionR(int m, int i)
            {
                // Bloque de instrucciones
                if ( i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return i * FuncionR(m, i - 1);
                    }
                    else
                    {
                        return FuncionR(m, i - 1);
                    }
                }
            }
            // Invocacion e impresion
            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");


            // Daniela Cordova Caloca 331-07
            // Sesion 27: Recursividad 
            // 3 / dic / 2026

            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (b == 0 && a == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > b)
                    {
                       return FuncionS(a - 1, b);
                    }
                    else
                    {
                       return FuncionS(a, b - 1);
                    }
                }
            }
            /*
            Daniela Córdova Caloca 331-07
            Proyecto 11 / dic / 2026
            
                Invocaciones                  Devoluciones               Evaluaciones
            NumeroPerfecto(28,28)   (n - n) + NumeroPerfecto(n-1, p)   28 - 28 + 28 = 28
            NumeroPerfecto(27,28)   (n - n) + NumeroPerfecto(n-1, p)   27 - 27 + 28 = 28
            NumeroPerfecto(26,28)   (n - n) + NumeroPerfecto(n-1, p)   26 - 26 + 28 = 28
            NumeroPerfecto(25,28)   (n - n) + NumeroPerfecto(n-1, p)   25 - 25 + 28 = 28
            NumeroPerfecto(24,28)   (n - n) + NumeroPerfecto(n-1, p)   24 - 24 + 28 = 28
            NumeroPerfecto(23,28)   (n - n) + NumeroPerfecto(n-1, p)   23 - 23 + 28 = 28
            NumeroPerfecto(22,28)   (n - n) + NumeroPerfecto(n-1, p)   22 - 22 + 28 = 28
            NumeroPerfecto(21,28)   (n - n) + NumeroPerfecto(n-1, p)   21 - 21 + 28 = 28
            NumeroPerfecto(20,28)   (n - n) + NumeroPerfecto(n-1, p)   20 - 20 + 28 = 28
            NumeroPerfecto(19,28)   (n - n) + NumeroPerfecto(n-1, p)   19 - 19 + 28 = 28
            NumeroPerfecto(18,28)   (n - n) + NumeroPerfecto(n-1, p)   18 - 18 + 28 = 28
            NumeroPerfecto(17,28)   (n - n) + NumeroPerfecto(n-1, p)   17 - 17 + 28 = 28
            NumeroPerfecto(16,28)   (n - n) + NumeroPerfecto(n-1, p)   16 - 16 + 28 = 28
            NumeroPerfecto(15,28)   (n - 1) + NumeroPerfecto(n-1, p)   15 -  1 + 14 = 28
            NumeroPerfecto(14,28)   (n - n) + NumeroPerfecto(n-1, p)   14 - 14 + 14 = 14
            NumeroPerfecto(13,28)   (n - n) + NumeroPerfecto(n-1, p)   13 - 13 + 14 = 14
            NumeroPerfecto(12,28)   (n - n) + NumeroPerfecto(n-1, p)   12 - 12 + 14 = 14
            NumeroPerfecto(11,28)   (n - n) + NumeroPerfecto(n-1, p)   11 - 11 + 14 = 14
            NumeroPerfecto(10,28)   (n - n) + NumeroPerfecto(n-1, p)   10 - 10 + 14 = 14
            NumeroPerfecto(9,28)    (n - n) + NumeroPerfecto(n-1, p)    9 -  9 + 14 = 14
            NumeroPerfecto(8,28)    (n - 1) + NumeroPerfecto(n-1, p)    8 -  1 +  7 = 14
            NumeroPerfecto(7,28)    (n - n) + NumeroPerfecto(n-1, p)    7 -  7 +  7 =  7
            NumeroPerfecto(6,28)    (n - n) + NumeroPerfecto(n-1, p)    6 -  6 +  7 =  7
            NumeroPerfecto(5,28)    (n - 1) + NumeroPerfecto(n-1, p)    5 -  1 +  3 =  7
            NumeroPerfecto(4,28)    (n - n) + NumeroPerfecto(n-1, p)    4 -  4 +  3 =  3
            NumeroPerfecto(3,28)    (n - 1) + NumeroPerfecto(n-1, p)    3 -  1 +  1 =  3
            NumeroPerfecto(2,28)    n - 1                               2 -  1 =  1
            */

        }
    }  
}
