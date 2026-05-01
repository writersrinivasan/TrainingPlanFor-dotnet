import { useEffect, useState } from 'react';

type PromptTemplate = {
  id: string;
  title: string;
  category: string;
  template: string;
  example: string;
};

function PromptLab() {
  const [templates, setTemplates] = useState<PromptTemplate[]>([]);
  const [input, setInput] = useState('');
  const [output, setOutput] = useState('');

  useEffect(() => {
    fetch('/api/prompts')
      .then((res) => res.json())
      .then((data) => setTemplates(data))
      .catch(() => setTemplates([]));
  }, []);

  const handleRun = async () => {
    const trimmed = input.trim();
    if (!trimmed) return;

    setOutput('Simulating AI execution in the training lab...');
    setTimeout(() => {
      setOutput(`AI Response for: "${trimmed}"\n\nGenerated draft result based on platform training patterns.`);
    }, 700);
  };

  return (
    <section>
      <div className="card">
        <h2>AI Prompt Lab</h2>
        <p>Experiment with prompt patterns and store reusable templates for enterprise .NET workflows.</p>
      </div>

      <div className="card">
        <h3>Prompt templates</h3>
        <ul>
          {templates.map((template) => (
            <li key={template.id}>
              <strong>{template.title}</strong> — {template.category}
              <p>{template.example}</p>
            </li>
          ))}
        </ul>
      </div>

      <div className="card">
        <h3>Run a prompt</h3>
        <textarea rows={6} value={input} onChange={(e) => setInput(e.target.value)} placeholder="Describe the feature or ask a prompt here..." />
        <button onClick={handleRun}>Execute Prompt</button>
      </div>

      <div className="card">
        <h3>Prompt execution output</h3>
        <pre>{output || 'Run a prompt to see a sample response.'}</pre>
      </div>
    </section>
  );
}

export default PromptLab;
