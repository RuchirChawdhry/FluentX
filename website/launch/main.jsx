import React, { useState, useRef, useEffect, lazy, Suspense } from "react";
import { createRoot } from "react-dom/client";
import {
  BookOpen,
  Github,
  Layers,
  Box,
  Mouse,
  Sun,
  Moon,
  Copy,
  Check,
  Menu,
  X,
  Search,
  Zap,
  Minus,
  Square,
  Settings,
  ChevronDown,
  RotateCcw,
} from "lucide-react";
import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import parts from "./parts.json";
import { pose, offset, clamp, ease } from "./motion";
import "./style.css";
gsap.registerPlugin(ScrollTrigger);
const Studio = lazy(() => import("./Studio"));
const repo = "https://github.com/RuchirChawdhry/FluentX",
  docs = "https://ruchirchawdhry.github.io/FluentX/getting-started/";
const a = {
  p: 0,
  ex: 0,
  x: 0,
  y: 0,
  w: innerWidth,
  h: innerHeight,
  mobile: innerWidth < 800,
};
const reduce = matchMedia("(prefers-reduced-motion: reduce)");
const go = (i) =>
  window.scrollTo({
    top: i * document.querySelector(".stage").offsetHeight,
    behavior: reduce.matches ? "instant" : "smooth",
  });
const names = [
  "Overview",
  "Components",
  "Command search",
  "Implementation",
  "Playground",
];
function Brand() {
  return (
    <button className="brand" onClick={() => go(0)}>
      <img src="./mark.svg" alt="" />
      FluentX
    </button>
  );
}
function Demo({ win, setWin }) {
  const [light, theme] = useState(false),
    [tab, select] = useState("Home"),
    [color, tint] = useState("Cobalt"),
    [query, change] = useState(""),
    [open, show] = useState(false),
    [copied, copy] = useState(false);
  const input = useRef(),
    colors = {
      Cobalt: "#0956ce",
      Iris: "#6348c7",
      Mint: "#007963",
      Peach: "#ad4932",
    };
  const matches = Object.keys(colors).filter((c) =>
    c.toLowerCase().includes(query.toLowerCase()),
  );
  function choose(c) {
    if (c) tint(c);
    show(false);
    change("");
    input.current.blur();
  }
  useEffect(() => {
    function key(e) {
      if (e.ctrlKey && e.key.toLowerCase() === "k" && a.p > 3.5) {
        e.preventDefault();
        input.current.focus();
      }
    }
    window.addEventListener("keydown", key);
    return () => window.removeEventListener("keydown", key);
  }, []);
  const pkg = "FluentX.TitleBar." + (win ? "WinUI" : "Wpf");
  return (
    <>
      <div className="copy">
        <small>Interactive preview</small>
        <h2>Playground</h2>
        <p>
          Press Ctrl+K and type a color name, or use the lightning button to
          cycle through accents.
        </p>
        <div className="switch">
          {["WPF", "WinUI 3"].map((v, i) => (
            <button
              key={v}
              aria-pressed={win === !!i}
              onClick={() => setWin(!!i)}
            >
              {v}
            </button>
          ))}
        </div>
        <div className="switch">
          {[Moon, Sun].map((I, i) => (
            <button
              key={i}
              aria-pressed={light === !!i}
              onClick={() => theme(!!i)}
            >
              <I size={16} />
              {i ? "Light" : "Dark"}
            </button>
          ))}
        </div>
        <button
          className="pkg"
          title="Copy install command"
          onClick={async () => {
            await navigator.clipboard.writeText("dotnet add package " + pkg);
            copy(true);
            setTimeout(() => copy(false), 1500);
          }}
        >
          {pkg}
          {copied ? <Check /> : <Copy />}
        </button>
        <a className="quick" href={docs + (win ? "winui" : "wpf") + "/"}>
          Read the {win ? "WinUI 3" : "WPF"} quickstart
        </a>
      </div>
      <div
        className={"preview " + (light ? "light" : "")}
        style={{ "--accent": colors[color] }}
      >
        <div className="title">
          <img src="./mark.svg" alt="" />
          <div className="tabs">
            {["Home", "Files"].map((t) => (
              <button
                key={t}
                aria-pressed={tab === t}
                onClick={() => select(t)}
              >
                {t}
              </button>
            ))}
          </div>
          <div className="field">
            <Search size={16} />
            <input
              ref={input}
              value={query}
              placeholder="Search commands"
              aria-label="Search colors"
              onFocus={() => show(true)}
              onBlur={() => setTimeout(() => show(false), 160)}
              onChange={(e) => change(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === "Enter") choose(matches[0]);
                if (e.key === "Escape") choose();
              }}
            />
            {open && (
              <div className="results">
                {matches.length
                  ? matches.map((c) => (
                      <button key={c} onClick={() => choose(c)}>
                        {c}
                      </button>
                    ))
                  : "No matching colors"}
              </div>
            )}
          </div>
          <button
            aria-label="Cycle accent"
            onClick={() =>
              choose(
                Object.keys(colors)[
                  (Object.keys(colors).indexOf(color) + 1) % 4
                ],
              )
            }
          >
            <Zap size={18} />
          </button>
          <span>
            <Minus />
            <Square />
            <X />
          </span>
        </div>
        <div className="surface">
          {tab === "Home" ? (
            <>
              <img src="./mark.svg" alt="" />
              <strong>{win ? "WinUI 3 Window" : "WPF FluentWindow"}</strong>
              <div>
                {color} · {light ? "Light" : "Dark"}
              </div>
            </>
          ) : (
            <>
              <strong>Files</strong>
              <code>App.xaml</code>
              <code>MainWindow.xaml</code>
              <code>MainWindow.xaml.cs</code>
            </>
          )}
        </div>
      </div>
    </>
  );
}
class Boundary extends React.Component {
  state = { bad: false };
  static getDerivedStateFromError() {
    return { bad: true };
  }
  componentDidCatch() {
    this.props.fail();
  }
  render() {
    return this.state.bad ? null : this.props.children;
  }
}
function App() {
  const [step, setStep] = useState(0),
    [exploded, toggle] = useState(false),
    [menu, expand] = useState(false),
    [win, setWin] = useState(false),
    [gpu, setGpu] = useState(false),
    [ready, show] = useState(false);
  const fallback = useRef(),
    stage = useRef(),
    target = useRef(0);
  useEffect(() => {
    let x = 0,
      y = 0,
      p = 0,
      id,
      prev = 0;
    const resize = () => {
      a.w = stage.current.clientWidth;
      a.h = stage.current.clientHeight;
      a.mobile = a.w < 800;
    };
    resize();
    const resizeObserver = new ResizeObserver(resize);
    resizeObserver.observe(stage.current);
    const trigger = ScrollTrigger.create({
      trigger: "main",
      start: "top top",
      end: "bottom bottom",
      onUpdate: (s) => (p = s.progress * 4),
    });
    p = trigger.progress * 4;
    function pointer(e) {
      x = (e.clientX / a.w) * 2 - 1;
      y = (e.clientY / a.h) * 2 - 1;
    }
    window.addEventListener("pointermove", pointer);
    function tick(t) {
      const slow = reduce.matches,
        k = slow ? 1 : 1 - Math.exp(-Math.min(60, t - prev) / 82);
      prev = t;
      a.p += (p - a.p) * k;
      a.ex += (target.current - a.ex) * k;
      a.x += ((slow ? 0 : x) - a.x) * k * 0.6;
      a.y += ((slow ? 0 : y + Math.sin(t * 0.001) * 0.35) - a.y) * k * 0.6;
      if (slow) a.p = Math.round(p);
      let s = Math.round(a.p);
      setStep(s);
      const m = pose(a),
        el = fallback.current;
      if (!el.hidden) {
        el.style.transform = `translate3d(${m.cx}px,${m.cy}px,0) perspective(${m.d}px) scale3d(${m.scale},${m.scale},${m.scale}) rotateZ(${m.rz}rad) rotateX(${-m.rx}rad) rotateY(${m.ry}rad)`;
        parts.forEach((part, i) => {
          let [u, v, z, o] = offset(part, m, a.p),
            l = el.children[i];
          l.style.transform = `translate3d(${u - part.w / 2}px,${v - part.h / 2}px,${z}px)`;
          l.style.opacity = o;
        });
      }
      stage.current.style.setProperty("--mix", ease((a.p - 3.62) / 0.38));
      stage.current.style.setProperty("--beam", 52 + a.x * 19 + "%");
      stage.current.style.setProperty(
        "--focus",
        Math.max(0, 1 - Math.abs(a.p - 2) * 3),
      );
      stage.current.style.setProperty(
        "--line",
        Math.floor(1 + clamp((a.p - 2.5) * 1.35) * 5),
      );
      stage.current.style.setProperty("--progress", a.p * 25 + "%");
      id = requestAnimationFrame(tick);
    }
    tick(0);
    function check() {
      setGpu(
        !reduce.matches &&
          !!document.createElement("canvas").getContext("webgl2") &&
          !!window.DecompressionStream,
      );
    }
    check();
    reduce.addEventListener("change", check);
    return () => {
      cancelAnimationFrame(id);
      trigger.kill();
      resizeObserver.disconnect();
      window.removeEventListener("pointermove", pointer);
      reduce.removeEventListener("change", check);
    };
  }, []);
  const fail = () => {
    setGpu(false);
    show(false);
  };
  return (
    <main>
      <div ref={stage} className={"stage step" + step}>
        <header>
          <Brand />
          <nav className={menu ? "open" : ""}>
            {[0, 1, 4].map((i) => (
              <button
                className={
                  i === step || (i === 1 && [2, 3].includes(step))
                    ? "active"
                    : ""
                }
                key={i}
                onClick={() => {
                  expand(false);
                  go(i);
                }}
              >
                {names[i]}
              </button>
            ))}
            <a href={docs + "installation/"}>Documentation</a>
          </nav>
          <div className="end">
            <a href={repo} aria-label="GitHub">
              <Github />
            </a>
            <button
              className="hamb"
              aria-label="Toggle navigation"
              onClick={() => expand(!menu)}
            >
              {menu ? <X /> : <Menu />}
            </button>
          </div>
        </header>
        <div className="scene" aria-hidden="true">
          <div className="floor" />
          <div className="model" ref={fallback} hidden={ready && gpu}>
            {parts.map((b) => (
              <img
                key={b.id}
                src={"./" + b.id + ".svg"}
                width={b.w}
                height={b.h}
                alt=""
                className={b.id}
              />
            ))}
          </div>
          {gpu && (
            <Boundary fail={fail}>
              <Suspense fallback={null}>
                <Studio state={a} ready={() => show(true)} failed={fail} />
              </Suspense>
            </Boundary>
          )}
        </div>
        <section inert={step !== 0} className="hero">
          <div className="copy">
            <small>
              <i />
              Windows 11
            </small>
            <h1>
              Fluent<span>X</span>
            </h1>
            <p>
              Native Windows 11 UI components
              <br /> for WPF and WinUI 3.
            </p>
            <div className="actions">
              <a href={docs + "installation/"}>
                <BookOpen />
                Get started
              </a>
              <a href={repo}>
                <Github />
                GitHub
              </a>
            </div>
          </div>
        </section>
        <section inert={step !== 1}>
          <div className="copy">
            <small>Components</small>
            <h2>
              Inside the <br />
              window.
            </h2>
            <p>
              FluentX brings tabs, command search and quick actions into a 56
              DIP title bar.
            </p>
            <dl>
              <dt>In the repository</dt>
              <dd>CommandBar · CommandSearch · QuickActionButton</dd>
              <dt>Planned</dt>
              <dd>Menu bar · Toolbar · Status bar</dd>
            </dl>
          </div>
          <div className="label l1">CommandSearch</div>
          <div className="label l2">Navigation · app-owned</div>
        </section>
        <section inert={step !== 2}>
          <div className="copy">
            <small>CommandSearch</small>
            <h2>
              One shortcut. <br />
              Full focus.
            </h2>
            <p>
              Bind Ctrl+K to <code>Bar.FocusSearch()</code>. When space runs
              short, the search field collapses into a button.
            </p>
            <button className="primary" onClick={() => go(4)}>
              Try in playground
            </button>
          </div>
        </section>
        <section inert={step !== 3}>
          <div className="copy">
            <small>Implementation</small>
            <h2>
              From XAML <br />
              to window.
            </h2>
            <div className="switch">
              {["WPF", "WinUI 3"].map((v, i) => (
                <button
                  key={i}
                  aria-pressed={win === !!i}
                  onClick={() => setWin(!!i)}
                >
                  {v}
                </button>
              ))}
            </div>
            <pre>{`<fx:CommandBar x:Name="Bar"
  QuickActionPlacement="RightOfSearch">
  <fx:CommandBar.Tabs>
    <${win ? "TabView" : "TabControl"} />
  </fx:CommandBar.Tabs>
</fx:CommandBar>`}</pre>
            <a className="quick" href={docs + (win ? "winui" : "wpf") + "/"}>
              View full example
            </a>
          </div>
        </section>
        <section inert={step !== 4}>
          <Demo {...{ win, setWin }} />
        </section>
        <footer>
          {step === 4 ? (
            <button onClick={() => go(0)}>
              <RotateCcw />
              Back to overview
            </button>
          ) : (
            <button onClick={() => go(step + 1)}>
              <Mouse />
              Scroll to explore
            </button>
          )}
          {step === 0 ? (
            <div className="switch modes">
              {[Box, Layers].map((I, i) => (
                <button
                  key={i}
                  aria-pressed={exploded === !!i}
                  onClick={() => {
                    toggle(!!i);
                    target.current = i;
                  }}
                >
                  <I />
                  {i ? "Exploded" : "Assembled"}
                </button>
              ))}
            </div>
          ) : (
            <div className="track">
              {names.map((n, i) => (
                <button
                  key={i}
                  aria-label={n}
                  aria-pressed={i === step}
                  onClick={() => go(i)}
                />
              ))}
            </div>
          )}
        </footer>
      </div>
    </main>
  );
}
createRoot(document.querySelector("#root")).render(<App />);
