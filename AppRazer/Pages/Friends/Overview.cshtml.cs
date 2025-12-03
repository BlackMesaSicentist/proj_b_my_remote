using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppRazer.Pages.Friends
{
    public class OverviewModel : PageModel
    {
        private readonly IAddressesService _adressService;
        private readonly IAdminService _adminService;
        public List<IFriend> Friends { get; set; } = new List<IFriend>();
        public IEnumerable<Models.DTO.GstUsrInfoFriendsDto>? CountryInfo;

        public async Task<IActionResult> OnGet()
        {
            var adresses = await _adressService.ReadAddressesAsync(true, false, "Denmark", 0, 10);
            var info = await _adminService.GuestInfoAsync();
            CountryInfo = info.Item.Friends.Where(f => f.Country == "Denmark").ToList();
            return Page();
        }

        public OverviewModel(IAddressesService addressService, IAdminService adminService)
        {
            _adressService = addressService;
            _adminService = adminService;
        }
    }
}
