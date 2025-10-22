namespace project_ecommers.Helper
{
    public static  class ShouldMapHelper
    {
        public static bool ShouldMap(object srcMember)
        {
            if (srcMember is string s)
            {
                // ❌ Không map nếu null, rỗng, toàn khoảng trắng, hoặc == "string"
                return !string.IsNullOrWhiteSpace(s) && s != "string";
            }

            if (srcMember is int i) return i > 0;             // số int
            if (srcMember is decimal d) return d > 0;        // số decimal
            if (srcMember is double db) return db > 0;       // số double
            if (srcMember is long l) return l > 0;           // số long

            return srcMember != null;
        }
    }
}
