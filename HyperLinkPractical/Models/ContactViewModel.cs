namespace HyperLinkPractical.Models
{
    public class ContactViewModel
    {
        public string MappingJson { get; set; }
        public string MappingJsonType { get; set; }
        public DateTime JoiningDateCriteria { get; set; } = DateTime.Now;
        public List<string> MemberTypesForIsMember { get; set; } = ["Senior Manager", "Escalation Manager", "Sales Manager"];
        public List<ContactGridDto> Contacts { get; set; } = new();
    }
}
