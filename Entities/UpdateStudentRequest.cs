namespace BlazorWasm.Entities;

public class UpdateStudentRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
     public int Phone { get; set; }
    public int BirthDate { get; set; }
}
