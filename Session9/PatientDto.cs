namespace Session9;

/// <summary>
/// Q3: a positional record that deliberately leaves MedicalHistory out - records are a good fit for read-only
/// data carriers, and here the carrier must never expose sensitive history.
/// </summary>
public record PatientDto(int Id, string FullName, string PhoneNumber);
