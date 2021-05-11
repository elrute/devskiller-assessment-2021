**note:** *You are given more time than needed to solve the problem, so please read these instructions thoroughly. This project is setup for .NET Core 3.x. Please use your normal C# IDE/Editor for development.*

## Writing the filter and ranking function.

We have a collection of `Person` objects, with the following fields:

* `name` (string)
* `ranking` (integer)
* `country` (string)

You are to implement a filtering and ranking function with the following method signature:

```csharp
public static IList<Person> FilterByCountryWithRank(
    IList<Person> people,
    IList<string> countries,
    int minRank,
    int maxRank,
    int maxCount
)
```

The following are the requirements for this function:

* Persons should be filtered by a list of countries, so that only those persons in the specified countries are returned.  All non matching persons are filtered out.  Country names are not guaranteed to be normalized to any specific case (case insensitive).
* Persons should be filtered by a range of rankings so that all persons are between `minRank` and `maxRank` inclusively.
* Persons should be ordered by their ranking, and when there is a tie, they should be ordered by the countries to match the same order as specified in the `countries` list, and any further tie should be broken by the order of their names (case insensitive).
* The function should return at most `maxCount` items **unless** this would divide a rank, and in that case more items should be returned so that all persons of the same rank are returned.   See the exampe below for more information.

You can find an empty version of the function in `Ranking.cs`.  Please write
your implementation there, but do not change the signature of the method or you will break automatic
testings.  

You are given extra time to ensure that you can:

* write clean code.
* write well-structured code.
* write idiomatic code.
* write reasonable optimal code for an input size of less than 500 persons.
* write a full set of unit tests (see `RankingTests.cs` for an example test case).

All of these elements are reviewed during evaluation of your code.  Total implementation time is less of a consideration.

Some examples, for clarity:  (_note, these do not match the unit test data, and are here to help explain the requirements_)

Given this input:

```text
Person:  Santiago, rank 1, country Aruba
Person:  Linda,    rank 2, country Aruba
Person:  Adena,    rank 1, country Zimbabwe
Person:  Marisma,  rank 2, country Zimbabwe
```

> calling the function with countries `["Zimbabwe", "Aruba"]`, this would order matches within the same rank by this same order.  "Zimbabwe" first, "Aruba" second.

```text
Person:  Adena,    rank 1, country Zimbabwe
Person:  Santiago, rank 1, country Aruba
Person:  Marisma,  rank 2, country Zimbabwe
Person:  Linda,    rank 2, country Aruba
```

> calling the function with countries `["Zimbabwe", "Aruba"]` and a `maxCount` of `3` could return 3 or more items to avoid breaking up a rank.

```text
Person:  Adena,    rank 1, country Zimbabwe
Person:  Santiago, rank 1, country Aruba
Person:  Marisma,  rank 2, country Zimbabwe  <--- don't stop here, we need all rank 2 people regardless of the max!
Person:  Linda,    rank 2, country Aruba
```