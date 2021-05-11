using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FilterAndRank.Tests
{
    public class RankingTests
    {
        // TODO: add additional test cases here of other patterns that concern you, all test cases you add must pass        

        [Test]
        public void TestBasicQueryForOneCountry()
        {            
            var expected = new List<Person>
            {
                new Person("Jennifer", 1, "Canada"),
                new Person("Stacey", 2, "Canada"),
                new Person("Michael", 3, "Canada"),
                new Person("Faerfy", 4, "Canada"),
                new Person("Lonnie", 5, "Canada")
            };
            var actual = Ranking.FilterByCountryWithRank(testAllPeople, new List<string>() { "Canada" }, 1, 10, 5);

            Assert.AreEqual(expected, actual);
        }    

        private static IList<Person> testAllPeople = new List<Person> {
            new Person("Frank", 1, "USA"),
            new Person("David", 2, "USA"),
            new Person("Amy", 3, "USA"),
            new Person("Dana", 3, "USA"),
            new Person("Jeff", 4, "USA"),
            new Person("Zinsky", 4, "USA"),
            new Person("Pila", 5, "USA"),
            new Person("Nord", 6, "USA"),
            new Person("Frances", 7, "USA"),
            new Person("Lulu", 8, "USA"),
            new Person("Zila", 8, "USA"),
            new Person("Derik", 8, "USA"),
            new Person("Kevin", 9, "USA"),
            new Person("Laurie", 10, "USA"),
            new Person("Maria", 11, "USA"),

            new Person("Jennifer", 1, "Canada"),
            new Person("Stacey", 2, "Canada"),
            new Person("Michael", 3, "Canada"),
            new Person("Faerfy", 4, "Canada"),
            new Person("Lonnie", 5, "Canada"),
            new Person("Zerk", 6, "Canada"),
            new Person("George", 7, "Canada"),
            new Person("Lindsly", 8, "Canada"),
            new Person("Deborah", 9, "Canada"),
            new Person("Tammy", 10, "Canada"),
            new Person("Tamarak", 11, "Canada"),
            new Person("Leah", 12, "Canada"),

            new Person("Amelia", 1, "Mexico"),
            new Person("Pamela", 2, "Mexico"),
            new Person("Ana Sofia", 2, "Mexico"),
            new Person("Maria Fernanda", 3, "Mexico"),
            new Person("Jorge", 4, "Mexico"),
            new Person("Luis", 5, "Mexico"),
            new Person("Pancho", 5, "Mexico"),
            new Person("Francisco", 5, "Mexico"),
            new Person("Denaldo", 5, "Mexico"),
            new Person("Ala", 5, "Mexico"),
            new Person("Paula", 5, "Mexico"),
            new Person("Kimberlia", 5, "Mexico"),
            new Person("Carlos", 5, "Mexico"),
            new Person("Mimi", 6, "Mexico")
        }.Select(p => new { person = p, guid = Guid.NewGuid() })
            .OrderBy(p => p.guid)
            .Select(p => p.person)
            .ToList(); // shuffle

    }
}