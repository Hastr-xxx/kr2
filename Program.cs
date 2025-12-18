using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(1000, true, 0);

            Door door = new Door(0, "Дверь", true);
            Trap trap = new Trap(1, "Ловушка", true, 100);
            Checkpoint checkpoint_1 = new Checkpoint(2, "Сохранение_1", true);

            Scene scene = new Scene();

            scene.AddObject(door);
            scene.AddObject(trap);
            scene.AddObject(checkpoint_1);
            scene.PrintAll();
            Console.WriteLine();

            Console.WriteLine("Интерактивные объекты:");
            foreach(GameObject obj in scene.OBJECTS)
            {
                if(obj is IInteractable)
                {
                    Console.WriteLine(obj.NAME);
                }
            }
            Console.WriteLine();

            while(true)
            {
                Console.WriteLine("Активные объекты:");
                foreach (GameObject obj in scene.OBJECTS)
                {
                    if (obj.ISACTIVE == true)
                    {
                        Console.WriteLine(obj.NAME);
                    }
                }
                Console.WriteLine();

                Console.WriteLine("Введите Id объекта для активации/деактивации");
                int new_Id = IntInput();

                for (int i = 0; i < scene.OBJECTS.Count; i++)
                {
                    if (scene.OBJECTS[i].ID == new_Id)
                    {
                        if (scene.OBJECTS[i] is IInteractable interactable)
                        {
                            if (scene.OBJECTS[i].ISACTIVE == true)
                            {
                                interactable.Interact(player);
                                scene.OBJECTS[i].Disable();
                            }
                            else
                            {
                                Console.WriteLine("Object is not active");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Object is not interactable");
                        }
                    }
                    
                }
                Console.ReadKey();
                Console.Clear();
            }
            


        }

        static int IntInput()
        {
            while (true)
            {
                Console.WriteLine("Введите целое число");
                if (int.TryParse(Console.ReadLine(), out int intNumber))
                {
                    return intNumber;
                }
                else
                {
                    Console.WriteLine("Введён не верный формат целого числа");
                }
            }
        }
    }
}
