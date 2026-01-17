using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Behavioural
{
    public class StrategyPattern
    {
        /*
         *  strategy Pattern 
         *  
         *  strategy pattern defines a family of algorithms, encapsulates each algorithm, 
         *  and makes the algorithms interchangeable within that family.
         *  
         *  How do I SWITCH behavior cleanly at runtime?”
         * 
         */

        public interface ISortingStrategy
        {
            void Sort(List<int> list);
        }

        public class BubbleSortStrategy : ISortingStrategy
        {
            public void Sort(List<int> list)
            {
                Console.WriteLine("Sorting using Bubble Sort");
                // Bubble sort logic here
            }
        }

        public class QuickSortStrategy : ISortingStrategy
        {
            public void Sort(List<int> list)
            {
                Console.WriteLine("Sorting using Quick Sort");
                // Quick sort logic here
            }
        }

        public class Sorter
        {
            private ISortingStrategy _sortingStrategy;
            public Sorter(ISortingStrategy sortingStrategy)
            {
                _sortingStrategy = sortingStrategy;
            }
            public void SetSortingStrategy(ISortingStrategy sortingStrategy)
            {
                _sortingStrategy = sortingStrategy;
            }
            public void Sort(List<int> list)
            {
                _sortingStrategy.Sort(list);
            }
        }
    }
}
