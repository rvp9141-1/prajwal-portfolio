import { HttpClient, provideHttpClient } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

interface Project {
  name: string;
  technologies: string;
  description: string;
}

interface Profile {
  name: string;
  title: string;
  location: string;
  email: string;
  gitHub: string;
  linkedIn: string;
  introduction: string;
  highlights: string[];
  skills: { programming: string[]; tools: string[]; other: string[] };
  experience: { role: string; company: string; location: string; period: string; responsibilities: string[] }[];
  projects: Project[];
  education: { course: string; institute: string; result: string; completed: string }[];
  certifications: string[];
  achievements: string[];
  languages: string[];
  canEdit: boolean;
}

const featuredSkills = [
  { name: 'C#', mark: 'C#', area: 'Programming', color: '#b59bff' },
  { name: '.NET Core', mark: '.NET', area: 'Application platform', color: '#9f9bff' },
  { name: 'WPF', mark: '▦', area: 'Desktop interfaces', color: '#67e8ff' },
  { name: 'SQL Server', mark: '⛁', area: 'Data and reporting', color: '#ff9d95' },
  { name: 'ASP.NET MVC', mark: '◈', area: 'Web development', color: '#9abfff' },
  { name: 'REST API', mark: '{ }', area: 'Application integration', color: '#65f5c5' }
];

@Component({
  selector: 'portfolio-app',
  templateUrl: './portfolio.html'
})
class PortfolioApp {
  private readonly http = inject(HttpClient);

  // Signals update the template automatically when an API response or button changes state.
  readonly profile = signal<Profile | null>(null);
  readonly failed = signal(false);
  readonly showSkills = signal(false);
  readonly showProjects = signal(false);
  readonly activeSection = signal('home');
  readonly expandedProject = signal<Project | null>(null);

  readonly navigation = [
    { id: 'home', text: 'Home' },
    { id: 'skills', text: 'Skills' },
    { id: 'projects', text: 'Projects' },
    { id: 'about', text: 'About' },
    { id: 'contact', text: 'Contact' }
  ];
  readonly year = new Date().getFullYear();
  readonly skills = computed(() => {
    const listed = this.profile()?.skills.programming ?? [];
    return featuredSkills.filter(skill => listed.includes(skill.name));
  });
  readonly projects = computed(() => {
    const projects = this.profile()?.projects ?? [];
    return this.showProjects() ? projects : projects.slice(0, 4);
  });

  constructor() {
    this.load();
  }

  load(): void {
    this.failed.set(false);
    // A relative URL keeps Angular and ASP.NET Core on the same origin in production.
    this.http.get<Profile>('/api/portfolio').subscribe({
      next: profile => this.profile.set(profile),
      error: () => this.failed.set(true)
    });
  }

  toggleProject(project: Project): void {
    this.expandedProject.update(current => current === project ? null : project);
  }
}

bootstrapApplication(PortfolioApp, { providers: [provideHttpClient()] })
  .catch(error => console.error('Portfolio startup failed', error));
