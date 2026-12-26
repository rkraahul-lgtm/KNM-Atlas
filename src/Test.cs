using System;using System.IO;using System.Net;using System.Net.Sockets;using System.Text;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Threading;using System.Collections.Generic;using System.Text.RegularExpressions;
public partial class Studio{
 static string shown="";static Queue<string> files=new Queue<string>();static List<string> asked=new List<string>();static StringBuilder log=new StringBuilder();static int bad=0;static string lastReq="";
 static string clip="",web="";static string Copied(){return clip;}static void ToCopy(string t){clip=t;}static void Web(string u){web=u;}
 bool Confirm(string s){asked.Add(s);return true;}
 string Pick(string f,bool save=false){return files.Count>0?files.Dequeue():"";}
 static void Ok(string n,bool v,string more=""){if(!v)bad++;log.AppendLine((v?"PASS  ":"FAIL  ")+n+(v?"":"   "+more));for(int z=0;z<40;z++)try{File.WriteAllText("result.txt",log.ToString());break;}catch(IOException){Thread.Sleep(50);}}
 static string Err(Action a){try{a();return "";}catch(Exception e){return e.Message;}}
 void Wait(){var t=DateTime.Now;while(busy&&(DateTime.Now-t).TotalSeconds<300){Application.DoEvents();Thread.Sleep(10);}Application.DoEvents();}
 void Shot(string n){Application.DoEvents();using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(0,0,Width,Height));b.Save(n);}}
 static int Server(){var l=new TcpListener(IPAddress.Loopback,0);l.Start();var t=new Thread(()=>{for(;;){var c=l.AcceptTcpClient();ThreadPool.QueueUserWorkItem(o=>{try{using(c){var st=c.GetStream();var head=new StringBuilder();int x;while((x=st.ReadByte())>=0){head.Append((char)x);if(head.ToString().EndsWith("\r\n\r\n"))break;}
  string h=head.ToString();var m=Regex.Match(h,@"Content-Length: (\d+)");if(h.Contains("100-continue")){var k=Encoding.ASCII.GetBytes("HTTP/1.1 100 Continue\r\n\r\n");st.Write(k,0,k.Length);}
  int n=m.Success?int.Parse(m.Groups[1].Value):0;var body=new byte[n];int g=0;while(g<n)g+=st.Read(body,g,n-g);string b=Encoding.UTF8.GetString(body);lastReq=h+b;
  int code=200;string r;byte[] raw=null;
  if(h.StartsWith("GET"))r="{\"data\":[{\"id\":\"text-embed-1\"},{\"id\":\"local-one\"},{\"id\":\"local-two\"}]}";
  else if(h.Contains("/video")){r="";raw=File.ReadAllBytes("in.mp4");}
  else if(b.Contains("BADKEY")){code=401;r="{\"error\":{\"message\":\"Wrong \\\"key\\\" given\"}}";}
  else if(b.Contains("EMPTY"))r="{\"choices\":[{\"message\":{\"content\":null}}]}";
  else if(b.Contains("text-to-video AI called Wan"))r="{\"choices\":[{\"message\":{\"content\":\"1. A young Indian lawyer in a white shirt opens a \\\"laptop\\\" on a wooden desk, warm morning light, slow camera push in.\\n\\nShot 2: The same young Indian lawyer smiles at the glowing laptop, warm morning light, slow pan to the right\\n**3.** The same young Indian lawyer closes a file and walks to the window, slow camera pull back\\n- The same young Indian lawyer shakes hands with a client, slow zoom out\\nSTYLE: realistic, soft light, calm colours\"}}]}";
  else if(b.Contains("Design a specialist"))r="{\"choices\":[{\"message\":{\"content\":\"**Name: Tara**\\nWrites short notes.\\nLine two\"}}]}";
  else r="{\"choices\":[{\"message\":{\"content\":\"<think>x</think>Line 1\\nLine 2 नमस्ते\"}}]}";
  var pay=raw??Encoding.UTF8.GetBytes(r);var hd=Encoding.ASCII.GetBytes("HTTP/1.1 "+code+" X\r\nContent-Length: "+pay.Length+"\r\nConnection: close\r\n\r\n");st.Write(hd,0,hd.Length);st.Write(pay,0,pay.Length);}}catch{}});}});t.IsBackground=true;t.Start();return ((IPEndPoint)l.LocalEndpoint).Port;}
 string Say(string g){shown="";goal.Text=g;result.Text="";Think("answer");Wait();return shown==""?result.Text:"ERR "+shown;}
 static void SelfTest(string[] args){
 if(Directory.Exists("testdata"))Directory.Delete("testdata",true);
 var a=new Studio();a.Shown+=(s0,e0)=>a.BeginInvoke(new Action(()=>Steps(a,args)));Application.Run(a);}
 static void Steps(Studio a,string[] args){
 try{
 Ok("starts with Live AI",a.live);Ok("window and nine agents",a.team.Items.Count==9&&a.Icon!=null);a.Shot("t-desk.png");
 Ok("empty request refused",Err(()=>{a.goal.Text="";a.Think("answer");}).Contains("Write your request"));
 int port=Server();string url="http://127.0.0.1:"+port+"/v1/chat/completions";
 a.custom=url;a.FindLocal();Ok("finds local models, skips embedding model",a.model.Text=="local-one"&&a.model.Items.Contains("local-two"),a.state.Text);
 string v=a.Say("hello");Ok("chat answer, lines and Hindi",v=="Line 1\r\nLine 2 नमस्ते",v);Ok("request carries model and role",lastReq.Contains("local-one")&&lastReq.Contains("Practical project lead"));Ok("no key sent when none given",!lastReq.Contains("Authorization"));
 a.customKey="k1";a.Say("hello");Ok("key sent as Bearer",lastReq.Contains("Bearer k1"));
 v=a.Say("BADKEY");Ok("wrong key explained",v.Contains("refused the key")&&v.Contains("Wrong \"key\" given"),v);
 v=a.Say("EMPTY");Ok("empty answer explained",v.Contains("empty answer"),v);
 a.custom="http://127.0.0.1:9/v1/chat/completions";v=a.Say("x");Ok("server off explained",v.Contains("No connection"),v);a.FindLocal();Ok("server off, address kept",a.state.Text.Contains("nothing answers"));
 a.model.SelectedIndex=a.model.Items.IndexOf("glm-5.3-flash");Ok("Z.ai address and key kept apart",a.server==Z&&a.secret=="");a.model.SelectedIndex=1;Ok("other key returns",a.secret=="k1"&&a.server==a.custom);a.custom=url;
 a.goal.Text="x";foreach(string mode in new[]{"plan","run","review","web"}){a.result.Text="draft";a.Think(mode);a.Wait();Ok("button "+mode,a.result.Text.StartsWith("Line 1"));}
 a.goal.Text="";a.goal.MaxLength=0;a.source.Text=new string('x',31000);a.goal.Text="q";Ok("too long refused",Err(()=>a.Think("answer")).Contains("30,000"));a.source.Text="";
 // design with AI, again and save
 int step=0;var tm=new System.Windows.Forms.Timer{Interval=300};string got="";tm.Tick+=(s,e)=>{var f=Application.OpenForms.Cast<Form>().LastOrDefault(q=>q.Text.Contains("Agent Maker"));if(f==null)return;var bx=f.Controls.OfType<TextBox>().ToArray();if(step==0){bx[1].Text="note writer";step=1;f.DialogResult=DialogResult.Yes;}else if(step==1){got=bx[0].Text+"/"+bx[1].Text;step=2;f.DialogResult=DialogResult.Yes;}else{step=3;f.DialogResult=DialogResult.OK;}};
 tm.Start();a.Maker(null);var t0=DateTime.Now;while(step<3&&(DateTime.Now-t0).TotalSeconds<30){Application.DoEvents();Thread.Sleep(20);}tm.Stop();Application.DoEvents();
 Ok("AI agent, two rounds, clean name",got=="Tara/Writes short notes.\r\nLine two",got);Ok("agent saved and chosen",a.Current().name=="Tara"&&Directory.GetFiles(a.home).Length==1);Ok("app is free again after nested work",!a.busy&&a.desk.Enabled&&a.team.Enabled);
 // files
 a.goal.Text="g";a.source.Text="s";a.result.Text="r1\r\nr2";files.Enqueue(Path.GetFullPath("w.atlas"));a.SaveWork();a.result.Text="other";files.Enqueue(Path.GetFullPath("w.atlas"));a.LoadWork();Ok("save and open work",a.result.Text=="r1\r\nr2"&&a.goal.Text=="g"&&a.saved==a.Desk());
 File.WriteAllText("bad.atlas","{oops");files.Enqueue("bad.atlas");Ok("damaged work file explained",Err(a.LoadWork).Contains("damaged"));
 a.result.Text="Here:\r\n<html><body>x</body></html> end";files.Enqueue("s.html");a.SaveSite();Ok("save website",File.ReadAllText("s.html")=="<!doctype html>\n<html><body>x</body></html>");a.result.Text="no";Ok("half website refused",Err(a.SaveSite).Contains("complete HTML"));
 Studio.clip="";a.model.SelectedIndex=a.model.Items.IndexOf(K);a.goal.Text="My question";a.source.Text="";a.result.Text="old";int na=asked.Count;lastReq="";a.Think("review");Ok("Kaggle: question copied, nothing sent",clip.Contains("My question")&&clip.Contains("Critique")&&lastReq==""&&!a.busy);
 Ok("Kaggle: question itself refused as answer",Err(a.FromKaggle).Contains("still your question"));clip="Answer\nतीन";a.FromKaggle();Ok("Kaggle: answer comes to the draft",a.result.Text=="Answer\r\nतीन");clip="";Ok("Kaggle: empty copy explained",Err(a.FromKaggle).Contains("Nothing is copied"));
 a.Setup();Ok("Kaggle: Server button opens the website",web.Contains("kaggle.com"));
 a.Switch(false);a.Chat();Ok("Kaggle: video brief copied",clip.Contains("storyboard"));clip="A | B";a.FromKaggle();Ok("Kaggle: scenes come back",a.reply.Text=="A | B");a.reply.Text="Too much paperwork? | One\r\nMeet | Two\r\nAsk | Three";a.Switch(true);a.model.SelectedIndex=1;
 // video studio
 a.Switch(false);a.Append();Ok("append three scenes",a.grid.RowCount==3);a.reply.Text="| Cap | Look |\r\n|---|---|\r\nplain line";a.Append();Ok("table lines read, others skipped",a.grid.RowCount==4&&a.Values(3)[0]=="Cap");
 a.SelectRow(3);a.MoveRow(-1);Ok("move scene",a.Values(2)[0]=="Cap");a.grid.Rows.RemoveAt(a.Row());Ok("remove scene",a.grid.RowCount==3);a.Shot("t-video.png");
 files.Enqueue("p.knm");a.Project(true);a.grid.Rows.Clear();files.Enqueue("p.knm");a.Project(false);Ok("save and open project",a.grid.RowCount==3);files.Enqueue("bad.atlas");Ok("damaged project explained",Err(()=>a.Project(false)).Contains("damaged"));
 using(var b=new Bitmap(641,361))using(var g=Graphics.FromImage(b)){g.Clear(Color.SteelBlue);b.Save("photo 50%02d off.jpg",System.Drawing.Imaging.ImageFormat.Jpeg);}
 string full=Path.GetFullPath(".");
 v=Err(()=>a.Render(new[]{new[]{"Hello & 'offers'","","1",""}},0,full+"\\in.mp4",""));Ok("title card movie",v=="",v);
 v=Err(()=>a.Render(new[]{new[]{"कागज़ी काम कम करें","","2",""},new[]{"Photo","","2",full+"\\photo 50%02d off.jpg"},new[]{"","","3",full+"\\in.mp4"}},0,full+"\\out wide.mp4",full+"\\voice.wav"));Ok("Hindi card, photo with % in name, looped clip, voice",v=="",v);
 v=Err(()=>a.Render(new[]{new[]{"Reel","","1",full+"\\photo 50%02d off.jpg"}},3,full+"\\out tall.mp4",""));Ok("tall 720 x 1280 movie",v=="",v);
 Ok("wrong seconds explained",Err(()=>a.Render(new[]{new[]{"a","","2.5",""}},0,full+"\\z.mp4","")).Contains("whole seconds"));
 a.model.SelectedIndex=a.model.Items.IndexOf(K);a.videoUrl="";clip="";a.SelectRow(0);a.Clip();Ok("Wan: scenes copied",clip.StartsWith("#")&&clip.Contains("\n#1 | "),clip);
 int rows=a.grid.RowCount;var keep=a.Values(0)[3];using(var z=System.IO.Compression.ZipFile.Open("wan-clips.zip",System.IO.Compression.ZipArchiveMode.Create))foreach(var nm in new[]{"scene-01.mp4","scene-999.mp4","../evil.mp4"})using(var w=new StreamWriter(z.CreateEntry(nm).Open()))w.Write("x");
 a.WanZip(full+"\\wan-clips.zip");Ok("Wan: ZIP fills the scene",a.Values(0)[3].EndsWith("scene-01.mp4")&&File.Exists(a.Values(0)[3])&&Directory.GetFiles(full,"*evil*",SearchOption.AllDirectories).Length==0);a.grid[3,0].Value=keep;
 File.WriteAllText("bad.zip","no");Ok("Wan: bad ZIP explained",Err(()=>a.WanZip(full+"\\bad.zip")).Contains("damaged"));a.model.SelectedIndex=1;
 a.videoUrl="http://127.0.0.1:"+port+"/video";a.videoModel="vm";a.SelectRow(0);files.Enqueue(full+"\\clip.mp4");a.Clip();a.Wait();Ok("own video server clip",File.Exists("clip.mp4")&&a.Values(0)[3].EndsWith("clip.mp4"),shown);
 a.videoUrl="";
 if(args.Contains("--online")){a.size.SelectedIndex=0;files.Enqueue(full+"\\real.mp4");shown="";a.Clip();a.Wait();Ok("REAL free video service",File.Exists("real.mp4"),shown);a.Switch(true);a.model.SelectedIndex=0;v=a.Say("Say hello in five words.");Ok("REAL free Qwen service (outside)",!v.StartsWith("ERR"),v);}
 a.model.SelectedIndex=a.model.Items.IndexOf(L1);string realG=a.G;
 if(args.Contains("--live")){a.lkey="not-a-real-key";v="";try{a.Ask(L1,"hi");}catch(WebException e){var h=e.Response as HttpWebResponse;v=h==null?e.Message:((int)h.StatusCode)+" "+new StreamReader(h.GetResponseStream()).ReadToEnd();}Ok("Groq website answers Atlas (wrong key refused)",v.StartsWith("401"),v);}
 a.G=url;a.SetLive(" live-key ",true);a.Switch(true);a.goal.Text="Live question";a.source.Text="";a.result.Text="";lastReq="";a.Think("draft");a.Wait();Ok("Live AI: answer comes by itself",a.result.Text!=""&&lastReq.Contains("openai/gpt-oss-120b")&&lastReq.Contains("Live question"),lastReq+a.result.Text+shown);
 a.prompt.Text="A 20 second video on how a small office saves time";using(var f=a.WanForm()){f.StartPosition=FormStartPosition.Manual;f.Show();Func<string,Control> g=nm=>f.Controls.Find(nm,true)[0];Action<string> press=nm=>{f.Controls.OfType<Button>().First(b=>b.Text==nm).PerformClick();};
 shown="";press("Write shots with AI");a.Wait();Thread.Sleep(500);Application.DoEvents();string code=g("code").Text;Ok("Wan script: AI writes 4 shots for 20 seconds",g("shots").Text.Split('\n').Length==5&&code.Contains("20 seconds, 4 shots")&&!Regex.IsMatch(code,"__[A-Z]+__")&&g("shots").Text.StartsWith("A young"),g("shots").Text+shown);
 clip="";press("Copy script");Ok("Wan script: copy",clip==code&&code.Length>5000);files.Enqueue("wan.ipynb");press("Save script");files.Enqueue("wan.py");press("Save script");Ok("Wan script: save",File.Exists("wan.py")&&File.ReadAllText("wan.ipynb").Contains("nbformat"));
 Application.DoEvents();using(var bm=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bm,new Rectangle(0,0,f.Width,f.Height));bm.Save("t-wan.png");}
 ((ComboBox)g("len")).SelectedIndex=6;Application.DoEvents();press("Write shots with AI");a.Wait();Application.DoEvents();Ok("Wan script: too few shots explained",f.Controls.OfType<Label>().Any(l=>l.Text.Contains("only 4 of 10")));}
 string sty;Ok("Wan script: numbers in text are kept",Studio.ParseShots("3D model of a house turns slowly\n12) A red car drives by the sea",out sty).SequenceEqual(new[]{"3D model of a house turns slowly","A red car drives by the sea"}));
 Ok("Wan script: no shots explained",Err(()=>a.WanScript("x",new string[0],"",false,25,false,7)).Contains("no shots"));
 a.SaveSet();var c3=new Studio();Ok("Live AI: key remembered, but locked",c3.live&&c3.lkey=="live-key"&&!Encoding.UTF8.GetString(File.ReadAllBytes(a.keyFile)).Contains("live-key")&&!File.ReadAllText(a.conf).Contains("live-key"));c3.Dispose();
 a.SetLive("",true);Ok("Live AI: key can be removed",!File.Exists(a.keyFile));a.G=realG;
 File.WriteAllText(a.conf,"[\"Kaggle + Ollama\",\"\"]");var c4=new Studio();Ok("old setting moves to Live AI",c4.live);c4.Dispose();
 a.model.Text="my-model";a.SaveSet();var c2=new Studio();Ok("model and address remembered, key not",c2.model.Text=="my-model"&&c2.custom==url&&!File.ReadAllText(a.conf).Contains("k1"));c2.Dispose();
 a.Switch(true);a.Size=new Size(1500,900);a.goal.Text="Draft a launch plan";a.result.Text="Example";a.Shot("t-big.png");a.Switch(false);a.Shot("t-bigv.png");
 if(args.Contains("--pics")){
 Action<string> modal=nm=>{var tk9=new System.Windows.Forms.Timer{Interval=600};tk9.Tick+=(s,e)=>{tk9.Stop();var f=Application.OpenForms.Cast<Form>().Last();foreach(var tb in f.Controls.OfType<TextBox>())tb.SelectionLength=0;Application.DoEvents();using(var bm=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bm,new Rectangle(0,0,f.Width,f.Height));bm.Save(nm);}f.Close();};tk9.Start();};
 a.Size=new Size(976,709);a.model.Text=L1;a.team.SelectedIndex=4;a.lkey="x";a.Switch(true);a.goal.Text="Write a 15 second script to show how a small law office can keep its files in order with an AI assistant.";a.source.Text="Audience: advocates in India. Simple English. No false claims.";
 a.result.Text=NL("Scene 1 (0 to 5 seconds): A lawyer looks at a desk full of files.\nVoice: \"Every morning, the same search for one file.\"\n\nScene 2 (5 to 10 seconds): She opens a laptop and types one question.\nVoice: \"Now I just ask.\"\n\nScene 3 (10 to 15 seconds): The right file is on the screen. She smiles.\nVoice: \"Found in a few seconds.\"");
 a.state.Text="Answer returned by Live AI. Check facts and claims before use.";a.team.Focus();a.model.SelectionLength=0;Thread.Sleep(200);a.Shot("d-desk.png");
 a.lkey="";modal("d-key.png");a.SetupLive();a.lkey="x";
 a.Switch(false);a.prompt.Text="Create four scenes on how a small law office keeps its files in order with an AI assistant.";
 string[] sc={"Too many files? | A young Indian woman lawyer in a white shirt looks at tall piles of files on a wooden desk, warm morning light, slow camera push in, realistic","Just ask | The young Indian woman lawyer in a white shirt opens a laptop on the wooden desk and types, warm morning light, slow pan to the right, realistic","Found in seconds | The young Indian woman lawyer in a white shirt smiles and picks one file from a tidy shelf, warm morning light, slow zoom in, realistic","A calm office | The young Indian woman lawyer in a white shirt greets a client at a tidy wooden desk, warm morning light, slow camera pull back, realistic"};
 a.reply.Text=string.Join("\r\n",sc);a.grid.Rows.Clear();a.Append();a.grid.ClearSelection();a.prompt.SelectionLength=0;a.model.SelectionLength=0;a.grid.Focus();a.Shot("d-video.png");
 using(var f=a.WanForm()){f.StartPosition=FormStartPosition.Manual;f.Show();((TextBox)f.Controls.Find("topic",true)[0]).Text="How a small law office in India keeps its files in order with an AI assistant";f.Controls.Find("shots",true)[0].Text=string.Join("\r\n",sc.Select(x=>x.Split('|')[1].Trim().Replace(", realistic","")))+"\r\nSTYLE: realistic, soft morning light, calm colours, shallow focus";f.Controls.OfType<Button>().First(b=>b.Text=="Make script").PerformClick();f.Controls.OfType<Button>().First(b=>b.Text=="Copy script").Focus();
 Application.DoEvents();using(var bm=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bm,new Rectangle(0,0,f.Width,f.Height));bm.Save("d-wan.png");}}}
 }catch(Exception e){Ok("test stopped",false,e.ToString());}
 log.AppendLine(bad==0?"ALL PASSED":bad+" FAILED");File.WriteAllText("result.txt",log.ToString());a.saved=a.Desk();Environment.Exit(bad);}
}
