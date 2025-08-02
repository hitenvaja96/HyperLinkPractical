using AutoMapper;
using HyperLinkPractical.Models;
using HyperLinkPractical.Repository;
using HyperLinkPractical.Utils;
using Newtonsoft.Json;

namespace HyperLinkPractical.Services
{
    public interface IContactService
    {
        Task LoadDataAndSaveAsync(string api1Json,
            string mappingJsonType,
            Func<Contact, bool> filterCriteria,
            Func<Contact, bool> isMemberCriteria);
        Task<List<ContactGridDto>> GetAllContactsAsync();
    }

    public class ContactService : IContactService
    {
        private readonly IContactRepository _repo;
        private readonly IMapper _mapper;
        public ContactService(IContactRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task LoadDataAndSaveAsync(string api1Json,
            string mappingJsonType,
            Func<Contact, bool> filterCriteria,
            Func<Contact, bool> isMemberCriteria)
        {
            List<Api1ContactDto> api1List = new List<Api1ContactDto>();
            List<Api2ContactDto> api2List = new List<Api2ContactDto>();

            if (mappingJsonType.Equals("API 1", StringComparison.InvariantCulture))
            {
                api1List = JsonConvert.DeserializeObject<List<Api1ContactDto>>(api1Json);
            }
            else 
            { 
                api2List = JsonConvert.DeserializeObject<List<Api2ContactDto>>(api1Json); 
            }

            var contacts = new List<Contact>();

            foreach (var c1 in api1List)
            {
                var contact = _mapper.Map<Contact>(c1);
                contact.ContactKey = Guid.NewGuid();
                if (!filterCriteria(contact)) continue;
                contact.IsMember = TransformationUtil.CheckIsMember(contact, isMemberCriteria);
                contacts.Add(contact);
            }

            foreach (var c2 in api2List)
            {
                var contact = _mapper.Map<Contact>(c2);
                contact.ContactKey = Guid.NewGuid();
                if (!filterCriteria(contact)) continue;
                contact.IsMember = TransformationUtil.CheckIsMember(contact, isMemberCriteria);
                contacts.Add(contact);
            }

            await _repo.AddRangeAsync(contacts);
        }

        public async Task<List<ContactGridDto>> GetAllContactsAsync()
        {
            var result = new List<ContactGridDto>();
            var contacts = await _repo.GetAllAsync();
            foreach (var c in contacts)
            {
                result.Add(_mapper.Map<ContactGridDto>(c));
            }
            return result;
        }
    }

}
