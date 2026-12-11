# 新しい版を出すときに使う：python3 tools/make_release.py 3.1 "変わったこと"
#  1. src の文字ファイルの改行を Windows 用（CRLF）にそろえる
#  2. version.json（版の番号と、各ファイルの SHA256）を作る … 自動更新が見る
#  3. 配る ZIP（hashiru-inu.zip）を作る
import hashlib, json, os, sys, zipfile, datetime
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
src = os.path.join(root, 'src'); sysd = os.path.join(src, 'system')
ver, note = sys.argv[1], (sys.argv[2] if len(sys.argv) > 2 else '')
for d in (src, sysd):
    for f in os.listdir(d):
        if f.endswith(('.ps1', '.cs', '.txt')):
            p = os.path.join(d, f); b = open(p, 'rb').read()
            n = b.replace(b'\r\n', b'\n').replace(b'\n', b'\r\n')
            if n != b: open(p, 'wb').write(n)
files = {f: hashlib.sha256(open(os.path.join(sysd, f), 'rb').read()).hexdigest()
         for f in sorted(os.listdir(sysd)) if f not in ('setup.ps1', 'version.json') and os.path.isfile(os.path.join(sysd, f))}
v = json.dumps({'version': ver, 'date': datetime.date.today().isoformat(), 'note': note, 'files': files}, ensure_ascii=False, indent=1) + '\n'
for p in (os.path.join(root, 'version.json'), os.path.join(sysd, 'version.json')):
    open(p, 'w', encoding='utf-8', newline='\n').write(v)
out = os.path.join(root, 'hashiru-inu.zip')
with zipfile.ZipFile(out, 'w', zipfile.ZIP_DEFLATED) as z:
    for r, ds, fs in os.walk(src):
        ds.sort()
        for f in sorted(fs):
            full = os.path.join(r, f)
            z.write(full, os.path.join('走る犬_配布用', os.path.relpath(full, src)))
print('version', ver, 'files', len(files), 'zip', os.path.getsize(out))
