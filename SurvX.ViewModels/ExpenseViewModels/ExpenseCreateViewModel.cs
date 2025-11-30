using SurvX.Infrastructure.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SurvX.ViewModels.ExpenseViewModels;

public class ExpenseCreateViewModel
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Сумата трябва да е положителна.")]
    [Display(Name = "Сума (лв)")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Дата на разхода")]
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "Категория")]
    public ExpenseCategory Category { get; set; }

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Това сметка ли е (фиксиран разход)?")]
    public bool IsBill { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Краен срок за сметката")]
    public DateTime? BillDueDate { get; set; }
}
