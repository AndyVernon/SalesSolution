import { useState } from 'react'
import SalesDashboard from './components/sales/SalesDashboard'
import './App.css'

type Page = 'home' | 'sales' | 'imported' | 'issues'

const menuItems: { id: Page; label: string }[] = [
  { id: 'home', label: 'Home' },
  { id: 'sales', label: 'Sales' },
  { id: 'imported', label: 'Imported' },
  { id: 'issues', label: 'Issues' },
]

function App() {
  const [currentPage, setCurrentPage] = useState<Page>('home')

  return (
    <>
      <nav className="app-menu" aria-label="Main navigation">
        <ul>
          {menuItems.map((item) => (
            <li key={item.id}>
              <a
                href={`#${item.id}`}
                aria-current={currentPage === item.id ? 'page' : undefined}
                onClick={() => setCurrentPage(item.id)}
              >
                {item.label}
              </a>
            </li>
          ))}
        </ul>
      </nav>
      <main id={currentPage}>
        {currentPage === 'home' && <h1>Home</h1>}
        {currentPage === 'sales' && <SalesDashboard />}
        {currentPage === 'imported' && (
          <section>
            <h1>Imported</h1>
            <p>Coming soon.</p>
          </section>
        )}
        {currentPage === 'issues' && (
          <section>
            <h1>Issues</h1>
            <p>Coming soon.</p>
          </section>
        )}
      </main>
    </>
  )
}

export default App
