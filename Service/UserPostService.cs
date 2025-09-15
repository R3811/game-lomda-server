using Data;
using Entitis.Entitis;
using Entitis.Interfaces;
using System.Text.RegularExpressions;
using Entitis.DTo.Users;
using Microsoft.Identity.Client;
using Entitis.Helpers;
using Entitis.Interfaces.ISupport;


namespace Service
{
    public class UserPostService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITempRepository _tempRepository;
        private readonly UserPackageService _userPackageService;
        private readonly ISupporter _supporter;
        private readonly ValidateClass _validateClass;

        public UserPostService(IUserRepository ur, ITempRepository tempRepository, UserPackageService userPackage,ISupporter supporter, ValidateClass validateClass)
        {
            _userRepository = ur;
            _tempRepository = tempRepository;
            _userPackageService = userPackage;
            _supporter = supporter;
            _validateClass = validateClass;
        }

        public async Task AddUserAndPackageAsync(User user, UserPackage userPackage)
        {
            using (var transaction = await _supporter.BeginTransactionAsync())
            {
                try
                {
                    int userId = await AddUserAsync(user);

                    userPackage.UserId = userId;
                    await _userPackageService.SetUserPackageAsync(userPackage);

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<int> AddUserAsync(User user)
        {
            try
            {
                string error = await ValidateManagerPasswordAsync(user.ManagerPassword);
                if (error != null)
                    throw new Exception("סיסמת מנהל לא מתאפשרת");

                bool existsAsTemp = await _tempRepository.IsTempExsist(user.Email);
                if (existsAsTemp)
                    await _tempRepository.RemoveRegistered(user.Email);

                await _userRepository.AddUserAsync(user);
                return user.UserId;
            }
            catch (Exception ex)
            {
                throw new Exception($"שגיאה בהוספת המשתמש: {ex.Message}");
            }
        }

        public async Task<bool> IsValidateUserDetails(CorrectUserDetailsDTo correctUser)
        {
            List<string> errors = await ValidateUserDetails(correctUser);
            if (errors.Any())
            {
                throw new AggregateException("שגיאות בוולידציה", errors.Select(e => new Exception(e)));
            }
            return true;
        }

        public async Task<List<string>> ValidateUserDetails(CorrectUserDetailsDTo correctUser)
        {
            var errors = new List<string>();

            string subscriptionPrefixError = await ValidateSubscriptionPrefixErrorAsync(correctUser.SubscriptionPrefix);
            if (subscriptionPrefixError != null)
            {
                errors.Add(subscriptionPrefixError);
            }

            string firstNameError =_validateClass.ValidateName(correctUser.FirstName);
            if (firstNameError != null)
            {
                errors.Add(firstNameError);
            }

            string lastNameError =_validateClass.ValidateName(correctUser.LastName);
            if (lastNameError != null)
            {
                errors.Add(lastNameError);
            }

            string emailError = await ValidateEmailAsync(correctUser.Email);
            if (emailError != null)
            {
                errors.Add(emailError);
            }

            string phoneError = _validateClass.ValidatePhone(correctUser.Phone);
            if (phoneError != null)
            {
                errors.Add(phoneError);
            }

            return errors;
        }

        public async Task<string> ValidateManagerPasswordAsync(string managerPassword)
        {
            bool existingManagerPassword = await _userRepository.IsManagerPasswordExsistAsync(managerPassword);
            if (existingManagerPassword)
                return "שגיאה: סיסמא זו כבר בשימוש";

            return null;
        }
        public async Task<string> ValidateSubscriptionPrefixErrorAsync(string SubscriptionPrefix)
        {
            bool existingSubscriptionPrefix = await _userRepository.IsSubscriptionPrefixExsistAsync(SubscriptionPrefix);
            if (existingSubscriptionPrefix)
                return "שגיאה: סיסמא זו כבר בשימוש";

            return null;
        }
        public async Task<string> ValidateEmailAsync(string email)
        {
            string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]+$";
            if (string.IsNullOrEmpty(email) || !Regex.IsMatch(email, pattern))
            {
                return "אימייל לא תקין";
            }

            bool existingEmail = await _userRepository.IsEmailExsistAsync(email);
            if (existingEmail)
            {
                return "כתובת אימייל תפוסה כבר";
            }

            return null;
        }
      
    }
}


