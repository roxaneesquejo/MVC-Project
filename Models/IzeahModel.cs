namespace MVC_Project.Models;

public record TechDomain(string Name, List<string> Items);
public record IzeahProject(string Name, string Desc, string Link);
public record IzeahExperience(string Placement, string Name, string Desc);

public class IzeahModel
{
    public List<string>? Interests  { get; set; }
    public List<TechDomain>? TechStack { get; set; }
    public List<IzeahProject>? Projects { get; set; }
    public List<IzeahExperience>? Experiences { get; set; }
}