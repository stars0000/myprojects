using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Quizapp.viewmodels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        string fullname;

        [ObservableProperty]
        string age;

        [RelayCommand]
        public async Task SubmitAsync()
        {
            if (string.IsNullOrWhiteSpace(fullname))
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please enter your name", "Ok"); 
                return;
            }

            if (string.IsNullOrWhiteSpace(age) || !int.TryParse(age, out int ageValue) || ageValue <= 0)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please enter a valid age", "Ok"); 
                return;
            }


            string userName = fullname;
            int userAge = ageValue;


            await Shell.Current.DisplayAlertAsync("Success", $"Welcome {userName}, age {userAge}!", "Ok");

            await Shell.Current.GoToAsync(nameof(Questionpage1));
            fullname = string.Empty;
            age = string.Empty;
        }
    }
}