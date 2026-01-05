using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS.BeautyCenterWebUI.Models.Entities
{
    [Table(name: "Blogs" , Schema = "ui")]
    public class Blog : BaseEntity
    {
        [ValidateNever]
        [DisplayName("Resim 1")]
        public string Image { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Tarih 1")]
        public string Date { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 1")]
        public string Descreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Buton 1")]
        public string Button { get; set; }

        [ValidateNever]
        [DisplayName("Resim 2")]
        public string Image2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Tarih 2")]
        public string Date2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 2")]
        public string Descreption2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Buton 2")]
        public string Button2 { get; set; }

        [ValidateNever]
        [DisplayName("Resim 3")]
        public string Image3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Tarih 3")]
        public string Date3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 3")]
        public string Descreption3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Buton 3")]
        public string Button3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        public Guid MainPageId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(MainPageId))]
        public virtual MainPage MainPage { get; set; }
    }
}
