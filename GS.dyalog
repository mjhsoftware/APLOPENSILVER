:Namespace QWC
    ⎕io ⎕ml←1 3

    Upper←{1(819⌶)⍵}
    Lower←{0(819⌶)⍵}
    rtb←{⍵↓⍨-+/∧\⌽⍵∊2↑⎕ucs 9}    ⍝ remove trailing blanks and tabs
    rlb←{⍵↓⍨+/∧\⍵∊2↑⎕ucs 9}      ⍝ remove leading blanks and tabs
    qPick←{r←((1⊃⍵)⍳⊆⍺)⊃¨⊂2⊃⍵ ⋄ 0=⍴⍴r:⊃r ⋄ r}
    Prefix←{m/⍳⍴m←⍵{W∘≡Upper ⍺↑⍨⍴W←Upper ⍵}¨⊆⍺}
    Out←{0≠×/⍴⍵:⍵}
    getEnv←{2 ⎕NQ'.' 'getenvironment'⍵}

    ∇ r←ReadConfig;a;sf;m
      :Trap 0
        ⍝  sf←⎕SE.input.c.SourceFile
          sf←⍎(''##.⎕ns ''),'.SourceFile'
          a←1⊃⎕NGET(sf,'.dcfg')1
          a~←⊂''
          m←~{'{},'∊⍨⍬⍴¯1↑⍵↓⍨-+/∧\⌽⍵=' '}¨a
          m[¯1+⍴m]←0
          a←⊃a,¨m\','
           a←,a
          ((a='\')/a)←'/'
          r←⎕JSON⍠'Dialect' 'JSON5'⊢a
      :Else
          r←⎕NS''
      :EndTrap
    ∇

    ∇ r←cfg GetConfig ra;name;def
      (name def)←2↑(⊆ra),⊂''
      :Trap 0
          r←cfg.⍎name
      :Else
          r←def
      :EndTrap
    ∇

    ∇ r←isWindows
      r←'Windows'≡(≢'Windows')↑⎕IO⊃'.'⎕WG'APLVersion'
    ∇

    ∇ r←RunProcess(exe args);id;⎕USING;psi
      :If 0=≢exe
          exe←getEnv'Dyalog'
          exe,←'/dyalog.exe'
      :EndIf
     
      :If isWindows
          ⎕USING←'System.Diagnostics,System.dll'
          psi←⎕NEW ProcessStartInfo ⍬
          psi.UseShellExecute←0
          psi.FileName←exe
          psi.Arguments←args
          r←Process.Start(psi)
      :Else
          r←⎕SH'{ ',exe,' ',args,' </dev/null >/dev/null 2>&1 & } ; echo $!'
      :EndIf
    ∇

    ∇ r←qTempFile ra
    ⍝ Returns temp file
    ⍝ First part of file name
    ⍝ r ←→ Temp file
    ⍝
      r←739⌶0
      r,←'/',ra,'.',(⍕10000 100 100⊥3↑⎕TS),'.',(⍕100 100 100 1000⊥3↓⎕TS),'.txt'
    ⍝ c mjh 14Aug21
    ∇

    ∇ r←la qPickSafe ra;a;m
      a←,⊆,la
      m←a∊1⊃ra
      r←(⍴m)⍴⊂''
      :If ∨/m
          (m/r)←⊆(m/a)qPick ra
      :EndIf
      :If 0=⍴⍴⊆la ⋄ r←⊃⍬⍴r
      :EndIf
    ∇

    ∇ r←List;desc;cmds
      cmds←'Nginx' 'Starts, Stops or refreshes the NGINX Docker container'
      cmds,←'GS' 'Starts or Stops the Global Server'
      cmds,←'Add' 'Starts a new QWC server with given port(s)'
      cmds,←'Down' 'Prevents new connection to servers'
      cmds,←'Up' 'returns which Git branch you are on'
      cmds,←'Remove' 'returns which Git branch you are on'
      (cmds desc)←⊂[1]((⌊0.5×⍴cmds),2)⍴cmds
      r←⎕NS¨(⍴cmds)⍴⊂''
      r.Group←⊂'GS'
      r.Name←cmds
      r.Parse←⊂''
      r.Desc←desc,(⍴desc)↓(⍴cmds)⍴⊂''
    ∇

    ∇ r←Help Cmd
      :Select Upper Cmd
      :Case 'NGINX'
          r←'Commands for the Nginx Docker container'
      :Case 'GS'
          r←'Commands for the Global Server'
      :Case 'ADD'
          r←'Adds a new qwc server and port to the Upstream pool'
      :Case 'DOWN'
          r←'Marks qwc server as down, so no new connections'
      :Case 'UP'
          r←'Marks qwc server as up (not down), so new connections allowed'
      :Case 'REMOVE'
          r←'Removes qwc server from upstream pool'
      :Else
          r←'?? Unknown help'
      :EndSelect
    ∇

    ∇ r←Run(Cmd Arg);a;ct;ty;path;file;MJHProperties;BaseDir;WSDir;DataDir;UserDir;ConfigDir;cfg
  ⍝ BaseDir = C:\Dyalog\Cmd\
  ⍝ WSDir   = c:\Dyalog\APLCSHTML5\Details\
  ⍝
      cfg←ReadConfig
      :If 0≠≢BaseDir←cfg GetConfig'BaseDir' ''
          WSDir←cfg GetConfig'WSDir' ''
          DataDir←cfg GetConfig'DataDir' ''
          UserDir←cfg GetConfig'UserDir' ''
          ConfigDir←cfg GetConfig'ConfigDir' ''
      :ElseIf 0≠≢BaseDir←GetValue'HKCU\Software\MJHSoftware\APL_CSHTML5\Directories' 'BaseDir' ''
          WSDir←GetValue'HKCU\Software\MJHSoftware\APL_CSHTML5\Directories' 'WSDir' ''
          DataDir←GetValue'HKCU\Software\MJHSoftware\APL_CSHTML5\Directories' 'DataDir' ''
          UserDir←GetValue'HKCU\Software\MJHSoftware\APL_CSHTML5\Directories' 'UserDir' ''
          ConfigDir←GetValue'HKCU\Software\MJHSoftware\APL_CSHTML5\Directories' 'ConfigDir' ''
      :ElseIf 0≠≢BaseDir←GetValue'HKLM\Software\MJHSoftware\APL_CSHTML5\Directories' 'BaseDir' ''
          WSDir←GetValue'HKLM\Software\MJHSoftware\APL_CSHTML5\Directories' 'WSDir' ''
          DataDir←GetValue'HKLM\Software\MJHSoftware\APL_CSHTML5\Directories' 'DataDir' ''
          UserDir←GetValue'HKLM\Software\MJHSoftware\APL_CSHTML5\Directories' 'UserDir' ''
          ConfigDir←GetValue'HKLM\Software\MJHSoftware\APL_CSHTML5\Directories' 'ConfigDir' ''
      :Else ⋄ r←'? Incorrect Registry entries'
      :EndIf
      :If ⎕NEXISTS BaseDir,'qWC\Config\config.html'
          ct←⊃,/';',¨1⊃⎕NGET 1,⍨⊂BaseDir,'qWC\Config\config.html'
          ct←(~ct∊';, =')⊆ct
          ct←((⌊0.5×⍴ct),2)⍴ct
          ct[;1]←Upper ct[;1]
          ct⍪←'LOCALHOST' 'host.docker.internal'
      :Else
          ct←1 2⍴'LOCALHOST' 'host.docker.internal'
      :EndIf
      ((Arg∊'=')/Arg)←' '
      Arg←,' '(≠⊆⊢)Arg
      :Select Upper Cmd
      :Case 'NGINX'
          r←RunNGINX Arg
      :Case 'GS'
          r←RunGS Arg
      :Case 'ADD'       ⍝ Compile method
          r←RunAdd Arg
      :Case 'DOWN'
          r←RunDown Arg
      :Case 'UP'
          r←RunUp Arg
      :Case 'REMOVE'
          r←RunRemove Arg
      :Case 'LIST'
          r←RunList Arg
      :Else
          r←'? Unknown Command'
      :EndSelect
    ∇

    ∇ r←RunNGINX args;cmd;connection;port;outputdir;ulist;tfile;a;d
    ⍝ args ←→ Start ←→ Starts NGinx Docker container
⍝         Stop  ←→ Stops NGinx Docker container
⍝         List  ←→ List the Nginx Docker container
⍝
      tfile←qTempFile'Docker'
      :Select Upper 1⊃args
      :Case 'START' ⍝ Starts NGINX instance
          ulist←ct[;1]
          connection←(ulist⍳⊂'CONNECTION')⊃ct[;2],⊂'localhost'
          outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
          port←(ulist⍳⊂'CONNECTIONPORT')⊃ct[;2],⊂'300'
         ⍝ cmd←'docker run -it --rm -d --add-host localnode:',connection
          cmd←'docker run --name qwc -it --rm -d --add-host=host.docker.internal:host-gateway'
          cmd,←' -p ',port,':80'
          outputdir,←(~'/\'∊⍨¯1↑outputdir)↑'/'
          cmd,←' -v ',outputdir,'NGINX/nginx.conf:/etc/nginx/nginx.conf'
          cmd,←' -v ',outputdir,'NGINX/sites-enabled:/etc/nginx/sites-enabled'
          cmd,←' -v ',outputdir,'NGINX/conf.d:/etc/nginx/conf.d'
          cmd,←' -v ',outputdir,'NGINX/logs:/var/log/nginx'
          cmd,←' -v ',outputdir,':/var/www'
      ⍝    cmd,←' --name web nginx'
          cmd,←' nginx'
          d←cmd,' & docker ps -a > ',tfile
          ⎕←d
          a←⎕CMD d
      :Case 'STOP'  ⍝ Stops NGINX instance
          d←'docker stop qwc & docker ps -a > ',tfile
          ⎕←d
          a←⎕CMD d
      :Case 'LIST'  ⍝ List NGINX instances
          a←⎕CMD'docker ps -a > ',tfile
      :EndSelect
      r←⍪1⊃⎕NGET tfile 1
      ⎕NDELETE tfile
    ∇

    ∇ r←RunGS args;a;ulist;outputdir
      ulist←Upper ct[;1]
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      a←RunProcess''(outputdir,'GlobalServer.dws')
      r←'* Global Server started'
    ∇

    ∇ r←RunAdd args;ulist;serverlist;spart;mpart;epart;oldfile;cslist;bol;lh;ts;ip;cpos;port;outputdir;a;csl;newser;nmp;⎕IO;⎕ML;mpb;mpb;i;d
      ⎕IO ⎕ML←1
      ulist←Upper ct[;1]
      serverlist lh←ulist GetServers args
      spart mpart epart oldfile cslist outputdir←GetParts ulist
      :If '?'≡1↑serverlist
          r←serverlist
      :Else
          mpb←∨/'server'∘≡¨6↑¨rlb¨mpart
          :If ~mpb
              :If ∨/bol←serverlist∊cslist
                  r←'? Server(s) ',(bol/serverlist),' already added'
                  :Return
              :EndIf
          :EndIf
          :For i :In ⍳≢serverlist
              ts←i⊃serverlist
              cpos←ts⍳':'
              ip←(¯1+cpos)↑ts
              port←cpos↓ts
              :If ip≡lh
                  a←RunProcess''('qwcWSPort=',port,' ',outputdir,'startup.dws useJarvis=No')
              :Else
            ⍝ add code for different ip addresses - TO DO!
              :EndIf
          :EndFor
     ⍝ Check servers have been added and are running - TO DO!
          csl←serverlist ⍝ only add servers that have worked to csl
          newser←{'server ',⍵}¨csl
          :If 0=≢mpart
              nmp←newser
          :Else
              nmp←mpart,newser
          :EndIf
          oldfile[1]←⊂⊆spart,nmp,epart
          r←outputdir UpdateNginxFile oldfile
          r,←(⊂'New server(s) '),csl,(⊂' added')
          r←⍪r
      :EndIf
    ∇

    ∇ r←RunAddOLD args;ulist;server;port;outputdir;a;f;i;j;k;new;tfile;list;file
    ⍝ Needs Holds against two person updates
    ⍝
      ulist←Upper ct[;1]
      :If 1=≢args   ⍝ Port
          port←⍕1⊃args
          server←∊ct[ulist⍳⊂'LOCALHOST';2]
      :Else
          (server port)←⍕¨2↑args
      :EndIf
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      f←1⊃file
      i←f⍳⊂'upstream WS_qWC {'
      j←⍸,'}'∊¨f
      j←j⊃⍨1++/j<i
      k←1↓i+⍳j-i+1
      new←server,':',port
      :If 0≠≢k
          list←rlb¨6↓¨rlb¨f[k]   ⍝ remove server
          :If (⊂new)∊list
              r←'? Server ',new,' already added'
              :Return
          :EndIf
      :EndIf
      a←RunProcess''('qwcWSPort=',port,' ',outputdir,'startup.dws')
      f←((j-1)↑f),(⊂'      server ',new,';'),(j-1)↓f
      (1⊃file)←f
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      a←⎕CMD'docker exec -it web service nginx reload > ',tfile
      r←1⊃⎕NGET tfile 1
      r,←⊂'New server ',server,':',port,' added'
      r←⍪r 
      ⎕NDELETE tfile
    ∇

    ∇ r←RunDown args;ulist;bol;serverlist;outputdir;lh;spart;mpart;epart;oldfile;cslist;addmpart;newmpart;⎕IO;⎕ML
      ⎕IO ⎕ML←1
      ulist←Upper ct[;1]
      serverlist lh←ulist GetServers args
      spart mpart epart oldfile cslist outputdir←GetParts ulist
      :If '?'≡1↑serverlist
          r←serverlist
      :Else
          :If ∨/bol←~serverlist∊cslist
              r←'? Server(s) ',(bol/serverlist),' not currently active'
              :Return
          :EndIf
          addmpart←{'server ',⍵,' down'}¨serverlist
          newmpart←((~bol)/mpart),addmpart
          oldfile[1]←⊂⊆spart,newmpart,epart
          r←outputdir UpdateNginxFile oldfile
          r,←⊂'server(s) ',cslist,' set to down'
          r←⍪r
      :EndIf
    ∇

    ∇ r←RunDownOLD args;ulist;server;port;outputdir;a;f;i;j;k;tfile;list;file;downserver;m
    ⍝ Needs Holds against two person updates
    ⍝
      ulist←upper ct[;1]
      :If 1=≢args   ⍝ Port
          port←⍕1⊃args
          server←∊ct[ulist⍳⊂'LOCALHOST';2]
      :Else
          (server port)←⍕¨2↑args
      :EndIf
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      f←1⊃file
      i←f⍳⊂'upstream WS_qWC {'
      j←⍸,'}'∊¨f
      j←j⊃⍨1++/j<i
      k←1↓i+⍳j-i+1
      downserver←server,':',port
      :If 0≠≢k
          list←rtb¨6↓¨rtb¨f[k]   ⍝ remove server
          :If ~∨/m←(⊂downserver)∊(≢downserver)↑¨list
              r←'? Server ',downserver,' not found'
              :Return
          :EndIf
      :EndIf
      k←(j-1)+m⍳1
      f←(k↑f),(⊂'      server ',downserver,' down;'),(k+1)↓f
      (1⊃file)←f
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      a←⎕CMD'docker exec -it web service nginx reload > ',tfile
      r←1⊃⎕NGET tfile 1
      r,←⊂'Server ',downserver,' marked as down'
      r←⍪r
      ⎕NDELETE tfile
    ∇

    ∇ r←RunUp args;ulist;bol;serverlist;outputdir;lh;spart;mpart;epart;oldfile;cslist;addmpart;newmpart
      ulist←Upper ct[;1]
      serverlist lh←ulist GetServers args
      spart mpart epart oldfile cslist outputdir←GetParts ulist
      :If '?'≡1↑serverlist
          r←serverlist
      :Else
          :If ∨/bol←~serverlist∊cslist
              r←'? Server(s) ',(bol/serverlist).' not currently active'
              :Return
          :EndIf
          addmpart←{'server ',⍵}¨serverlist
          newmpart←((~bol)/mpart),addmpart
          oldfile[1]←⊂⊆spart,newmpart,epart
          r←outputdir UpdateNginxFile oldfile
          r,←⊂'server(s) ',cslist,' set to up'
          r←⍪r
      :EndIf
    ∇

    ∇ r←RunUpOLD args;ulist;server;port;outputdir;a;f;i;j;k;tfile;list;file;downserver;m
    ⍝ Needs Holds against two person updates
    ⍝
      ulist←Upper ct[;1]
      :If 1=≢args   ⍝ Port
          port←⍕1⊃args
          server←∊ct[ulist⍳⊂'LOCALHOST';2]
      :Else
          (server port)←⍕¨2↑args
      :EndIf
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      f←1⊃file
      i←f⍳⊂'upstream WS_qWC {'
      j←⍸,'}'∊¨f
      j←j⊃⍨1++/j<i
      k←1↓i+⍳j-i+1
      downserver←server,':',port
      :If 0≠≢k
          list←rtb¨6↓¨rtb¨f[k]   ⍝ remove server
          :If ~∨/m←(⊂downserver)∊(≢downserver)↑¨list
              r←'? Server ',downserver,' not found'
              :Return
          :EndIf
      :EndIf
      k←(j-1)+m⍳1
      f←(k↑f),(⊂'      server ',downserver,';'),(k+1)↓f
      (1⊃file)←f
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      a←⎕CMD'docker exec -it web service nginx reload > ',tfile
      r←1⊃⎕NGET tfile 1
      r,←⊂'Server ',downserver,' marked as up'
      r←⍪r
      ⎕NDELETE tfile
    ∇
    ∇ r←RunRemove args;ulist;serverlist;lh;spart;mpart;epart;oldfile;cslist;outputdir;bol;newmpart;⎕IO;⎕ML
      ⎕IO ⎕ML←1
      ulist←Upper ct[;1]
      serverlist lh←ulist GetServers args
      spart mpart epart oldfile cslist outputdir←GetParts ulist
      :If '?'≡1↑serverlist
          r←serverlist
      :Else
          :If ∨/bol←~serverlist∊cslist
              r←'? Server(s) ',(bol/serverlist).' not currently active'
              :Return
          :EndIf
          newmpart←(~bol)/mpart
          oldfile[1]←⊂⊆spart,newmpart,epart
          r←outputdir UpdateNginxFile oldfile
          r,←⊂'server(s) ',cslist,' removed'
          r←⍪r
      :EndIf
    ∇
    ∇ r←RunRemoveOLD args;ulist;server;port;outputdir;a;f;i;j;k;tfile;list;file;downserver;m
    ⍝ Needs Holds against two person updates
    ⍝
      ulist←Upper ct[;1]
      :If 1=≢args   ⍝ Port
          port←⍕1⊃args
          server←∊ct[ulist⍳⊂'LOCALHOST';2]
      :Else
          (server port)←⍕¨2↑args
      :EndIf
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      f←1⊃file
      i←f⍳⊂'upstream WS_qWC {'
      j←⍸,'}'∊¨f
      j←j⊃⍨1++/j<i
      k←1↓i+⍳j-i+1
      downserver←server,':',port
      :If 0≠≢k
          list←rtb¨6↓¨rtb¨f[k]   ⍝ remove server
          :If ~∨/m←(⊂downserver)∊(≢downserver)↑¨list
              r←'? Server ',downserver,' not found'
              :Return
          :EndIf
      :EndIf
      list←(~m)/f[k]
      f←((i+1)↑f),list,(j-1)↓f
      (1⊃file)←f
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      a←⎕CMD'docker exec -it web service nginx reload > ',tfile
      r←1⊃⎕NGET tfile 1
      r,←⊂'Server ',downserver,' marked as up'
      r←⍪r
      ⎕NDELETE tfile
    ∇
    ∇ r←RunStart args;ulist;server;port;outputdir;a;f;i;j;k;tfile;list;file;downserver;m;l;s;p
    ⍝ Needs Holds against two person updates
    ⍝
      ulist←Upper ct[;1]
      :If 1=≢args   ⍝ Port
          port←⍕1⊃args
          server←∊ct[ulist⍳⊂'LOCALHOST';2]
      :ElseIf 1<≢args
          (server port)←⍕¨2↑args
      :EndIf
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      f←1⊃file
      i←f⍳⊂'upstream WS_qWC {'
      j←⍸,'}'∊¨f
      j←j⊃⍨1++/j<i
      k←1↓i+⍳j-i+1
      downserver←server,':',port
      :If 0≠≢k
          list←rtb¨6↓¨rtb¨f[k]   ⍝ remove server
          :If ~∨/m←(⊂downserver)∊(≢downserver)↑¨list
              r←'? Server ',downserver,' not found'
              :Return
          :EndIf
      :Else
          r←'? No servers found'
          :Return
      :EndIf
      :If 0≠≢args
          ulist←Upper ct[;1]
          outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
          a←RunProcess''('qwcWSPort=',port,' ',outputdir,'startup.dws')
          r←'* Server ',downserver,' started'
      :Else
          list←('down'∘≢¨¯4↑¨list)/list
          :For l :In list
              (s p)←' '(≠⊆⊢)l
              a←RunProcess''('qwcWSPort=',p,' ',outputdir,'startup.dws')
              '* Server ',s,':',p,' started'
          :EndFor
          r←0 0⍴''
      :EndIf
     
      k←(j-1)+m⍳1
      f←(k↑f),(⊂'      server ',downserver,' down;'),(k+1)↓f
      (1⊃file)←f
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      a←⎕CMD'docker exec -it web service nginx reload > ',tfile
      r←1⊃⎕NGET tfile 1
      r,←⊂'Server ',downserver,' marked as down'
      r←⍪r
      ⎕NDELETE tfile
    ∇
    ∇ r←GetValue ra;key;dir;regobj;pos;⎕IO;⎕ML;⎕USING
 ⍝ Retrieves the Value of keys ra
 ⍝ ra ←→ dir [key [default]
 ⍝ If ra is simple then dir and key is empty
 ⍝ If 2=⍴ra and non simple then dir key
 ⍝ If 3 =⍴ra and non simple then dir key default
 ⍝ r  ←→ if key empty, then list of keys
 ⍝       otherwise value of key or default
 ⍝
      ⎕IO ⎕ML←1 3
      ⎕USING←'' 'Microsoft.Win32'
      (regobj dir key)←_GetDir ra             ⍝ Retrieves key details and registry object
      r←pos←''                                ⍝ Set empty position
      :If 0=×/⍴key                            ⍝ If key is empty
          :Trap 0
              pos←regobj.OpenSubKey⊂dir       ⍝ Open sub directory
              r←pos.GetValueNames             ⍝ List keys
              :If isNull r
                  r←pos←''
              :EndIf
          :Else ⋄ r←pos←''                    ⍝ or return empty on error
          :EndTrap
      :Else
          :Trap 0                              ⍝ If key is non empty, read thje subtree
              pos←regobj.OpenSubKey dir RegistryKeyPermissionCheck.ReadSubTree
              :If ⎕NULL≡pos
                  r←pos←''
              :EndIf
          :Else ⋄ r←pos←''
          :EndTrap
          :If 3=⍴ra                            ⍝ Input includes default
              :If 0=×/⍴pos ⋄ r←3⊃ra            ⍝ return default if result is empty
              :Else ⋄ r←pos.GetValue key(3⊃ra) ⍝ or return key value
              :EndIf
          :ElseIf 0≠×/⍴pos                     ⍝ Or if pos is object
              r←pos.GetValue key''             ⍝ Return value
          :EndIf
      :EndIf
      :If 0≠×/⍴pos                             ⍝ If pos is open object
          pos.Close                            ⍝ Close it
      :EndIf
 ⍝ c mjh 6Feb2013
    ∇

    ∇ r←{obj}_GetDir ra;key;dir;a;obj;⎕ML;⎕USING
   ⍝ Resolves the dir and key values from ra
   ⍝ ra      ←→ obj dir key
   ⍝ ra      ←→ dir key (obj is taken from start of dir or '')
   ⍝ ra      ←→ dir (key is set to '', obj is taken from start of dir or '')
   ⍝ Handles HKLM type start to key
   ⍝ r ←→ obj  dir key
   ⍝
      ⎕ML←3
      ⎕USING←'' 'Microsoft.Win32'
      :If 900⌶0 ⋄ obj←''
      :EndIf
      :If 3=⍴ra ⋄ (dir key)←2↑ra
      :ElseIf 2=⍴ra ⋄ (dir key)←ra
      :Else ⋄ dir←ra ⋄ key←''
      :EndIf
      :If 9≠⎕NC'obj'
          :Select a←(¯1+⌊/dir⍳'\/')↑dir
          :CaseList 'HKCR' 'HKEY_CLASSES_ROOT' ⋄ obj←Registry.ClassesRoot ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKCU' 'HKEY_CURRENT_USER' ⋄ obj←Registry.CurrentUser ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKLM' 'HKEY_LOCAL_MACHINE' ⋄ obj←Registry.LocalMachine ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKUS' 'HKU' 'HKEY_USERS' ⋄ obj←Registry.Users ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKCC' 'HKEY_CURRENT_CONFIG ' ⋄ obj←Registry.CurrentConfig ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKPD' 'HKEY_PERFORMANCE_DATA'obj←Registry.PerformanceData ⋄ dir←(1+⍴a)↓dir
          :CaseList 'HKDD' 'HKEY_DYN_DATA' ⋄ obj←Registry.DynData ⋄ dir←(1+⍴a)↓dir
          :EndSelect
      :EndIf
      r←obj dir key
   ⍝ c mjh 6Feb2013
    ∇

    ∇ r←ulist GetServers args;lh;la;bol;lhip;⎕ML;⎕IO
      ⎕IO ⎕ML←1
      lhip←(ulist⍳⊂'LOCALHOST')⊃ct[;2],⊂''
      :If ''≡lhip
          r←'? Localhost not found in config file' ''
      :Else
          lh←∊ct[ulist⍳⊂'LOCALHOST';2]
          la←,⊆,Lower args
        ⍝ putting server IP before just port numbers
          bol←{⊃1⊃⎕VFI ⍵}¨args
          la[⍸bol]←(⊂lh,':'),¨la[⍸bol]
        ⍝ replacing localhost: with IP address
          bol←(⊂'localhost:')∊⍨10↑¨la
          la[⍸bol]←{lh,9↓⍵,';'}¨la[⍸bol]
          r←la lh
      :EndIf
    ∇

    ∇ r←GetParts ulist;outputdir;file;spos;spart;remain;epos;epart;mpart;allparts;cslist;dp;⎕ML;⎕IO
      ⎕ML ⎕IO←1
      outputdir←(ulist⍳⊂'OUTPUTDIR')⊃ct[;2],⊂'C:/Dyalog/cmd/qWC/Output/'
      file←⎕NGET 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      allparts←1⊃file
      spos←1+allparts⍳⊂'upstream WS_QWC {'
      spart←spos↑allparts
      remain←spos↓allparts
      epos←¯1+⊃⍸'}'∊¨remain
      epart←epos↓remain
      mpart←epos↑remain
      cslist←rlb¨rtb¨6↓¨rtb¨mpart
      dp←⍸,(¯4↑¨cslist)∊⊂'down'
      :If 0≠≢dp
          cslist[dp]←¯5↓¨cslist[dp]
      :EndIf
      r←spart mpart epart file cslist outputdir
    ∇

    ∇ r←outputdir UpdateNginxFile file;tfile;a;d
      file ⎕NPUT 1,⍨⊂outputdir,'NGINX/sites-enabled/qwc.conf'
      tfile←qTempFile'Docker'
      'nginx rerefreshed with ',d←'docker exec -it qwc nginx -s reload & docker ps -a > ',tfile
      a←⎕CMD d
      r←1⊃⎕NGET tfile 1
      ⎕NDELETE tfile
    ∇
:EndNamespace
