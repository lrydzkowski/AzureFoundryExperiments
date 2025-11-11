import { useState } from 'react';

import './App.css';

function App() {
  const [text, setText] = useState('');
  const [isStreaming, setIsStreaming] = useState(false);
  const [isLoading, setIsLoading] = useState(false);

  const getStreamedResponse = async () => {
    if (isStreaming || isLoading) {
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

  const getFullResponse = async () => {
    if (isStreaming || isLoading) {
      return;
    }

    setIsLoading(true);
    setText('');

    try {
      const response = await fetch('/api/content/complete');

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data = await response.json();
      setText(data.response);
    } catch (error) {
      console.error('Complete response error:', error);
      setText('Error: Failed to get complete response');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="app-container">
      <h1>Azure Foundry Experiments</h1>
      <div className="button-group">
        <button onClick={getStreamedResponse} disabled={isStreaming || isLoading}>
          {isStreaming ? 'Streaming...' : 'Start Stream'}
        </button>
        <button onClick={getFullResponse} disabled={isStreaming || isLoading} className="complete-button">
          {isLoading ? (
            <>
              <span className="spinner"></span>
              Loading...
            </>
          ) : (
            'Get Complete Response'
          )}
        </button>
      </div>
      <textarea value={text} readOnly placeholder="Click a button to start..." />
    </div>
  );
}

export default App;
