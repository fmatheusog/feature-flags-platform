# Visual direction

**Switchboard.** The console is a control panel where the first question is always "in which environment am I, and what is on?". Plum for actions, one color per environment, flat rows separated by rules instead of cards, and flag keys set in a monospace made to tell `0/O` and `1/l/I` apart. It does not use the blue of the ledger, the green paper of the finance project or the serif of the portfolio.

## Typography and spacing

- [Atkinson Hyperlegible Next](https://www.brailleinstitute.org/freefont/) for text and Atkinson Hyperlegible Mono for keys and values, self-hosted with `@fontsource-variable` and their license.
- Body 1 rem / 1.5; page title 1.5 to 2 rem; percentages in tabular numerals.
- 4 px base: 8, 12, 16, 24, 32, 48. Radius 4 px on controls, 0 on rows.

## Color

| Token | Light | Dark | Use |
|---|---|---|---|
| `canvas` | `#F3F0F4` | `#131017` | Page background |
| `surface` | `#FFFFFF` | `#1D1923` | Rows and panels |
| `sunken` | `#E9E4EC` | `#27222F` | Table heads, inactive cells |
| `text` | `#1D1823` | `#F2EEF6` | Main text |
| `muted` | `#554C60` | `#BDB3C9` | Labels |
| `action` | `#8A1C6B` | `#F29BD7` | Buttons, links, "on" |
| `on-action` | `#FFFFFF` | `#33082A` | Text on `action` |
| `border` | `#7A6F87` | `#877B96` | Control boundaries |
| `focus` | `#1B55C0` | `#93B8FF` | 2 px ring, offset 2 px |
| `danger` | `#A4221C` | `#FF9F95` | Errors, revoke, archive |
| `env-dev` | `#474F69` | `#B3BCDA` | Development |
| `env-stg` | `#0F5E73` | `#82D3E8` | Staging |
| `env-prod` | `#8A4B00` | `#FFBA5C` | Production |
| `on-prod` | `#FFFFFF` | `#2E1900` | Text on `env-prod` band |

Computed with the WCAG 2.2 relative luminance formula, over `canvas`, `surface` and `sunken`:

| Pairs | Light, lowest | Dark, lowest | Needed |
|---|---|---|---|
| `text` | 13.89 | 13.52 | 4.5 |
| `muted` | 6.48 | 7.71 | 4.5 |
| `action` | 6.82 | 7.70 | 4.5 |
| `danger` | 5.94 | 7.85 | 4.5 |
| environment colors | 5.43 (`env-prod`) | 8.20 (`env-dev`) | 4.5 |
| `border` | 3.77 | 3.91 | 3 |
| `focus` | 5.40 | 7.77 | 3 |
| `on-action` on `action` | 8.54 | 8.64 | 4.5 |
| `on-prod` on `env-prod` | 6.80 | 9.90 | 4.5 |

The focus ring has little contrast against a filled `action` button (1.26 light, 1.01 dark), so it is always offset onto the background. Confirm the rendered pairs in the interface.

Color never carries meaning alone: environments are named, the switch shows **On**/**Off** in text and position, and errors have a message.

## Signature elements

- **Environment band.** A 4 px band under the header with the environment name. In production it is a filled band that says "Production — changes reach users".
- **Rollout strip.** 100 cells, filled up to the percentage, with the number beside it. It is decoration for screen readers; the value is in the input. In the explain view and the playground, one cell is one bucket range, and it marks where the chosen user falls.
- **Status line** in the playground: source of values, version and age, as the SDK reports them.

## Screens

Entry, flags list, flag detail (rules, rollout, explain, history), segments, keys, and the demo playground.

| Width | Layout |
|---|---|
| 360 px | One column, 16 px gutters. Header wraps: project, environment selector, member. Flag rows stack key, state and percentage. Rule conditions stack. Dialogs are full screen |
| 768 px | 24 px gutters. Flag rows in columns: key, state, rollout, last change. Detail in one column |
| 1440 px | Up to 1200 px. Fixed side navigation; detail has rules on the left and explain plus history on the right. Playground: controls beside a grid of users. DOM order stays as at 360 px |

## States and behavior

- Loading keeps the row shape; empty says what to do next; errors offer retry and keep what was typed.
- Saving shows pending and disables the button. A 412 explains who changed the flag and offers to reload, keeping the draft visible.
- Changes in production, archiving and browser visibility open a confirmation that repeats the change and asks for the comment; focus goes to it and returns to its trigger.
- A new SDK key is shown once, with a copy button and that warning. The list shows the name and the first characters of each key.
- Follow the system theme, with an explicit switch. Respect reduced motion and forced colors. Targets of at least 24 × 24 px. Reflow at 320 px and 200% zoom.

## Verification

Captures at 360, 768 and 1440 px in both themes, with seeded data; automated axe checks in CI; manual keyboard and screen reader pass.
