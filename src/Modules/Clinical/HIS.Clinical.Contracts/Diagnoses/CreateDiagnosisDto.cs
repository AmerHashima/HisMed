using System.ComponentModel.DataAnnotations;

namespace HIS.Clinical.Contracts.Diagnoses;

public class CreateDiagnosisDto
{
    [Required(ErrorMessage = "Encounter is required")]
    public Guid EncounterId { get; set; }

    public bool IsPrimary { get; set; } = false;
}