import React, { useMemo, useRef, useEffect, useState } from "react";
import { Canvas, useFrame, useLoader } from "@react-three/fiber";
import { AdaptiveDpr } from "@react-three/drei";
import * as T from "three";
import { GLTFLoader } from "three/addons/loaders/GLTFLoader.js";
import parts from "./parts.json";
import { pose, offset } from "./motion";
function Product({ state, model, ready }) {
  const group = useRef(),
    last = useRef(0);
  const maps = useLoader(
    T.TextureLoader,
    parts.map(({ id }) => "./" + id + ".svg"),
  );
  const materials = useMemo(
    () =>
      maps.map((map, i) => {
        map.colorSpace = T.SRGBColorSpace;
        map.anisotropy = 4;
        const ribbon = parts[i].id.startsWith("ribbon");
        let mat = new T.MeshBasicMaterial({
          map,
          transparent: true,
          alphaTest: 0.015,
        });
        mat.onBeforeCompile = (s) => {
          s.uniforms.beam = { value: 0 };
          mat.userData.s = s;
          s.fragmentShader =
            "uniform float beam;\n" +
            s.fragmentShader.replace(
              "#include <opaque_fragment>",
              `float beamLine = pow(max(0.,1.-abs(vMapUv.x + vMapUv.y*.29 - beam)), 8.);
 outgoingLight+=vec3(0.19,0.33,0.52)*beamLine*${ribbon ? "0.85" : "0.115"};
 #include <opaque_fragment>`,
            );
        };
        mat.customProgramCacheKey = () => String(ribbon);
        return mat;
      }),
    [maps],
  );
  useFrame(({ camera, gl, clock, performance }, delta) => {
    const a = state,
      m = pose(a),
      g = group.current;
    if (!g) return;
    if (delta > 0.043 && clock.elapsedTime > 1) performance.regress();
    camera.position.z = m.d;
    camera.fov = (2 * Math.atan(a.h / (2 * m.d)) * 180) / Math.PI;
    camera.setViewOffset(a.w, a.h, a.w / 2 - m.cx, a.h / 2 - m.cy, a.w, a.h);
    camera.updateProjectionMatrix();
    g.scale.setScalar(m.scale);
    g.rotation.set(m.rx, m.ry, -m.rz, "ZXY");
    g.children.forEach((child, i) => {
      let [x, y, z, o] = offset(parts[i], m, a.p);
      child.position.set(x, -y, z);
      child.visible = o > 0.05;
      materials[i].opacity = o;
      if (materials[i].userData.s)
        materials[i].userData.s.uniforms.beam.value =
          0.52 + a.x * 0.6 + a.p * 0.28;
    });
    if (++last.current === 3) ready();
  });
  return (
    <>
      <ambientLight intensity={1.4} />
      <directionalLight color="#8cdcff" intensity={4} position={[-3, 5, 2]} />
      <directionalLight color="#365bff" intensity={6} position={[3, -4, 1]} />
      <group ref={group}>
        {parts.map(({ id, w, h }, i) => (
          <group key={id}>
            <mesh geometry={model.getObjectByName(id).geometry}>
              <meshPhysicalMaterial
                color={
                  id === "title" || i < 2 || id.startsWith("ribbon")
                    ? "#1573ff"
                    : "#536789"
                }
                ior={1.48}
                iridescence={id.startsWith("ribbon") ? 0.36 : 0.06}
                roughness={0.23}
                metalness={0.48}
                clearcoat={0.9}
                emissive={i < 2 ? "#002cab" : "#02091c"}
              />
            </mesh>
            <mesh position-z={0.28} material={materials[i]} renderOrder={i}>
              <planeGeometry args={[w, h]} />
            </mesh>
          </group>
        ))}
      </group>
      <AdaptiveDpr />
    </>
  );
}
export default function Studio({ state, ready, failed }) {
  const [model, set] = useState(null);
  useEffect(() => {
    fetch("./studio.glbz")
      .then((r) =>
        new Response(
          r.body.pipeThrough(new DecompressionStream("gzip")),
        ).arrayBuffer(),
      )
      .then((b) => new GLTFLoader().parseAsync(b, ""))
      .then((v) => set(v.scene))
      .catch(failed);
  }, []);
  return (
    model && (
      <Canvas
        gl={{
          alpha: true,
          antialias: true,
          powerPreference: "high-performance",
        }}
        dpr={[1, 1.7]}
        camera={{ near: 1, far: 12000 }}
        onCreated={({ gl }) =>
          gl.domElement.addEventListener("webglcontextlost", failed)
        }
      >
        <Product {...{ state, model, ready }} />
      </Canvas>
    )
  );
}
