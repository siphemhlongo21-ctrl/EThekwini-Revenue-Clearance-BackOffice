using RCS_BackOffice.Mvc.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RCS_BackOffice.Mvc.ViewModels
{
    public class ManageUserViewModel
    {
        [Required]
        [DataType( DataType.Password )]
        [Display( Name = "Current password" )]
        public string OldPassword { get; set; }

        [Required]
        [StringLength( 100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6 )]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,15}$", ErrorMessage = "The password must contain at least one uppercase character, one lowercase character, one numeric and one special character")]
        [DataType( DataType.Password )]
        [Display( Name = "New password" )]
        public string NewPassword { get; set; }

        [DataType( DataType.Password )]
        [Display( Name = "Confirm new password" )]
        [Compare( "NewPassword", ErrorMessage = "The new password and confirmation password do not match." )]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        [Display(Name = "Username")]
        public string UserName { get; set; }

        [Display(Name = "Mobile Number")]
        [DataType(DataType.PhoneNumber)]
        public string MobileNumber { get; set; }
        [Display(Name = "Preferred Method Of Communication")]
 
        public int PrefMethodOfCommunication { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [Display( Name = "Username" )]
        public string UserName { get; set; }

        [Required]
        [DataType( DataType.Password )]
        [Display( Name = "Password" )]
        public string Password { get; set; }

        [Display( Name = "Remember me?" )]
        public bool RememberMe { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }
    }

    public class UserLogViewModel: BaseModel
    {
        public Needed needed { get; set; }
        public Notneeded Notneeded { get; set; }
    }
    public class Notneeded
    {
        public string id { get; set; }
        public string sub_title { get; set; }
        public string sub_Last { get; set; }
        public string sub_First { get; set; }
        public string Sub_IdNum { get; set; }
        public string sub_Fcc { get; set; }
        public string sub_CellNum { get; set; }
        public string sub_WorkNum { get; set; }
        public string sub_Email { get; set; }
        public string sub_Pass { get; set; }
        public string sub_Role { get; set; }
        public string sub_firmOwner { get; set; }
        public string sub_Status { get; set; }
        public string lawCheck { get; set; }
        public string email_verified { get; set; }
    }

    public class Needed
    {
        public string Ideas { get; set; }
        public string Firm { get; set; }
    }

    public class FAQViewModel
    {
        public List<InfoMation> infoMation { get; set; }
    }
    public class InfoMation
    {
        public string FAQ_ID { get; set; }
        public string FAQ_QUESTIONS { get; set; }
        public string FAQ_ANSWERS { get; set; }
        public string FAQ_TIMESTAMP { get; set; }
        public string FAQ_STATUS { get; set; }
    }
    public class RegisterViewModel
    {
        [Required]
        [Display( Name = "First Name" )]
        [RegularExpression( @"^[a-zA-Z ]+$", ErrorMessage = "The FirstName field should consist of characters only" )]
        public string FirstName { get; set; }

        [Required]
        [Display( Name = "Last Name" )]
        [RegularExpression(@"^[a-zA-Z0-9_ ]*$", ErrorMessage = "The LastName field should consist of characters only")]
        public string LastName { get; set; }

        [Display( Name = "Email Address" )]
        [EmailAddress( ErrorMessage = "Invalid Email Address" )]
        [DataType( DataType.EmailAddress )]
        public string EmailAddress { get; set; }

        [Display( Name = "Confirm Email Address" )]
        [DataType( DataType.EmailAddress )]
        [Compare( "EmailAddress", ErrorMessage = "The email and confirmation email do not match." )]
        public string ConfirmEmailAddress { get; set; }

        [Phone(ErrorMessage = "Invalid Mobile Number")]
        [Display(Name = "Mobile Number")]
        [DataType(DataType.PhoneNumber)]
        public string MobileNumber { get; set; }

        [Display(Name = "Confirm Mobile Number")]
        [DataType(DataType.PhoneNumber)]
        [Compare("MobileNumber", ErrorMessage = "The mobile number and confirmation mobile number do not match.")]
        public string ConfirmMobileNumber { get; set; }

        [Display( Name = "Designation" )]
        public string Designation { get; set; }

        [Display( Name = "Company Name" )]
        public string CompanyName { get; set; }
        [Required]
        [Display(Name = "RSA ID No")]
        [MaxLength(13)]
        [MinLength(13)]
        public string IdentificationNumber { get; set; }

        [Required]
        [Display( Name = "Username" )]
        [RegularExpression(@"^[a-zA-Z0-9]{6,20}$", ErrorMessage = "The Username field must be 6 to 20 characters long, without any special characters eg. !,@,#,$,%,&,*.")]
        public string UserName { get; set; }

        [Required]
        [StringLength( 100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6 )]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,15}$", ErrorMessage = "The password must contain at least one uppercase character, one lowercase character, one numeric and one special character")]
        [DataType( DataType.Password )]
        [Display( Name = "Password" )]
        public string Password { get; set; }

        [DataType( DataType.Password )]
        [Display( Name = "Confirm password" )]
        [Compare( "Password", ErrorMessage = "The password and confirmation password do not match." )]
        public string ConfirmPassword { get; set; }
        
        [Display( Name = "System User Type" )]
        public string SystemUserTypeId { get; set; }
        
        [Display( Name = "Status" )]
        public string StatusId { get; set; }
    }

    public class RegisterViewModelApi
    {
        [Required]
        [Display(Name = "First Name")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "The FirstName field should consist of characters only")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        [RegularExpression(@"^[a-zA-Z0-9_ ]*$", ErrorMessage = "The LastName field should consist of characters only")]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }

        [Display(Name = "Designation")]
        public string Designation { get; set; }

        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Required]
        [Display(Name = "Username")]
        [RegularExpression(@"^[a-zA-Z0-9]{6,20}$", ErrorMessage = "The Username field must be 6 to 20 characters long, without any special characters eg. !,@,#,$,%,&,*.")]
        public string UserName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,15}$", ErrorMessage = "The password must contain at least one uppercase character, one lowercase character, one numeric and one special character")]
        //[DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "System User Type")]
        public string SystemUserTypeId { get; set; }

        [Display(Name = "Status")]
        public string StatusId { get; set; }

        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }

        [Display(Name = "ID/ Passport No")]
        [MaxLength(100)]
        public string IdentificationNumber { get; set; }

        public string CellPhoneNumber { get; set; }
        public string WorkPhoneNumber { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        
        [EmailAddress]
        [Display( Name = "Email" )]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }
    }
}