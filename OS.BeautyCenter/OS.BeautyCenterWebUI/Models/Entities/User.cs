using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS.BeautyCenterWebUI.Models.Entities
{
    [Table(name: "Users" , Schema = "ui")]
    public class User : BaseEntity
    {
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Kullanıcı İsim")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Bu alan bş bırakılamaz!")]
        [DisplayName("E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Telefon Numarası")]
        public string PhoneNumber { get; set; }
    }
}
