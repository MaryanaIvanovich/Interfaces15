using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces15
{
    internal class ArithProgression : ISeries
    {
        int step;
        int startNumber;
        int currentNumber;
        public int GetNext()
        {
            currentNumber += step;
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
        public void SetStep(int s) 
        {
            step = s;
        }
    }
}
