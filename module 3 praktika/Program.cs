using System;
using System.Collections.Generic;
interface IPayment
{
    void ProcessPayment(double amount);
}
class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount) => Console.WriteLine($"Оплата {amount} картой прошла успешно");
}

class PayPalPayment : IPayment
{
    public void ProcessPayment(double amount) => Console.WriteLine($"Оплата {amount} через PayPal прошла успешно");
}

class BankTransferPayment : IPayment
{
    public void ProcessPayment(double amount) => Console.WriteLine($"Оплата {amount} банковским переводом прошла успешно");
}

interface IDelivery
{
    void DeliverOrder(Order order);
}

class CourierDelivery : IDelivery
{
    public void DeliverOrder(Order order) => Console.WriteLine("Заказ доставлен курьером");
}

class PostDelivery : IDelivery
{
    public void DeliverOrder(Order order) => Console.WriteLine("Заказ отправлен почтой");
}

class PickUpPointDelivery : IDelivery
{
    public void DeliverOrder(Order order) => Console.WriteLine("Заказ можно забрать в пункте выдачи");
}

interface INotification
{
    void SendNotification(string message);
}

class EmailNotification : INotification
{
    public void SendNotification(string message) => Console.WriteLine($"Email: {message}");
}

class SmsNotification : INotification
{
    public void SendNotification(string message) => Console.WriteLine($"SMS: {message}");
}

interface IDiscount
{
    double ApplyDiscount(double total);
}

class NoDiscount : IDiscount
{
    public double ApplyDiscount(double total) => total;
}

class PercentDiscount : IDiscount
{
    private readonly double percent;
    public PercentDiscount(double percent) => this.percent = percent;
    public double ApplyDiscount(double total) => total - total * percent / 100;
}

class DiscountCalculator
{
    private readonly IDiscount discount;
    public DiscountCalculator(IDiscount discount) => this.discount = discount;
    public double Calculate(double total) => discount.ApplyDiscount(total);
}

class Order
{
    public List<(string Item, double Price)> Items { get; } = new();
    public IPayment PaymentMethod { get; set; }
    public IDelivery DeliveryMethod { get; set; }
    public INotification NotificationMethod { get; set; }
    public DiscountCalculator DiscountCalculator { get; set; }


public void AddItem(string item, double price) => Items.Add((item, price));

    public double GetTotalPrice()
    {
        double total = 0;
        foreach (var item in Items) total += item.Price;
        return DiscountCalculator?.Calculate(total) ?? total;
    }

    public void CompleteOrder()
    {
        double total = GetTotalPrice();
        PaymentMethod.ProcessPayment(total);
        DeliveryMethod.DeliverOrder(this);
        NotificationMethod.SendNotification($"Ваш заказ на сумму {total} успешно оформлен");
    }


}

class Program
{
    static void Main()
    {
        Order order = new Order
        {
            PaymentMethod = new CreditCardPayment(),
            DeliveryMethod = new CourierDelivery(),
            NotificationMethod = new SmsNotification(),
            DiscountCalculator = new DiscountCalculator(new PercentDiscount(10))
        };


    order.AddItem("Моисеев Руслан", 5000);
        order.AddItem("Чернов Ален", 7000);
        order.AddItem("Адилмагамбетов Аскар", 6000);
        order.AddItem("Абубакаров Тимур", 5500);
        order.AddItem("Пузанов Роман", 7200);
        order.AddItem("Атай Тимур", 4800);

        order.CompleteOrder();
    }


}
