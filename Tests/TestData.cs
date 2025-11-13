using Base;

namespace Tests
{
    internal static class TestData
    {
        public static IEnumerable<object[]> GetUsers()
        {
            yield return new User[] {  // all have same password "secret_sauce"
                new("problem_user"),
                new("locked_out_user"),
                new("perfomance_glitch_user"),
                new("error_user"),
                new("visual_user"),
                new() // "standard_user"
            };
        }
    }
}
