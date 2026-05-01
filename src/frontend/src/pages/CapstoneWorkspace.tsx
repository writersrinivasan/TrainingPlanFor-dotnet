import { useEffect, useState } from 'react';

type CapstoneProject = {
  id: string;
  title: string;
  description: string;
  status: string;
  deliverables: string[];
};

function CapstoneWorkspace() {
  const [projects, setProjects] = useState<CapstoneProject[]>([]);

  useEffect(() => {
    fetch('/api/capstone')
      .then((res) => res.json())
      .then((data) => setProjects(data))
      .catch(() => setProjects([]));
  }, []);

  return (
    <section>
      <div className="card">
        <h2>Capstone Workspace</h2>
        <p>Manage the flagship enterprise product development simulation and finalize the training MVP.</p>
      </div>

      {projects.map((project) => (
        <div className="card" key={project.id}>
          <h3>{project.title}</h3>
          <p>{project.description}</p>
          <p><strong>Status:</strong> {project.status}</p>
          <p><strong>Deliverables:</strong></p>
          <ul>
            {project.deliverables.map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ul>
        </div>
      ))}
    </section>
  );
}

export default CapstoneWorkspace;
