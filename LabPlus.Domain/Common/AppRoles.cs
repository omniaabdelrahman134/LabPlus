namespace LabPlus.Domain.Common;

// Role names in one place: used by the seeder now and by [Authorize(Roles = ...)] later
public static class AppRoles
{
    public const string Patient = "Patient";
    public const string Doctor = "Doctor";
    public const string Lab = "Lab";
    public const string Admin = "Admin";

    public static readonly string[] All = { Patient, Doctor, Lab, Admin };
}