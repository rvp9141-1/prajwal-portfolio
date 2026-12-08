using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PrajwalPortfolio.Models;

namespace PrajwalPortfolio.Services
{
    public class PortfolioRepository
    {
        private readonly string _dataPath;
        private readonly JsonSerializerSettings _jsonSettings;

        public PortfolioRepository(IWebHostEnvironment environment)
        {
            _dataPath = Path.Combine(environment.ContentRootPath, "App_Data", "portfolio.json");
            _jsonSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.Indented
            };
        }

        public PortfolioProfile GetProfile()
        {
            EnsureDataFile();
            var json = File.ReadAllText(_dataPath);
            return JsonConvert.DeserializeObject<PortfolioProfile>(json, _jsonSettings) ?? new PortfolioProfile();
        }

        public string GetRawJson()
        {
            EnsureDataFile();
            return File.ReadAllText(_dataPath);
        }

        public void SaveProfile(PortfolioProfile profile)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_dataPath));
            var json = JsonConvert.SerializeObject(profile, _jsonSettings);
            File.WriteAllText(_dataPath, json);
        }

        public void SaveRawJson(string json)
        {
            var profile = JsonConvert.DeserializeObject<PortfolioProfile>(json, _jsonSettings);
            if (profile == null)
            {
                throw new JsonException("Resume JSON is empty or invalid.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(_dataPath));
            File.WriteAllText(_dataPath, json);
        }

        private void EnsureDataFile()
        {
            if (File.Exists(_dataPath))
            {
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(_dataPath));
            var json = JsonConvert.SerializeObject(CreateDefaultProfile(), _jsonSettings);
            File.WriteAllText(_dataPath, json);
        }

        private static PortfolioProfile CreateDefaultProfile()
        {
            return new PortfolioProfile
            {
                Name = "Prajwal S",
                Title = ".NET Developer",
                Location = "Bengaluru, India",
                Phone = "+91 9108056135",
                Email = "prajwalhar2@gmail.com",
                GitHub = "https://github.com/Prajwal-S02",
                LinkedIn = "https://www.linkedin.com/in/prajwal-s-672b11206",
                Introduction = ".NET Developer with nearly 2 years of experience building C#, WPF, ASP.NET MVC, SQL Server, REST API, and ADO.NET applications for defense, railway safety, POS, and CRM workflows. Strong in real-time monitoring dashboards, debugging, database-driven UI, API integration, hardware communication screens, responsive web pages, and practical AI/ML features using Python, machine learning, prompt engineering, and data analytics.",
                Highlights = new List<string>
                {
                    "Built and maintained .NET C# and WPF screens for IPMS Submarine, Steering Console, and Locomotive Kavach monitoring workflows.",
                    "Developed real-time operator dashboards for sensor values, alarms, propulsion status, equipment health, and railway safety signals.",
                    "Improved Agave POS support and debugging workflows by 25% through SQL validation, structured issue tracking, and code-level fixes.",
                    "Hands-on with ASP.NET MVC, REST APIs, SQL Server, ADO.NET, JavaScript, GitHub, Agile delivery, testing, and production support.",
                    "Practicing AI technologies including Python ML models, prompt engineering, data analytics, model evaluation, and AI-assisted developer productivity."
                },
                Skills = new SkillSet
                {
                    Programming = new List<string> { ".NET Framework", ".NET Core", "C#", "WPF", "ASP.NET MVC", "ADO.NET", "SQL", "SQL Server", "REST API", "Java", "HTML5", "CSS3", "JavaScript", "Python", "Machine Learning", "AI/ML", "Prompt Engineering", "Data Analytics", "Bootstrap", "Entity Framework Basics", "LINQ", "JSON", "XML" },
                    Tools = new List<string> { "Visual Studio 2022", "SQL Server Management Studio", "SQL Server", "Jupyter Notebook", "Git", "GitHub", "Postman", "MS Excel", "MS Word", "MS PowerPoint" },
                    Other = new List<string> { "Software Testing", "Debugging", "API Integration", "Hardware Communication", "Real-time Monitoring", "Data Visualization", "Defense Systems UI", "Agile Collaboration", "Client Support", "Database Optimization", "Data Analytics", "Prompt Engineering", "AI-assisted Development", "Problem Solving", "Requirement Analysis", "Production Support" }
                },
                Experience = new List<ExperienceItem>
                {
                    new ExperienceItem
                    {
                        Role = "Software Developer",
                        Company = "D&G Info Services",
                        Location = "Bengaluru",
                        Period = "April 2025 - Present",
                        Responsibilities = new List<string>
                        {
                            "Working as a .NET Developer deployed at Bharat Electronics Limited (BEL) through D&G Info Services.",
                            "Developing C# WPF modules for Locomotive Kavach, IPMS Submarine, and Steering Console systems with real-time monitoring and operator-focused UI.",
                            "Building screens for alarms, propulsion parameters, equipment health, sensor values, signal status, and control-room visualization.",
                            "Integrating SQL Server data, REST-style service flows, ADO.NET logic, and hardware communication inputs for reliable dashboard behavior.",
                            "Debugging production issues, validating edge cases, coordinating with senior engineers, and improving UI performance for critical systems."
                        }
                    },
                    new ExperienceItem
                    {
                        Role = "Junior Software Engineer",
                        Company = "Sigmoss System Private Limited",
                        Location = "Bengaluru",
                        Period = "Aug 2024 - April 2025",
                        Responsibilities = new List<string>
                        {
                            "Enhanced Agave POS modules using .NET C#, SQL Server, ADO.NET, API integration, and Visual Studio.",
                            "Resolved client issues by analyzing logs, debugging code, validating database records, and testing fixes before deployment.",
                            "Improved support turnaround by 25% through reusable troubleshooting steps and clearer SQL/data validation workflows.",
                            "Maintained billing, order, modifier, and integration modules for smoother client operations and user experience."
                        }
                    }
                },
                Projects = new List<ProjectItem>
                {
                    new ProjectItem { Name = "IPMS Submarine & Steering Console", Technologies = "WPF, .NET C#, SQL Server, ADO.NET, Hardware Communication", Description = "Primary defense project contribution at BEL. Designed real-time monitoring panels for submarine and steering console modules, showing sensor values, propulsion parameters, alarms, equipment status, and system health. Worked on hardware data acquisition screens, operator-focused UI flows, backend synchronization, error handling, and reliable control interfaces for naval-grade operations." },
                    new ProjectItem { Name = "Locomotive Kavach System", Technologies = "WPF, .NET C#, SQL Server, Real-time Dashboards", Description = "Developed BEL railway safety dashboards for real-time train monitoring, collision avoidance alerts, live locomotive status, signal tracking, data synchronization, and control system communication." },
                    new ProjectItem { Name = "Modifier Mapping Tool", Technologies = "WPF, .NET C#, SQL Server, Dynamic Dropdowns", Description = "Built a data management tool for modifier mapping with real-time updates, dynamic dropdown filtering, SQL synchronization, and reduced manual data handling errors." },
                    new ProjectItem { Name = "CRM System", Technologies = "ASP.NET MVC, C#, REST APIs, SQL Server, Bootstrap", Description = "Designed CRM modules for contact and lead management, sales tracking, communication logs, API data exchange, and role-based access control." },
                    new ProjectItem { Name = "CareerPath Leave Management", Technologies = "ASP.NET Core, C#, REST API, MySQL, ADO.NET", Description = "Built employee records, attendance and work logs, and manager approval and rejection workflows for leave requests." },
                    new ProjectItem { Name = "Dynamic Portfolio & Resume Management Website", Technologies = "Angular, TypeScript, ASP.NET Core, C#, REST API", Description = "Built a responsive portfolio with editable profile data and downloadable PDF resumes tailored to a job description." },
                    new ProjectItem { Name = "Phishing URL Detection", Technologies = "Python, Machine Learning, Random Forest, Decision Tree, SVM, AI/ML", Description = "Built an AI/ML system to classify malicious URLs using feature extraction, supervised learning, model comparison, accuracy evaluation, precision, recall, and confusion-matrix analysis." }
                },
                Education = new List<EducationItem>
                {
                    new EducationItem { Course = "Bachelor of Engineering in Computer Science", Institute = "Don Bosco Institute of Technology, Bengaluru", Result = "7.7 CGPA", Completed = "July 2024" },
                    new EducationItem { Course = "Pre-University Education", Institute = "Sri Lakshmi PU College, Bengaluru", Result = "77.12%", Completed = "March 2020" },
                    new EducationItem { Course = "High School", Institute = "Blue Bell Public High School, Bengaluru", Result = "78.5%", Completed = "April 2018" }
                },
                Certifications = new List<string> { "Java Full Stack Development", "Data Analytics", "ASP.NET MVC and C# Application Development", "SQL Server Database Development", "Python for Machine Learning", "Prompt Engineering and Generative AI Fundamentals", "REST API Integration" },
                Achievements = new List<string>
                {
                    "Reduced Agave POS debugging turnaround by 25% through structured issue analysis, SQL validation, and repeatable support steps.",
                    "Delivered real-time WPF monitoring screens for BEL defense and railway safety workflows.",
                    "Created an AI/ML phishing URL detection project with feature extraction, model comparison, and performance evaluation.",
                    "Completed Java Full Stack Development and Data Analytics training while building job-ready .NET, SQL, API, and analytics skills.",
                    "Built a dynamic ASP.NET MVC portfolio and ATS-friendly resume system with downloadable PDF output."
                },
                Languages = new List<string> { "English", "Kannada", "Telugu", "Hindi" }
            };
        }
    }
}
