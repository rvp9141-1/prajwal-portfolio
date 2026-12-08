using System.Collections.Generic;

namespace PrajwalPortfolio.Models
{
    public class PortfolioProfile
    {
        public PortfolioProfile()
        {
            Highlights = new List<string>();
            Skills = new SkillSet();
            Experience = new List<ExperienceItem>();
            Projects = new List<ProjectItem>();
            Education = new List<EducationItem>();
            Certifications = new List<string>();
            Achievements = new List<string>();
            Languages = new List<string>();
        }

        public string Name { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string GitHub { get; set; }
        public string LinkedIn { get; set; }
        public string Introduction { get; set; }
        public List<string> Highlights { get; set; }
        public SkillSet Skills { get; set; }
        public List<ExperienceItem> Experience { get; set; }
        public List<ProjectItem> Projects { get; set; }
        public List<EducationItem> Education { get; set; }
        public List<string> Certifications { get; set; }
        public List<string> Achievements { get; set; }
        public List<string> Languages { get; set; }
    }

    public class SkillSet
    {
        public SkillSet()
        {
            Programming = new List<string>();
            Tools = new List<string>();
            Other = new List<string>();
        }

        public List<string> Programming { get; set; }
        public List<string> Tools { get; set; }
        public List<string> Other { get; set; }
    }

    public class ExperienceItem
    {
        public ExperienceItem()
        {
            Responsibilities = new List<string>();
        }

        public string Role { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Period { get; set; }
        public List<string> Responsibilities { get; set; }
    }

    public class ProjectItem
    {
        public string Name { get; set; }
        public string Technologies { get; set; }
        public string Description { get; set; }
    }

    public class EducationItem
    {
        public string Course { get; set; }
        public string Institute { get; set; }
        public string Result { get; set; }
        public string Completed { get; set; }
    }
}
