namespace FilterAndRank
{        
    public struct Person
    {
        public readonly string name;
        public readonly int ranking;
        public readonly string country;

        public Person(string name, int ranking, string country)
        {
            this.name = name;
            this.ranking = ranking;
            this.country = country;
        }       

        public override string ToString()
        {
            return $"{name}:{ranking}:{country}";
        }
    }
}
