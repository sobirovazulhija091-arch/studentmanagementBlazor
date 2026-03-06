namespace BlazorWasm.Entities;

public class CreateStudentRequest
{
    public string FullName { get; set; } = "";
    public int Phone { get; set; }
    public int BirthDate { get; set; }
    public int GroupId { get; set; }

}
