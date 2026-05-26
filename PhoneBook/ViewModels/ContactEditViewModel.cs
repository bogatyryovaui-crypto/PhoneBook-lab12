using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Models.Entities;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;
        private readonly PhoneBookDbContext _context;
        private Contact _contact = null!;

        public string EditName
        {
            get => _contact.Name;
            set { _contact.Name = value; OnPropertyChanged(); }
        }

        public string EditPhone
        {
            get => _contact.Phone;
            set { _contact.Phone = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigation, PhoneBookDbContext context)
        {
            _navigation = navigation;
            _context = context;
            SaveCommand = new RelayCommand(SaveContact);
            CancelCommand = new RelayCommand(() => _navigation.NavigateTo<ContactsListViewModel>());
        }

        private void SaveContact()
        {
            _context.Entry(_contact).State = EntityState.Modified;
            _context.SaveChanges();
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c)
            {
                _contact = c;
            }
        }
    }
}