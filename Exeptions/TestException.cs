using System.Dynamic;
AdvancedSKills Networking= new AdvancedSKills();
Networking.courseId=Guid.NewGuid();
Networking.creditHours=3;
Networking.courseTitle="Advanced Networking";

public class AdvancedSKills
{
    public string courseTitle{get;set;}

    public int creditHours{get; set;}

    public Guid courseId{get; set;}
}