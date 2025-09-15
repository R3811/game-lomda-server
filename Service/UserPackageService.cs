using Entitis.Entitis;
using Entitis.Interfaces;
using Entitis.Interfaces.ISupport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class UserPackageService
    {
        private readonly IUserPackageRepository _userPackageRepository;
        private readonly ISupportPackageRepository _supportPackageRepository;
        private readonly ISupportUserRepository _supportUserRepository;
        DateOnly endDate;
        public UserPackageService(IUserPackageRepository upr, ISupportPackageRepository packages, ISupportUserRepository supportUserRepository)
        {
            _userPackageRepository = upr;
            _supportPackageRepository = packages;
            _supportUserRepository = supportUserRepository;
        }

        public async Task<DateOnly> SetEndDateAsync(DateOnly startDate, int packageId)
        {
            int? daysValid = await _supportPackageRepository.GetDaysValidFromPackageAsync(packageId);
            DateOnly endDate;

            if (daysValid == null)
                endDate = DateOnly.MinValue;
            else
                endDate = startDate.AddDays(daysValid.Value);

            return endDate;
        }
        public async Task<string> ValidateEndTimeAsync(UserPackage userPackage)
        {
            userPackage.EndDate = await SetEndDateAsync(userPackage.StartDate, userPackage.PackageId);
            if (userPackage.EndDate == DateOnly.MinValue)
                return "שגיאה בהגדרת תאריך הסיום. תוקף החבילה לא נמצא.";
            else
                return null;
        }
        public async Task<string> ValidatePackageAsync(int packageId)
        {
            var isPackage = await _supportPackageRepository.IsPackageIdAsync(packageId);
            if (!isPackage)
                return "שגיאה: לא נמצאה חבילה";

            return null;
        }
        public async Task<string> ValidateUserAsync(int userId)
        {
            bool isUser = await _supportUserRepository.IsUserIdAsync(userId);
            if (!isUser)
                return "שגיאה: לא נמצא משתמש זהה לבקשה";
            else
            return null;
        }
        public async Task<List<string>> ValidateUserPackage(UserPackage userPackage)
        {
            List<string> errors = new List<string>();

            string userError = await ValidateUserAsync(userPackage.UserId);
            if (userError != null)
            {
                errors.Add(userError);
            }
            var packageError =await ValidatePackageAsync(userPackage.PackageId);
            if (packageError != null)
            {
                errors.Add(packageError);
            }
            var endTimeError =await ValidateEndTimeAsync(userPackage);
            if (endTimeError != null)
            {
                errors.Add(endTimeError);
            }
            return errors;

        }
        public async Task SetUserPackageAsync(UserPackage userPackage)
        {
             //אם יש תקלה - להוסיף איתחול שדה זמן התחלה בתאריך הנוכחי
            List<string> errors = await ValidateUserPackage(userPackage);
            if (errors.Any())
            {
                throw new AggregateException("שגיאות בוולידציה", errors.Select(e => new Exception(e)));
            }
            if (await _userPackageRepository.IsCombinationExists(userPackage.UserId, userPackage.StartDate, userPackage.PackageId))
            {
                throw new InvalidOperationException("לא ניתן לרכוש שתי חבילות זהות");
            }

            await _userPackageRepository.AddUserPackageAsync(userPackage);
        }
    }
}
