using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectInterfaceORM.Models.Admin;

namespace ProjectInterfaceORM.ViewModels
{
    public class WorkspaceRoomViewModel
    {
        public WorkspaceRoom Room { get; set; } = new WorkspaceRoom();
        public IFormFile? ImageFile { get; set; }
        public IEnumerable<SelectListItem> Branches { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Amenities { get; set; } = new List<SelectListItem>();
        public List<int> SelectedAmenityIds { get; set; } = new List<int>();
    }
}
