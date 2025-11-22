namespace Application.Aggregates.Users.ViewModels;

public class CreateUserViewModel
{
    public CreateUserViewModel()
    {
    }


    public string Username { get; set; }
    public string Password { get; set; }
    public string Mobile { get; set; }
    public bool IsActive { get; set; }
}
