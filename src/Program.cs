namespace ProjectBILIBOB
{
    using System;

    class MainClass
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать! Введите имя персонажа:");
            string playerName = Console.ReadLine();
            Console.WriteLine($"Вы просыпаетесь в комнате. {playerName}, вы пытаетесь вспомнить свое имя.");

            bool doorOpened = false;
            bool keyFound = false;
            bool statueActivated = false;
            bool boxOpened = false;

            int artifactsFound = 0;
            int ventilationAttempts = 0;

            while (!doorOpened)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1. Открыть дверь");
                Console.WriteLine("2. Заглянуть под кровать");
                Console.WriteLine("3. Открыть ящик в углу комнаты");
                Console.WriteLine("4. Открыть вентиляцию");
                Console.WriteLine("5. Взглянуть на тумбочку");
                Console.WriteLine("6. Взглянуть на статую рядом с дверью");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        if (doorOpened)
                        {
                            Console.WriteLine("Дверь уже открыта!");
                        }
                        else if (artifactsFound == 3 && keyFound)
                        {
                            Console.WriteLine("Вы открыли дверь! Вы сбежали!");
                            doorOpened = true;
                        }
                        else
                        {
                            Console.WriteLine("Дверь закрыта. Найдите отмычку.");
                        }
                        break;
                    case 2:
                        if (artifactsFound == 0)
                        {
                            Console.WriteLine($"{playerName}, вы нашли первый артефакт под кроватью.");
                            artifactsFound++;
                        }
                        else
                        {
                            Console.WriteLine("Здесь больше ничего нет.");
                        }
                        break;
                    case 3:
                        if (statueActivated && !boxOpened)
                        {
                            Console.WriteLine($"{playerName}, вы нашли ключ в ящике.");
                            keyFound = true;
                            boxOpened = true;
                        }
                        else
                        {
                            Console.WriteLine("Ящик пуст или уже открыт.");
                        }
                        break;
                    case 4:
                        if (ventilationAttempts < 3)
                        {
                            Console.WriteLine("Вентиляция закрыта. Попробуйте открыть ее еще.");
                            ventilationAttempts++;
                        }
                        else if (artifactsFound == 1)
                        {
                            Console.WriteLine($"{playerName}, вы нашли второй артефакт в вентиляции.");
                            artifactsFound++;
                        }
                        else
                        {
                            Console.WriteLine("Здесь больше ничего нет.");
                        }
                        break;
                    case 5:
                        if (artifactsFound == 2)
                        {
                            Console.WriteLine($"{playerName}, вы нашли третий артефакт на тумбочке.");
                            artifactsFound++;
                        }
                        else
                        {
                            Console.WriteLine("Здесь больше ничего нет.");
                        }
                        break;
                    case 6:
                        if (artifactsFound == 3 && !statueActivated)
                        {
                            Console.WriteLine("Вы активировали статую.");
                            statueActivated = true;
                        }
                        else
                        {
                            Console.WriteLine("Статуя требует артефакты для активации.");
                        }
                        break;
                    default:
                        Console.WriteLine("Выберите действие от 1 до 6.");
                        break;
                }
            }
        }
    }
}
       