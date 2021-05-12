using System.Collections.Generic;
using System.Linq;

namespace FilterAndRank
{
    public class Ranking
    {
        public static IList<Person> FilterByCountryWithRank(IList<Person> people, IList<string> countries, int minRank, int maxRank, int maxCount)
        {
            //I keep normalizedCountries appart to lowercase the list only once.
            //It could be researched (with more time) if linq is clever enough internally, if you lowercase in every comparison.
            //Since this creates a new list (to use indexOf down below), depending on the expected length, this might be an issue
            //We could also use ConvertAll here
            var normalizedCountries = countries.Select(d => d.ToLower()).ToList(); 

            var selected = people.Where(p => normalizedCountries.Contains(p.country.ToLower()) && p.ranking >= minRank && p.ranking <= maxRank)
                .OrderBy(x => x.ranking)
                .ThenBy(y => normalizedCountries.IndexOf(y.country.ToLower()))
                .ThenBy(z => z.name.ToLower());

            if (selected.Count() > maxCount)
            {
                var lastRank = selected.ElementAt(maxCount - 1).ranking;
                return selected.TakeWhile(n => n.ranking <= lastRank).ToList(); //take all elements of that rank
            }
            else
            {
                return selected.ToList();
            }                           
        }        
    }
}
