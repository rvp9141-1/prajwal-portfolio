using System.ComponentModel.DataAnnotations;

namespace PrajwalPortfolio.Models
{
    public class ResumeEditViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Title { get; set; }

        public string Location { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string GitHub { get; set; }
        public string LinkedIn { get; set; }

        [Required]
        public string Introduction { get; set; }

        [Display(Name = "Career Highlights")]
        public string HighlightsText { get; set; }

        [Display(Name = "Programming Skills")]
        public string ProgrammingSkillsText { get; set; }

        [Display(Name = "Tools")]
        public string ToolsText { get; set; }

        [Display(Name = "Other Skills")]
        public string OtherSkillsText { get; set; }

        [Display(Name = "Experience")]
        public string ExperienceText { get; set; }

        [Display(Name = "Featured IPMS Project Description")]
        public string FeaturedProjectDescription { get; set; }

        [Display(Name = "Other Projects")]
        public string OtherProjectsText { get; set; }

        [Display(Name = "Education")]
        public string EducationText { get; set; }

        [Display(Name = "Courses")]
        public string CertificationsText { get; set; }

        [Display(Name = "Achievements")]
        public string AchievementsText { get; set; }

        [Display(Name = "Languages")]
        public string LanguagesText { get; set; }

        [Display(Name = "Job description")]
        public string JobDescription { get; set; }

        public string StatusMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}
