using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces15
{
    internal class GeomProgression : ISeries
    {
        int denominator;
        int startNumber;
        int currentNumber;
        public int GetNext()
        {
            currentNumber *= denominator;
            return currentNumber;
        }
        public void Reset()
        {
            currentNumber = startNumber;
        }
        public void SetStart(int x)
        {
            startNumber = x;
            currentNumber = startNumber;
        }
        public void SetDenominator(int d)
        {
            denominator = d;
        }
    }
}
