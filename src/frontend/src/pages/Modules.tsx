import { useEffect, useState } from 'react';

type ModuleOverview = {
  id: string;
  title: string;
  summary: string;
  duration: string;
  sequence: number;
  objectives: string[];
  coreTopics: string[];
};

function Modules() {
  const [modules, setModules] = useState<ModuleOverview[]>([]);

  useEffect(() => {
    fetch('/api/modules')
      .then((res) => res.json())
      .then((data) => setModules(data))
      .catch(() => setModules([]));
  }, []);

  return (
    <section>
      <div className="card">
        <h2>Module Library</h2>
        <p>Explore the progressive curriculum from foundations through enterprise lifecycle simulation.</p>
      </div>

      {modules.map((module) => (
        <div className="card" key={module.id}>
          <h3>{module.sequence}. {module.title}</h3>
          <p>{module.summary}</p>
          <p><strong>Duration:</strong> {module.duration}</p>
          <p><strong>Core topics:</strong> {module.coreTopics.join(', ')}</p>
          <ul>
            {module.objectives.map((objective) => (
              <li key={objective}>{objective}</li>
            ))}
          </ul>
        </div>
      ))}
    </section>
  );
}

export default Modules;
