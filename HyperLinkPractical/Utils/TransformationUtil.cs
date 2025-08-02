using HyperLinkPractical.Models;

namespace HyperLinkPractical.Utils
{
    public static class TransformationUtil
    {
        public static bool StringToBool(string status)
        {
            if (string.IsNullOrEmpty(status)) return false;
            return status.Trim().ToLower() == "active";
        }

        public static bool EvaluateCriteria(Contact c, Func<Contact, bool> criteria)
        {
            return criteria(c);
        }

        public static bool CheckIsMember(Contact c, Func<Contact, bool> isMemberCriteria)
        {
            return isMemberCriteria(c);
        }
    }

}
