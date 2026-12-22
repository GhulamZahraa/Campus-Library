using Microsoft.AspNetCore.Mvc;

namespace CampusLib.ViewComponents;

public class NotificationBellViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
