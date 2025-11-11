import { useState } from 'react';

import './App.css';

function App() {
  const [text, setText] = useState('');
  const [isStreaming, setIsStreaming] = useState(false);

  const handleStream = async () => {
    if (isStreaming) {
      return;
    }

    setIsStreaming(true);
    setText('');

    try {
      const response = await fetch('/api/content');

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      if (!response.body) {
        throw new Error('Response body is null');
      }

      const reader = response.body.getReader();
      const decoder = new TextDecoder();

      while (true) {
        const { done, value } = await reader.read();

        if (done) {
          break;
        }

        const chunk = decoder.decode(value, { stream: true });
        setText((prev) => prev + chunk);
      }
    } catch (error) {
      console.error('Streaming error:', error);
      setText((prev) => prev + 'Error: Failed to stream content');
    } finally {
      setIsStreaming(false);
    }
  };

  return (
    <div className="app-container">
      <h1>Azure Foundry Experiments</h1>
      <button onClick={handleStream} disabled={isStreaming}>
        {isStreaming ? 'Streaming...' : 'Start Stream'}
      </button>
      <textarea value={text} readOnly placeholder="Click the button to start streaming..." />
    </div>
  );
}

export default App;
