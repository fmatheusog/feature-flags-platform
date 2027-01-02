// The first page renders and has the structure that screen readers rely on. It renders to
// a string, which needs no browser; interaction tests arrive with the first control.
import { renderToStaticMarkup } from 'react-dom/server'
import { describe, expect, it } from 'vitest'
import { App } from '../src/App.tsx'

describe('App', () => {
  it('has one main landmark with the name of the product as its heading', () => {
    const markup = renderToStaticMarkup(<App />)

    expect(markup.match(/<main>/g)).toHaveLength(1)
    expect(markup).toContain('<h1>Feature Flags</h1>')
  })
})
