import { useEffect, useState } from 'react';

type ModuleProgress = {
  moduleId: string;
  title: string;
  completedLessons: number;
  totalLessons: number;
};

type DashboardSummary = {
  totalModules: number;
  completedModules: number;
  activeUsers: number;
  availablePromptTemplates: number;
  moduleProgress: ModuleProgress[];
};

function Dashboard() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null);

  useEffect(() => {
    fetch('/api/dashboard')
      .then((res) => res.json())
      .then((data) => setSummary(data))
      .catch(() => null);
  }, []);

  return (
    <section>
      <div className="card">
        <h2>Bootcamp Dashboard</h2>
        <p>Enterprise learning, AI prompts, and capstone orchestration in one platform.</p>
      </div>

      {summary ? (
        <div className="card">
          <h3>Key metrics</h3>
          <p>Modules: {summary.totalModules}</p>
          <p>Completed modules: {summary.completedModules}</p>
          <p>Active learners: {summary.activeUsers}</p>
          <p>Prompt templates: {summary.availablePromptTemplates}</p>
        </div>
      ) : (
        <div className="card">
          <p>Loading dashboard data...</p>
        </div>
      )}

      {summary && (
        <div className="card">
          <h3>Progress overview</h3>
          <ul>
            {summary.moduleProgress.map((item) => (
              <li key={item.moduleId}>
                {item.title}: {item.completedLessons}/{item.totalLessons} lessons complete
              </li>
            ))}
          </ul>
        </div>
      )}
    </section>
  );
}

export default Dashboard;
