import { useEffect, useState } from 'react'

type TargetStatus = {
  name: string
  isUp: boolean
  avgMs: number | null
  p95Ms: number | null
}

type HostStats = {
  cpuPercent: number | null
  memoryUsedPercent: number | null
  diskUsedPercent: number | null
}

type StatsSnapshot = {
  updatedAt: string
  host: HostStats
  targets: TargetStatus[]
}

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5266'

export default function App() {
  const [stats, setStats] = useState<StatsSnapshot | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const loadStats = async () => {
      try {
        const res = await fetch(`${API_BASE_URL}/api/stats`)
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        setStats(await res.json())
        setError(null)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load stats')
      }
    }

    loadStats()
    const timer = setInterval(loadStats, 15_000)
    return () => clearInterval(timer)
  }, [])

  const downCount = stats?.targets.filter((t) => !t.isUp).length ?? 0

  return (
    <main className="page">
      <header className="header">
        <h1>Upwatch</h1>
        {stats && (
          <span className={`pill ${downCount === 0 ? 'up' : 'down'}`}>
            {downCount === 0 ? 'All systems operational' : `${downCount} down`}
          </span>
        )}
      </header>

      {error && <p className="error">Could not reach API: {error}</p>}
      {!stats && !error && <p className="muted">Loading status…</p>}

      {stats && (
        <>
          <section className="host-grid">
            <div className="host-card">
              <span className="host-label">CPU</span>
              <span className="host-value">
                {stats.host.cpuPercent !== null ? `${stats.host.cpuPercent}%` : '—'}
              </span>
            </div>
            <div className="host-card">
              <span className="host-label">Memory</span>
              <span className="host-value">
                {stats.host.memoryUsedPercent !== null ? `${stats.host.memoryUsedPercent}%` : '—'}
              </span>
            </div>
            <div className="host-card">
              <span className="host-label">Disk</span>
              <span className="host-value">
                {stats.host.diskUsedPercent !== null ? `${stats.host.diskUsedPercent}%` : '—'}
              </span>
            </div>
          </section>
          <ul className="list">
            {stats.targets.map((target) => (
              <li key={target.name} className="row">
                <span className="name">{target.name}</span>
                <span className="metrics">
                  {target.avgMs !== null ? `avg ${target.avgMs} ms` : 'avg —'}
                  {' · '}
                  {target.p95Ms !== null ? `p95 ${target.p95Ms} ms` : 'p95 —'}
                </span>
                <span className={`pill ${target.isUp ? 'up' : 'down'}`}>
                  {target.isUp ? 'UP' : 'DOWN'}
                </span>
              </li>
            ))}
          </ul>

          <p className="muted footer">
            Last updated: {new Date(stats.updatedAt).toLocaleTimeString()}
          </p>
        </>
      )}
    </main>
  )
}