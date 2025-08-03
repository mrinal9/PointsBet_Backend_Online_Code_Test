namespace PointsBet_Backend_Online_Code_Test
{

    /*
    Improve a block of code as you see fit in C#.
    You may make any improvements you see fit, for example:
      - Cleaning up code
      - Removing redundancy
      - Refactoring / simplifying
      - Fixing typos
      - Any other light-weight optimisation
    */
    public static class StringFormatter
    {

        //Code to improve
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            return items != null && items.Length > 0
                    ? string.Join(", ",
                        items.Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(x => $"{quote}{x.Trim()}{quote}"))
                    : string.Empty;
        }
    }
}
