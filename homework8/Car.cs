using System;
using System.Collections.Generic;
using System.Text;

namespace homework8
{
    internal class Car
    {
       
            private string brand;
            private string model;
            private int year;
            private double price;
            private string color;

           
            public Car(string brand, string model, int year, double price, string color)
            {
                Brand = brand;
                Model = model;
                Year = year;
                Price = price;
                Color = color;
            }

            public string Brand
            {
                get { return brand; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        brand = value;
                    else
                        brand = "Unknown";
                }
            }

            public string Model
            {
                get { return model; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        model = value;
                    else
                        model = "Unknown";
                }
            }

            public int Year
            {
                get { return year; }
                set
                {
                    if (value >= 1900 )
                        year = value;
                    else
                        year = 2000;
                }
            }

            public double Price
            {
                get { return price; }
                set
                {
                    if (value >= 0)
                        price = value;
                    else
                        price = 0;
                }
            }

            public string Color
            {
                get { return color; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        color = value;
                    else
                        color = "Unknown";
                }
            }

            public void PrintInfo()
            {
                Console.WriteLine($"{Brand} {Model} {Year} {Price} {Color}");
            }

            public bool IsNew()
            {
                return Year >= 2022;
            }

            public bool IsExpensive()
            {
                return Price > 50000;
            }

            public void Discount(double percent)
            {
                if (percent > 0 && percent <= 100)
                    Price -= Price * percent / 100;
            }

            public void ChangeColor(string newColor)
            {
                if (!string.IsNullOrWhiteSpace(newColor))
                    Color = newColor;
            }
        }
    }
