namespace Session9;

/// <summary>Q4: the single place that converts the full model into the safe DTO.</summary>
public static class PatientMapper
{
    public static PatientDto MapFromModelToDto(Patient patient)
    {
        ArgumentNullException.ThrowIfNull(patient);

        // MedicalHistory is intentionally not copied - the DTO must not carry it.
        return new PatientDto(patient.Id, patient.FullName, patient.PhoneNumber);
    }
}
