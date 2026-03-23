import React from 'react';
import './App.css';
import BookList from './BookList';

function App() {
  return (
    <div className="App">
      <header className="bg-primary text-white text-center py-3 mb-4">
        <h1>Amazon Clone - IS 413 Bookstore</h1>
      </header>
      <BookList />
    </div>
  );
}

export default App;