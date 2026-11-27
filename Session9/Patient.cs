namespace Session9;

/// <summary>
/// Q1: a class with a primary constructor. The parameters are captured into read-only properties so the rest of
/// the program can read them; the class does NOT override Equals/GetHashCode (that difference is the point of Q2).
/// </summary>
public class Patient(int id, string fullName, string phoneNumber, string medicalHistory)
{
    public int Id { get; } = id;
    public string FullName { get; } = fullName;
    public string PhoneNumber { get; } = phoneNumber;
    public string MedicalHistory { get; } = medicalHistory;

    /// <summary>The exact format required by Q1.</summary>
    public override string ToString() =>
        $"Id: {Id} :: FullName: {FullName} :: PhoneNumber: {PhoneNumber} :: MedicalHistory: {MedicalHistory}";
}
