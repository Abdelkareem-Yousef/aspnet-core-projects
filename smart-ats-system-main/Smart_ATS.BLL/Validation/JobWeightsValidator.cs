namespace Smart_ATS.BLL.Validation
{
    /// <summary>BR-01: the four matching weights must each be 0–100 and must total exactly 100.</summary>
    public static class JobWeightsValidator
    {
        public const int RequiredTotal = 100;

        public static IReadOnlyList<string> Validate(int required, int preferred, int experience, int education)
        {
            var errors = new List<string>();

            void CheckRange(string name, int value)
            {
                if (value < 0 || value > 100)
                    errors.Add($"{name} weight must be between 0 and 100.");
            }

            CheckRange("Required skills", required);
            CheckRange("Preferred skills", preferred);
            CheckRange("Experience", experience);
            CheckRange("Education", education);

            var total = required + preferred + experience + education;
            if (total != RequiredTotal)
                errors.Add($"The matching weights must add up to {RequiredTotal} (they currently add up to {total}).");

            return errors;
        }

        public static bool IsValid(int required, int preferred, int experience, int education) =>
            Validate(required, preferred, experience, education).Count == 0;
    }
}
