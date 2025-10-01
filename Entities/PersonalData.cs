using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContactManagerDAL.Entities;

[Table("people")]
public class PersonalData
{
    public int Id { get; set; }
    
    [Column("name")]
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; }

    [Column("date_of_birth")]
    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    [PastDate(ErrorMessage = "Date of Birth must be in the past")]
    public DateTime DateOfBirth { get; set; }

    [Column("married")]
    public bool Married { get; set; }

    [Column("phone")]
    [Required]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string Phone { get; set; }

    [Column("salary")]
    [Range(0, 10000000, ErrorMessage = "Salary must be a positive value.")]
    public decimal Salary { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public class PastDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime dateTime)
        {
            return dateTime < DateTime.Now;
        }
        return true;
    }
}