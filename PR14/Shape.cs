using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR14
{
    public abstract class Shape
    {
        public abstract string Draw();
    }

    public class Circle : Shape
    {
        public override string Draw()
        {
            return "Рисую круг";
        }
    }

    public class Triangle : Shape
    {
        public override string Draw()
        {
            return "Рисую треугольник";
        }
    }
}
