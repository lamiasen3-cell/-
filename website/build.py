"""Build only public downloads and pages, from the checked-in release."""
import hashlib, json, re, shutil, struct, zipfile, zlib
from pathlib import Path

out = Path("dist")
def check(ok, msg):
    if not ok:
        raise ValueError(msg)

def sha(data):
    return hashlib.sha256(data).hexdigest()

meta = json.loads(Path("starlab-chrome.json").read_text())
v = meta["version"]
check(meta["product"] == "starlab-chrome" and re.fullmatch(r"\d+\.\d+\.\d+", v), "release")
archive = Path(f"StarLab-Chrome-{v}.zip")
raw = archive.read_bytes()
check(sha(raw) == meta["sha256"], "release digest")
files = {}
with zipfile.ZipFile(archive) as z:
    expected = set("manifest.json background.js boss.js friend.js host.html host.js panel.js under.js 安装说明.txt".split())
    check(set(z.namelist()) == expected and len(z.namelist()) == len(expected), "ZIP file list")
    manifest = json.loads(z.read("manifest.json"))
    check(manifest["version"] == manifest["version_name"] == v, "manifest")
    for info in z.infolist():
        pos = info.header_offset
        n, extra = struct.unpack_from("<HH", raw, pos + 26)
        start = pos + 30 + n + extra
        data = raw[start:start + info.compress_size]
        check(info.compress_type in [0, 8], "unsupported compression")
        if info.compress_type == 8:
            data = zlib.decompress(data, -15)
        check(data == z.read(info), info.filename)
        files[info.filename] = [start, info.compress_size, info.compress_type, sha(data)]

out.mkdir(exist_ok=True)
for name, digest in json.loads(Path("website/scripts.json").read_text()).items():
    src = Path("website/scripts") / name
    check(src.is_file() and sha(src.read_bytes()) == digest, name)
    target = out / name
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(src, target)
for src in [Path("website/night.png"), Path("starlab-chrome.json"), *Path(".").glob("StarLab-*.zip")]:
    shutil.copyfile(src, out / src.name)
for page in ("update.html", "index.html"):
    html = (Path("website") / page).read_text()
    html = html.replace("@@VERSION@@", v).replace("@@SHA@@", meta["sha256"]).replace("@@FILES@@", json.dumps(files, ensure_ascii=False))
    check("@@" not in html and archive.name in html, page)
    (out / page).write_text(html)
for page in out.glob("*.html"):
    for link in re.findall(r'href="/([^"?#]+)', page.read_text()):
        check((out / link).is_file(), "Missing " + link)
(out / "_headers").write_text("/*\n  Cache-Control: no-cache\n  X-Content-Type-Options: nosniff\n")
print("Verified", archive.name, len(files), "extension files,", len(list(out.rglob('*.*'))), "site entries")
