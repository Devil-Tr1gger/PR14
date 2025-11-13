using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR14
{
    class Program
    {
        static void Main0()
        {
            Instrument[] band = { new Guitar(), new Drum(), new Instrument() };
            foreach (var i in band)
                i.Play();
        }
        static void Main1()
        {
            Message[] messages = { new Email(), new SMS(), new Message() };
            foreach (var m in messages)
                m.Send();
        }
        static void Main2()
        {
            Food[] lunch = { new Pizza(), new Burger(), new Food() };
            foreach (var f in lunch)
                f.Eat();
        }
        static void Main3()
        {
            Shape[] shapes = { new Circle(), new Triangle() };
            foreach (var s in shapes)
                Console.WriteLine(s.Draw());
        }
        static void Main4()
        {
            Player[] team = { new Warrior(), new Archer(), new Player() };
            foreach (var p in team)
                p.Attack();
        }
    }
}
