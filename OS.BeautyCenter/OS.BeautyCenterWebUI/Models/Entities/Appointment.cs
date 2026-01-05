using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS.BeautyCenterWebUI.Models.Entities
{
    [Table(name: "Appointments" , Schema = "ui")]
    public class Appointment : BaseEntity
    {
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Masaj seçme")]
        public string MassageSelect { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Tarih Saat")]
        public int AppointmentDateTime { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Açıklama")]
        public string Descreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Buton")]
        public string Button {  get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        public Guid MainPageId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(MainPageId))]
        public virtual MainPage MainPage { get; set; }
    }
}
