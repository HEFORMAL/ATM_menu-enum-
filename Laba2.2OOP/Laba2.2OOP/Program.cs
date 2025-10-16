using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2._2OOP
{
    class Check
    {
        public static int number()
        {
            while (true)
            {
                string word = Console.ReadLine();


                if (int.TryParse(word, out int number))
                {
                    if (number > 0)
                    {

                        return number;

                    }
                    else if (number == 0)
                    {
                        Console.WriteLine("Ошибка: Вы ввели 0, поменяй на положительное число!");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Отрицательное число не допускается!");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: Не удалось распознать число, введите цифры!");
                }
            }
        }

    }
    
    enum Menu
    {
        AddTarif = 1,
        AddСlient,
        InfoClientSumm,
        InfoSumm,
        ShowTarif,
        Exit
    }
    class TarifType
    {
        public List<string> tarif = new List<string>() { "Город", "Загород", "В другую страну" };
        public List<int> tarifcost = new List<int>() { 200, 1000, 3000 };

        public void Print()
        {
            for (int i = 0; i < tarif.Count; i++)
            {
                Console.WriteLine($"{i+1}. Тариф: {tarif[i]} Цена: {tarifcost[i]} Р.");
                
            }
            
        }
        public void AddTarif()
        {
            Console.Write("Введите название тарифа:");
            string newtarif = Console.ReadLine();
            Console.Write("Введите цену тарифа:");
            int newtarifcoat = Check.number();
            tarif.Add(newtarif);
            tarifcost.Add(newtarifcoat);
        }
    }

    class People_and_Call
    {
        public List<string> Surname = new List<string>() { "Клиент1", "Клиент2", "Клиент3" };
        public List<int> Summ_calls = new List<int>() { 200, 4, 3 };
        public void AddPeople_and_Callt(TarifType tarif)
        {

            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();
            if (!Surname.Contains(surname))
            {
                Surname.Add(surname);

            }
            Console.Write("Введите количество звонков: ");
            int calls = Check.number();
            Console.Write("Введите тариф по котрому происходили звонки: \n");
            tarif.Print();
            int numbertarif = Check.number();
            int summcall = calls * tarif.tarifcost[numbertarif - 1];
            Console.WriteLine($"Cумма: {summcall}");
            int indexsurname = Surname.IndexOf(surname);
            Summ_calls[indexsurname-1] += summcall;
        }
        public void ClientCost()
        {
            Console.WriteLine("Введите фамилию"); // сумма для чела 
            string name = Console.ReadLine();
            if (Surname.Contains(name))
            {
                int index = Surname.IndexOf(name);

                Console.WriteLine(Summ_calls[index]);

            }
            else
            {
                Console.WriteLine("Таокго нет");
            }
        }
        public void TotalCost()
        {
            Console.WriteLine("Общая сумма"); // Сумма
            Console.WriteLine(Summ_calls.Sum());

        }

        internal class Program
        {
            static void Main(string[] args)
            {

                Console.WriteLine("Меню действий");
                Console.WriteLine("1. Добавить тариф");
                Console.WriteLine("2. Добавить клиента и звонок");
                Console.WriteLine("3. Найти стоимость звонков клиента по фамилии");
                Console.WriteLine("4. Показать общую стоимость всех звонков");
                Console.WriteLine("5. Показать все тарифы");
                Console.WriteLine("6. Выход");
                

                TarifType Type = new TarifType();
                People_and_Call people_And_Call = new People_and_Call();

                while(true) {
                    Console.Write("Выберите пункт меню: ");
                    int choice = Check.number();
                    Console.WriteLine($"Вы выбрали {choice}");
                    switch (choice)
                    {
                        case (int)Menu.AddTarif:
                            Type.AddTarif();
                            break;

                        case (int)Menu.AddСlient:
                            people_And_Call.AddPeople_and_Callt(Type);
                            break;

                        case (int)Menu.InfoClientSumm:
                            people_And_Call.ClientCost();
                            break;

                        case (int)Menu.InfoSumm:
                            people_And_Call.TotalCost();
                            break;

                        case (int)Menu.ShowTarif:
                            Type.Print();
                            break;
                        case (int)Menu.Exit:
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда!\n");
                            break;
                    }

                }















                        /////*#ТАРИФЫ */
                        ////Console.Write("Введите название тарифа:");
                        ////string newtarif = Console.ReadLine();
                        ////Console.Write("Введите цену тарифа:");
                        ////int newtarifcoat = Check.number();
                        ////Type.tarif.Add(newtarif);
                        ////Type.tarifcost.Add(newtarifcoat);
                        ////Type.Print();






                        //// добовляем чела и звонки 
                        //Console.Write("Введите фамилию: ");
                        //string surname = Console.ReadLine();
                        //if (people_And_Call.Surname.Contains(surname))
                        //{
                        //    Console.WriteLine("Есть");

                        //}
                        //else
                        //{
                        //    people_And_Call.Surname.Add(surname);
                        //    Console.WriteLine("Неут");
                        //}

                        //Console.Write("Введите количество звонков: ");
                        //int calls = Check.number();
                        //Console.Write("Введите тариф по котрому происходили звонки: \n");
                        //Type.Print();
                        //int numbertarif = Check.number();
                        //int summcall = calls * Type.tarifcost[numbertarif - 1];
                        //Console.WriteLine($"Cумма: {summcall}");

                        ////for (int i = 0; i < people_And_Call.Summ_calls.Count; i++)
                        ////{
                        ////    Console.WriteLine($"{i + 1}. Было : {people_And_Call.Summ_calls[i]} ");

                        ////}
                        //// добавили в список деньги 
                        //int indexsurname = people_And_Call.Surname.IndexOf(surname);
                        //people_And_Call.Summ_calls[indexsurname] += summcall;
                        ////for (int i = 0; i < people_And_Call.Summ_calls.Count; i++)
                        ////{
                        ////    Console.WriteLine($"{i + 1}. Стало : {people_And_Call.Summ_calls[i]} ");

                        ////}


                        //Console.WriteLine("Введите фамилию"); // сумма для чела 
                        //string name = Console.ReadLine();
                        //if (people_And_Call.Surname.Contains(name))
                        //{
                        //    int index = people_And_Call.Surname.IndexOf(name);

                        //    Console.WriteLine(people_And_Call.Summ_calls[index]);

                        //}
                        //else
                        //{
                        //    Console.WriteLine("Таокго нет");
                        //}


                        //Console.WriteLine("Сумма"); // Сумма
                        //Console.WriteLine(people_And_Call.Summ_calls.Sum());




                        // ENUM С SWITCH И КЕЙС 
                }
            }



        }
    }


