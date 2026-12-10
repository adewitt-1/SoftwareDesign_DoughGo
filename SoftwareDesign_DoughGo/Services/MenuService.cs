public class MenuService
{
    private readonly List<IMenuItem> _menuItems;

    public MenuService()
    {
        _menuItems = new List<IMenuItem>();
    }

    public List<IMenuItem> GetMenuItems()
    {
        return _menuItems;
    }

    public void AddMenuItem(IMenuItem menuItem)
    {
        _menuItems.Add(menuItem);
    }

    public void RemoveMenuItem(IMenuItem menuItem)
    {
        _menuItems.Remove(menuItem);
    }
}