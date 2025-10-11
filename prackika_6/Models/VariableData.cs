using prackika_6.Data;

namespace prackika_6.Models;

internal class VariableData
{
    public static User authUser { get; set; }
    public static User selectedUser { get; set; }
    public static Product selectedItem { get; set; }
    public static Role selectedRole { get; set; }
}
