# Double Dicer window: test map

Everything the window does, and which test covers it. Tick a row when its test passes.

| Done | # | Area | I do | The app should |
|------|---|------|------|----------------|
| [ ] | 1 | A. Startup | open it | say `READY`, with an empty result and an empty sheet |
| [ ] | 2 | B. Number types | dice `1` / `2` | say `NORMAL` |
| [ ] | 3 | B. Number types | dice `0` / `5` | say `ZERO` |
| [ ] | 4 | B. Number types | dice `1` / `0` | say `INFINITY` |
| [ ] | 5 | B. Number types | dice `0` / `0` | say `NAN` |
| [ ] | 6 | B. Number types | dice `5e-324` / `1` | say `SUBNORMAL` |
| [ ] | 7 | C. Bad input | dice `abc` / `2` | say the numerator is not a number |
| [ ] | 8 | C. Bad input | dice `1` / `abc` | say the denominator is not a number |
| [ ] | 9 | C. Bad input | dice a good one, then a bad one | clear the old result and keep 1 sheet row |
| [ ] | 10 | D. The sheet | dice twice | have 2 rows, numbered 1 and 2 |
| [ ] | 11 | D. The sheet | dice `1` / `2`, read the row | show the right hex, sign, exponent and mantissa |
| [ ] | 12 | E. Controls | press Enter instead of clicking DICE | dice it just the same |

Left out on purpose: colors, layout, resizing, and every possible number. One number
from each group is enough.
