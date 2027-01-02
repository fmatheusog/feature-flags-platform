// Keeps the limits of the SDK (AGENTS.md). Crossing one takes a single line that compiles,
// so these tests make that line fail.
import { readdirSync, readFileSync } from 'node:fs'
import { join, relative, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { describe, expect, it } from 'vitest'

const root = fileURLToPath(new URL('..', import.meta.url))
const sources = join(root, 'src')

describe('SDK boundaries', () => {
  // Whatever the SDK depends on is installed into every client application.
  it('has no runtime dependencies', () => {
    const manifest = JSON.parse(readFileSync(join(root, 'package.json'), 'utf8'))

    for (const field of ['dependencies', 'peerDependencies', 'optionalDependencies']) {
      expect(Object.keys(manifest[field] ?? {}), field).toEqual([])
    }
  })

  // A relative path can leave the package without any entry in package.json, for example
  // into the console.
  it('imports only its own files and the Node standard library', () => {
    const files = readdirSync(sources, { recursive: true, encoding: 'utf8' })
      .filter((file) => file.endsWith('.ts'))
      .map((file) => join(sources, file))
    expect(files).not.toEqual([])

    const forbidden = files.flatMap((file) =>
      // Covers `from '…'`, `import '…'` and `import('…')`.
      [...readFileSync(file, 'utf8').matchAll(/(?:\bfrom|\bimport)\s*\(?\s*['"]([^'"]+)['"]/g)]
        .map((match) => match[1] ?? '')
        .filter((specifier) => !specifier.startsWith('node:'))
        .filter(
          (specifier) =>
            !specifier.startsWith('.') ||
            relative(sources, resolve(file, '..', specifier)).startsWith('..'),
        )
        .map((specifier) => `${relative(root, file)} -> ${specifier}`),
    )

    expect(forbidden).toEqual([])
  })
})
