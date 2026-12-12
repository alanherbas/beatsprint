"""Local-only delivery packaging. Run with Blender's Python; never writes audio to Assets."""
import json, pathlib, subprocess, shutil, time, hashlib
import numpy as np

ROOT = pathlib.Path(__file__).resolve().parents[2]
BIN = ROOT / 'Backups/Phase081Tools/FFmpeg/ffmpeg-master-latest-win64-lgpl/bin'
OUT = ROOT / 'Builds/Beatsprint_Final'
EVIDENCE = ROOT / 'TestResults/FinalPolish'

def run(exe, args):
    return subprocess.run([str(BIN / exe), *map(str, args)], check=True, capture_output=True)

def phase(path, bpm):
    # Fixed author BPM, onset envelope over the entire file, independent section agreement.
    raw = run('ffmpeg.exe', ['-v','error','-i',path,'-vn','-ac','1','-ar','11025','-f','f32le','pipe:1']).stdout
    pcm = np.frombuffer(raw, dtype='<f4')
    hop = 110
    n = len(pcm)//hop
    frames = pcm[:n*hop].reshape(n, hop)
    high = np.diff(frames, axis=1)
    energy = np.sqrt(np.mean(high*high, axis=1))
    onset = np.maximum(0, np.diff(energy, prepend=energy[0]))
    cap = np.quantile(onset, .98)
    onset = np.minimum(onset, cap)
    t = (np.arange(n)*hop+hop/2)/11025
    cycle = 2*np.pi*bpm/60*t
    vectors=[]
    for ids in np.array_split(np.arange(n), 6):
        w=onset[ids]; total=w.sum()
        if total>1e-9:
            vectors.append(np.sum(w*np.exp(1j*cycle[ids]))/total)
    strength=float(abs(np.mean(vectors))) if vectors else 0
    angle=float(np.angle(np.mean(vectors))) if vectors else 0
    agreement=float(abs(np.mean([v/abs(v) for v in vectors if abs(v)>.015]))) if any(abs(v)>.015 for v in vectors) else 0
    period=60/bpm
    proposed=(angle/(2*np.pi)*period)%period
    reliable=strength>=.12 and agreement>=.85
    return dict(offset=round(proposed,4) if reliable else 0, proposedMs=round(proposed*1000,1), strength=round(strength,4), sectionAgreement=round(agreement,4), applied=reliable, note='Fixed-BPM onset phase; human listening pending' if reliable else 'Uncertain phase: keep zero, human listening required')

def main():
    entries=json.loads((ROOT/'Backups/FinalPolish_Before/LegacyInput.json').read_text(encoding='utf-8-sig'))
    manifest_path=OUT/'DemoContent/manifest.json'
    manifest=json.loads(manifest_path.read_text(encoding='utf-8-sig'))
    report=[]; levels=[]
    native_path=EVIDENCE/'LegacyNativeDurations.json'
    native={e['number']:e for e in json.loads(native_path.read_text())['entries']} if native_path.exists() else {}
    for item in entries:
        start=time.perf_counter(); source=pathlib.Path(item['path']); number=item['number']
        meta=json.loads(run('ffprobe.exe',['-v','error','-show_format','-show_streams','-of','json',source]).stdout)
        tags={k.lower():v for k,v in meta['format'].get('tags',{}).items()}
        title=item.get('title') or tags.get('title') or source.stem
        artist=item.get('artist') or tags.get('artist') or 'Artista desconocido'
        target=OUT/f'DemoContent/Legacy/{number:02d}{source.suffix.lower()}'
        target.parent.mkdir(parents=True,exist_ok=True)
        if not target.exists() or target.stat().st_size!=source.stat().st_size: shutil.copy2(source,target)
        cover=''
        if number not in (10,12) and any(s.get('disposition',{}).get('attached_pic') for s in meta['streams']):
            picture=OUT/f'DemoContent/Legacy/{number:02d}.jpg'
            run('ffmpeg.exe',['-v','error','-y','-i',source,'-map','0:v:0','-frames:v','1','-vf','scale=1024:1024:force_original_aspect_ratio=decrease',picture])
            cover=picture.relative_to(OUT).as_posix()
        result=phase(source,item['bpm'])
        duration=float(meta['format']['duration'])
        calibrated=native.get(number)
        if calibrated:
            with source.open('rb') as f: fingerprint=hashlib.file_digest(f,'sha256').hexdigest().upper()
            if fingerprint==calibrated['hash']: duration=calibrated['duration']
        entry=dict(number=number,path=target.relative_to(OUT).as_posix(),title=title,artist=artist,bpm=item['bpm'],duration=duration,offset=result['offset'],coverPath=cover)
        levels.append(entry)
        report.append({**entry,**result,'processingSeconds':round(time.perf_counter()-start,3)})
        print(f'Legacy {number:02d}: {title} / {artist}; cover={bool(cover)}; offset={result["offset"]*1000:.1f}ms',flush=True)
    manifest['legacyLevels']=levels
    manifest['legacyPath']=levels[0]['path']; manifest['legacyBpm']=levels[0]['bpm']
    temp=manifest_path.with_suffix('.tmp'); temp.write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8'); temp.replace(manifest_path)
    EVIDENCE.mkdir(parents=True,exist_ok=True)
    (EVIDENCE/'LegacyAudioAudit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')

if __name__=='__main__': main()
