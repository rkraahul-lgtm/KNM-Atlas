# ==============================================================
#  WAN VIDEO SCRIPT, made by KNM Atlas
#  Topic : __TITLE__
#  Length: __TOTAL__ seconds, __COUNT__ shots of 5 seconds
#
#  Kaggle: Session options > Accelerator: GPU T4 x2, Internet: On.
#  Paste this whole script in ONE empty code cell and run it.
#  Result: wan-video.mp4 (full video) and wan-clips.zip (each shot).
# ==============================================================
SHOTS = __SHOTS__
STYLE   = __STYLE__
SHAPE   = "__SHAPE__"      # "WIDE" = YouTube, "REEL" = phone
QUALITY = __QUALITY__            # 12 = quick look, 25 = normal, 50 = best (slow)
MODEL   = "__MODEL__"     # "small" = Wan 2.1 1.3B, "big" = Wan 2.2 5B (much slower)
SEED    = __SEED__             # change the number to get a different video

import gc, json, os, shutil, subprocess as sp, sys, time, zipfile
from pathlib import Path
TMP = Path("/kaggle/temp"); OUT = Path("/kaggle/working")
TMP.mkdir(parents=True, exist_ok=True)
os.environ["HF_HOME"] = str(TMP / "hf")

# ---------- 1. Load Wan (skipped if it is already loaded) ----------
if globals().get("LOADED") != MODEL:
    if shutil.which("nvidia-smi") is None or sp.run(["nvidia-smi"], capture_output=True).returncode:
        raise SystemExit("No GPU. On the right: Session options > Accelerator > GPU T4 x2. Then run again.")
    print("Installing ...")
    if sp.run([sys.executable, "-m", "pip", "install", "-q", "-U", "diffusers", "ftfy", "imageio", "imageio-ffmpeg"]).returncode:
        raise SystemExit("Installation failed. On the right: Session options > Internet > On. Then run again.")
    if globals().get("LOADED"): raise SystemExit("Another model is loaded. Restart the session, then run again.")
    need = 45 if MODEL == "big" else 22
    if shutil.disk_usage(TMP).free / 1e9 < need: raise SystemExit(f"Not enough disk space. {need} GB is needed. Restart the session.")
    import torch
    from diffusers import AutoencoderKLWan, UniPCMultistepScheduler, WanPipeline, WanTransformer3DModel
    from transformers import AutoTokenizer, UMT5EncoderModel
    if torch.cuda.device_count() < 2: raise SystemExit("Two GPUs are needed. Session options > Accelerator > GPU T4 x2.")
    GPU, GPU2 = "cuda:0", "cuda:1"
    BIG = "Wan-AI/Wan2.2-TI2V-5B-Diffusers"
    REPO = BIG if MODEL == "big" else "Wan-AI/Wan2.1-T2V-1.3B-Diffusers"
    print("Loading the text reader (about 11 GB) ...")
    tokenizer = AutoTokenizer.from_pretrained(BIG, subfolder="tokenizer")
    reader = UMT5EncoderModel.from_pretrained(BIG, subfolder="text_encoder", torch_dtype=torch.bfloat16, low_cpu_mem_usage=True).to(GPU2)
    print("Loading the video maker ...")
    maker = WanTransformer3DModel.from_pretrained(REPO, subfolder="transformer", torch_dtype=torch.float16, low_cpu_mem_usage=True).to(GPU)
    vae = AutoencoderKLWan.from_pretrained(REPO, subfolder="vae", torch_dtype=torch.float32).to(GPU)
    vae.enable_tiling()
    sched = UniPCMultistepScheduler.from_pretrained(REPO, subfolder="scheduler")
    if MODEL != "big": sched = UniPCMultistepScheduler.from_config(sched.config, flow_shift=8.0)
    extra = {"expand_timesteps": True} if MODEL == "big" else {}
    read = WanPipeline(tokenizer=tokenizer, text_encoder=reader, vae=None, scheduler=sched, transformer=None)
    pipe = WanPipeline(tokenizer=None, text_encoder=None, vae=vae, scheduler=sched, transformer=maker, **extra)
    pipe.set_progress_bar_config(disable=True)
    LOADED = MODEL
    print("Wan is ready.")

# ---------- 2. Make each shot (5 seconds) ----------
import numpy as np
import imageio_ffmpeg
from diffusers.utils import export_to_video
W, H = (480, 832) if SHAPE == "REEL" else (832, 480)
FPS = 24 if MODEL == "big" else 16
BAD = "blurry, low quality, distorted, deformed hands, extra fingers, watermark, subtitles, text, static picture, overexposed"
NOTE = OUT / "wan-done.json"
done = json.loads(NOTE.read_text()) if NOTE.exists() else {}
paths, missing, began, made = [], [], time.time(), 0
for n, words in enumerate(SHOTS, 1):
    name, full = f"scene-{n:02d}.mp4", (words + ". " + STYLE).strip()
    key, path = [full, W, H, QUALITY, SEED, MODEL], OUT / name
    if done.get(name) == key and path.exists():
        print(name, "is already made."); paths.append(path); continue
    print(f"Shot {n} of {len(SHOTS)}: {words[:90]}")
    t0 = time.time()
    def tell(p, i, t, d):
        if i == 0 or (i + 1) % 5 == 0:
            print(f"  step {i+1} of {QUALITY}, about {(time.time()-t0)/(i+1)*(QUALITY-i-1)/60:.0f} minutes left for this shot")
        return d
    video = None
    for attempt in range(2):
        try:
            with torch.inference_mode():
                yes, no = read.encode_prompt(full, BAD, True, max_sequence_length=512, device=GPU2)
                video = pipe(prompt_embeds=yes.to(GPU, torch.float16), negative_prompt_embeds=no.to(GPU, torch.float16),
                             height=H, width=W, num_frames=5 * FPS + 1, num_inference_steps=QUALITY,
                             guidance_scale=5.0 if MODEL == "big" else 6.0,
                             generator=torch.Generator("cpu").manual_seed(SEED + n + 100 * attempt), callback_on_step_end=tell).frames[0]
        except torch.cuda.OutOfMemoryError:
            gc.collect(); torch.cuda.empty_cache()
            raise SystemExit('The GPU memory is full. Restart the session and use MODEL = "small".')
        if np.isfinite(video).all() and float(np.std(video)) >= 0.005: break
        video = None; print("  This shot came out blank. Trying once more.")
    if video is None: missing.append(n); continue
    export_to_video(list(video)[:5 * FPS], str(path), fps=FPS)
    done[name] = key; NOTE.write_text(json.dumps(done)); paths.append(path); made += 1
    left = (time.time() - began) / made * (len(SHOTS) - n) / 60
    print(f"  {name} is ready. About {left:.0f} minutes left for the full video.")
    torch.cuda.empty_cache()

# ---------- 3. Join the shots into one video ----------
if not paths: raise SystemExit("No shot was made. Change SEED and run again.")
(TMP / "join.txt").write_text("".join(f"file '{p}'\n" for p in paths))
sp.run([imageio_ffmpeg.get_ffmpeg_exe(), "-y", "-loglevel", "error", "-f", "concat", "-safe", "0", "-i", str(TMP / "join.txt"),
        "-c", "copy", "-movflags", "+faststart", str(OUT / "wan-video.mp4")], check=True)
with zipfile.ZipFile(OUT / "wan-clips.zip", "w") as z:
    for p in paths: z.write(p, p.name)
if missing: print("These shots stayed blank and were left out:", missing, "- change SEED and run again.")
print(f"FINISHED: {len(paths) * 5} seconds of video. On the right: Output > /kaggle/working > download wan-video.mp4.")
try:
    from IPython.display import Video, display
    display(Video(str(OUT / "wan-video.mp4"), embed=True, width=420))
except Exception: pass
