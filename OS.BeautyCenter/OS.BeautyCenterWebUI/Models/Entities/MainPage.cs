using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS.BeautyCenterWebUI.Models.Entities
{
    [Table(name: "MainPages" , Schema = "ui")]
    public class MainPage : BaseEntity
    {
        public MainPage()
        {
           this.Services = new HashSet<Service>(); 
           this.Appointments = new HashSet<Appointment>();
           this.Blogs = new HashSet<Blog>(); 
        }

        #region Banner 
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Banner Logo")]
        public string BannerLogo { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Banner Başlık")]
        public string BannerTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Banner Açıklama")]
        public string BannerDescription { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Banner Buton")]
        public string BannerButton { get; set; }

        [ValidateNever]
        [DisplayName("Banner Resim")]
        public string BannerImage { get; set; }
        #endregion

        #region About
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Üst Başlık")]
        public string AboutUpperTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Başlık")]
        public string AboutTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Üst Açıklama")]
        public string AboutUpperDescreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Açıklama 1")]
        public string AboutDescreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Buton")]
        public string AboutButton { get; set; }

        [ValidateNever]
        [DisplayName("Hakkımızda Resim")]
        public string AboutImage { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Sayı")]
        public int AboutNumber { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Açıklama 2")]
        public string AboutDescreption2 { get; set; }
        #endregion

        #region Service
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Servis Üst Başlık")]
        public string ServiceUpperTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Servis Başlık")]
        public string ServiceTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Hakkımızda Açıklama")]
        public string ServiceDescription { get; set; }

        public virtual ICollection<Service> Services { get; set; }
        #endregion

        #region Appointment
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Başlık 1")]
        public string AppointmentTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Açıklama 1")]
        public string AppointmentDescreption { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Logo 1")]
        public string AppointmentLogo { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Başlık 2")]
        public string AppointmentTitle2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Açıklama 2")]
        public string AppointmentDescreption2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Logo 2")]
        public string AppointmentLogo2 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Başlık 3")]
        public string AppointmentTitle3 { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Rezervasyon Açıklama 3")]
        public string AppointmentDescreption3 { get; set; }

        [ValidateNever]
        [DisplayName("Rezervasyon Resim")]
        public string AppointmentImage { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
        #endregion

        #region Testimonial
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Referans Sayılar")]
        public int TestimonialNumbers { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Referans Açıklamalar")]
        public string TestimonialDescreptions { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Referans İsimler")]
        public string TestimonialNames { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Referans Konumlar")]
        public string TestimonialLocations { get; set; }

        [ValidateNever]
        [DisplayName("Referans Resimler")]
        public string TestimonialImages { get; set; }
        #endregion

        #region Blog
        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Blog Üst Başlık")]
        public string BlogUpperTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Blog Başlık")]
        public string BlogTitle { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DisplayName("Blog Açıklama")]
        public string BlogDescreption { get; set; }

        public virtual ICollection<Blog> Blogs { get; set; }
        #endregion
    }
}
