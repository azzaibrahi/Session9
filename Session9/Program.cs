namespace Session9;

internal static class Program
{
    private static void Main()
    {
        Part1PrimaryConstructorAndRecords();
        Console.WriteLine();
        Part2Singleton();
        Console.WriteLine();
        Part3VarAndDynamic();
        Console.WriteLine();
        Part4AnonymousTypes();
        Console.WriteLine();
        Part5And6ExtensionMethods();
    }

    // ==================== Part 1 ====================

    private static void Part1PrimaryConstructorAndRecords()
    {
        Console.WriteLine("===== Part 1: Primary constructor & records (Q1-Q4) =====");

        // Q1: two distinct objects with identical values, made with the primary constructor.
        var patient01 = new Patient(1, "Mohamed Ali", "01012345678", "Sample history: asthma");
        var patient02 = new Patient(1, "Mohamed Ali", "01012345678", "Sample history: asthma");

        Console.WriteLine($"patient01: {patient01}");
        Console.WriteLine($"patient02: {patient02}");
        Console.WriteLine();

        // Q2/1: a class keeps reference identity. It does not override GetHashCode(), so two different objects
        // normally get different identity hashes even when every property matches.
        var h1 = patient01.GetHashCode();
        var h2 = patient02.GetHashCode();
        Console.WriteLine("Q2 - GetHashCode():");
        Console.WriteLine($"  patient01: {h1}");
        Console.WriteLine($"  patient02: {h2}");
        Console.WriteLine($"  Equal? {h1 == h2}. Expected false: Patient is a class and does not override GetHashCode().");

        // Q2/2: object.Equals also defaults to reference equality, so identical values are still not equal.
        Console.WriteLine($"Q2 - patient01.Equals(patient02): {patient01.Equals(patient02)} -> false for the same reason.");

        // Q2/3: assignment copies the reference, not the object. Both variables now point at the same object.
        patient01 = patient02;
        Console.WriteLine($"Q2 - after 'patient01 = patient02', Equals: {patient01.Equals(patient02)} -> true (same reference).");
        Console.WriteLine();

        // Q3: a positional record gets value-based equality and a value-based hash code for free.
        var dto01 = new PatientDto(1, "Mohamed Ali", "01012345678");
        var dto02 = new PatientDto(1, "Mohamed Ali", "01012345678");
        Console.WriteLine("Q3 - record comparisons:");
        Console.WriteLine($"  dto01.GetHashCode(): {dto01.GetHashCode()}");
        Console.WriteLine($"  dto02.GetHashCode(): {dto02.GetHashCode()}");
        Console.WriteLine($"  Equal hashes? {dto01.GetHashCode() == dto02.GetHashCode()}");
        Console.WriteLine($"  dto01.Equals(dto02): {dto01.Equals(dto02)}");
        // Difference: the CLASS compares references (two equal-valued objects are unequal, hashes differ),
        // while the RECORD compares all property values (equal values -> equal hashes and Equals == true).
        // The record also exposes no MedicalHistory, unlike the model.
        Console.WriteLine("  Comment: class = reference equality; record = value equality. That is the observed difference.");
        Console.WriteLine();

        // Q4: map the model to the safe DTO.
        var mapped = PatientMapper.MapFromModelToDto(patient02);
        Console.WriteLine($"Q4 - mapped DTO: {mapped}");
        Console.WriteLine($"  MedicalHistory is absent from PatientDto: no way to print it here.");
    }

    // ==================== Part 2 ====================

    private static void Part2Singleton()
    {
        Console.WriteLine("===== Part 2: Singleton (Q5-Q6) =====");

        // Q6: four calls, four hash codes.
        var logger1 = AppLogger.GetLogger();
        var logger2 = AppLogger.GetLogger();
        var logger3 = AppLogger.GetLogger();
        var logger4 = AppLogger.GetLogger();

        Console.WriteLine($"GetLogger() #1: {logger1.GetHashCode()}");
        Console.WriteLine($"GetLogger() #2: {logger2.GetHashCode()}");
        Console.WriteLine($"GetLogger() #3: {logger3.GetHashCode()}");
        Console.WriteLine($"GetLogger() #4: {logger4.GetHashCode()}");
        Console.WriteLine($"All four are the same object: {ReferenceEquals(logger1, logger2) && ReferenceEquals(logger2, logger3) && ReferenceEquals(logger3, logger4)}");
        // Q5/Q6 comment: the constructor is private so no outside code can call new; the private static field
        // starts null; the first call creates the one instance and every later call returns that same reference.
        // Identical hash codes are the visible proof of a single instance (object identity hash).
    }

    // ==================== Part 3 ====================

    private static void Part3VarAndDynamic()
    {
        Console.WriteLine("===== Part 3: var & dynamic (Q7) =====");

        // 1. Target-typed new: the type is written on the left and omitted on the right.
        Patient p = new(2, "Sara Hassan", "01098765432", "Sample history: none");

        // 2. var: the compiler infers Patient from the right-hand side at compile time.
        var anotherPatient = new Patient(3, "Ahmed Fouad", "01022223333", "Sample history: none");

        // 3. dynamic: the compiler emits a dynamically bound call; ToString() is resolved at run time.
        dynamic dynamicPatient = new Patient(4, "Dynamic Patient", "01055556666", "Sample history: none");

        Console.WriteLine($"target-typed new: {p}");
        Console.WriteLine($"var:              {anotherPatient}");
        Console.WriteLine($"dynamic:          {dynamicPatient}");

        // 4. Comment: 'var' is NOT dynamic - its type is fixed at COMPILE time and the compiler checks every
        // member call. 'dynamic' is resolved at RUN time by the DLR, so bad member calls only fail when executed.
    }

    // ==================== Part 4 ====================

    private static void Part4AnonymousTypes()
    {
        Console.WriteLine("===== Part 4: Anonymous types (Q8) =====");

        // Two anonymous objects with exactly the same property names, types, order and values are instances of
        // the SAME compiler-generated anonymous type in this assembly.
        var doctor01 = new { Name = "Sara", Specialty = "Cardiology", ExperienceYears = 8, Salary = 25_000 };
        var doctor02 = new { Name = "Sara", Specialty = "Cardiology", ExperienceYears = 8, Salary = 25_000 };

        Console.WriteLine($"1. doctor01.Name: {doctor01.Name} | doctor01.Specialty: {doctor01.Specialty}");
        Console.WriteLine($"2. doctor01.GetHashCode(): {doctor01.GetHashCode()}");
        Console.WriteLine($"   doctor02.GetHashCode(): {doctor02.GetHashCode()}");
        Console.WriteLine($"3. doctor01.GetType(): {doctor01.GetType()}");
        Console.WriteLine($"4. doctor01.Equals(doctor02): {doctor01.Equals(doctor02)}");
        Console.WriteLine($"5. doctor01.ToString(): {doctor01}");

        // Comment: anonymous types override Equals/GetHashCode to compare ALL property values, like a record.
        // A normal class (e.g. Patient) uses reference equality unless it overrides them, so two equal-valued
        // class objects stay unequal; records and anonymous objects with equal values compare equal.
    }

    // ==================== Parts 5 & 6 ====================

    private static void Part5And6ExtensionMethods()
    {
        Console.WriteLine("===== Parts 5 & 6: Extension methods (Q9-Q10) =====");

        const string stethoscope = "Stethoscope";

        // Bonus: the normal static method first, then the extension method with 'this'.
        Console.WriteLine($"Normal static call: TextHelper.IsShorterThanNormal(\"Stethoscope\", 5) = {TextHelper.IsShorterThanNormal(stethoscope, 5)}");
        Console.WriteLine($"Q10: \"Stethoscope\".IsShorterThan(5) = {stethoscope.IsShorterThan(5)}");
        Console.WriteLine($"Q10: \"Ab\".Repeat(4) = {"Ab".Repeat(4)}");

        // Comment: adding 'this' to the first parameter lets us call the same static method with instance syntax.
        // The compiler rewrites value.IsShorterThan(5) into TextHelper.IsShorterThan(value, 5).
    }
}
