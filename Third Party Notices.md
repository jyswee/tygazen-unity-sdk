# Third Party Notices

The TYGAZEN SDK bundles and derives from the third-party components below. Each is
distributed under its own licence by its respective authors; Tyga.Cloud Ltd claims
no ownership of them, and they are carved out of the reservation in
[COPYRIGHT](COPYRIGHT).

## @dicebear/core — the pixel-art PRNG and SVG assembly

- Author: Florian Körner
- Source: https://github.com/dicebear/dicebear
- Version this port tracks: 9.4.3 (verified byte-identical in output to 9.4.2)
- Licence: MIT

`Runtime/Avatar/Core/DiceBearPrng.cs` and the surrounding renderer are a C# port of
this package's seeded pseudo-random generator and option-resolution order. The port
is a derivative work of MIT-licensed source, so the notice below is retained and
travels with every copy, as the licence requires. Parity against the JavaScript
original is held by the fixtures under `Parity~`.

```
MIT License

Copyright (c) 2024 Florian Körner

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## @dicebear/pixel-art — the character catalogue

- Author: Florian Körner
- Source: https://github.com/dicebear/dicebear
- Version this catalogue tracks: 9.4.3
- Licence: MIT (package code)

`Runtime/Avatar/Core/PixelArtCatalogData.cs` is generated from this style package's
shipped part data by `Parity~/gen-catalog.mjs`.

```
Licenses
--------

# Design
Applies to all design files in this package.

Source: Pixel Art (https://www.figma.com/community/file/1198754108850888330)
Designer: DiceBear (https://www.dicebear.com)
License: CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/)

# Code
Applies to all non-design files in this package.

MIT License

Copyright (c) 2024 Florian Körner

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### The artwork itself

The "Pixel Art" character artwork from which the catalogue is derived is by DiceBear,
published at https://www.figma.com/community/file/1198754108850888330 and licensed
**CC0 1.0 Universal** (https://creativecommons.org/publicdomain/zero/1.0/). CC0 places
the work in the public domain and requires no attribution; it is credited here because
crediting it is right, not because it is compelled.

## uqr — the citizen QR on a Tygazen's back

- Authors: Project Nayuki (QR Code generator library); Anthony Fu (uqr)
- Source: https://github.com/unjs/uqr
- Version this port tracks: 0.1.3
- Licence: MIT

`Runtime/Avatar/Voxel/QrEncoder.cs` is a C# port of uqr's `encode()`, the encoder blender's body builder and
morph's body baker use. Parity: every QR in `Tests/Fixtures/voxel-golden.json` is reproduced bit for bit.

```
MIT License

Copyright (c) Project Nayuki
Copyright (c) 2023 Anthony Fu <https://github.com/antfu>

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## glTFast (com.unity.cloud.gltfast) — loads the body rig

A package DEPENDENCY (Unity Technologies, Unity Companion License), resolved by the Package Manager, not bundled.
