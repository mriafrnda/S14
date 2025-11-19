using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Mibiblioteca
{
    public class Class1
    {
       static  string[] Vproductos = {"inca cola 600ml", "oreo 120g", "inca chips 90g" };
        static float[] Vprecios = {2.2f,1f,5f };

        public void mostrar() { 
        
            for (int i = 0; i < Vproductos.Length; i++) { 

              Console.WriteLine("{0} S/. {1}", Vproductos[i], Vprecios[i]);

            }        
        }
        public void ordenar()
        {
            for (int i = 0; i < Vproductos.Length; i++)
            {
  //       "inca cola 600ml", "oreo 120g", "inca chips 90g"
//indice           0              1               2

                for (int j = 0; j < Vproductos.Length - 1; j++)
                {
                    string P1 = Vproductos[j];    //P1= inca cola 600ml
                    string P2 = Vproductos[j+1];  //P2=  oreo 120g
                    //i (105)        >   o (111)
                    if (P1[0] > P2[0])//
                    {
                        string aux = Vproductos[j];
                        Vproductos[j] = Vproductos[j + 1];
                        Vproductos[j + 1] = aux;

                    }

                }

            }

        }
        public void buscar() {
            Console.WriteLine("ingrese el nombre del producto a buscar: ");
            string buscando = Console.ReadLine().ToLower(); //toLower convierte todo a minúsculas
        
            for(int i = 0;i < Vproductos.Length;i++) {
                //"inca cola 600ml" "oreo 120gr" "inca chips 90gr"
                //buscado= oreo

                //"oreo 120 gr oreo
                if (Vproductos[i].Contains(buscando))
                {
                    Console.WriteLine("encontrado! {0} S/.{1}", Vproductos[i], Vproductos[i]);
                }
         
            }
        }
    }
}
