from pathlib import Path
import re
root=Path(__file__).resolve().parents[1]/'Entries'; langs={x:{} for x in ('ru','uz','en')}
for l in langs:
 for line in (root/f'{l}.properties').read_text(encoding='utf-8').splitlines():
  if line.strip() and not line.lstrip().startswith('#'):
   k,v=line.split('=',1); langs[l][k]=v
keys=set().union(*(set(v) for v in langs.values())); issues=[]
for k in sorted(keys):
 if any(not langs[l].get(k,'').strip() for l in langs): issues.append(f'missing {k}')
 refs=[set(re.findall(r'\{([\w.-]+)\}',langs[l].get(k,''))) for l in langs]
 if len({tuple(sorted(x)) for x in refs})>1: issues.append(f'placeholder mismatch {k}')
 for l in langs:
  if any(x in langs[l].get(k,'').lower() for x in ('todo','translation missing','english placeholder','uzbek placeholder')): issues.append(f'placeholder marker {l}: {k}')
if issues: print('\n'.join(issues)); raise SystemExit(1)
print(f'Properties validation: PASS ({len(keys)} keys, 3 languages)')
