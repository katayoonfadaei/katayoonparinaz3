using System;

namespace AnimalInterfaceExample
{
    interface IAnimal
    {
        void Walk();
        void Eat();
        void Sleep();
        void MakeSound();
    }

    // کلاس اسب
    class Horse : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("Horse gallops majestically across the field.");
        }

        public void Eat()
        {
            Console.WriteLine("Horse eats hay and grass.");
        }

        public void Sleep()
        {
            Console.WriteLine("Horse sleeps while standing quietly.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Horse neighs: Neighhh!");
        }
    }

    // کلاس شیر
    class Lion : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("Lion walks proudly through the savannah.");
        }

        public void Eat()
        {
            Console.WriteLine("Lion eats meat — it hunts for food.");
        }

        public void Sleep()
        {
            Console.WriteLine("Lion sleeps under a shade in the heat.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Lion roars: ROAAARR!");
        }
    }

    // کلاس فیل
    class Elephant : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("Elephant moves slowly but powerfully.");
        }

        public void Eat()
        {
            Console.WriteLine("Elephant eats leaves and bananas with its trunk.");
        }

        public void Sleep()
        {
            Console.WriteLine("Elephant sleeps standing up for short periods.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Elephant trumpets: TRUUUMP!");
        }
    }

    // کلاس جغد
    class Owl : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("Owl flutters its wings and perches on branches.");
        }

        public void Eat()
        {
            Console.WriteLine("Owl eats mice and small insects at night.");
        }

        public void Sleep()
        {
            Console.WriteLine("Owl sleeps during the day, hidden in trees.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Owl hoots softly: Hoo-hoo!");
        }
    }

    class Program
    {
        static void Main()
        {
            IAnimal[] animals = {
                new Horse(),
                new Lion(),
                new Elephant(),
                new Owl()
            };

            foreach (var animal in animals)
            {
                animal.Walk();
                animal.Eat();
                animal.Sleep();
                animal.MakeSound();
                Console.WriteLine("----------------------------------");
            }
        }
    }
}
