import { useEffect, type ReactNode } from 'react'
import { bootstrapAuthSession } from '@shared/api'
import { useAuthStore } from '@shared/lib'
import { FullPageSpinner } from '@shared/ui'

let bootstrap: Promise<void> | null = null

export function AuthSessionProvider({ children }: { children: ReactNode }) {
  const status = useAuthStore((s) => s.status)
  useEffect(() => {
    bootstrap ??= bootstrapAuthSession()
  }, [])
  return status === 'pending' ? <FullPageSpinner /> : <>{children}</>
}
