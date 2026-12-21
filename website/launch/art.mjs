import { gzipSync } from "node:zlib";
import * as L from "lucide-react";
import { createElement } from "react";
import { renderToStaticMarkup } from "react-dom/server";
import fs from "node:fs";
import * as T from "three";
import { GLTFExporter } from "three/addons/exporters/GLTFExporter.js";
fs.mkdirSync("public", { recursive: true });
let parts = [],
  scene = new T.Scene();
const ic = (key, x, y, s = 20, c = "#f3f7ff") =>
  '<g transform="translate(' +
  x +
  " " +
  y +
  ')">' +
  renderToStaticMarkup(
    createElement(L[key], { size: s, color: c, strokeWidth: 1.65 }),
  ) +
  "</g>";
const txt = (x, y, t, s = 17, c = "#eef5ff") =>
  `<text x="${x}" y="${y}" font-family="Segoe UI, Arial, sans-serif" font-size="${s}" fill="${c}">${t}</text>`;
const grad = (a, b, ...cs) =>
  `<linearGradient id="${a}" x2="${b[0]}" y2="${b[1]}">${cs.map((c, i) => `<stop offset="${i / (cs.length - 1)}" stop-color="#${c}"/>`).join("")}</linearGradient>`;
const defs =
  grad("frame", "11", "badfff", "285297", "0d1323", "090d1a", "6b94da") +
  grad("bar", "10", "008afa", "0056da", "083fac", "0c2164") +
  grad("metal", "11", "39465d", "1c2637", "111723", "212e47") +
  grad("side", "11", "283a57", "182136", "101725") +
  grad("blue", "11", "bafaff", "2aaeff", "0051ff", "0023ac", "625fff") +
  grad("glass", "01", "7498ff", "2248b0", "081943", "010921", "285ba2") +
  grad("shine", "11", "e3ffff", "7ccaff", "0960f8", "253ff6", "9288ff") +
  grad("fold", "01", "103695", "00caff", "007bfb", "2022ae", "000c58") +
  grad("white", "11", "d2faff", "47ccff", "166dff", "1539d9") +
  `<radialGradient id="sky" cx=".55" cy=".48" r=".7"><stop stop-color="#1459cc"/><stop offset=".45" stop-color="#0a2457"/><stop offset="1" stop-color="#070d1b"/></radialGradient>`;
const box = (w, h, f, r = 9, stroke = "#b3d9ff55") =>
  `<rect x="1" y="1" width="${w - 2}" height="${h - 2}" rx="${r}" stroke="${stroke}" fill="${f.startsWith("#") ? f : "url(#" + f + ")"}"/>`;
const svg = (w, h, b) =>
  `<svg xmlns="http://www.w3.org/2000/svg" width="${w * 2}" height="${h * 2}" viewBox="0 0 ${w} ${h}"><defs>${defs}</defs>${b}</svg>`;
function part(id, x, y, w, h, z, d, r, b, path) {
  fs.writeFileSync("public/" + id + ".svg", svg(w, h, b));
  parts.push({ id, x: x + w / 2 - 480, y: y + h / 2 - 300, w, h, z, d, r });
  let s = new T.Shape(),
    a = w / 2 - 1.5,
    k = h / 2 - 1.5;
  if (path) {
    path.forEach(([u, v], i) =>
      s[i ? "lineTo" : "moveTo"](u - w / 2, h / 2 - v),
    );
    s.closePath();
  } else {
    s.moveTo(-a + r, k);
    s.lineTo(a - r, k);
    s.quadraticCurveTo(a, k, a, k - r);
    s.lineTo(a, -k + r);
    s.quadraticCurveTo(a, -k, a - r, -k);
    s.lineTo(-a + r, -k);
    s.quadraticCurveTo(-a, -k, -a, -k + r);
    s.lineTo(-a, k - r);
    s.quadraticCurveTo(-a, k, -a + r, k);
  }
  let g = new T.ExtrudeGeometry(s, {
    depth: d - 2,
    bevelThickness: 1,
    bevelSize: 1,
    bevelSegments: 3,
    curveSegments: 6,
  });
  g.translate(0, 0, 1 - d);
  let m = new T.Mesh(g);
  m.name = id;
  scene.add(m);
}
const ribbons = [
  [
    "M8 12 L101 12 Q113 12 122 26 L284 266 L189 266 Q179 266 170 252 Z",
    "blue",
    [
      [8, 12],
      [106, 12],
      [284, 266],
      [180, 266],
    ],
  ],
  [
    "M8 12 L95 12 Q114 12 124 29 L196 136 L146 211 Z",
    "shine",
    [
      [8, 12],
      [106, 12],
      [196, 136],
      [146, 211],
    ],
  ],
  [
    "M8 266 L177 22 Q184 12 197 12 H284 L114 256 Q107 266 94 266 Z",
    "white",
    [
      [8, 266],
      [185, 12],
      [284, 12],
      [107, 266],
    ],
  ],
  [
    "M8 266 L102 131 Q131 98 194 105 L277 21 L115 254 Q105 266 94 266 Z",
    "fold",
    [
      [8, 266],
      [102, 131],
      [194, 105],
      [277, 21],
      [107, 266],
    ],
  ],
];
let paths = ribbons.map(
  ([p, g]) =>
    `<path d="${p}" fill="url(#${g})" stroke="url(#shine)" stroke-width="2" stroke-linejoin="round"/>`,
);
fs.writeFileSync("public/mark.svg", svg(292, 278, paths.join("")));
part(
  "back",
  0,
  0,
  960,
  600,
  -85,
  13,
  17,
  box(960, 600, "glass", 17, "#56abff"),
);
part("rim", 0, 0, 960, 600, -48, 12, 17, box(960, 600, "blue", 17, "#97ddff"));
part(
  "shell",
  0,
  0,
  960,
  600,
  0,
  24,
  15,
  box(960, 600, "frame", 15, "#9ecfff") +
    '<g transform="translate(4 4)">' +
    box(952, 592, "#111727", 12) +
    "</g>",
);
part(
  "canvas",
  220,
  164,
  734,
  395,
  4,
  4,
  6,
  box(734, 395, "sky", 6) +
    `<pattern id="dots" width="24" height="24" patternUnits="userSpaceOnUse"><circle cx="2" cy="2" r="1" fill="#98c9ff" opacity=".19"/></pattern><rect width="734" height="395" fill="url(#dots)"/><ellipse cx="367" cy="348" rx="164" ry="9" fill="#03071e" opacity=".5" filter="url(#blur)"/><filter id="blur" x="-50%" y="-500%" width="200%" height="1100%"><feGaussianBlur stdDeviation="13"/></filter>`,
);
paths.forEach((p, i) =>
  part("ribbon" + i, 441, 218, 292, 278, 22 + i * 9, 8, 0, p, ribbons[i][2]),
);
part(
  "title",
  2,
  2,
  956,
  68,
  14,
  13,
  10,
  box(956, 68, "bar", 10, "#77ceff") +
    `<g transform="translate(19 16) scale(.124)">${paths.join("")}</g>` +
    txt(70, 42, "FluentX", 21) +
    ic("Zap", 712, 22, 24) +
    ic("Settings", 761, 23, 22) +
    ic("Minus", 813, 25, 18) +
    ic("Square", 865, 27, 14) +
    ic("X", 915, 24, 20),
);
part(
  "search",
  282,
  14,
  394,
  44,
  21,
  6,
  7,
  box(394, 44, "#07215fa8", 7, "#94cfff99") +
    ic("Search", 15, 12) +
    txt(47, 28, "Search commands", 17, "#e4f0ff") +
    txt(330, 28, "Ctrl K", 15),
);
part(
  "menu",
  4,
  71,
  952,
  40,
  6,
  5,
  3,
  box(952, 40, "#182135", 3) +
    ["File", "Edit", "View", "Insert", "Help"]
      .map((t, i) => txt(21 + 68 * i, 26, t))
      .join(""),
);
part(
  "tools",
  4,
  113,
  952,
  50,
  10,
  9,
  5,
  box(952, 50, "metal", 5) +
    [
      "Undo2",
      "Redo2",
      "Scissors",
      "Copy",
      "Clipboard",
      "Trash2",
      "MousePointer2",
      "Square",
      "Circle",
      "PenTool",
      "Type",
      "Image",
      "Layers",
      "Ellipsis",
    ]
      .map((t, i) =>
        ic(
          t,
          20 + i * 53 + Math.floor(i / 2) * 7,
          14,
          22,
          i === 6 ? "#65bbff" : "#eff6ff",
        ),
      )
      .join("") +
    ic("Share", 845, 15) +
    txt(876, 31, "Share"),
);
part(
  "nav",
  5,
  164,
  213,
  395,
  12,
  10,
  6,
  box(213, 395, "side", 6) +
    ic("Menu", 21, 20, 23) +
    '<rect x="9" y="59" width="195" height="47" rx="6" fill="#a4cfff25"/><rect x="9" y="68" width="4" height="28" rx="2" fill="#53c7ff"/>' +
    ["Home", "Projects", "Recent", "Favorites", "Assets"]
      .map(
        (t, i) =>
          ic(
            ["House", "Folder", "Clock3", "Star", "Layers"][i],
            23,
            71 + i * 51,
            23,
            i ? "#d9e9ff" : "#61c6ff",
          ) + txt(64, 89 + i * 51, t, 19),
      )
      .join("") +
    ic("Settings", 22, 348, 23) +
    txt(64, 366, "Settings", 19),
);
part(
  "status",
  5,
  561,
  950,
  34,
  8,
  7,
  6,
  box(950, 34, "#131c2d", 6) +
    ic("CircleCheck", 16, 8, 18, "#78dfff") +
    txt(43, 23, "Ready", 15) +
    ic("Minus", 746, 8, 17) +
    txt(786, 23, "100%", 15) +
    ic("Plus", 849, 8, 17) +
    ic("Maximize", 906, 8, 18),
);
part(
  "context",
  696,
  248,
  210,
  154,
  48,
  8,
  9,
  box(210, 154, "metal") +
    ["Copy", "Duplicate", "Delete"]
      .map(
        (t, i) =>
          ic(["Copy", "CopyPlus", "Trash2"][i], 16, 20 + i * 47) +
          txt(52, 36 + i * 47, t),
      )
      .join(""),
);
fs.writeFileSync("parts.json", JSON.stringify(parts));
globalThis.FileReader = class {
  async readAsArrayBuffer(b) {
    this.result = await b.arrayBuffer();
    this.onloadend();
  }
};
fs.writeFileSync(
  "public/studio.glbz",
  gzipSync(
    Buffer.from(await new GLTFExporter().parseAsync(scene, { binary: true })),
  ),
);
