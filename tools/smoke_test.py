"""Run real HTTP smoke checks against a published application (Python standard library)."""
import argparse, json, os, re, socket, subprocess, time, urllib.request, urllib.error, xml.etree.ElementTree as ET
from pathlib import Path
parser=argparse.ArgumentParser();parser.add_argument('publish_dir');args=parser.parse_args()
folder=Path(args.publish_dir).resolve()
with socket.socket() as sock:
    sock.bind(('127.0.0.1',0));port=sock.getsockname()[1]
env=os.environ.copy();env.update(ASPNETCORE_ENVIRONMENT='Production',ASPNETCORE_URLS=f'http://127.0.0.1:{port}',Hosting__HttpsRedirect='false',Portfolio__PublicUrl='https://portfolio.example.com',AllowedHosts='127.0.0.1')
log_path=folder/'smoke-server.log'
with log_path.open('w') as log:
    process=subprocess.Popen(['dotnet',str(folder/'PrajwalPortfolio.dll')],cwd=folder,env=env,stdout=log,stderr=subprocess.STDOUT)
    def request(path,method='GET',headers=None):
        req=urllib.request.Request(f'http://127.0.0.1:{port}{path}',data=b'' if method=='POST' else None,method=method,headers=headers or {})
        try:
            with urllib.request.urlopen(req,timeout=5) as response:return response.status,response.read(),response.headers
        except urllib.error.HTTPError as error:return error.code,error.read(),error.headers
    try:
        for _ in range(80):
            if process.poll() is not None:raise RuntimeError(log_path.read_text())
            try:
                if request('/health')[0]==200:break
            except OSError:pass
            time.sleep(.25)
        else:raise RuntimeError('Application did not become healthy: '+log_path.read_text())
        status,body,headers=request('/')
        assert status==200 and b'<portfolio-app>' in body
        bundles=re.findall(rb'src="(/portfolio/[^"]+\.js)"',body)
        assert bundles and all(request(path.decode())[0]==200 for path in bundles)
        assert request('/portfolio/prajwal-professional-portrait.png')[1].startswith(b'\x89PNG')
        status,profile_json,_=request('/api/portfolio')
        profile=json.loads(profile_json)
        assert status==200 and profile['name'] and profile['canEdit'] is False
        assert any('CCTV Monitoring' in project['name'] for project in profile['projects'])
        project_names = {project['name'] for project in profile['projects']}
        assert {'CareerPath Leave Management', 'Dynamic Portfolio & Resume Management Website'} <= project_names
        assert 'Advanced Cake Ordering System' not in project_names
        assert b'https://portfolio.example.com/' in body
        assert headers['X-Content-Type-Options']=='nosniff'
        assert request('/Resume/Edit')[0]==404
        assert request('/Resume/Edit','POST')[0] in (400,404)
        assert request('/Resume/TailoredPdf','POST')[0] in (400,404)
        status,pdf,headers=request('/Resume/Pdf')
        assert status==200 and pdf.startswith(b'%PDF')
        assert 'Prajwal_S_2_Years_Experience_Resume.pdf' in headers['Content-Disposition']
        assert re.search(rb'/Type /Pages /Kids \[\d+ 0 R\s*\] /Count 1\b', pdf)
        status,sitemap,_=request('/sitemap.xml')
        assert status==200
        locations=[n.text for n in ET.fromstring(sitemap).iter() if n.tag.endswith('loc')]
        assert locations==['https://portfolio.example.com/','https://portfolio.example.com/engineering.html']
        assert b'Sitemap: https://portfolio.example.com/sitemap.xml' in request('/robots.txt')[1]
        assert b'Recording workflows' in request('/engineering.html')[1]
        assert request('/',headers={'Host':'attacker.example'})[0]==400
        print('PASS: health, Angular shell and assets, portfolio API, production editor protection, PDF, canonical URL, sitemap, robots, case study, security headers, host filtering.')
    finally:
        process.terminate()
        try:process.wait(timeout=10)
        except subprocess.TimeoutExpired:process.kill();process.wait()
