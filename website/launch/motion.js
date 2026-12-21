export const clamp = (x) => Math.max(0, Math.min(1, x));
export function ease(x) {
  x = clamp(x);
  return x * x * (3 - 2 * x);
}
const keys = [
  // center, width, rotation, tilt, roll
  [0.802, 0.49, 0.631, 0.5, 0.21, -0.155],
  [0.748, 0.51, 0.49, -0.72, 0.32, -0.11],
  [0.758, 0.846, 1.02, -0.29, 0.12, -0.09],
  [0.774, 0.52, 0.587, -0.38, 0.18, -0.08],
  [0.69, 0.51, 0.535, 0, 0, 0],
];
export function pose(a) {
  const { w, h, p, x, y, mobile } = a,
    i = Math.min(3, Math.floor(p)),
    t = ease(p - i);
  const [cx, cy, size, ry, rx, rz] = keys[i].map((v, j) => {
    let b = keys[i + 1][j],
      u = keys[Math.max(0, i - 1)][j],
      d = keys[Math.min(4, i + 2)][j];
    return (
      v +
      0.5 *
        t *
        (b - u + t * (2 * u - 5 * v + 4 * b - d + t * (3 * (v - b) + d - u)))
    );
  });
  const scale = mobile
    ? Math.min(w * (p > 3 ? 0.92 : 1.01), h * 0.66) / 960
    : Math.min(w * size, h * 1.085) / 960;
  const f = 1 - ease(p - 3),
    ex = Math.max(a.ex * (1 - ease(p)), ease(p) * ease((2 - p) * 1.35));
  return {
    cx: w * (mobile ? 0.55 : cx),
    cy: h * (mobile ? 0.684 + 0.04 * ease(p - 2) : cy) + y * 6 * f,
    scale,
    ry: ry + x * 0.085 * f,
    rx: rx - y * 0.08 * f,
    rz,
    ex,
    d: scale * 2200,
  };
}
export function offset(part, m, p) {
  const { id, x, y, z } = part,
    step = [
      "shell",
      "nav",
      "tools",
      "menu",
      "title",
      "search",
      "status",
      "context",
    ].indexOf(id);
  const e = ease(m.ex * 1.4 - Math.max(0, step) * 0.055);
  let burst =
    e *
    ({
      nav: 216,
      tools: 124,
      menu: 85,
      title: 164,
      search: 305,
      status: 130,
      back: -310,
      rim: -170,
      context: 270,
    }[id] || 0);
  let dz = z + burst,
    dy =
      y +
      e *
        ({ title: -58, search: -85, status: 65, tools: 38, menu: 4 }[id] || 0);
  if (id === "search") dz += ease(p - 1) * ease(3 - p) * 55;
  if (p > 2.5 && step >= 1)
    dz += (1 - ease((p - 3) * 2 - step * 0.09)) * ease((p - 2.5) * 2) * 58;
  return [
    x + (id === "nav" ? -55 * e : 0),
    dy,
    dz,
    id === "context" ? ease((m.ex - 0.4) * 2) : 1,
  ];
}
