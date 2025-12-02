using System;

/*Даний інтерфейс поганий тим, що він включає занадто багато методів.
 А що, якщо наш клас товарів не може мати знижок або промокодом, або для нього немає сенсу встановлювати матеріал з 
 якого зроблений (наприклад, для книг). Таким чином, щоб не реалізовувати в кожному класі невикористовувані в ньому методи, краще 
розбити інтерфейс на кілька дрібних і кожним конкретним класом реалізовувати потрібні інтерфейси.
Перепишіть, розбивши інтерфейс на декілька інтерфейсів, керуючись принципом розділення інтерфейсу. 
Опишіть класи книжки (розмір та колір не потрібні, але потрібна ціна та знижки) та верхній одяг (колір, розмір, ціна знижка),
які реалізують притаманні їм інтерфейси.*/

//ISP 

namespace Solid4
{
    interface IPrice
    {
        void SetPrice(double price);
    }

    interface IDiscountable
    {
        void ApplyDiscount(String discount);
        void ApplyPromocode(String promocode);
    }

    interface ISpecifiable
    {
        void SetColor(byte color);
        void SetSize(byte size);
    }

    class Book : IPrice, IDiscountable
    {
        public void SetPrice(double price)
        {
            Console.WriteLine($"Book price set to {price}");
        }

        public void ApplyDiscount(String discount)
        {
            Console.WriteLine($"aply discount '{discount}'");
        }

        public void ApplyPromocode(String promocode)
        {
            Console.WriteLine($"aply promocode '{promocode}'");
        }
    }

    class Outerwear : IPrice, IDiscountable, ISpecifiable
    {
        public void SetPrice(double price)
        {
            Console.WriteLine($"outerwear price set to {price}");
        }

        public void ApplyDiscount(String discount)
        {
            Console.WriteLine($"applying discount '{discount}' to outerwear.");
        }

        public void ApplyPromocode(String promocode)
        {
            Console.WriteLine($"applying promocode '{promocode}' to outerwear.");
        }

        public void SetColor(byte color)
        {
            Console.WriteLine($"outerwear color set to {color}");
        }

        public void SetSize(byte size)
        {
            Console.WriteLine($"outerwear size set to {size}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Console.ReadKey();
        }
    }
}
