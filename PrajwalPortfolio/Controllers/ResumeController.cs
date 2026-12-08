using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using PrajwalPortfolio.Models;
using PrajwalPortfolio.Services;
using PrajwalPortfolio.Filters;

namespace PrajwalPortfolio.Controllers
{
    public class ResumeController : Controller
    {
        private readonly PortfolioRepository _repository;
        private readonly PublicSite _site;
        private const string ResumeFileName = "Prajwal_S_2_Years_Experience_Resume.pdf";

        public ResumeController(PortfolioRepository repository, PublicSite site)
        {
            _repository = repository;
            _site = site;
        }

        [HttpGet]
        [LocalEditorOnly]
        public IActionResult Edit()
        {
            var profile = _repository.GetProfile();
            return View(ToEditViewModel(profile));
        }

        [HttpGet]
        public IActionResult Pdf()
        {
            var profile = _repository.GetProfile();
            var bytes = BuildStyledResumePdf(profile, _site.Url);
            return File(bytes, "application/pdf", ResumeFileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [LocalEditorOnly]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult TailoredPdf(ResumeEditViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.JobDescription) || model.JobDescription.Length > 12000)
                ModelState.AddModelError(nameof(model.JobDescription), "Paste a job description of up to 12,000 characters.");

            if (!ModelState.IsValid)
                return View("Edit", model);

            // Build from the submitted fields so tailoring can use edits before they are saved.
            var profile = ToProfile(model);
            var bytes = BuildStyledResumePdf(profile, _site.Url, model.JobDescription);
            return File(bytes, "application/pdf", ResumeFileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [LocalEditorOnly]
        public IActionResult Edit(ResumeEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _repository.SaveProfile(ToProfile(model));
                model.StatusMessage = "Resume saved. Your portfolio page is updated.";
            }
            catch (Exception ex)
            {
                model.ErrorMessage = "Could not save resume: " + ex.Message;
            }

            return View(model);
        }

        private static ResumeEditViewModel ToEditViewModel(PortfolioProfile profile)
        {
            var featuredProject = profile.Projects.FirstOrDefault(p => p.Name.Contains("IPMS"));
            var otherProjects = profile.Projects.Where(p => !p.Name.Contains("IPMS")).ToList();

            return new ResumeEditViewModel
            {
                Name = profile.Name,
                Title = profile.Title,
                Location = profile.Location,
                Phone = profile.Phone,
                Email = profile.Email,
                GitHub = profile.GitHub,
                LinkedIn = profile.LinkedIn,
                Introduction = profile.Introduction,
                HighlightsText = JoinLines(profile.Highlights),
                ProgrammingSkillsText = JoinComma(profile.Skills.Programming),
                ToolsText = JoinComma(profile.Skills.Tools),
                OtherSkillsText = JoinComma(profile.Skills.Other),
                ExperienceText = JoinExperience(profile.Experience),
                FeaturedProjectDescription = featuredProject != null ? featuredProject.Description : string.Empty,
                OtherProjectsText = JoinProjects(otherProjects),
                EducationText = JoinEducation(profile.Education),
                CertificationsText = JoinComma(profile.Certifications),
                AchievementsText = JoinLines(profile.Achievements),
                LanguagesText = JoinComma(profile.Languages)
            };
        }

        private static PortfolioProfile ToProfile(ResumeEditViewModel model)
        {
            var profile = new PortfolioProfile
            {
                Name = model.Name,
                Title = model.Title,
                Location = model.Location,
                Phone = model.Phone,
                Email = model.Email,
                GitHub = model.GitHub,
                LinkedIn = model.LinkedIn,
                Introduction = model.Introduction,
                Highlights = SplitLines(model.HighlightsText),
                Skills = new SkillSet
                {
                    Programming = SplitComma(model.ProgrammingSkillsText),
                    Tools = SplitComma(model.ToolsText),
                    Other = SplitComma(model.OtherSkillsText)
                },
                Experience = ParseExperience(model.ExperienceText),
                Projects = new List<ProjectItem>
                {
                    new ProjectItem
                    {
                        Name = "IPMS Submarine & Steering Console",
                        Technologies = "WPF, .NET C#, SQL Server",
                        Description = model.FeaturedProjectDescription
                    }
                },
                Education = ParseEducation(model.EducationText),
                Certifications = SplitComma(model.CertificationsText),
                Achievements = SplitLines(model.AchievementsText),
                Languages = SplitComma(model.LanguagesText)
            };

            profile.Projects.AddRange(ParseProjects(model.OtherProjectsText));
            return profile;
        }

        private static string JoinLines(IEnumerable<string> values)
        {
            return string.Join(Environment.NewLine, values ?? new List<string>());
        }

        private static string JoinComma(IEnumerable<string> values)
        {
            return string.Join(", ", values ?? new List<string>());
        }

        private static List<string> SplitLines(string value)
        {
            return (value ?? string.Empty)
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();
        }

        private static List<string> SplitComma(string value)
        {
            return (value ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();
        }

        private static string JoinProjects(IEnumerable<ProjectItem> projects)
        {
            return string.Join(Environment.NewLine, (projects ?? new List<ProjectItem>())
                .Select(p => p.Name + " | " + p.Technologies + " | " + p.Description));
        }

        private static List<ProjectItem> ParseProjects(string value)
        {
            return SplitLines(value).Select(line =>
            {
                var parts = line.Split(new[] { '|' }, 3);
                return new ProjectItem
                {
                    Name = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                    Technologies = parts.Length > 1 ? parts[1].Trim() : string.Empty,
                    Description = parts.Length > 2 ? parts[2].Trim() : string.Empty
                };
            }).Where(p => p.Name.Length > 0).ToList();
        }

        private static string JoinEducation(IEnumerable<EducationItem> education)
        {
            return string.Join(Environment.NewLine, (education ?? new List<EducationItem>())
                .Select(e => e.Course + " | " + e.Institute + " | " + e.Result + " | " + e.Completed));
        }

        private static List<EducationItem> ParseEducation(string value)
        {
            return SplitLines(value).Select(line =>
            {
                var parts = line.Split(new[] { '|' }, 4);
                return new EducationItem
                {
                    Course = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                    Institute = parts.Length > 1 ? parts[1].Trim() : string.Empty,
                    Result = parts.Length > 2 ? parts[2].Trim() : string.Empty,
                    Completed = parts.Length > 3 ? parts[3].Trim() : string.Empty
                };
            }).Where(e => e.Course.Length > 0).ToList();
        }

        private static string JoinExperience(IEnumerable<ExperienceItem> experience)
        {
            return string.Join(Environment.NewLine, (experience ?? new List<ExperienceItem>())
                .Select(e => e.Role + " | " + e.Company + " | " + e.Location + " | " + e.Period + " | " + string.Join("; ", e.Responsibilities)));
        }

        private static List<ExperienceItem> ParseExperience(string value)
        {
            return SplitLines(value).Select(line =>
            {
                var parts = line.Split(new[] { '|' }, 5);
                return new ExperienceItem
                {
                    Role = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                    Company = parts.Length > 1 ? parts[1].Trim() : string.Empty,
                    Location = parts.Length > 2 ? parts[2].Trim() : string.Empty,
                    Period = parts.Length > 3 ? parts[3].Trim() : string.Empty,
                    Responsibilities = parts.Length > 4 ? parts[4].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList() : new List<string>()
                };
            }).Where(e => e.Role.Length > 0).ToList();
        }

        private static string BuildAtsResume(PortfolioProfile profile)
        {
            var builder = new StringBuilder();

            builder.AppendLine(profile.Name);
            builder.AppendLine(profile.Title);
            builder.AppendLine(profile.Location + " | " + profile.Phone + " | " + profile.Email);
            builder.AppendLine(profile.GitHub + " | " + profile.LinkedIn);
            builder.AppendLine();

            builder.AppendLine("PROFESSIONAL SUMMARY");
            builder.AppendLine(profile.Introduction);
            builder.AppendLine();

            builder.AppendLine("TECHNICAL SKILLS");
            builder.AppendLine("Programming: " + JoinComma(profile.Skills.Programming));
            builder.AppendLine("Tools: " + JoinComma(profile.Skills.Tools));
            builder.AppendLine("Engineering: " + JoinComma(profile.Skills.Other));
            builder.AppendLine();

            builder.AppendLine("PROFESSIONAL EXPERIENCE");
            foreach (var job in profile.Experience)
            {
                builder.AppendLine(job.Role + " | " + job.Company + " | " + job.Location + " | " + job.Period);
                foreach (var item in job.Responsibilities)
                {
                    builder.AppendLine("- " + item);
                }
                builder.AppendLine();
            }

            builder.AppendLine("PROJECTS");
            foreach (var project in profile.Projects)
            {
                builder.AppendLine(project.Name);
                builder.AppendLine("Technologies: " + project.Technologies);
                builder.AppendLine("- " + project.Description);
                builder.AppendLine();
            }

            builder.AppendLine("EDUCATION");
            foreach (var education in profile.Education)
            {
                builder.AppendLine(education.Course + " | " + education.Institute + " | " + education.Result + " | " + education.Completed);
            }
            builder.AppendLine();

            builder.AppendLine("CERTIFICATIONS / COURSES");
            builder.AppendLine(JoinComma(profile.Certifications));
            builder.AppendLine();

            builder.AppendLine("LANGUAGES");
            builder.AppendLine(JoinComma(profile.Languages));

            return builder.ToString();
        }

        private static byte[] BuildStyledResumePdf(PortfolioProfile profile, string portfolioUrl, string jobDescription = null)
        {
            var skills = profile.Skills;
            var knownTerms = skills.Programming.Concat(skills.Tools).Concat(skills.Other)
                .Concat(profile.Projects.SelectMany(project => SplitComma(project.Technologies)))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            // Match phrases from existing profile data. The JD only changes what the PDF emphasizes.
            var requirements = string.IsNullOrWhiteSpace(jobDescription)
                ? Array.Empty<Regex>()
                : knownTerms.Select(CreateTermPattern).Where(pattern => pattern.IsMatch(jobDescription)).ToArray();
            var highlightedTerms = requirements.Length == 0
                ? knownTerms.OrderByDescending(term => term.Length).Select(CreateTermPattern).ToArray()
                : requirements.OrderByDescending(pattern => pattern.ToString().Length).ToArray();
            const string bel = "Bharat Electronics Limited (BEL)";
            var writer = new ResumePdfWriter(highlightedTerms.Prepend(CreateTermPattern(bel)).ToArray());
            int Relevance(string value) => requirements.Count(pattern => pattern.IsMatch(value ?? string.Empty));
            IEnumerable<string> Prioritize(IEnumerable<string> values) => values.OrderByDescending(Relevance);

            writer.DrawHeader(profile.Name, profile.Title);
            writer.ContactLine(string.Join("  |  ", new[] { profile.Location, profile.Phone, profile.Email }
                .Where(value => !string.IsNullOrWhiteSpace(value))));
            writer.ContactLine(string.Join("  |  ", new[] { profile.LinkedIn, profile.GitHub }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => Regex.Replace(value, @"^https?://", "", RegexOptions.IgnoreCase))));

            writer.PortfolioLink(portfolioUrl);
            writer.Section("PROFESSIONAL SUMMARY");
            writer.Paragraph(profile.Introduction);

            writer.Section("TECHNICAL SKILLS");
            writer.LabelValue("Programming & .NET", JoinComma(Prioritize(skills.Programming).Take(9)));
            writer.LabelValue("Tools", JoinComma(Prioritize(skills.Tools).Take(5)));
            writer.LabelValue("Engineering", JoinComma(Prioritize(skills.Other).Take(3)));

            writer.Section("PROFESSIONAL EXPERIENCE");
            foreach (var job in profile.Experience)
            {
                writer.Role(job.Role, job.Company, string.Join(" | ", new[] { job.Location, job.Period }
                    .Where(value => !string.IsNullOrWhiteSpace(value))));
                foreach (var responsibility in Prioritize(job.Responsibilities)
                    .OrderByDescending(item => item.Contains(bel, StringComparison.OrdinalIgnoreCase)).Take(2))
                    writer.Bullet(responsibility);
            }

            writer.Section("KEY PROJECTS");
            // Prefer project names and declared technologies over incidental terms in descriptions.
            var projects = profile.Projects.OrderByDescending(project =>
                2 * Relevance(project.Name + " " + project.Technologies) + Relevance(project.Description));
            foreach (var project in projects.Take(6))
            {
                writer.Project(project.Name);
                writer.Paragraph(project.Description);
            }

            writer.Section("EDUCATION, CERTIFICATIONS & LANGUAGES");
            foreach (var education in profile.Education.Take(1))
            {
                writer.Role(education.Course, education.Institute, education.Completed);
            }
            writer.LabelValue("Certifications", JoinComma(Prioritize(profile.Certifications).Take(3)));
            writer.LabelValue("Languages", JoinComma(profile.Languages));

            return writer.ToPdf();
        }

        private static Regex CreateTermPattern(string value)
        {
            var term = string.Join(@"\s+", value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Regex.Escape));
            return new Regex(@"(?<![\w+#])" + term + @"s?(?![\w+#])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }


        private static IEnumerable<string> WrapLine(string line)
        {
            line = (line ?? string.Empty).TrimEnd();
            if (line.Length <= 92)
            {
                yield return line;
                yield break;
            }

            while (line.Length > 92)
            {
                var splitAt = line.LastIndexOf(' ', 92);
                if (splitAt < 40)
                {
                    splitAt = 92;
                }

                yield return line.Substring(0, splitAt).Trim();
                line = line.Substring(splitAt).Trim();
            }

            if (line.Length > 0)
            {
                yield return line;
            }
        }

        private static string EscapePdfText(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }

        private static byte[] WritePdf(IList<string> objects)
        {
            using (var stream = new MemoryStream())
            {
                WriteAscii(stream, "%PDF-1.4\n");
                var offsets = new List<long> { 0 };

                for (var i = 0; i < objects.Count; i++)
                {
                    offsets.Add(stream.Position);
                    WriteAscii(stream, (i + 1) + " 0 obj\n");
                    WriteAscii(stream, objects[i]);
                    WriteAscii(stream, "\nendobj\n");
                }

                var xrefPosition = stream.Position;
                WriteAscii(stream, "xref\n");
                WriteAscii(stream, "0 " + (objects.Count + 1) + "\n");
                WriteAscii(stream, "0000000000 65535 f \n");

                for (var i = 1; i < offsets.Count; i++)
                {
                    WriteAscii(stream, offsets[i].ToString("0000000000") + " 00000 n \n");
                }

                WriteAscii(stream, "trailer\n");
                WriteAscii(stream, "<< /Size " + (objects.Count + 1) + " /Root 1 0 R >>\n");
                WriteAscii(stream, "startxref\n");
                WriteAscii(stream, xrefPosition + "\n");
                WriteAscii(stream, "%%EOF");
                return stream.ToArray();
            }
        }

        private static void WriteAscii(Stream stream, string value)
        {
            var bytes = Encoding.ASCII.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }

        private class ResumePdfWriter
        {
            private readonly List<StringBuilder> _pages = new List<StringBuilder>();
            private StringBuilder _page;
            private int _pageNumber;
            private int _y;
            private string _name;
            private string _portfolioAnnotation;
            private readonly Regex _keywords;
            private const int Left = 36;
            private const int Right = 559;
            private const string Ink = "0.08 0.12 0.18 rg";
            private const string Muted = "0.28 0.33 0.40 rg";

            public ResumePdfWriter(IReadOnlyCollection<Regex> keywords)
            {
                if (keywords.Count > 0)
                    _keywords = new Regex(string.Join("|", keywords.Select(pattern => pattern.ToString())),
                        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                NewPage();
            }

            public void DrawHeader(string name, string title)
            {
                _name = name;
                // Match the reference's centered masthead and compact, single-column body.
                foreach (var line in WrapLine(name.ToUpperInvariant(), 45))
                {
                    Center(line, 20, "F3", Ink);
                    _y -= 23;
                }
                foreach (var line in WrapLine(title.ToUpperInvariant(), 96))
                {
                    Center(line, 9, "F2", Muted);
                    _y -= 11;
                }
            }

            public void ContactLine(string value)
            {
                foreach (var line in WrapLine(value, 114))
                {
                    Center(line, 8, "F1", Muted);
                    _y -= 12;
                }
            }

            public void PortfolioLink(string url)
            {
                if (string.IsNullOrWhiteSpace(url)) return;
                var label = "Portfolio: " + url;
                var left = (595 - EstimateWidth(label, 8, false)) / 2;
                Text(label, left, _y, 8, "F1", "0.06 0.23 0.40 rg");
                _portfolioAnnotation = $"/Annots [<< /Type /Annot /Subtype /Link /Rect [{left - 3} {_y - 3} {598 - left} {_y + 9}] /Border [0 0 0] /A << /S /URI /URI ({EscapePdfText(url)}) >> >>]";
                _y -= 12;
            }

            public void Section(string heading)
            {
                EnsureSpace(34);
                if (heading == "PROFESSIONAL SUMMARY")
                    Line(Left, _y + 4, Right, _y + 4, "0.08 0.12 0.18 RG", 1.2);
                _y -= 8;
                Text(heading, Left, _y, 9, "F2", Ink);
                Line(Left, _y - 4, Right, _y - 4, "0.69 0.73 0.79 RG", 0.6);
                _y -= 15;
            }

            public void Role(string role, string company, string period)
            {
                EnsureSpace(29);
                var dateFits = EstimateWidth(role, 9, true) + EstimateWidth(period, 8, true) + 12 < Right - Left;
                if (dateFits)
                    TextRight(period, Right, _y, 8, "F2", Muted);
                WriteLines(role, Left, 9, "F2", Ink, 97);
                if (!dateFits)
                    WriteLines(period, Left, 8, "F2", Muted, 112);
                WriteLines(company, Left, 8, "F1", Muted, 112);
            }

            public void Project(string name)
            {
                EnsureSpace(35);
                _y -= 4;
                WriteLines(name, Left, 10, "F2", Ink, 95);
            }

            public void LabelValue(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;
                EnsureSpace(10);
                Text(label + ":", Left, _y, 8, "F2", Ink);
                WriteLines(value, Left + 111, 8, "F1", Ink, 95);
            }

            public void Paragraph(string value)
            {
                WriteLines(value, Left, 10, "F4", Ink, 104);
            }

            public void Bullet(string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;
                EnsureSpace(10);
                Text("-", Left + 5, _y, 9, "F4", Ink);
                WriteLines(value, Left + 13, 10, "F4", Ink, 101);
            }

            private void WriteLines(string value, int x, int size, string font, string color, int lineLength)
            {
                foreach (var line in WrapLine(value, lineLength))
                {
                    EnsureSpace(10);
                    Text(line, x, _y, size, font, color, emphasize: true);
                    _y -= 12;
                }
            }

            private void Center(string value, int size, string font, string color)
            {
                EnsureSpace(size);
                Text(value, (595 - EstimateWidth(value, size, font != "F1")) / 2, _y, size, font, color);
            }

            public byte[] ToPdf()
            {
                var objects = new List<string>();
                var kids = new StringBuilder();

                objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
                objects.Add(string.Empty);
                objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
                objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>");
                objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Times-Bold >>");
                objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Times-Roman >>");

                for (var i = 0; i < _pages.Count; i++)
                {
                    var pageObjectId = 7 + (i * 2);
                    var contentObjectId = pageObjectId + 1;
                    kids.Append(pageObjectId).Append(" 0 R ");
                    var content = _pages[i].ToString();
                    var links = i == 0 ? _portfolioAnnotation : string.Empty;
                    objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " + links + " /Resources << /Font << /F1 3 0 R /F2 4 0 R /F3 5 0 R /F4 6 0 R >> >> /Contents " + contentObjectId + " 0 R >>");
                    objects.Add("<< /Length " + Encoding.ASCII.GetByteCount(content) + " >>\nstream\n" + content + "\nendstream");
                }

                objects[1] = "<< /Type /Pages /Kids [" + kids + "] /Count " + _pages.Count + " >>";
                return WritePdf(objects);
            }

            private void EnsureSpace(int needed)
            {
                if (_y - needed < 35)
                {
                    NewPage();
                }
            }

            private void NewPage()
            {
                _page = new StringBuilder();
                _pages.Add(_page);
                _pageNumber++;
                _page.AppendLine("1 1 1 rg");
                _page.AppendLine("0 0 595 842 re f");
                if (_pageNumber > 1)
                {
                    Text(_name, Left, 812, 9, "F2", Muted);
                    Line(Left, 802, Right, 802, "0.80 0.86 0.88 RG", 0.6);
                }
                _y = _pageNumber == 1 ? 798 : 786;
            }

            private void Line(int x1, int y1, int x2, int y2, string color, double width)
            {
                _page.AppendLine(color);
                _page.AppendLine(width.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " w");
                _page.AppendLine(x1 + " " + y1 + " m");
                _page.AppendLine(x2 + " " + y2 + " l");
                _page.AppendLine("S");
            }

            private void Text(string value, int x, int y, int size, string font, string color, bool emphasize = false)
            {
                _page.AppendLine("BT");
                _page.AppendLine(color);
                _page.AppendLine("/" + font + " " + size + " Tf");
                _page.AppendLine(x + " " + y + " Td");
                if (emphasize && font == "F4" && _keywords != null && (font == "F4" || font == "F1"))
                {
                    // Change font in the same text run so the PDF still extracts in reading order.
                    var position = 0;
                    var boldFont = font == "F4" ? "F3" : "F2";
                    foreach (Match match in _keywords.Matches(value))
                    {
                        _page.AppendLine("(" + EscapePdfText(value.Substring(position, match.Index - position)) + ") Tj");
                        _page.AppendLine("/" + boldFont + " " + size + " Tf");
                        _page.AppendLine("(" + EscapePdfText(match.Value) + ") Tj");
                        _page.AppendLine("/" + font + " " + size + " Tf");
                        position = match.Index + match.Length;
                    }
                    _page.AppendLine("(" + EscapePdfText(value.Substring(position)) + ") Tj");
                }
                else
                {
                    _page.AppendLine("(" + EscapePdfText(value) + ") Tj");
                }
                _page.AppendLine("ET");
            }

            private void TextRight(string value, int rightX, int y, int size, string font, string color)
            {
                var textWidth = EstimateWidth(value, size, font == "F2");
                Text(value, rightX - textWidth, y, size, font, color);
            }

            private static int EstimateWidth(string value, int size, bool bold)
            {
                var factor = bold ? 0.56 : 0.52;
                return (int)Math.Round((value ?? string.Empty).Length * size * factor);
            }

            private static IEnumerable<string> WrapLine(string value, int maxLength)
            {
                value = (value ?? string.Empty).Trim();
                value = Regex.Replace(value, @"\s+", " ");
                if (value.Length == 0)
                {
                    yield break;
                }

                while (value.Length > maxLength)
                {
                    var splitAt = value.LastIndexOf(' ', maxLength);
                    if (splitAt < 35)
                    {
                        splitAt = maxLength;
                    }

                    yield return value.Substring(0, splitAt).Trim();
                    value = value.Substring(splitAt).Trim();
                }

                yield return value;
            }
        }
    }
}













