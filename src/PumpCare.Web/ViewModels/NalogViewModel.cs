using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using PumpCare.Dto;

namespace PumpCare.Web.ViewModels
{
    public class StavkaViewModel
    {
        [StringLength(200, ErrorMessage = "Opis posla može imati najviše 200 karaktera.")]
        [Display(Name = "Opis posla")]
        public string? OpisPosla { get; set; }

        [StringLength(100, ErrorMessage = "Naziv dela može imati najviše 100 karaktera.")]
        [Display(Name = "Utrošeni deo")]
        public string? UtrosenDeo { get; set; }

        [Range(0, 10000, ErrorMessage = "Količina ne može biti negativna.")]
        [Display(Name = "Količina")]
        public int Kolicina { get; set; }
    }

    public class NalogViewModel
    {
        public int PrijavaId { get; set; }

        [ValidateNever]
        public PrijavaDto? Prijava { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Izaberite tehničara.")]
        [Display(Name = "Tehničar")]
        public int DodeljeniTehnicarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Izaberite prioritet.")]
        [Display(Name = "Prioritet")]
        public int PrioritetId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Rok")]
        public DateTime? Rok { get; set; }

        [StringLength(500, ErrorMessage = "Napomena može imati najviše 500 karaktera.")]
        [Display(Name = "Napomena")]
        public string? Napomena { get; set; }

        public List<StavkaViewModel> Stavke { get; set; } = new List<StavkaViewModel>();

        [ValidateNever]
        public List<SelectListItem> Tehnicari { get; set; } = new List<SelectListItem>();

        [ValidateNever]
        public List<SelectListItem> Prioriteti { get; set; } = new List<SelectListItem>();
    }
}