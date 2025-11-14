using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;

namespace AnhTuanWPF.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? message;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    public async Task SignIn(string? password)
    {
        if (IsBusy) return;
        IsBusy = true;
        Message = null;
        try
        {
            var result = await _authService.SignInAsync(Email, password ?? string.Empty);
            switch (result)
            {
                case SignInResult.Admin:
                    OnSignedIn?.Invoke(this, SignInResult.Admin);
                    break;
                case SignInResult.Customer:
                    OnSignedIn?.Invoke(this, SignInResult.Customer);
                    break;
                default:
                    Message = "Email hoặc mật khẩu không đúng";
                    break;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    public event EventHandler<SignInResult>? OnSignedIn;
}
