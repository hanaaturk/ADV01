using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01;

public class Range<T> where T : IComparable<T>
{
    public T Min { get; set; }
    public T Max { get; set; }

    public Range(T _min , T _max)
    {
        Min = _min; 
        Max = _max;
    }

    public bool IsRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }

    public int Length()
    {
        dynamic x = Max;
        dynamic y = Min;

        return x - y;
    }
}
