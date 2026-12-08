namespace QCCircleProject.Utilities
{
    public static class InputText
    {
        // Cuts browser-supplied text to the column size so saving never fails
        public static string Limit(string value, int maxLength)
        {
            if (value == null || value.Length <= maxLength)
            {
                return value;
            }
            return value.Substring(0, maxLength);
        }
    }
}
