using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaT3
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    
        public class Producto
        {
            public string nombre;
            public int cantidad;
            public double preciouni;

            public double Subtotal
            {
                get { return cantidad * preciouni; }
            }

            public Producto(string nombreIngre, int cantidadIngre, double preciouniIngre)
            {
                nombre = nombreIngre;
                cantidad = cantidadIngre;
                preciouni = preciouniIngre;
            }
        }
        class Program
        {
            public static int Registro(Producto[] productos)
            {
                int contador = 0;

                for (int i = 0; i < productos.Length; i++)
                {
                    Console.WriteLine("--- PRODUCTO " + (i + 1) + " ---");
                    Console.Write("Nombre: ");
                    string nombre2 = Console.ReadLine();
                    Console.Write("Cantidad vendida: ");
                    int cantidad2 = int.Parse(Console.ReadLine());
                    Console.Write("Precio unitario: ");
                    double precio2 = double.Parse(Console.ReadLine());
                    productos[i] = new Producto(nombre2, cantidad2, precio2);
                    contador++;
                    if (i < productos.Length - 1)
                    {
                        Console.Write("¿Desea registrar otro producto? (s/n): ");
                        string resp = Console.ReadLine().ToLower();
                        if (resp == "n")
                            break;
                    }
                }
                return contador;
            }
            public static void Listar(Producto[] productos, int cantidadRegistrada)
            {
                double totalGeneral = 0;
                Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                for (int i = 0; i < cantidadRegistrada; i++)
                {
                    Console.WriteLine("Producto " + (i + 1) + ":");
                    Console.WriteLine("Nombre: " + productos[i].nombre);
                    Console.WriteLine("Cantidad vendida: " + productos[i].cantidad);
                    Console.WriteLine("Precio unitario: " + productos[i].preciouni);
                    Console.WriteLine("Subtotal: " + productos[i].Subtotal);
                    Console.WriteLine("-------------------------------");

                    totalGeneral = totalGeneral + productos[i].Subtotal;
                }

                Console.WriteLine("TOTAL GENERAL: " + totalGeneral + "\n");
            }
            public static void Buscar(Producto[] productos, int cantidadRegistrada)
            {
                Console.Write("Qué producto deseas buscar?: ");
                string nombreBuscado = Console.ReadLine().ToLower();
                bool encontrado = false;
                for (int i = 0; i < cantidadRegistrada; i++)
                {
                    if (productos[i].nombre.ToLower() == nombreBuscado)
                    {
                        Console.WriteLine("\nEl producto ha sido encontrado! Aquí estan sus datos:");
                        Console.WriteLine("Nombre: " + productos[i].nombre);
                        Console.WriteLine("Cantidad: " + productos[i].cantidad);
                        Console.WriteLine("Precio unitario: " + productos[i].preciouni);
                        Console.WriteLine("Subtotal: " + productos[i].Subtotal + "\n");
                        encontrado = true;
                        break;
                    }
                }
                if (encontrado == false)
                {
                    Console.WriteLine("\nEl producto no ha sido encontrado :(\n");
                }
            }
            public static void ModificarPrecio(Producto[] productos, int cantidadRegistrada)
            {
                Console.Write("Cuál es el nombre del producto que modificarás?: ");
                string nombreBuscado = Console.ReadLine().ToLower();
                bool encontrado = false;
                for (int i = 0; i < cantidadRegistrada; i++)
                {
                    if (productos[i].nombre.ToLower() == nombreBuscado)
                    {
                        Console.WriteLine("El precio actual es: " + productos[i].preciouni);
                        Console.Write("Ingresa el nuevo precio: ");
                        double nuevoPrecio = double.Parse(Console.ReadLine());
                        productos[i].preciouni = nuevoPrecio;
                        Console.WriteLine("El precio ha sido actualizado con éxito!\n");
                        encontrado = true;
                        break;
                    }
                }
                if (encontrado == false)
                {
                    Console.WriteLine("\nEl producto no ha sido encontrado :(\n");
                }
            }
            static void Main(string[] args)
            {
                int opcion;
                Producto[] productos = new Producto[5];
                int cantidadRegistrada = 0;
                bool hayRegistros = false;
                do
                {
                    Console.WriteLine("===== MENÚ PRINCIPAL =====");
                    Console.WriteLine("<1> Registrar productos");
                    Console.WriteLine("<2> Listar productos con subtotal y total");
                    Console.WriteLine("<3> Buscar producto por nombre");
                    Console.WriteLine("<4> Modificar precio de un producto");
                    Console.WriteLine("<5> Salir");
                    Console.Write("Ingresa una opción: ");
                    opcion = int.Parse(Console.ReadLine());
                    switch (opcion)
                    {
                        case 1:
                            cantidadRegistrada = Registro(productos);
                            hayRegistros = true;
                            break;
                        case 2:
                            if (hayRegistros)
                            {
                                Listar(productos, cantidadRegistrada);
                            }
                            else
                            {
                                Console.WriteLine("\nDebes ingresar los productos antes de usar esta opción...\n");
                            }
                            break;
                        case 3:
                            if (hayRegistros)
                            {
                                Buscar(productos, cantidadRegistrada);
                            }
                            else
                            {
                                Console.WriteLine("\nDebes ingresar los productos antes de usar esta opción...\n");
                            }
                            break;
                        case 4:
                            if (hayRegistros)
                            {
                                ModificarPrecio(productos, cantidadRegistrada);
                            }
                            else
                            {
                                Console.WriteLine("\nDebes ingresar los productos antes de usar esta opción...\n");
                            }
                            break;
                        case 5:
                            Console.WriteLine("Nos vemos luego! :)");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("La opción que ingresaste no es válida, intenta de nuevo...");
                            break;
                    }
                    Console.WriteLine();

                } while (opcion != 5);
            }
        }
    }

        
    
