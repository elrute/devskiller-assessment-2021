using System.Collections.Generic;
using System.Linq;

namespace FilterAndRank
{
    public class Ranking
    {
        public static IList<Person> FilterByCountryWithRank(IList<Person> people, IList<string> countries, int minRank, int maxRank, int maxCount)
        {
            // TODO: write your solution here.  Do not change the method signature in any way, or validation of your solution will fail.
            return people.Take(maxCount).ToList();            
        }
    }
}
