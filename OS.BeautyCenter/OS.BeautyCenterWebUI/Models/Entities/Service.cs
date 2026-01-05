using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS.BeautyCenterWebUI.Models.Entities
{
    [Table(name: "Services" , Schema = "ui")]
    public class Service : BaseEntity
    {
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("İkon 1")]
        public string Icon { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Başlık 1")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 1")]
        public string Descreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("İkon 2")]
        public string Icon2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Başlık 2")]
        public string Title2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 2")]
        public string Descreption2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("İkon 3")]
        public string Icon3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Başlık 3")]
        public string Title3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 3")]
        public string Descreption3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("İkon 4")]
        public string Icon4 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Başlık 4")]
        public string Title4 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama 4")]
        public string Descreption4 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        public Guid MainPageId {  get; set; }

        [ValidateNever]
        [ForeignKey(nameof(MainPageId))]
        public virtual MainPage MainPage { get; set; }
    }
}
