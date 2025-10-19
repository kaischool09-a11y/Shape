using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Shapes
    {
        public string color { get; set; }

        public Shapes(string Color)
        {
            this.color = Color;
        }

    
    public virtual double Area()
        {
            return 0;
        }
        public virtual double Perimeter()
        {
            return 0;
        }
    }
  
    }
