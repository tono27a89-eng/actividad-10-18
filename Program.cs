using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad_10_18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Desarrolle un programa que permita registrar usuarios y validar si ya existen antes de agregarlos.");
            Dictionary<int,string>usuario = new Dictionary<int,string>();
            int id=1;
            string nombre;
            while (id != 0)
            {
                Console.WriteLine("ingrese id de usuario/ cero para salir");
                int.TryParse(Console.ReadLine(), out id);
                if (usuario.ContainsKey(id))
                {
                    Console.WriteLine("ID ya existente");
                }
                else
                {
                    Console.WriteLine("ingrese nombre: ");
                    nombre = Console.ReadLine();
                    usuario.Add(id, nombre);
                }
            }
            for (int i = 0; i < usuario.Count; i++)
            {
                Console.WriteLine("id: "+usuario.Keys+" nombres: "+usuario.Values);   
            }
            
        }
    }
}
