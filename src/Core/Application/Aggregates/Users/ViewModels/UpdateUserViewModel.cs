namespace Application.Aggregates.Users.ViewModels;

public class UpdateUserViewModel : CreateUserViewModel
{
    public UpdateUserViewModel()
    {
    }


    public Guid Id { get; set; }
}
