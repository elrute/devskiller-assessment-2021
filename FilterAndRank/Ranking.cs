using System.Collections.Generic;
using System.Linq;

namespace FilterAndRank
{
    public class Ranking
    {
        public static IList<Person> FilterByCountryWithRank(IList<Person> people, IList<string> countries, int minRank, int maxRank, int maxCount)
        {
            var normalizedCountries = countries.Select(d => d.ToLower()).ToList(); //I keep this appart to do it only once per country.
                                                                         //It could be researched (with more time) if linq is clever enough internally, if you lowercase in every comparison.
                                                                         //Since this creates a new list, depending on the expected length, this might be an issue
                                                                         //We could use also ConvertAll here

            var selected = people.Where(p => normalizedCountries.Contains(p.country.ToLower()) && p.ranking >= minRank && p.ranking <= maxRank)
                .OrderBy(x => x.ranking)
                .ThenBy(y => normalizedCountries.IndexOf(y.country.ToLower()))
                .ThenBy(z => z.name.ToLower());

            if (selected.Count() > maxCount)
            {
                var lastRank = selected.ElementAt(maxCount - 1).ranking;
                return selected.TakeWhile(n => n.ranking <= lastRank).ToList();
            }
            else
            {
                return selected.ToList();
            }                           
        }        
    }
}
