"""Stage only the author's explicitly selected local audio. No downloads/transcoding.
Run with Blender --background --python; private source paths remain in ignored Backups.
The generated Content directory is for the private project/personal build only.
"""
import json, pathlib, hashlib, shutil, subprocess, sys, importlib.util

ROOT=pathlib.Path(__file__).resolve().parents[2]
BIN=ROOT/'Backups/Phase081Tools/FFmpeg/ffmpeg-master-latest-win64-lgpl/bin'
OUT=ROOT/'Content'
QA=ROOT/'TestResults/Closure20261212/Content'

def run(exe,*args):
    return subprocess.run([str(BIN/exe),*map(str,args)],check=True,capture_output=True).stdout

def stage(path):
    source=pathlib.Path(path)
    with source.open('rb') as f: digest=hashlib.file_digest(f,'sha256').hexdigest().upper()
    target=OUT/'Audio'/(digest[:20]+source.suffix.lower())
    target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists(): shutil.copy2(source,target)
    meta=json.loads(run('ffprobe.exe','-v','error','-show_format','-show_streams','-of','json',source))
    tags={k.lower():v for k,v in meta['format'].get('tags',{}).items()}
    audio=next(s for s in meta['streams'] if s['codec_type']=='audio')
    cover=''
    if any(s.get('disposition',{}).get('attached_pic') for s in meta['streams']):
        picture=OUT/'Artwork'/(digest[:20]+'.jpg');picture.parent.mkdir(parents=True,exist_ok=True)
        if not picture.exists():run('ffmpeg.exe','-v','error','-i',source,'-map','0:v:0','-frames:v','1','-vf','scale=1024:1024:force_original_aspect_ratio=decrease',picture)
        cover=picture.relative_to(ROOT).as_posix()
    return dict(path=target.relative_to(ROOT).as_posix(),contentHash=digest,title=tags.get('title',source.stem),artist=tags.get('artist','Artista desconocido'),duration=float(meta['format']['duration']),sampleRate=int(audio['sample_rate']),channels=audio['channels'],coverPath=cover,sourceLength=source.stat().st_size,sourceTicks=source.stat().st_mtime_ns//100+621355968000000000)

def main():
    config=json.loads((ROOT/'Backups/Closure_20261212_Before/AuthorAudioInput.json').read_text(encoding='utf-8-sig'))
    current=OUT/'manifest.json'
    old=json.loads((current if current.exists() else ROOT/'Builds/Beatsprint_Final/DemoContent/manifest.json').read_text(encoding='utf-8-sig'))
    native={}
    for report_path in (ROOT/'TestResults/FinalPolish/LegacyNativeDurations.json',ROOT/'TestResults/Closure20261212/LegacyNativeDurations.json'):
        if report_path.exists():native.update({e['number']:e for e in json.loads(report_path.read_text(encoding='utf-8-sig'))['entries']})
    legacy_input=json.loads((ROOT/'Backups/FinalPolish_Before/LegacyInput.json').read_text(encoding='utf-8-sig'))
    spec=importlib.util.spec_from_file_location('legacy_phase',ROOT/'Tools/Art/package_final_legacy.py');phase=importlib.util.module_from_spec(spec);spec.loader.exec_module(phase)
    songs=[];legacy=[];report=[]
    for i,item in enumerate(config['songs']):
        song=stage(item['path']);song['id']='demo095-3' if i==0 else 'shipped-'+song['contentHash'][:20].lower()
        known=next((s for s in old['songs'] if s.get('contentHash')==song['contentHash']),None)
        if known:
            for key in ('duration','sampleRate','channels'):song[key]=known[key]
        song.update(bpm=item['bpm'],offset=0,seed=121200+i,manualBpm=True,bpmSource='Manual',analysisState='Ready',recipeHash='',importedAt=0)
        for key in ('title','artist'):
            if key in item:song[key]=item[key]
        songs.append(song);print('Library',i+1,song['title'],'cover',bool(song['coverPath']),flush=True)
    for item in legacy_input:
        audio=stage(item['path']);number=item['number'];previous=old['legacyLevels'][number-1]
        entry={k:audio[k] for k in ('path','title','artist','duration','coverPath')};entry.update(number=number,bpm=item['bpm'],offset=previous['offset'])
        for key in ('title','artist'):
            if key in item:entry[key]=item[key]
        # Preserve the author's accepted Ninajirachi alignment. Other tracks have
        # a quantitative proposal, not a claimed human calibration.
        measured=phase.phase(item['path'],item['bpm'])
        accepted=number not in (6,7,11,14) and measured['sectionAgreement']>=.9 and measured['strength']>=.06
        if accepted:entry['offset']=round(measured['proposedMs']*.001,4)
        if number in (10,12):entry['coverPath']=''
        # Codec/container header durations can differ by more than a second.
        # Preserve Windows measurements by exact content identity, never tolerance.
        calibrated=native.get(number)
        if calibrated and calibrated['hash'].upper()==audio['contentHash']:entry['duration']=calibrated['duration']
        elif previous['path']==audio['path']:entry['duration']=previous['duration']
        legacy.append(entry);report.append(dict(number=number,previousOffsetMs=previous['offset']*1000,offsetMs=entry['offset']*1000,proposalApplied=accepted,manualVerified=False,legacyEstimator=measured,rule='Preserve accepted Ninajirachi; elsewhere agreement >= .90 and phase strength >= .06. Proposal requires listening.'))
        print('Legacy',number,entry['title'],'offset ms',entry['offset']*1000,flush=True)
    shell={}
    for use,item in config['shell'].items():
        entry=stage(item['path']);shell[use]=dict(path=entry['path'],bpm=item.get('bpm',0),offset=0)
    artwork=[dict(songId=s['id'],contentHash=s['contentHash'],path=s['coverPath']) for s in songs if s['coverPath']]
    manifest=dict(version=2,packageId='class-095',songs=songs,songArtwork=artwork,legacyPath=legacy[0]['path'],legacyBpm=legacy[0]['bpm'],legacyLevels=legacy,shellAudio=shell)
    (OUT/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
    QA.mkdir(parents=True,exist_ok=True);(QA/'LegacyPhaseProposals.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    files=list((OUT/'Audio').glob('*'));print('STAGED',len(songs),'songs',len(legacy),'Legacy',len(files),'unique audio files',sum(p.stat().st_size for p in files),'bytes',flush=True)

if __name__=='__main__':main()
