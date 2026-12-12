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
        }
    }  
}