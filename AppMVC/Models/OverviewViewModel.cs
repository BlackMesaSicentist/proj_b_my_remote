using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services;
using Services.Interfaces;
using global::Models.DTO;

namespace AppMVC.Models;

public class OverviewViewModel
{
    public IEnumerable<GstUsrInfoFriendsDto>? CountryInfo;
}
