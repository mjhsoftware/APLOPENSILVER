:Namespace OpenSilver  

    ⎕io ⎕ml←1 3
    :if 19<ActVer←{⊃(//)⎕VFI ⍵/⍨2>+\'.'=⍵}2⊃'#'⎕WG'APLVersion'   ⍝ Actual APL version being used
        Upper←{1 ⎕C ⍵}
        Lower←{¯1 ⎕C ⍵}  
    :else 
        Upper←{1(819⌶)⍵}
        Lower←{0(819⌶)⍵}
    :endif
    rtb←{⍵↓⍨-+/∧\⌽⍵∊2↑⎕ucs 9}
    rlb←{⍵↓⍨+/∧\⍵∊2↑⎕ucs 9}
    qPick←{r←((1⊃⍵)⍳⊆⍺)⊃¨⊂2⊃⍵ ⋄ 0=⍴⍴r:⊃r ⋄ r}
    Prefix←{m/⍳⍴m←⍵{W∘≡Upper ⍺↑⍨⍴W←Upper ⍵}¨⊆⍺}
    Out←{0≠×/⍴⍵:⍵}

    ∇ r←ReadConfig ra;a;sf;m;b
      :If 0=×/⍴ra
          :Trap 0
              sf←⍎(''##.⎕ns ''),'.SourceFile'
              a←1⊃⎕NGET(sf,'.dcfg')1
              a~←⊂''
              m←~{'{},'∊⍨⍬⍴¯1↑⍵↓⍨-+/∧\⌽⍵=' '}¨a
              m[¯1+⍴m]←0
              a←⊃a,¨m\','
              r←⎕JSON⍠'Dialect' 'JSON5'⊢a
          :Else      
              r←⎕ns ''
              :trap 0
                   a←',"{}'{(~⍵∊⍺)⊆⍵},a
                   a←rtb¨rlb¨a
                   a~←⊂''
                   a←((0.5×≢a),2)⍴a
                   a[;1]←a[;1]~¨':' 
                   r.⍎('(',,⍕a[;1]),')←##.a[;2]'
                   :if ∨/m←⊃,/1⊃¨b←⎕vfi¨r.⍎¨a←r.⎕NL-2
                       r.⍎'(',(,⍕m/a),')←##.(↑¨2⊃¨m/b)'
                   :endif
              :else
              r←⎕NS''
              :endtrap
          :EndTrap
      :Else
          a←1⊃⎕NGET(ra,'.dcfg')1
          a~←⊂''
          m←~{'{},'∊⍨⍬⍴¯1↑⍵↓⍨-+/∧\⌽⍵=' '}¨a
          m[¯1+⍴m]←0
          a←⊃a,¨m\','
          r←⎕JSON⍠'Dialect' 'JSON5'⊢a
      :EndIf
    ∇

    ∇ r←cfg GetConfig ra;name;def
      (name def)←2↑(⊆ra),⊂''
      :Trap 0
          r←cfg.⍎name
      :Else
          r←def
      :EndTrap
    ∇

    ∇ r←TempDir
    ⍝ Temporary Director
      r←739⌶0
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

    ∇ r←List;cmds;desc
      cmds←'BuildWS' 'Build a dws from .lws'
      cmds,←'Create' 'Creates an empty CSHTML5 project'
      cmds,←'Compile' 'Pre-parses Xaml and calls CSHTML5 compiler, creates Output'
      cmds,←'GNew' 'Creates a NEW Git branch'
      cmds,←'GBranch' 'returns which Git branch you are on'
      cmds,←'GPull' 'Pulls from GitHub'
      cmds,←'GPush' 'Pushes to GitHub'
      cmds,←'GSave' 'Saves to GitHub'
      cmds,←'GStatus' 'Status of local Git'
      cmds,←'GLoad' 'Loads a Linked WorkSpace'
      cmds,←'GCheck' 'Changes the git branch'
      cmds,←'GRevert' 'Reverts local back to last commit'
      cmds,←'GDelete' 'Deletes a branch'
      (cmds desc)←⊂[1]((⌊0.5×⍴cmds),2)⍴cmds
      r←⎕NS¨(⍴cmds)⍴⊂''
      r.Group←⊂'CSHTML5'
      r.Name←cmds
      r.Parse←⊂''
      r.Desc←desc,(⍴desc)↓(⍴cmds)⍴⊂''
    ∇

    ∇ r←Help Cmd
      :Select Upper Cmd
      :Case 'BUILDWS'
          r←'Builds a workspace from .lws'
      :Case 'CREATE'
          r←'Creates an empty CSHTML5 project'
      :Case 'COMPILE'
          r←'Pre-parses Xaml and calls CSHTML5 compiler'
      :Case 'GNEW'
          r←'Creates a NEW Git branch'
      :Case 'GBRANCH'
          r←'Returns which Git branch you are on'
      :Case 'GPULL'
          r←'Pulls from GitHub'
      :Case 'GPUSH'
          r←'Pushes to GitHub'
      :Case 'GSAVE'
          r←'Saves to GitHub'
      :Case 'GSTATUS'
          r←'Status of local Git'
      :Case 'GLOAD'
          r←'Loads a Linked WorkSpace'
      :Case 'GCHECK'
          r←'Checkout (move) to a different existing git branch'
      :Case 'GREVERT'
          r←'Reverts current branch back to last committed changes'
      :Case 'GDELETE'
          r←'Deletes a branch'
      :EndSelect
    ∇

    ∇ r←Run(Cmd Arg);a;ty;path;file;MJHProperties;BaseDir;WSDir;DataDir;UserDir;ConfigDir;cfg;ConfigFile;BuildWSVersion
  ⍝ BaseDir = C:\Dyalog\Cmd\
  ⍝ WSDir   = c:\Dyalog\APLCSHTML5\Details\
  ⍝
      cfg←ReadConfig''
      :If 0≠≢BaseDir←cfg GetConfig'BaseDir' ''
          WSDir←cfg GetConfig'WSDir' ''
          DataDir←cfg GetConfig'DataDir' 'Data'
          UserDir←cfg GetConfig'UserDir' 'User'
          ConfigDir←cfg GetConfig'ConfigDir' 'Config'
          ConfigFile←cfg GetConfig'ConfigFile' '' 
          BuildWSVersion←cfg GetConfig'BuildWSVer' '17'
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
      :Else ⋄ r←'? Incorrect Config or Registry entries'
      :EndIf
      DataDir←'/',DataDir,(~∨/' /\'∊⍨¯1↑DataDir)↑'/'
      UserDir←'/',UserDir,(~∨/' /\'∊⍨¯1↑UserDir)↑'/'
      ConfigDir←'/',ConfigDir,(~∨/' /\'∊⍨¯1↑ConfigDir)↑'/'
      :Select Upper Cmd
      :Case 'BUILDWS'
          r←RunBuildWS Arg
      :Case 'CREATE'
          r←RunCreate Arg
      :Case 'COMPILE'       ⍝ Compile method
          r←RunCompile Arg
      :Case 'GNEW'
          r←RunCreateBranch Arg
      :Case 'GBRANCH'
          r←RunGitBranch Arg
      :Case 'GPULL'
          r←RunGitPull Arg
      :Case 'GPUSH'
          r←RunGitPush Arg
      :Case 'GSAVE'
          r←RunGitSave Arg
      :Case 'GSTATUS'
          r←RunGitStatus Arg
      :Case 'GRESET'
          r←RunGitReset Arg
      :Case 'GLOAD'
          r←RunGitLoad Arg
      :Case 'GCHECK'
          r←RunGitCheckout Arg
      :Case 'GREVERT'
          r←RunGitRevert Arg
      :Case 'GDELETE'
          r←1 RunGitCheckout Arg
      :Else
          r←'? Unknown Command'
      :EndSelect
    ∇

    ∇ r←RunBuildWS args;cmddir;row;cmd;versions;m;shell;from;to;dir;orlock;name;extn;f;a;k;b;i;c;d;dir2;name2;extn2;version;lock;profile;wsid
⍝ args ←→ dir+name[.lws] [dir] [-shell][-version=xx.y] [-lx=lxfunction]
⍝
      versions←1 2⍴17 '"C:\Program Files\Dyalog\Dyalog APL-64 17.0 Unicode\dyalog.exe"'
      versions⍪←17.1 '"C:\Program Files\Dyalog\Dyalog APL-64 17.1 Unicode\dyalog.exe"'
      versions⍪←18 '"C:\Program Files\Dyalog\Dyalog APL-64 18.0 Unicode\dyalog.exe"'
      versions⍪←18.2 '"C:\Program Files\Dyalog\Dyalog APL-64 18.2 Unicode\dyalog.exe"'  
      versions⍪←19 '"C:\Program Files\Dyalog\Dyalog APL-64 19.0 Unicode\dyalog.exe"'    
      versions⍪←20 '"C:\Program Files\Dyalog\Dyalog APL-64 20.0 Unicode\dyalog.exe"'  
      versions⍪←21 '"C:\Program Files\Dyalog\Dyalog APL-64 21.0 Unicode\dyalog.exe"'
      (((0=2|+\'"'=args)∧args=' ')/args)←','
      args←','(≠⊆⊢)args
      m←(Upper args)∊⊂'-OVERRIDELOCK'
      orlock←⍕∨/m
      args/⍨←~m
      m←(Upper args)∊⊂'-SHELL'
      shell←∨/m
      args/⍨←~m
      m←(Upper args)∊⊂'-PROFILE'
      profile←∨/m
      args/⍨←~m
      :If ∨/m←(Upper 9↑¨args)∊⊂'-VERSION='
          version←⊃(//)⎕VFI'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
          args/⍨←~m
      :Else ⋄ version←{⊃(//)⎕VFI ⍵/⍨2>+\'.'=⍵}2⊃'#'⎕WG'APLVersion'
      :EndIf
      row←versions[;1]⍳version
      'Invalid interpreter level'⎕SIGNAL 604/⍨row>≢versions
      :If 3>⍴args ⋄ from to←args
      :Else ⋄ 'Incorrect number of arguments'⎕SIGNAL 604
      :EndIf
      from←rtb rlb from        ⍝ Removes any leading trailing blanks from ] command line
      to←rtb rlb to
      dir name extn←1 ⎕NPARTS from
      :If (Upper extn)≢'.LWS'
          name,←extn
          extn←'.lws'
      :EndIf
      :If ⎕NEXISTS(⊃,/dir name extn),'/.defn'
          a←1⊃⎕NGET 1,⍨⊂(⊃,/dir name extn),'/.defn'
          a←('-'=1↑¨a)↓¨a
          a←('⎕'=1↑¨a)↓¨a
          :If 0≠b←¯1↑⍸,'VERSION='∘≡¨Upper 8↑¨a
              version←⊃(//)⎕VFI'='(⍳⍨↓⊢)b⊃a
          :EndIf
          :If 0=version
              version←{⊃(//)⎕VFI ⍵/⍨2>+\'.'=⍵}2⊃'#'⎕WG'APLVersion'
          :EndIf
      :EndIf
      (dir2 name2 extn2)←1 ⎕NPARTS to
      :If (⊂Upper extn2)∊'.DWS' '.LWS'
          extn2←'.dws'                        
      :Else
          name2,←extn2
          extn2←'.dws'
      :EndIf
      :If ⎕NEXISTS f←dir,name,extn    ⍝ Directory exists
          from←dir,name,extn
          ((from=' ')/from)←'⍉'
          to←dir2,name2,extn2
          ((to=' ')/to)←'⍉'
          cmddir←1⊃1 ⎕NPARTS ¯1↓WSDir
          cmd←(∊versions[row;2]),' ',cmddir,'CSHTML5.dws mjhfrom=',from,' mjhto=',to,' mjhover=',orlock,' ',(profile/'mjh_profile=yes')⍝ ,' ',(0≠≢wsid/'mjh_wsid=',wsid)
          r←⎕CMD cmd
      :Else
          r←'? Linked ws ',(¯4↓f),' NOT found'
          ⎕TRAP←0 'S' ⋄ r ⋄ ∘∘∘
      :EndIf
    ∇
    ∇ r←RunCreate Name
      :If ⎕NEXISTS BaseDir,Name
          r←'? CSHTML5 project ',Name,' already exists'
      :Else
          BuildDirStructure Name
          r←'* ',Name,' cshtml5 framework created'
      :EndIf
    ∇

    ∇ r←GetImageSize file;⎕USING;img
      [1]⎕USING←'' 'System.Drawing,System.Drawing.dll'
      [2]img←Image.FromFile(⊂file)
      [3]r←img.(Height Width)
    ∇

    ∇ r←RunCompile args;editionname;y;d;ct;edition;liba;sz;devplatform;noej1;keep;release;license;Nargs;rch;fpath;dirc;ver2;ExcludedFilesProfile;nugetpack;name;text;file;port;Target;Source;ws;types;j;i;res;a;b;n;namespace;outputdir;x;sink;AppName;AppDir;appdir;appname;fn;index;size;m;tn;g;h;ins;wss;ind;cr;nf;wstype;names;k;qwc;bd;files;debug;async;EJ1Details;EJ2Details;options;profile;themes;uargs;e;f;docker;OldTarget;ts;mth;th;testdata;config;xuargs;component;dir
  ⍝ args used in Properties.txt etc. Set to true and false if prefixed with ~
  ⍝ Win=Windows, Lin=Linux, PT=Pass Through, Dir=Direct + any others
  ⍝
      ExcludedFilesProfile←Upper'BindableObject.cs' 'JsonConvert.cs' 'MJH_WebSockets.cs'
      :If 0=×/⍴args~' '
          r←'? No project name given'
      :Else
          args←'"'~¨⍨args⊆⍨~(args∊', -')∧0=2|+\args='"'           5
          uargs←Upper args
          debug←uargs∊⍨⊂'DEBUG'           
          :If uargs∊⍨⊂'CSHTML5' ⋄ devplatform←'CSHTML5'
          :else ⋄ devplatform←'OpenSilver'                
          :EndIf
          async←1                        ⍝ default
          :If uargs∊⍨⊂'ASYNC' ⋄ async←1
          :EndIf
          :If uargs∊⍨⊂'NOASYNC' ⋄ async←0
          :EndIf
          testdata←uargs∊⍨⊂'TESTDATA'
          themes←(1+≢args)|uargs⍳⊂'THEME='
          noej1←uargs∊⍨⊂'NOEJ1'
          keep←uargs∊⍨⊂'KEEP'
          docker←uargs∊⍨⊂'DOCKER'
          profile←uargs∊⍨⊂'PROFILE'
          :If profile ⋄ debug←1
          :EndIf
       
          m←~uargs∊'DEBUG' 'ASYNC' 'NOASYNC' 'TESTDATA' 'NOEJ1' 'KEEP' 'DOCKER' 'PROFILE' 
          (uargs args)←m∘/¨uargs args 
          :If ∨/m←((≢'RELEASE=')↑¨uargs)∊⊂'RELEASE='
              release←⊃'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
          :Else
              ts←⎕TS
              mth←ts[2]⊃'Jan' 'Feb' 'Mar' 'Apr' 'May' 'Jun' 'Jul' 'Aug' 'Sep' 'Oct' 'Nov' 'Dec'
              th←(4⌊ts[3])⊃'st' 'nd' 'rd' 'th'
              release←,((⍕ts[3]),th,' ',mth,' ',⍕ts[1]),,'G⍞ 99.99.99⍞'⎕FMT 100 100 100⊥3↑3↓ts
          :EndIf
        
          :If ∨/m←((≢'EDITION=')↑¨uargs)∊⊂'EDITION=' ⍝ Can be Home (Hom), Pro and Enterprise (Ent)
              edition←{⎕ML←3 ⋄ ⊃⍵}'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
          :Else ⋄ edition←'Pro' ⍝ Default
          :EndIf
          edition←Upper 1↑edition
     
          :If ∨/m←((≢'CONFIG=')↑¨uargs)∊⊂'CONFIG=' ⍝ Can be Home (Hom), Pro and Enterprise (Ent)
              config←{⎕ML←3 ⋄ ⊃⍵}'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
          :Else ⋄ config←''
          :EndIf
          :If 0=≢config~' ' ⋄ config←'config',('HPE'⍳1↑edition)⊃'Home' 'Pro' 'EntNginx' 'Pro'
          :EndIf
     
          :If ∨/m←(uargs↑¨⍨≢'THEME=')∊⊂'THEME='
              themes←⊃'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
          :Else ⋄ themes←'material'
          :EndIf
     
          license←''
          :If ∨/m←(uargs↑¨⍨≢'LICENSE=')∊⊂'LICENSE='
              license←⊃(//)⎕VFI'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
              :If 1≠≢license ⋄ license←''
              :EndIf
          :EndIf
     
          :If 0=≢license
              license←⎕TS
              license[2]+←3
              :If license[2]>12
                  license[1]+←1
                  license[2]←3
              :EndIf
              license←10000 100 100⊥(3⌊≢license)↑license
          :EndIf
          license←⍕license
     
          :If ∨/m←(uargs↑¨⍨≢'VERSION=')∊⊂'VERSION='
              APLVersion←⊃(//)⎕VFI'='(⍳⍨↓⊢)args⊃⍨⌈/⍸m
              (args uargs)←(⊂~m)/¨args uargs
          :Else ⋄ APLVersion←BuildWSVersion
          :EndIf
     
          file←1⊃args
          ver2←~uargs∊⍨⊂'VER1' 
          m←~uargs∊⊆'VER1' 
          (uargs args)←m∘/¨uargs args 
          
       
          :if devplatform≡'CSHTML5' 
            liba←GetDirs WSDir,'packages\'
          
            ⍝ CSHTML5 = nugetpack
            ⍝
            nugetpack←''
            :For a :In liba
                :If 'CSHTML5.'≡Upper 8↑a ⋄ nugetpack←a
                :EndIf
            :EndFor
            :If 0≠≢nugetpack
                a←,[.5]'* Version 2 (Alpha ',nugetpack,') 7th March 2021  '
            :else
                a←0 0⍴''
            :EndIf
          :else
             a←,[.5]'* Version 3 (OpenSilver 3.3.3) 13th August 2026  '
          :endif
          sz←¯1↑⍴a
          ⎕←sz⍴'*'
          ⎕←((¯1+sz)↑'*'),'*'
          :if devplatform≡'CSHTML5' 
          ⎕←((¯1+sz)↑'* APL+CSHTML5 Compiler, using CSHTML5 2'),'*'
          :else
              ⎕←((¯1+sz)↑'* APL+OpenSilver Compiler, using OpenSilver 3.3.3'),'*'
          :endif
          ⎕←((¯1+sz)↑'* Copyright MJH Software Services Ltd.'),'*'
          ⎕←((¯1+sz)↑[2]a),'*'
          ⎕←((¯1+sz)↑'*'),'*'
          ⎕←sz⍴'*'
          
         :If '.CSPROJ'≢Upper ¯7↑file
              file,←'.csproj'
          :EndIf
          name←¯7↓file
          
          xuargs←uargs
          m←xuargs∊(Upper name) 'QWC'
          xuargs↓⍨←'-'=1⊃¨xuargs
          m∨←((1⊃¨1↑¨xuargs)∊'ABCDEFGHIJKLMNOPQRSTUVWXYZ')∧∧/¨xuargs∊¨⊂'ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
          :if ~∧/m
              r←⍪⊂'? Strange entries in user command list'
              r⍪←⊂'  ',(~m)/args
              :return
          :endif
        
          res←args BuildProperties name
          :If 0≠≢n←'MJHName'qPickSafe MJHProperties ⋄ name←n
          :EndIf
          :If 0≠≢n←'MJHAppName'qPickSafe MJHProperties ⋄ AppName←n
          :Else ⋄ AppName←name
          :EndIf
          :If 0≠≢n←'MJHAppDir'qPickSafe MJHProperties ⋄ AppDir←n
          :Else ⋄ AppDir←''
          :EndIf
          MJHProperties,¨⍨←('MJHAppName' 'MJHAppDir')(AppName AppDir)
          :If ~⎕NEXISTS BaseDir,name
              r←'? Project ',name,' not found'
              :Return
          :EndIf
 ⍝ Overwrite above from Arg later
          :If 0≠≢n←'MJHNamespace'qPickSafe MJHProperties ⋄ namespace←n
          :Else ⋄ namespace←name
          :EndIf
          e←('HPE'⍳Upper 1↑edition)⊃'Home' 'Pro' 'Enterprise' 'Pro'
          MJHProperties,¨⍨←((⊂'MJH'),¨'Name' 'Namespace' 'BaseDir' 'WSDir' 'Debug' 'Async' 'TestData' 'CompVersion' 'Nuget' 'Edition')(name namespace BaseDir WSDir debug async testdata(1+ver2)nugetpack e)
          MJHProperties,¨⍨←(⊂'MJHUseAPLControls')(⎕NEXISTS BaseDir,name,'\Input\APLControls')
          CopyFiles name
          :If ⎕NEXISTS BaseDir,name,ConfigDir,config,'.dcfg'
              (BaseDir,name,ConfigDir,config,'.dcfg')CopyFile BaseDir,name,'/Working/',name,'/Config/config.dcfg'
              ct←ReadConfig BaseDir,name,'/Working/',name,'/Config/config'
              a←ct.⎕NL-2
              b←ct.⍎⍕a
              MJHProperties,¨←a b
          :EndIf
     
          :If ~(⊂'QWC')∊uargs 
              m←~uargs∊⊂Upper name 
              (uargs args)←m∘/¨uargs args 
          
              a←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\App.xaml.cs' ⍝ text vector with nl/lf delimiters
              (1⊃a)←1↓1⊃a
              i←(Upper 13↑¨1⊃a)⍳⊂'NAMESPACE QWC'
              b←1⊃a
              b[i]←⊂'namespace ','MJHNamespace'qPickSafe MJHProperties
              (1⊃a)←b
              a ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\App.xaml.cs'
          :EndIf    
          
          a←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\App.xaml' ⍝ text vector with nl/lf delimiters
          i←(Upper rtb¨rlb¨1⊃a)⍳⊂Upper'<ResourceDictionary>'
          m←0≠≢¨(2⊃res)~¨' '
          b←(⊂'<sys:String xml:space="preserve" x:Key="'),¨(m/1⊃res),¨(⊂'">'),¨(m/2⊃res),¨⊂'</sys:String>'
       ⍝   bd←BaseDir,name,'\Working\',name,'\fonts\'
       ⍝   (WSDir,'fonts/')CopyAll bd
       ⍝   files←GetAllFiles bd
       ⍝   m←'woff'GetTypes files
       ⍝   :For font :In (≢bd)↓¨m/files
       ⍝       b,←⊂'<FontFamily x:Key="APL385">ms-appx:///',AppName,'/fonts/',font,'</FontFamily>'
       ⍝   :EndFor
          (1⊃a)←(i↑1⊃a),b,i↓1⊃a
          a ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\App.xaml'
          Out(⎕JSON'{"overwrite":1}')⎕SE.Link.Import'#.MJH_WS'(WSDir,'BindingWS.lws') 
          Out(⎕JSON'{"overwrite":1}')⎕SE.Link.Import'#.MJH_CS'(BaseDir,name,'\Input\Workspaces\Client.lws\MJH_CS')
          #.MJH_WS.Build.profile←profile
          #.MJH_WS.Build.ver2←ver2
          #.MJH_WS.Build.noej1←noej1
          #.MJH_WS.Build.debug←debug
          #.MJH_WS.Build.async←async
          #.MJH_WS.Build.testdata←testdata
          #.MJH_WS.Build.edition←(Upper 1↑edition)
          #.MJH_WS.Build.release←release
          :If 'H'=Upper 1↑edition
              #.MJH_WS.⎕FX'AppendConnections ra' '⍝ Home Edition fixed at one connection' '⍝ ra ←→ queued direct' 'Common.Connections←ra'
          :Else
              #.MJH_WS.⎕FX'AppendConnections ra' '⍝ Pro/Enterprise Edition with multiple connections' '⍝ ra ←→ queued direct' 'Common.Connections,←ra'
          :EndIf
          editionname←('HPE'⍳Upper 1↑edition)⊃'Home' 'Pro' 'Enterprise' 'Pro'
          #.MJH_WS.⎕FX'r←GetEdition'('r←''',editionname,'''')
          (r EJ1Details EJ2Details qwc)←(MJHProperties WSDir)#.MJH_WS.Build.Build BaseDir,name,'\Working\',name,'\'
          :If '*'=1↑r
              :If qwc
                  (WSDir,'MJH_Enqueue.cs')replaceAll'MJH_Enqueue.cs',⍨BaseDir,name,'\Working\',name,'\'
              :Else
                  name RemoveFromSln'APLControls' 'MJHSoftware.Common'
              :EndIf
              ⎕←r
              :If 0=≢port←'MJHPort'qPickSafe MJHProperties
                  port←'4321'
              :EndIf
              MJHProperties #.MJH_WS.Build.BuildLX AppName port
              :If 0≠≢d←'MJHDataDir'qPickSafe MJHProperties
                  DataDir←d,'\'/⍨~'/\'∊⍨¯1↑d
              :EndIf
              ⎕EX'#.MJH_WS.Build'
              dirc←1⊃1 ⎕NPARTS ¯1↓WSDir
              (⎕JSON'{"overwrite":1}')⎕SE.Link.Import'#.Compiler'(dirc,'Compiler.lws')
              (⎕JSON'{"source":"ns","overwrite":1}')⎕SE.Link.Export'#.MJH_WS'(BaseDir,name,'\Working\',name,'\StartUp.lws\MJH_WS')
              Out ⎕SE.Link.Break'#.MJH_WS'  
              (⎕JSON'{"source":"ns","overwrite":1}')⎕SE.Link.Export'#.MJH_CS'(BaseDir,name,'\Working\',name,'\Workspaces\Client.lws\MJH_CS') 
              Out ⎕SE.Link.Break'#.MJH_CS' 
              :If ⎕NEXISTS BaseDir,name,'\Input\.defn'
                  (BaseDir,name,'\Input\.defn')CopyFile BaseDir,name,'\Working\',name,'\StartUp.lws\.defn'
              :EndIf
              :If 0≠×/⍴r←BuildXamlEvents BaseDir,name,'\Working\',name,'\'
                  r←,⊂r
              :Else
                  DeleteControls name
                  BuildActControlsUtils name
                  :If qwc
                      BuildEnqueue name
                      'APLControls'BuildControlsproj name
                      text←⎕NGET 1,⍨⊂BaseDir,name,'\Working\DataBinding\qwc_Root_Object.cs'
                      (1⊃text)←'using APLControls;' 'using MJHSoftware.Common;',1⊃text
                      x←text ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\DataBinding\qwc_Root_Object.cs'
                      '* qwc_Root_Object.cs updated'
                  :EndIf
                  Buildcsproj name
                  Buildsolncsproj name
                  :If ~qwc
                      EraseDir BaseDir,name,'\Working\APLControls\'
                      EraseDir BaseDir,name,'\Working\MJHSoftware.Common\'
                  :EndIf
                  'DataBinding'BuildControlsproj name
                  qwc InsertVersionToCSPROJ name
                  EraseFile BaseDir,name,'\Working\',name,'\*.txt'
                  EraseDir Source←BaseDir,name,'\Working\',name,'\bin\Debug\Output\'
                  :If profile
                      '* Adding Profiling code'
                      AddProfile BaseDir,name,'\Working\'
                  :End
                  '* Please wait.. compiling.. will return success or errors'
                  BuildStartUp
     ⍝             BuildGlobalServer
                  r←#.Compiler.Compile BaseDir,name,'\Working\',name,'\',file
              :EndIf
              ⎕EX'#.Compiler'
              ⎕EX'#.MJH_WS'
              #.LogTxt←r
              :If (⊂'Build succeeded.')∊r
        ⍝          EraseDir OldTarget←BaseDir,name,'\Output\' ⍝ Erase old Output base directory
                  EraseDir Target←BaseDir,name,'\Output\' ⍝ Erase old Output base directory
        ⍝          Target←OldTarget,docker/'QWC/'
                  :If ⎕NEXISTS BaseDir,name,'\System\'
                      x←3 ⎕MKDIR Target,'System\' ⍝ Create new one
                      (BaseDir,name,'\System\')CopyAll Source,'System\'
                  :EndIf
                  :If ⎕NEXISTS BaseDir,name,'/Working/',name,'/Config/config.dcfg'
                      x←3 ⎕MKDIR Target,'Config\' ⍝ Create new one
                      (BaseDir,name,'/Working/',name,'/Config/')CopyAll Source,'/Config/'
                  :EndIf
                  :If ⎕NEXISTS BaseDir,name,'\Images\'
                      x←3 ⎕MKDIR Target,'Images\'  
                      (BaseDir,name,'\Images\')CopyAll Source,'Images\'
                  :EndIf
                  :If ⎕NEXISTS BaseDir,name,'\',DataDir
                      x←3 ⎕MKDIR Target,DataDir
                      (BaseDir,name,'\',DataDir)CopyAll Source,DataDir
                  :EndIf
     
                  ws←GetFiles BaseDir,name,'\Working\',name,'\UserCmds\*.*'
                  :For i :In ⍳≢ws
                      Target(⎕NCOPY⍠('Wildcard' 0)('IfExists' 'Replace'))BaseDir,name,'\Working\',name,'\UserCmds\',i⊃ws
                  :EndFor
                  :For j :In ⍳≢types←'*.dcf' '*.mjh' '*.dws'
                      ws←GetFiles BaseDir,name,'\Working\',name,'\',j⊃types
                      :For i :In ⍳≢ws
                          Target(⎕NCOPY⍠('Wildcard' 0)('IfExists' 'Replace'))BaseDir,name,'\Working\',name,'\',i⊃ws
                      :EndFor
                  :EndFor   
                  :If ⎕NEXISTS BaseDir,name,'\User\'
                      x←3 ⎕MKDIR Target,'User\' ⍝ Outputput base directory
                      bd←BaseDir,name,'\User\'
                      ws←GetDirs bd,'*.lws'
                      :For i :In ⍳≢ws
               ⍝           Out ⎕SE.UCMD'BuildWS ',(bd,i⊃ws),' ',Target,'User\',(¯4↓i⊃ws),' -Version=',(⍕APLVersion),' ',(debug/'-overridelock'),' ',(profile/'-profile'),' '  
                          Out ⎕SE.UCMD'BuildWS ',(bd,i⊃ws),' ',Target,'User\',(¯4↓i⊃ws),' -Version=',(⍕APLVersion),' -overridelock ',(profile/'-profile'),' '
                      :EndFor
                  :EndIf 
                  :If ⎕NEXISTS bd←BaseDir,name,'\Input\Workspaces\'
                      ⍝ Build worspace like GlobalServer.dws, ClientServer.dws, APLProcess.dws, etc.
                      x←3 ⎕MKDIR Target,name,'\' ⍝ Outputput base directory
                      ws←GetDirs bd,'*.lws'
                      :For i :In ⍳≢ws
                          Out ⎕SE.UCMD'BuildWS ',(bd,i⊃ws),' ',(Target,name,'\',¯4↓i⊃ws),' -Version=',(⍕APLVersion),' ',(debug/'-overridelock'),' ',(profile/'-profile'),' '
                      :EndFor 
                  :endif    
                  :If ⎕NEXISTS bd←BaseDir,name,'\Working\',name,'\Workspaces\' 
                       ws←GetDirs bd,'*.lws'
                       :For i :In ⍳≢ws
                          Out ⎕SE.UCMD'BuildWS ',(bd,i⊃ws),' ',(Target,name,'\',¯4↓i⊃ws),' -Version=',(⍕APLVersion),' ',(debug/'-overridelock'),' ',(profile/'-profile'),' '
                       :EndFor 
                  :EndIf
                  Target(⎕NCOPY⍠('IfExists' 'Replace'))WSDir,'Jarvis.dyalog'
                  ws←GetFiles bd,'*.dws'
                  :For i :In ⍳≢ws
                      (Target,'User\')(⎕NCOPY⍠('Wildcard' 0)('IfExists' 'Replace'))bd,i⊃ws
                  :EndFor
                  ProcessIndex name Source ⍝ Puts apps back into app-cshtml5 wait CSHTML5.com fix
              ⍝ Process Index.min.html as well
                  1 ProcessIndex name Source ⍝ Puts apps back into app-cshtml5 wait CSHTML5.com fix
                  Source CopyAll Target  
               
                  component←'\app-cshtml5\res\QWC\'
                  dir←⊃,/1 ⎕nparts Target,component
                  :if ~⎕nexists y←⊃,/1 ⎕nparts dir,'/user'
                      x←3 ⎕MKDIR y              ⍝ Output resources User directory
                  :endif
                  :if ~⎕nexists y←⊃,/1 ⎕nparts dir,'/user/images'
                      x←3 ⎕MKDIR y              ⍝ Output resources User directory
                  :endif

                  :If docker
                      (WSDir,'NGINX/')CopyAll Target,'NGINX/'
                  :EndIf
                  :If edition≠'E'
                      EraseFile Target,name,'\GlobalServer.dws'
                  :EndIf
                  :If edition≠'H'
                      EraseFile Target,name,'\ClientServer.dws'
                  :EndIf
                  debug BuildDebug Target
                ⍝  '* Output copied to ',OldTarget
                  '* Output copied to ',Target
                  :If 0≠≢outputdir←'MJHOutputDir'qPickSafe MJHProperties
                      outputdir,←(~'\/'∊⍨¯1↑outputdir)↑'/'
                      ((outputdir='/')/outputdir)←'\'
                      EraseDir outputdir
                      x←3 ⎕MKDIR outputdir
                ⍝      OldTarget CopyAll outputdir
                      Target CopyAll outputdir
                  ⍝    '* Files copied from ',OldTarget,' to ',outputdir,' successful'
                      '* Files copied from ',Target,' to ',outputdir,' successful'
                  :EndIf
                  :If 0≠≢appdir←'MJHAppDir'qPickSafe MJHProperties
                      appdir,←(~'\/'∊⍨¯1↑appdir)↑'/'
                      ((appdir='/')/appdir)←'\'
                      EraseDir appdir
                      :Trap 0 ⋄ x←3 ⎕MKDIR appdir
                      :Else ⋄ x←3 ⎕MKDIR appdir
                      :EndTrap
         ⍝             OldTarget CopyAll appdir
                      Target CopyAll appdir
           ⍝           '* Application files copied from ',OldTarget,' to ',appdir,' successful'
                      '* Application files copied from ',Target,' to ',appdir,' successful'
                  :EndIf
                  :If ~keep∨debug
                      EraseDir BaseDir,name,'\Working\'
                  :EndIf
                  r←'* Compilation succeeded.'
              :Else
                  #.LogTxt←1↓⊃,/(⊂⎕UCS 13),¨r~⊂''
                  r←'?? Compilation FAILED !! - See #.LogTxt for details'
              :EndIf
          :EndIf
      :EndIf
    ∇

    ∇ BuildStartUp;a;startws;line
⍝ All in BaseDir,Name,'\Working\',Name,'\'
      a←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\StartUp.lws\.defn'
      (1⊃a),←(⍕¨'Version 17.1'('lock'(debug=0))('License'license)('⎕LX' '#.MJH_WS.RunQuadLX'))
      a ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\StartUp.lws\.defn'
      :If edition≠'E'
          EraseDir BaseDir,name,'\Working\',name,'\StartUp.lws\MJH_WS\GS\'
          '⎕⎕⎕ Global Server support removed ⎕⎕⎕'
      :EndIf
      '* Written ',(BaseDir,name,'\Working\',name,'\StartUp.lws\.defn'),', prior to creating StartUp.dws'
      startws←BaseDir,name,'\Working\',name,'\StartUp.lws'
      '* ',line←'BuildWS ',startws,' ',BaseDir,name,'\Working\',name,'\startup -Version=',(⍕APLVersion),' ',(debug/'-overridelock'),' ',(profile/'-profile'),' '
      Out ⎕SE.UCMD line
      EraseDir startws
    ∇

    ∇ {min}ProcessIndex(name Source);async;dosplash;findin;company;template;e;lfontsize;mfontsize;sfontsize;fna;fn;size;index;a;i;b;c;j;d;k;newdir;l;file;title;hi;bi;js;ti;f;fid;ind;libdir;m
      :If 900⌶0 ⋄ min←0
      :EndIf
      findin←{⍸∨/¨(Upper ⍺)∘⍷¨rtb¨rlb¨Upper ⍵}
      :If 0=≢' '~⍨title←'MJHTitle'qPickSafe MJHProperties ⋄ title←''
      :EndIf
      async←'MJHAsync'qPickSafe MJHProperties
      :If 0=≢' '~⍨company←'MJHCompany'qPickSafe MJHProperties ⋄ title←''
      :EndIf
      fn←0⍴⊂''
      dosplash←''
      :If ⎕NEXISTS BaseDir,name,'\Input\Images\splashscreen.png'
          dosplash←'splashscreen.png'
      :EndIf
      :If ⎕NEXISTS BaseDir,name,'\Input\Images\splashscreen.jpg'
          dosplash←'splashscreen.jpg'
      :EndIf
      :If 0≠≢dosplash
          lfontsize mfontsize sfontsize←36 28 24
          fn←⊂'<div id="mjhsplashscreen" style="font-family: APL385" >'
          fna←'<img src=''app-cshtml5/res/',name,'/images/',dosplash,''' alt=''',name,''''
          fna,←' style="display:block;position: absolute; z-index: 1000;'
          fna,←'top: 20%; left: 50%; transform: translate(-50%, -50%);" >'
          fn,←⊂fna
          fna←'<p style="display:block;position: absolute; z-index: 1000;'
          fna,←'top: 35%; left: 0%; transform: translate(0%, -50%);'
          fna,←'width: 100%;text-align: center;color: black; font-size: ',(⍕lfontsize),'px;font-weight: 700;"'
          fna,←'>',title,'</p>'
          fn,←⊂fna
          fna←'<p style="display:block;position: absolute; z-index: 1000;'
          fna,←'top: 45%; left: 0%; transform: translate(0%, -50%);'
          fna,←'width: 100%;text-align: center;color: red; font-size: ',(⍕mfontsize),'px;font-weight: 600;"'
          fna,←'>',release,'</p>'
          fn,←⊂fna
          fna←'<p style="display:block;position: absolute; z-index: 1000;'
          fna,←'top: 80%; left: 0%; transform: translate(0%, -50%);'
          fna,←'width: 100%;text-align: center;color: black; font-size: ',(⍕sfontsize),'px;font-weight: 500;"'
          fna,←'>',company,'</p>'
          fn,←⊂fna
          fn,←⊂'</div>'
      :EndIf
      index←⎕NGET 1,⍨⊂file←Source,'Index.',(min/'min.'),'html'                                                           ⍝ Start up Index.html/Index.min.html
      a←1⊃index
 ⍝ Put the app back - beig fixed by CSHTML5
      3 ⎕MKDIR newdir←Source,'app-cshtml5/app/'
      :If async
          b←'<!-- TTILE'findin a
          e←⊆'<script>'
          e,←⊆'mjh_filesloaded = {value: 1, total:1};'
          e,←⊆'function mjh_AddFiles(){ mjh_filesloaded.value +=1;'
          e,←⊆'if (mjh_filesloaded.page && mjh_filesloaded.page.filesReady && mjh_filesloaded.value === mjh_filesloaded.total) {var x = mjh_filesloaded.page.filesReady.trySetResult(true);}}'
          e,←⊆'</script>'
          a←((b-1)↑a),e,(b-1)↓a
      :EndIf
      b←'<!-- STYLESHEETS'findin a
      c←'<!-- JAVASCRIPT LIBRARIES'findin a
      ind←b+⍳c-b
      ind/⍨←0≠≢¨a[ind]~¨' '
      :For j :In ind
          d←j⊃a
          :If '='∊d                                                                                                      ⍝ File to move
              k←¯2+d⍳'>'   ⍝ Locate h of href
              l←¯1+d⍳'?'
              :If async
                  (j⊃a)←' media="print" onload="this.media=''all''" />',⍨k↑d
              :EndIf
          :EndIf
      :EndFor
      e←0⍴⊂''
      :If async∧0≠≢EJ1Details
          e,←⊂'<link href="app-cshtml5/res/',name,'/themes/startup1/material/ej.web.all.min.css" rel="stylesheet" type="text/css"',(async/' media="print" onload="this.media=''all''"'),' />'
      :EndIf
      :If async∧0≠≢EJ2Details
          e,←⊆'<link href="app-cshtml5/res/',name,'/themes/startup2/material.min.css" rel="stylesheet" type="text/css"',(async/' media="print" onload="this.media=''all''"'),' />'
      :EndIf
      f←GetFiles Source,'app-cshtml5/res/',name,'/mjhcustom/*.css'
      e,←(⊂'<link href="app-cshtml5/res/',name,'/mjhcustom/'),¨f,¨⊂'" rel="stylesheet" type="text/css"',(async/' media="print" onload="this.media=''all''"'),' />'
     
      f←GetFiles Source,'app-cshtml5/res/',name,'/scrollbars/*.min.css'
      e,←(⊂'<link href="app-cshtml5/res/',name,'/scrollbars/'),¨f,¨⊂'" rel="stylesheet" type="text/css"',(async/' media="print" onload="this.media=''all''"'),' />'
      a←((c-1)↑a),e,(c-1)↓a
     
      b←'<!-- APPLICATION FILES'findin a
      c←'<!--RESX FILES'findin a
      :For j :In b+⍳c-b
          d←j⊃a
          :If '='∊d                                                                                                      ⍝ File to move
              k←d⍳'"'
              l←¯1+d⍳'?'
              newdir(⎕NMOVE⍠('Wildcard' 0)('RenameOnly' 0))Source,k↓l↑d
              (j⊃a)←'<script ',(async/'defer '),'src="app-cshtml5/app/',k↓d
          :EndIf
      :EndFor
     
      :If async
          c←'<!--RESX FILES'findin a
          b←'<div id="cshtml5-root"'findin a
          ind←c+⍳b-c
          ind/⍨←0≠≢¨a[ind]~¨' '
          d←'<script src='findin a[ind]
          ind←ind[d]
          :For j :In ind
              d←j⊃a
              :If '='∊d                                                                                                      ⍝ File to move
                  k←d⍳'"'
                  l←¯1+d⍳'?'
                  (j⊃a)←'<script ',(async/'defer '),'src="',k↓d
              :EndIf
          :EndFor
      :EndIf
  ⍝ CDN - didnt render EJ1 Spreadsheet - check order
⍝ e,←⊂'<link href=" http://cdn.syncfusion.com/16.1.0.24/js/web/flat-azure/ej.web.all.compatibility.min.css " rel="stylesheet" type="text/css" />'
⍝ e,←⊂'<!-- Essential JS 2 material theme -->'
⍝ e,←⊂'<link href="https://cdn.syncfusion.com/ej2/styles/compatibility/material.css" rel="stylesheet" type="text/css" />'
⍝ e,←⊂'<!-- Essential JS 1 scripts -->'
⍝ e,←⊂'<script src="https://cdn.syncfusion.com/js/assets/external/jquery-1.10.2.min.js" type="text/javascript"></script>'
⍝ e,←⊂'<script src="https://cdn.syncfusion.com/js/assets/external/jquery.easing.1.3.min.js" type="text/javascript"></script>'
⍝ e,←⊂'<script src=" https://cdn.syncfusion.com/16.1.0.24/js/web/ej.web.all.min.js" type="text/javascript"></script>'
⍝ e,←⊂'<!-- Essential JS 2 script -->'
⍝ e,←⊂'<script src="https://cdn.syncfusion.com/ej2/dist/ej2.min.js" type="text/javascript"></script>'
⍝ e,←⊂'<script src="https://cdn.syncfusion.com/18.3.0.35/js/web/ej.web.all.min.js" type="text/javascript" />'
⍝ e,←⊂'<link rel="stylesheet" type="text/css" href="https://cdn.syncfusion.com/ej2/styles/compatibility/material.css" />'
⍝ e,←⊂'<link rel="stylesheet" type="text/css" href="https://cdn.syncfusion.com/ej2/material.css" />'
⍝ e,←⊂'<script src="https://cdn.syncfusion.com/ej2/dist/ej2.min.js" type="text/javascript"></script>'
      :If async∧0≠≢EJ2Details
          f←(≢Source)↓¨GetAllFiles Source,'app-cshtml5/res/',name,'/scripts/startup2'
          m←∨/¨'/ej2.'∘⍷¨f
          fid←(⍴m)⍴⊂''
          (m/fid)←⊂' onload="mjh_AddFiles()"'
          e←(⊂'<script',(async/' async')),¨' src="'∘,¨f,¨(⊂'"'),¨fid,¨⊂'></script>'
          b←'<!-- APPLICATION FILES'findin a
          a←(b↑a),(m/e),((~m)/e),b↓a
      :EndIf
      e←⊂'<script',(async/' async'),' src="https://unpkg.com/peerjs@1.3.1/dist/peerjs.min.js"></script>'
      :If async∧0≠≢EJ1Details
          e,←⊂'<script',(async/' defer'),' src="app-cshtml5/res/',name,'/scripts/startup1jq/jquery-3.4.1.min.js"></script>'
          e,←⊂'<script',(async/' defer'),' src="app-cshtml5/res/',name,'/scripts/startup1jq/jsrender.min.js"></script>'
          e,←⊂'<script',(async/' defer'),' src="app-cshtml5/res/',name,'/scripts/startup1/ej.web.all.min.js"></script>'
      :EndIf
    ⍝  :If (0≠≢EJ1Details)∧0≠≢EJ2Details
    ⍝  :if ~async
    ⍝       e,←⊂'<script>'
    ⍝       e,←⊂'//Extend ej namespace with Syncfusion'
    ⍝       e,←⊂'$.extend(ej, Syncfusion)'
    ⍝       e,←⊂'</script>'
    ⍝  :endif
    ⍝  :EndIf
     
      f←GetFiles Source,'app-cshtml5/res/',name,'/mjhcustom/*.js'
      e,←(⊂'<script',(async/' async'),' src="app-cshtml5/res/',name,'/mjhcustom/'),¨f,¨⊂'"></script>'
     
      f←GetFiles Source,'app-cshtml5/res/',name,'/scrollbars/*.min.js'
      e,←(⊂'<script',(async/' async'),' src="app-cshtml5/res/',name,'/scrollbars/'),¨f,¨⊂'"></script>'
     
      a←(c↑a),e,c↓a
      b←'<!-- TTILE'findin a
      a←(b↑a),(⊂'<link rel="shortcut icon" href="app-cshtml5/res/',name,'/images/favicon.ico" type="image/x-icon" />'),b↓a
     
      js←'<!-- JAVASCRIPT LIBRARIES -->'findin a
      hi←'</HEAD>'findin a
     
      bi←'<BODY>'findin a
     
      template←⊆'<script id="menuTemplate" type="text/x-template">'
      template,←⊆'${if(url)}'
      template,←⊆'<div style="text-align: left;"><img src="${url}.png" width="12" />${text}</div>'
      template,←⊆'${else}'
      template,←⊆'<div style="padding-left: 12px;" >${text}</div>'
      template,←⊆'${/if}' '</script>'
     
      a←((js-1)↑a),'</head>' '<body>',template,fn,((js-1)↓(hi-1)↑a),bi↓a
      :If async
          a←{⍵↓⍨+/∧\' '=⍵}¨a
          c←'<script src='
          c←⍸c∘≡¨(≢c)↑¨a
          :For j :In c
              (j⊃a)←'<script async',7↓j⊃a
          :EndFor
      :EndIf
      e←0⍴⊂''
      b←'<!-- PREVENT THIS FILE FROM BEING CACHED'findin a
      d←⊂'<link rel="preload" href="app-cshtml5/res/QWC/images/',dosplash,'" as="image">'
      a←(b↑a),d,b↓a
      b←'<!-- STYLESHEETS'findin a
      c←'<link href='findin a
      d←a[c]
     
      a[c]←⊂''
      a←(b↑a),d,b↓a
      a←a←{W←⍵↓⍨+/∧\' '=⍵ ⋄ W↓⍨-+/∧\⌽' '=W}¨a
      a~←⊂''
      b←'.css'findin a
      c←5+⍸¨'href="'∘⍷¨a[b]
      d←c+¯1+(c↓¨a[b])⍳¨'"'
      f←c↓¨d↑¨a[b]
      f←'<link rel="preload" href="'∘,¨f,¨⊂'" as="style" onload="this.rel=''stylesheet''">'
      m←1+(⍳⍴a)∊b
      a←m/a
      a[b+¯1+⍳+/m=2]←f
      b←'<img'findin a
      a[b]←'<img '∘,¨4↓¨a[b]
      :If async
          b←'<!-- APPLICATION FILES'findin a
          c←¯1+'<div id="cshtml5-root"'findin a
          ind←(b-1)+⍳1+c-b
          d←a[ind]
          a/⍨←~ind∊⍨⍳⍴a
          b←'<!-- TTILE'findin a
          a←((b-1)↑a),d,(b-1)↓a
     
          b←'<!-- JAVASCRIPT'findin a
          c←¯1+'<div id="cshtml5-root"'findin a
          ind←(b-1)+⍳1+c-b
          d←a[ind]
          a/⍨←~ind∊⍨⍳⍴a
          b←'<!-- TTILE'findin a
          a←((b-1)↑a),d,(b-1)↓a
      :EndIf
      (1⊃index)←a
      index ⎕NPUT 1,⍨⊂file
    ∇

    ∇ BuildDirStructure Name
      3 ⎕MKDIR BaseDir,Name,'\Input\Images\'
      3 ⎕MKDIR BaseDir,Name,'\Output\'
    ∇

    ∇ res←{args}BuildProperties Name;sf;m;n;Namespace
⍝ Name ←→ Project name
⍝
      :If 900⌶0 ⋄ args←0⍴⊂''
      :EndIf
      res←args GetProperties BaseDir Name'Properties'
      res,¨←(⊂,⊂'Namespace'),⊂,⊂'Name'qPickSafe res
      res,¨←(⊂,⊂'Name'),⊂,⊂'Namespace'qPickSafe res
      res,¨←(⊂'Name' 'Namespace'),⊂2⍴⊂Name
      res,¨←(⊂'Connection' 'ConnectionType'),⊂':' 'Direct'
      res/¨⍨←⊂×≢¨1⊃res
      res/¨⍨←⊂((1⊃res)⍳1⊃res)=⍳≢1⊃res
      Name←'Name'qPickSafe res
      Namespace←'Namespace'qPickSafe res
      sf←('BaseDir' 'WSDir')(BaseDir WSDir)
      sf,¨←('DLL' 'Namespace')(Name Namespace)
      sf,¨←(⊂'Title')(,⊂Name,' System')
      sf,¨←('Globals' 'Description' 'Culture' 'Config' 'Company' 'Trademark')(6⍴⊂'')
      sf,¨←('Company' 'Product')(2⍴'MJH Software Services Ltd.'(Name,' Product'))
      sf,¨←('Copyright' 'Version' 'FileVersion')('MJH @2017' '1.0.0.0' '1.0.0.0')
      sf,¨⍨←res
      sf/¨⍨←⊂{(⍳≢⍵)=⍵⍳⍵}1⊃sf
      (1⊃sf),¨⍨←⊂'MJH'
      MJHProperties←sf
     ⍝ (2⊃MJHProperties)←replacetext¨2⊃MJHProperties
     ⍝ (2⊃res)←replacetext¨2⊃res
      (2⊃MJHProperties)←replacetext 2⊃MJHProperties
      (2⊃res)←replacetext 2⊃res
    ∇

    ∇ res←BuildXamlEvents dir;files;i;a;b;j;c;m;d;k;n;no;ev;handlers;left;apl;l;cb;ns;name;fn;handler;type;cs;args;p;fna;add;csdata;adata;pre;post;z;delim
      res←''
      dir,←(~'\/'∊⍨¯1↑dir)/'\'
      files←GetFiles dir,'*.xaml.cs'
      no←0
      :For i :In ⍳⍴files
          fn←handlers←0⍴⊂''
          adata←⎕NGET 1,⍨⊂dir,¯3↓i⊃files           ⍝ Xaml file
          a←1⊃adata
          csdata←⎕NGET 1,⍨⊂dir,i⊃files           ⍝ Xaml.cs file
          cs←1⊃csdata
          :Trap 0
              b←⎕XML∊a
          :Else
              res←'? Invalid Xaml structure in ',dir,¯3↓i⊃files
              :Return
          :EndTrap
          :For j :In ⍸0≠≢¨b[;4]
              c←⊃b[j;4]
              type←∊b[j;2]
              d←'{apl:Event '
              :If ∨/m←((≢d)↑¨c[;2])≡¨⊂d
                  d←'x:Name '
                  :If ∨/n←d∘≡¨(≢d)↑¨c[;1]
                      name←∊n/c[;2]
                  :Else
                      d←'Name '
                      n←d∘≡¨(≢d)↑¨c[;1]
                      :If ∨/n
                          name←∊n/c[;2]
                      :Else
                          name←'MJHCtl',⍕no
                          c⍪←1 2⍴'x:Name'name
                          no+←1
                      :EndIf
                  :EndIf
                  :For k :In ⍸m
                      handler←'RunAPL',⍕no
                      no+←1
                      d←≢'{apl:Event '
                      apl←d↓∊c[k;2]
                      apl←(apl≠',')⊂apl
                      :If ~'='∊1⊃apl ⋄ (1⊃apl),⍨←'CB='
                      :EndIf
                      apl←⊃,/(apl≠'=')⊆¨apl
                      :If 0≠2|≢apl
                          '? ',c[k;1],'=',c[k;2],'} has incorrect format'
                          :Continue
                      :EndIf
                      apl←((0.5×≢apl),2)⍴apl
                      apl[;1]←Upper apl[;1]
                      apl[;2]←{(-+/∧\⌽⍵∊' }')↓⍵}¨apl[;2]
                      (cb left ns pre post args)←(apl[;2],⊂'')[apl[;1]⍳'CB' 'LEFT' 'NS' 'PRE' 'POST' 'ARGS']
                      ev←∊c[k;1]
                      c[k;2]←⊂handler
                      :If 0=≢args
                          fn,←⊂'public void ',handler,'(object sender,RoutedEventArgs e){'
                      :Else
                          fn,←⊂'public void ',handler,'(object sender,',args,' e){'
                      :EndIf
                      fn,←⊂'Boolean AllReady = (Boolean) Application.Current.Resources["AllReady"];'
                      fn,←⊂'if (AllReady) {'
                      fn,←⊂'string eventname = "',ev,'";'
                      fn,←⊂'string objectname = "',name,'";'
                      fn,←⊂'string left = "',left,'";'
                      fn,←⊂'string ns = "',ns,'";'
                      fn,←⊂'string handler = "',cb,'";'
                      fn,←⊂'string args = "";'
                      delim←'[mjh]'
                      :Select args
                      :Case 'TappedRoutedEventArgs'
                          fn,←⊂'string position = e.GetCurrentPoint(this).Position.ToString();'
                          fn,←⊂'args = args + "position" + "',delim,'" + position;'
                      :Case 'RightTappedRoutedEventArgs'
                          fn,←⊂'string position = e.GetCurrentPoint(this).Position.ToString();'
                          fn,←⊂'args = args + "position" + "',delim,'" + position;'
                      :EndSelect
                      fn,←⊂'TransferString xstring=new TransferString();'
                      fn,←⊂type,' obj = (',type,') sender;'
                      fn,←⊂'xstring.Class="',ev,'";'
                      fn,←⊂'xstring.Type="Event";'
                      fn,←⊂'xstring.Name=(String) obj.Name;'
                      fn,←⊂'xstring.Extras=args;'
                      fn,←⊂'xstring.Data = "',cb,'";'
                      fn,←⊂'xstring.Args = "',left,'";'
                      fn,←⊂'string ds = TD.FromTransferString(xstring);'
                      fn,←⊂'CSHTML5.Extensions.WebSockets.WebSocket webSocket = (CSHTML5.Extensions.WebSockets.WebSocket) Application.Current.Resources["WebSocket"];'
                      fn,←⊂'webSocket.Send(ds);'
                      fn,←⊂'} '
                      fn,←⊂'} '
                  :EndFor
              :EndIf
              b[j;4]←⊂c
          :EndFor
          (1⊃adata)←⎕XML b
          adata ⎕NPUT 1,⍨⊂dir,¯3↓i⊃files
          cs~←⊂''
          cs←(¯2↓cs),fn,⊂'}}'
          (1⊃csdata)←cs
          csdata ⎕NPUT 1,⍨⊂dir,i⊃files
      :EndFor
    ∇

    ∇ r←ub UpdateProfile(text bool);i;j;x;⎕IO;⎕ML;end
⍝ ub ←→ Upper no-space version of data
⍝ ra ←→ text bool
⍝       text = text being searched for
⍝       bool = 1 or 0 to set to range
⍝
      ⎕IO ⎕ML←1 3
      text←Upper text
      :If text≡'#ELSE' ⋄ end←,⊂'#ENDIF'
      :Else ⋄ end←'#ELSE' '#ENDIF'
      :EndIf
 ⍝ Start of range
      i←⍸,⊃,/((≢text)↑¨ub)∊⊂text
 ⍝ End of range
      j←⍬
      :For x :In ⍳≢end
          j,←⍸,⊃,/((≢x⊃end)↑¨ub)∊end[x]
      :EndFor
      j←j[⍋j]
      j←j[(0,j)⍸i]
      r←(≢ub)⍴1
      :For x :In ⍳≢i
          r[(i[x]-1)+⍳j[x]-i[x]]←bool
      :EndFor
    ∇

    ∇ b←b UpdateSingle text;ub;d;x;m;i;a;b;c;d;e;f;split
⍝ Updates a Single for if else
⍝ text ←→ 'IF(' 'ELSE ELSEIF( FOR(
⍝ b    ←→ text from file sv 1 element per row
⍝
      ub←Upper b~¨⊂' '
      d←⍸,((≢text)↑¨ub~¨⊂' ')∊⊂text
      :For i :In ⌽d
          :If '{'≠1↑(i+1)⊃b
              x←i⊃b
              m←0=2|+\''''=x
              m∧←0=2|+\'"'=x
              a←m\m/x
              :If '('=¯1↑text
                  c←¯1+a⍳'('
                  a←c↓a
                  f←(+\a='(')-+\a=')'
                  f←f⍳0
                  a←(c+f)↑x
                  x←(c+f)↓x
                  x←rtb x
                  :If ';'≠¯1↑x
                      x,←' ',(i+1)⊃b
                      ((i+1)⊃b)←''
                  :EndIf
              :Else
                  c←¯1+a⍳' '
                  a←c↑x
                  x←c↓x
                  x←rtb x
                  :If ';'≠¯1↑x
                      x,←' ',(i+1)⊃b
                      ((i+1)⊃b)←''
                  :EndIf
              :EndIf
              a←⊂a
              x←⊂x
              b←((i-1)↑b),a,(⊂,'{'),x,(⊂,'}'),i↓b
          :EndIf
      :EndFor
    ∇

    ∇ AddProfile dir;flg;l;y;b;a;c;d;e;m;f;⎕IO;⎕ML;i;z;types;names;methods;namespace;ub;n;dirn;header;class;cn;smn;emn;line;x;z;file;files;j;ignored;k;ex
      ⎕IO ⎕ML←1 3
      dir,←(~∨/'/\'∊¯1↑dir)↑'/'
      :For i :In ⍳≢dirn←GetDirs dir
          AddProfile dir,(i⊃dirn),'/'
      :EndFor
      :If 0≠≢files←GetFiles dir,'*.cs'
          :For file :In files
              :If (⊂Upper file)∊ExcludedFilesProfile
                  :Continue
              :EndIf
     
              file←dir,file
              a←⎕NGET file 1
              b←1⊃a
              b←rlb¨rtb¨b
              b←(-+/¨∨\¨(⊂'//')⍷¨b)↓¨b
              b←b,¨⍨⊂⎕UCS 13
              m←0=2|¨+\¨(⊂'''')=¨b
              m∧←0=2|¨+\¨(⊂'"')=¨b
       ⍝ n←'FOR'∘≡¨Upper 3↑¨b
       ⍝ (n/m)←(n/m)∧(n/b)≠¨⊂';'
              b←⊃,/b
              m←⊃,/m
       ⍝ b←(+\m∧b∊'{};',⎕ucs 13)⊆b
              b←(+\m∧b∊'{}',⎕UCS 13)⊆b
              b~¨←⊂⎕UCS 13
              b←rlb¨rtb¨b
              b~←⊂''
        ⍝c←↑¨b
        ⍝d←c=';'
        ⍝b←d↓¨b
        ⍝d←⍸1↓d,0
       ⍝ b[d]←b[d],¨⊂';'
              ub←Upper b~¨⊂' '
              m←(≢ub)⍴1
              m∧←ub UpdateProfile'#IFBRIDGE' 1
              m∧←ub UpdateProfile'#IFBRIDGE' 0
              m∧←ub UpdateProfile'#ELSE' 0
              i←⍸,⊃,/((≢e)↑¨ub)∊⊂e←'#IFBRIDGE'
              b[i]←(≢e)↓¨b[i]
              i←⍸,⊃,/((≢e)↑¨ub)∊⊂e←'#IF!BRIDGE'
              b[i]←(≢e)↓¨b[i]
              i←⍸,⊃,/((≢e)↑¨ub)∊⊂e←'#ELSE'
              b[i]←(≢e)↓¨b[i]
              i←⍸,⊃,/((≢e)↑¨ub)∊⊂e←'#ENDIF'
              b[i]←(≢e)↓¨b[i]
              b←m/b
              b←rlb¨rtb¨b
              b~←⊂''
              ub←Upper b
        ⍝ remove all comments and blank lines
        ⍝ Check no single lines with for
              b←b UpdateSingle'FOR('
              b←b UpdateSingle'IF('
              b←b UpdateSingle'ELSEIF('
              b←b UpdateSingle'ELSE'
     
        ⍝ Now all single for if else lines protected by {}
              c←↑¨b
              types←(+\c='{')-+\c='}'   ⍝ Get blocks
              ignored←(types=2)∧1⌽types=3
              ignored←(+\ignored)∊⍸~'('∘∊¨ignored∘/b
              types←(+\c='{')-+\c='}'   ⍝ Get blocks
              (ignored/types)←0
              :If 0∧.=types
                  :Continue
              :EndIf
        ⍝ types
        ⍝ 0  = non-timed lines
        ⍝ 1  = Namespace
        ⍝ 2  = Class
        ⍝ 3  = Method
        ⍝ 3+ = Groups of method lines, 1st 3 is method name
        ⍝
        ⍝ namespace at 0 followed by 1
              :If 1≠≢namespace←⍸,(types=0)∧1⌽types=1
              :OrIf 'NAMESPACE'≢Upper 1⊃namespace←' '(≠⊆⊢)∊b[⍬⍴namespace]
                  :Continue
              :Else
                  namespace←2⊃namespace
              :EndIf
     
              b←rlb¨rtb¨b
              m←~b∊⊂''
              b←m/b
              types←m/types
              ub←Upper b
     
        ⍝ classes at 1 followed by 2
              cn←⍸,(types=1)∧1⌽types∊2 0
              class←⌽¨b[cn]
              class←rlb¨((class)⍳¨⊂':')↓¨class
              class←⌽¨(¯1+class⍳¨⊂' ')↑¨class
        ⍝ methods at 2 followed by 3  to the next 3 followed by 2
              smn←⍸,(types=2)∧1⌽types=3    ⍝ start method
              emn←⍸,(types=3)∧1⌽types=2    ⍝ end method
              methods←b[smn]
              ex←Upper'ForEach(' 'lock(' 'else' 'if(' 'for(' 'try' 'catch'
              :For i :In ⌽⍳≢smn
                  :For j :In x←⌽(smn[i]+1)+⍳0⌈emn[i]-smn[i]+1
                      z←cn⍸j
                      flg←'{}'∊⍨1↑j⊃b,⊂''
                      f←Upper(j⊃b)~' {}'
                      flg∨←'RETURN'≡6↑Upper f
     
                      :If ~flg
                          :For k :In ⍳≢ex
                              e←k⊃ex
                              flg←e≡Upper(≢e)↑f
                              :If flg ⋄ :Leave
                              :EndIf
                          :EndFor
                      :EndIf
                      flg←~flg
                      :If 'LOG'≢Upper 3↑i⊃methods
                      :AndIf flg
                          :If j=914
                          :EndIf
                          line←'APL.log("',(⍕j),' ',namespace,'.',(z⊃class),'.',(i⊃methods),'"); // ',⍕j
                          b[j]←⊂(j⊃b),'     // ',⍕j
                          b←(j↑b),(⊂line),j↓b
                      :EndIf
                  :EndFor
              :EndFor
              (1⊃a)←b
              a ⎕NPUT file 1
          :EndFor
      :EndIf
    ∇

    ∇ r←{la}GetFileConfig file;a;spaces;bad;cols
 ⍝ Gets config info from file
 ⍝ file ←→ BaseDir,name,'\Input\NamespacesIncluded.txt'
 ⍝ r    ←→ Nested matrix, 1 row per config details
 ⍝         Width determined by row 1
 ⍝ la   ←→ Determines whether // entries are used as bad    (la=0)
 ⍝         or             non // entries are used as good   (la=1) default
 ⍝
      r←0⍴⊂'' ⋄ cols←6
      :Trap 0
          :If 900⌶0 ⋄ la←1
          :EndIf
          bad←(,la)≡,0
          spaces←⎕UCS 32 9
          :If 0≠≢a←1⊃⎕NGET 1,⍨⊂file
              a←(bad=∨\¨a⍷¨⍨⊂'//')/¨a
              :If 0≠≢(a~¨⊂spaces)~⊂''
                  a←⊃,/a,¨' '
                  a←(~a∊spaces)⊆a
                  r←((⌊cols÷⍨⍴a),cols)⍴a
                  :If bad
                      r[;1]←2↓¨r[;1]
                  :EndIf
              :EndIf
          :EndIf
      :EndTrap
    ∇

    ∇ CopyControls;name;a;CClass;APLClass;dir;guid;i
      :Return
      a←GetFileConfig BaseDir,Name,'\Input\NamespacesIncluded.txt'
      a←(~a[;1]∊⊂'Main')⌿a
      :For i :In ⍳≢a
          CClass APLClass dir guid←4↑a[i;]
          :If dir≢'""'
              3 ⎕MKDIR BaseDir,Name,'\Working\',dir,'\Properties\'
              (WSDir,dir,'\Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\',dir,'\Properties\'
              (WSDir,dir,'\')CopyAll BaseDir,Name,'\Working\',dir,'\'
          :EndIf
      :EndFor
    ∇

    ∇ DeleteControls name;a;CClass;APLClass;dir;guid;i
      :Return
      :If 0≠≢a←0 GetFileConfig BaseDir,name,'\Input\NamespacesIncluded.txt'
      :AndIf 0≠≢a←(~a[;1]∊⊂'Main')⌿a
          :For i :In ⍳≢a
              CClass APLClass dir guid←4↑a[i;]
              :If CClass≢'""'
                  EraseFile BaseDir,name,'\Working\APLControls\',CClass,'.*'
              :EndIf
              :If APLClass≢'""'
                  EraseFile BaseDir,name,'\Working\DataBinding\',APLClass,'.*'
                  EraseFile BaseDir,name,'\Working\DataBinding\',APLClass,'_*.*'
              :EndIf
          :EndFor
      :EndIf
    ∇

    ∇ txt←qwc SetCorrectVersion txt;m;a
      txt←rlb¨txt
      a←':IF',⍕ver2+1
      m←(⊂a)∊⍨(≢a)↑¨Upper txt
      (m/txt)←(≢a)↓¨m/txt
      :If qwc
          a←':IFQWC'
          m←(⊂a)∊⍨(≢a)↑¨Upper txt
          (m/txt)←(≢a)↓¨m/txt
      :EndIf
      m←~(⊂':IF')∊⍨3↑¨Upper txt
      txt←m/txt
    ∇

    ∇ CopyFiles Name;ws;b;c;files;i;file;a;dir;d;dirs;sz;custom;m;n;bd;type;types;exts;t;adir;startws;x;debug;nugetpack;filesource;filetarget;e;f;proc;uc;s;ft;ed
⍝ Copy all files to the working directory
⍝ Name ←→ Project Name
⍝
      EraseDir BaseDir,Name,'\Working\'
      3 ⎕MKDIR BaseDir,Name,'\Working\User\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\Config\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\Images\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\scripts\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\themes\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\fonts\'
      3 ⎕MKDIR BaseDir,Name,'\Working\',Name,'\Properties\'
      (debug nugetpack)←'MJHDebug' 'MJHNuget'qPickSafe MJHProperties
      :If 0≠≢nugetpack
          3 ⎕MKDIR BaseDir,Name,'\Working\packages\',nugetpack,'\'
          (BaseDir,Name,'\Working\packages\',nugetpack,'\')(⎕NCOPY⍠('Wildcard' 1)('IfExists' 'Replace'))WSDir,'packages\',nugetpack,'\*'
      :EndIf
      3 ⎕MKDIR BaseDir,Name,'\Working\APLControls\Properties\'
      3 ⎕MKDIR BaseDir,Name,'\Working\APLExtension\Properties\'
      CopyControls
      3 ⎕MKDIR BaseDir,Name,'\Working\MJHSoftware.Common\Properties\'
      3 ⎕MKDIR BaseDir,Name,'\Working\DataBinding\Properties\'
      (WSDir,'Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\',Name,'\Properties\'
      (WSDir,'Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\DataBinding\Properties\'
      (WSDir,'APLControls\Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\APLControls\Properties\'
      (WSDir,'APLExtension\Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\APLExtension\Properties\'
      (WSDir,'DataBinding\Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\DataBinding\Properties\'
      (WSDir,'MJHSoftware.Common\Properties\AssemblyInfo.cs')replaceAll'AssemblyInfo.cs',⍨BaseDir,Name,'\Working\MJHSoftware.Common\Properties\'
      (WSDir,'MJHNamespace.sln')replaceAll'.sln',⍨Name,⍨BaseDir,Name,'\Working\'
      (WSDir,'App.xaml')replaceAll'App.xaml',⍨BaseDir,Name,'\Working\',Name,'\'
      (WSDir,'App.xaml.cs')replaceAll'App.xaml.cs',⍨BaseDir,Name,'\Working\',Name,'\'
      (WSDir,'MJHNamespace.csproj')replaceAll'.csproj',⍨Name,⍨BaseDir,Name,'\Working\',Name,'\'
      (WSDir,'MJHNamespace.csproj.user')replaceAll'.csproj.user',⍨Name,⍨BaseDir,Name,'\Working\',Name,'\'
      (BaseDir,Name,'\Input\')CopyInputFiles BaseDir,Name,'\Working\',Name,'\'
      AppDir←,Name,'\Input\'
      :If 0=≢DataDir
          :If 0=≢DataDir←'MJHDataDir'qPickSafe MJHProperties
              DataDir←'Data/'
          :EndIf
      :EndIf
      :If ':'≠1↓2↑DataDir
      :AndIf ~'\/'∊⍨1↑DataDir
          DataDir,⍨←BaseDir,Name,'\Input\'
      :EndIf
      :If 0=≢UserDir
          :If 0=≢UserDir←'MJHUserDir'qPickSafe MJHProperties
              UserDir←'User/'
          :EndIf
      :EndIf
      :If ':'≠1↓2↑UserDir
      :AndIf ~'\/'∊⍨1↑UserDir
          UserDir,⍨←BaseDir,Name,'\'
      :EndIf
     
      ws←GetDirs UserDir,'*.lws'
      :For i :In ⍳≢ws
⍝    ⎕se.UCMD 'BuildWS ',(UserDir,i⊃ws),' ',BaseDir,Name,'\Working\User\',(i⊃ws),' -Version=',(⍕APLVersion),' ',debug/'-overridelock'
          Out ⎕SE.UCMD'BuildWS ',(UserDir,i⊃ws),' ',BaseDir,Name,'\Working\User\',(i⊃ws),' -Version=',(⍕APLVersion),' -overridelock ',(profile/'-profile')
      :EndFor
      files←GetFiles UserDir,'*.*'
      :For i :In ⍳≢files
          x←(BaseDir,Name,'\Working\User\')(⎕NCOPY⍠('Wildcard' 0)('IfExists' 'Replace'))UserDir,i⊃files
      :EndFor
     
      :If 0=≢ConfigDir
          :If 0=≢ConfigDir←'MJHConfigDir'qPickSafe MJHProperties
              ConfigDir←'Config/'
          :EndIf
      :EndIf
      :If ':'≠1↓2↑ConfigDir
      :AndIf ~'\/'∊⍨1↑ConfigDir
          ConfigDir,⍨←BaseDir,Name,'\'
      :EndIf
     
      DataDir CopyAll BaseDir,Name,'\Working\Data\'
      ConfigDir CopyAll BaseDir,Name,'\Working\',Name,'\Config\'
     
      sz←⍴bd←BaseDir,Name,'\Input\Images\'
      files←GetAllFiles bd
      :For i :In ⍳≢files
          file←sz↓i⊃files
          (bd,file)CopyFile BaseDir,Name,'\Working\',Name,'\Images\',file
      :EndFor
      dirs←GetDirs WSDir
     
      :For dir :In (⊂''),⊆,dirs
          sz←⍴WSDir,dir,(0=≢dir)↓'\'
          types←'\Images\' '\scripts\' '\themes\' '\fonts\'
          exts←('png' 'ico')'js' 'css' 'woff'
          custom←GetAllFiles WSDir,dir,(0=≢dir)↓'\mjhcustom\'
          :For t :In ⍳≢types
              type←t⊃types
              files←GetAllFiles WSDir,dir,(0=≢dir)↓type
              m←(t⊃exts)GetTypes custom
              files,←m/custom
              :For i :In ⍳≢files
                  file←sz↓i⊃files
                  (WSDir,dir,('\'/⍨0≠≢dir),file)CopyFile BaseDir,Name,'\Working\',Name,'\',file
              :EndFor
          :EndFor
          types←'\scrollbars\' '\scrollbars\'
          exts←'js' 'css'
          custom←GetAllFiles WSDir,dir,(0=≢dir)↓'\scrollbars\'
          :For t :In ⍳≢types
              type←t⊃types
              files←GetAllFiles WSDir,dir,(0=≢dir)↓type
              m←(t⊃exts)GetTypes custom
              files,←m/custom
              :For i :In ⍳≢files
                  file←sz↓i⊃files
                  (WSDir,dir,('\'/⍨0≠≢dir),file)CopyFile BaseDir,Name,'\Working\',Name,'\',file
              :EndFor
          :EndFor
      :EndFor
      files←GetFiles BaseDir,Name,'\Input\*.*' 
      a←'_STYLE_OBJECT.CS'
      b←⍸,∨/¨a∘⍷¨Upper files
      proc←0⍴⊂''
      uc←{∪a↑¨⍨¯1+'_'⍳¨⍨a←⍵/⍨'_'∊¨⍵}GetFiles BaseDir,name,'\Input\*.txt'
      a←-≢a
      :For i :In b
          s←1⊃⎕NGET 1,⍨⊂'.txt',⍨¯3↓BaseDir,Name,'\Input\',¯7↓i⊃files
          s↓¨⍨←+/¨∧\¨' '=s
          s←{⍵⊆⍨~⍵∊', '}{7↓⍵⊃⍨1⍳⍨'Styles'∘≡¨6↑¨⍵}s
          :For ft :In s
              filesource←BaseDir,Name,'\Input\',i⊃files
              proc,←⊂i⊃files
              filetarget←(('_Style'⎕R ft)⍠'Regex' 0)⊢BaseDir,Name,'\Working\DataBinding\',i⊃files
              filesource CopyFile filetarget
              proc,←⊂⊂⊃,/1↓1 ⎕NPARTS filesource
              proc,←⊂⊃,/1↓1 ⎕NPARTS filetarget
              filesource←(('_Style'⎕R ft)⍠'Regex' 0)filesource
              proc,←⊂⊃,/1↓1 ⎕NPARTS filesource
              e←⎕NGET 1,⍨⊂filetarget  ⍝ use ⎕r on _Style
              ed←⊃,/¯2↑1⊃e
              ed←ed↓⍨-2++/∧\⌽ed=' '
              (1⊃e)←(¯2↓1⊃e),⊂ed
              :If ⎕NEXISTS filesource
                  f←⎕NGET 1,⍨⊂filesource
                  (1⊃e),←1⊃f
              :EndIf 
              (1⊃e),←⊂'}}'
              (1⊃e)←(('_Style'⎕R ft)⍠'Regex' 0)⊢1⊃e
              e ⎕NPUT 1,⍨⊂filetarget
          :EndFor
      :EndFor
      files~←proc
      a←'_OBJECT.CS'
      b←⍸,∨/¨a∘⍷¨Upper files
      a←-≢a
      :For i :In b
          filesource←(BaseDir,Name,'\Input\',i⊃files)
          proc,←⊂⊃,/1↓1 ⎕NPARTS filesource
          filetarget←'_Object.cs',⍨a↓BaseDir,Name,'\Working\DataBinding\',i⊃files  ⍝ ensure casing
          filesource CopyFile filetarget
          proc,←⊂⊃,/1↓1 ⎕NPARTS filesource
      :EndFor
      files~←proc
      :For i :In ⍳⍴files
          (BaseDir,Name,'\Input\',i⊃files)CopyFile BaseDir,Name,'\Working\',Name,'\',i⊃files
      :EndFor
      proc,←2⊃¨1 ⎕NPARTS¨files
      files←GetFiles BaseDir,'*.cs'      ⍝ Get General cs files from top level
      files~←proc
      :For i :In ⍳≢files
          (BaseDir,i⊃files)CopyFile BaseDir,Name,'\Working\DataBinding\',i⊃files
      :EndFor
      (WSDir,'APLControls\')CopyAll BaseDir,Name,'\Working\APLControls\'
      (WSDir,'APLExtension\')CopyAll BaseDir,Name,'\Working\APLExtension\'
      (WSDir,'DataBinding\')CopyAll BaseDir,Name,'\Working\DataBinding\'
      (WSDir,'MJHSoftware.Common\')CopyAll BaseDir,Name,'\Working\MJHSoftware.Common\'
      (WSDir,'GlobalServer.lws\')CopyAll BaseDir,Name,'\Working\GlobalServer.lws\'
    ∇

    ∇ from CopyFile to;a;fty;tty;ufrom;d;t;f;⎕ML;ty
      ⎕ML←3
      from←rtb from
      ufrom←Upper from
      :If '.XAML'≡(-≢'.XAML')↑ufrom
      :OrIf '.CS'≡(-≢'.CS')↑ufrom
          from replaceAll to
      :Else
          3 ⎕MKDIR d←1⊃1 ⎕NPARTS to
          d(⎕NCOPY⍠('IfExists' 'Replace'))from
          :If 0≠×/≢¨1↓t←1 ⎕NPARTS to    ⍝ Actual file
          :AndIf (1↓t)≢1↓f←1 ⎕NPARTS from
              ty←0 ⎕NTIE⍨(1⊃t),⊃,/1↓f
              to ⎕NRENAME ty
              ⎕NUNTIE ty
          :End
      :EndIf
    ∇

    ∇ dir CopyDir(from to);a;files;type;j
      3 ⎕MKDIR to,dir,'\'
      :For type :In 'cs' 'png' 'ico' 'xaml' 'xaml.cs'
          :For j :In ⍳≢files←GetFiles from,dir,'\*.',type
              (from,dir,'\',j⊃files)CopyFile to,dir,'\',j⊃files
          :EndFor
      :EndFor
    ∇

    ∇ from CopyInputFiles to;dirs;i;files;file;dir;j;m;dirx;ov;debug;n;sdirs
⍝ All dirs except System go to same dirs in Source
⍝ All files/dirs except *.lws and /System go to to same dirs in Source
⍝ /System/*.lws/*.*  goes to StartUp.lws/MJH_WS/*.*
⍝ *.lws goes to StartUp.lws/*.*
⍝ /System/*.lws/*.*  goes to StartUp.lws/MJH_WS/*.*
⍝ *.lws goes to StartUp.lws/*.*
⍝
      dirs←GetDirs from      ⍝ from is
      m←(Upper ¯4↑¨dirs)∊⊂'.LWS'
      n←(Upper dirs)∊⊂'SYSTEM'
      :For i :In ⍸~m∨n  ⍝ Not *.lws and not \System\*.*
          3 ⎕MKDIR to,(i⊃dirs),'\'
          (from,(i⊃dirs),'\')CopyAll to,(i⊃dirs),'\'
      :EndFor
      3 ⎕MKDIR to,'StartUp.lws\MJH_WS'
      :For i :In ⍸m    ⍝ *.lws _> #.
          (from,(i⊃dirs),'\')CopyAll to,'StartUp.lws\'
      :EndFor
      :For i :In ⍸n    ⍝ System directory -> #.MJH_WS
          :For j :In ⍳≢sdirs←GetDirs from,(i⊃dirs),'\*.lws'
              (from,(i⊃dirs),'\',(j⊃sdirs),'\')CopyAll to,'StartUp.lws\MJH_WS\'
          :EndFor
      :EndFor
 ⍝debug←'MJHDebug' qPickSafe MJHProperties
 ⍝ov←debug/'-OverrideLock'
 ⍝:for i :in ⍸m
 ⍝   dirx←1 ⎕nparts from,i⊃dirs
 ⍝   ⎕se.UCMD 'BuildWS ',(from,i⊃dirs),' ',(to,2⊃dirx),' -Version=',(⍕APLVersion),' ',ov
 ⍝:endfor
    ∇

    ∇ names←GetDirs path
 ⍝ List directories in a given directory
 ⍝
      ((path='/')/path)←'\'
      names←⎕CMD'dir ',path,' /B /A:D-H'
    ∇

    ∇ r←modes GetTypes files;mode
 ⍝ files ←→ files
 ⍝ modes ←→ one or more extensions, stranded
 ⍝
      modes←,⊆,modes
      r←(≢files)⍴0
      :For mode :In modes
          r∨←(⊂'.',mode)∊⍨(-1+≢mode)↑¨files
      :EndFor
    ∇

    ∇ r←{la}GetAllFiles ra;type;info;dirs;dir
   ⍝ ra ←→ Directory
   ⍝
      :If 0=⎕NC'la' ⋄ la←0⍴⊂''
      :EndIf
      ra,←'/'↑⍨~'/\'∊⍨¯1↑ra
      :Trap 0
          info type←(0 1)⎕NINFO⍠1⊢ra,'*'
      :Else
          info←0⍴⊂''
      :EndTrap
      :If 0=≢info
          r←la
      :Else
          r←la,(type=2)/info
          dirs←(type=1)/info
          :For dir :In dirs
              r←r GetAllFiles dir
          :EndFor
      :EndIf
    ∇

    ∇ names←GetFiles path
 ⍝ List files in a given directory
 ⍝
      ((path='/')/path)←'\'
      names←⎕CMD'dir ',path,' /B /A:-D-H'
    ∇


    ∇ r←{args}GetProperties(basedir name file);a;names;i;general;c;b;au;mi;m;d;n;start;ni;ci;neg;f;e;mx
      :If 900⌶0 ⋄ args←0⊂''
      :EndIf
      r←2⍴⊂0⍴⊂'' 
      :If 0≠≢a←(basedir name)GetPropertiesTxt file
          a,←'Connection=' 'ConnectionType=Direct'
          m←(≢a)⍴1
          au←Upper a
          mi←':IF'∘≡¨3↑¨au
          m∧←~mi
          d←⍬
          :If ∨/mi
              args←1↓args
              :If 0≠≢args
                  args←Upper args
                  neg←⊃,/(1↑¨args)∊¨⊂'~'
                  args←neg↓¨args
                  mx←((1⊃¨1↑¨args)∊'ABCDEFGHIJKLMNOPQRSTUVWXYZ')∧∧/¨args∊¨⊂'ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
                  (args neg)←mx∘/¨args neg
                  :if 0≠≢args 
                    ⎕SHADOW args
                    ⍎,(⍕args),'←1-neg'   ⍝ Set all Uppercase values in args to true for properties.txt
                :endif
              :EndIf
              d←⍸mi
              c←(≢d)⍴0
              :For ci :In ⍳≢d
                  :Trap 0
                      f←e←Upper 3↓d[ci]⊃a
                      ((~e∊'ABCDEFGHIJKLMNOPQRSTUVWXYZ')/e)←' '
                      e←(e≠' ')⊂e
                      e~←args
                      :If 0≠≢e
                          ⎕SHADOW e
                          ⍎,(⍕e),'←0'
                      :EndIf
                      c[ci]←0≠⍎f
                  :EndTrap
              :EndFor
          :EndIf
          mi←+\mi
          mi-←+\ni←':ENDIF'∘≡¨6↑¨au
          'Mismatched :if :Endif'⎕SIGNAL 604/⍨0≠¯1↑mi
          m∧←~ni
          :For i :In ⍳≢d
              start←d[i]-1
              n←start↓mi
              :If 0≠≢n
                  n←⍸∧\n[1]≤n
                  m[start+n]←c[i]
                  m[start+1]←0
              :EndIf
          :EndFor
          a←m/a
          a←{rtb¨rlb¨(⍵≠'=')⊆⍵}¨a,¨' '
          r←↓⍉{⎕ML←3 ⋄ ⊃⍵}a
      :EndIf
    ∇

    ∇ r←la GetPropertiesTxt file;inc;dir;name;basedir
      basedir name←la
      file←(' '≠file)⊆file
      :Select ≢file
      :Case 0 ⋄ dir file←name'Properties'
      :Case 1 ⋄ dir←name
      :Case 2 ⋄ dir file←file
      :EndSelect
      file←∊file
      file,←('.TXT'≢Upper ¯4↑file)/'.txt'
      :Trap 0
          r←1⊃⎕NGET 1,⍨⊂basedir,dir,'/Input/',file
      :Else
          r←0⍴⊂''
      :EndTrap
      :If 0≠⍴r
          r←{rtb rlb ⍵}¨r     ⍝ remove leading blanks
          r~←⊂''
      :EndIf
      :If 0≠⍴r
      :AndIf 0≠×/⍴inc←':Include 'Prefix r
          r[inc]←(⊂basedir name)GetPropertiesTxt¨(1+≢':Include')↓¨r[inc]
          r←⊃,/⊆¨r
      :EndIf
    ∇

    ∇ BuildActControlsUtils name;children;a;mi;main;b;c;i;j;d;e;f;name;guid;dir;mainname;maindir;mainguid;x;elseif;x;y;CClass;APLClass
      :Return
      :If 0≠≢a←GetFileConfig BaseDir,name,'\Input\NamespacesIncluded.txt'
          mi←a[;1]⍳⊂'Main'
          a←(mi≠⍳≢a)⌿a
          c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\APLControls\Utils.cs'
          f←0⍴⊂''
          :For i :In ⍳≢a
              CClass APLClass dir guid children←5↑a[i;]
              :If CClass≢'""'
              :AndIf children≢'""'
                  f,←⊂'public static ObservableCollection<string> AdjustChildList(ObservableCollection<string> childlist, ',CClass,' parent) {'
                  f,←⊂'List<string> names = new List<string>();'
                  f,←⊂'if (0 != parent.',children,'.Count) {'
                  f,←⊂'for (int i = parent.',children,'.Count - 1; i >= 0; i--) {'
                  f,←⊂'string name = LastName(parent.',children,'[i]);'
                  f,←⊂'if (!names.Contains(name)) {'
                  f,←⊂'names.Add(name);'
                  f,←⊂'}}}'
                  f,←⊂'ObservableCollection<string> ch = new ObservableCollection<string>();'
                  f,←⊂'if (0 !=names.Count) {'
                  f,←⊂'for (int i = names.Count - 1; i < 0; i--) {'
                  f,←⊂'ch.Add(names[i]);'
                  f,←⊂'}}'
                  f,←⊂'return ch;'
                  f,←⊂'} '
              :EndIf
          :EndFor
          c←(¯2↓c),f,¯2↑c
          (1⊃b)←c
          b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\APLControls\Utils.cs'
      :EndIf
    ∇

    ∇ BuildEnqueue name;a;mi;main;b;c;i;j;d;e;f;name;guid;dir;mainname;maindir;mainguid;x;elseif;x;y;CClass;APLClass
      :If ver2
          :Return
      :EndIf
      :If 0≠≢a←GetFileConfig BaseDir,name,'\Input\NamespacesIncluded.txt'
          mi←a[;1]⍳⊂'Main'
          a←(mi≠⍳≢a)⌿a
          c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\MJH_Enqueue.cs'
          e←⊂'public static string DoIfLoaded(TransferString ds, object actthis) {'
          f←⊂'public static string DoIfRendered(TransferString ds, object actthis) {'
          e,←⊂'object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);'
          f,←⊂'object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);'
          e,←⊂'bool result = true;'
          f,←⊂'bool result = true;'
          elseif←'if'
          :For i :In ⍳≢a
              CClass APLClass x y←4↑a[i;]
              :If CClass≢'""'
                  e,←⊂elseif,' ("',APLClass,'_Data" == ds.Class) {'
                  f,←⊂elseif,' ("',APLClass,'_Data" == ds.Class) {'
                  e,←⊂CClass,' self = (',CClass,')((MJH_CommonData)obj).MJH_Self;'
                  f,←⊂CClass,' self = (',CClass,')((MJH_CommonData)obj).MJH_Self;'
                  e,←⊂'result = self.InstanceLoaded; }'
                  f,←⊂'result = self.IsRendered(); }'
                  elseif←'else if'
              :EndIf
          :EndFor
          e,←⊂'return result.ToString();'
          f,←⊂'return result.ToString();'
          e,←'} ' ''
          f,←'} ' ''
          c←(¯2↓c),e,f,¯2↑c
          (1⊃b)←c
          b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\MJH_Enqueue.cs'
      :EndIf
    ∇

    ∇ la BuildControlsproj name;mf;f;files;sz;dir;type;extn;ext;z;ad;ind;class;CCLass;APLClass;dir;guid;a;m;mi;main;b;c;i;j;d;e;name;guid;dir;mainname;maindir;mainguid;x;nf
 ⍝ la ←→ 'APLControls'
 ⍝       'DataBinding'
 ⍝
      :Select la
      :Case 'APLControls'
          ind←1
          extn←,⊂'.xaml.cs'
      :Case 'DataBinding'
          ind←2
          extn←0⍴⊂''  ⍝'.cs' '_*.cs'
      :EndSelect
      c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',la,'\',la,'.csproj'
      c←rlb¨c
      :If la≡'APLControls'
          d←'</ItemGroup>'
          i←1↑⍸(⊂d)∊⍨(⍴d)↑¨c
          files←e←0⍴⊂''
          dir←BaseDir,name,'\Working\',la,'\'
          :If 0≠≢files←GetFiles dir,'*.xaml.cs'
              e,←(⊂'<Compile Include="'),¨files,¨⊂'" />'
          :EndIf
          :If 0≠≢e
              e←(⊂'<ItemGroup>'),e,⊂'</ItemGroup>'
              c←(i↑c),e,i↓c
          :EndIf
          e←0⍴⊂''
          :If 0≠≢files←GetFiles dir,'*.xaml'
              :For f :In files
                  e,←⊂'<Page Include="',f,'">'
                  e,←⊂'<Generator>MSBuild:Compile</Generator>'
                  e,←⊂'<SubType>Designer</SubType>'
                  e,←⊂'</Page>'
              :EndFor
          :EndIf
          :If 0≠≢e
              d←'</ItemGroup>'
              i←1↑⍸(⊂d)∊⍨(⍴d)↑¨c
              e←(⊂'<ItemGroup>'),e,⊂'</ItemGroup>'
              c←(i↑c),e,i↓c
          :EndIf
      :EndIf
      (1⊃b)←c
      b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',la,'\',la,'.csproj'
    ∇

    ∇ name RemoveFromSln files;text;a;b;c;d;e;f;x
  ⍝ Firebrand, etc
      text←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'.sln'
      a←1⊃text
      b←∨/¨(⊂'APLControls')⍷¨a
      b←⍸b∨∨/¨(⊂'MJHSoftware.Common')⍷¨a
      c←a[b]
      d←~(⍳≢a)∊,b∘.+0 1
      a←d/a
      :For e :In c
          f←1↓e/⍨3=+\e∊'{}'
          b←~∨/¨(⊂b)⍷¨a
          a←b/a
      :EndFor
      (1⊃text)←a
      x←text ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'.sln'
      '* ',name,' Solution file updated'
    ∇

    ∇ Buildsolncsproj name;a;mi;main;b;c;i;j;d;e;name;guid;dir;mainname;maindir;mainguid;x;namex;source;target
      :Return
      :If 0≠≢a←GetFileConfig BaseDir,name,'\Input\NamespacesIncluded.txt'
          mi←a[;1]⍳⊂'Main'
          mainname x maindir mainguid←4↑a[mi;]
          a←(mi≠⍳≢a)⌿a
          c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\',name,'.csproj'
          c←rlb¨c
          d←'</ProjectReference>'
          i←⌈/0,⍸(⊂d)∊⍨(⍴d)↑¨c
          e←0⍴⊂''
          :For j :In ⍳≢a
              namex x dir guid←4↑a[j;]
              :If dir≢'""'
              :AndIf guid≢'""'
                  e,←⊂'<ProjectReference Include="..\',dir,'\',dir,'.csproj">'
                  e,←⊂'<Project>',guid,'</Project>'
                  e,←⊂'<Name>',dir,'</Name>'
                  e,←⊂'</ProjectReference>'
              :EndIf
          :EndFor
          c←(i↑c),e,i↓c
          (1⊃b)←c
          b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\',name,'.csproj'
     
          c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'.sln'
          c←rlb¨c
          d←'EndProject'
          i←⌈/0,⍸(⊂d)∊⍨(⍴d)↑¨c
          e←0⍴⊂''
          :For j :In ⍳≢a
              namex x dir guid←4↑a[j;]
              :If dir≢'""'
              :AndIf guid≢'""'
                  e,←⊂'Project("',mainguid,'") = "',dir,'", "',dir,'\',dir,'.csproj", "',guid,'"'
                  e,←⊂'EndProject'
              :EndIf
          :EndFor
          c←(i↑c),e,i↓c
          d←,'{'
          i←⌈/0,⍸(⊂d)∊⍨(⍴d)↑¨c
          e←0⍴⊂''
          :For j :In ⍳≢a
              namex x dir guid←4↑a[j;]
              :If guid≢'""'
                  e,←⊂guid,'.Debug|Any CPU.ActiveCfg = Debug|Any CPU'
                  e,←⊂guid,'.Debug|Any CPU.Build.0 = Debug|Any CPU'
              :EndIf
          :EndFor
          c←(i↑c),e,i↓c
          (1⊃b)←c
          b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'.sln'
      :EndIf
     
    ∇
    ∇ Buildcsproj name;f;CClass;APLClass;dirx;guid;a;m;b;i;n;c;e;bd;p;b1;b2;x;j;types;z;d;dirs;file;size;exts;sz;custom;t;type;files;m1;i1;dir;d1
      x←a←0⍴⊂''
      :If 0≠≢b←GetFiles BaseDir,name,'\Working\',name,'\*.*'
          c←Upper b
          :If ∨/m←'.XAML.CS'∘≡¨¯8↑¨c
              d←m/b
              z←(⊂'<Compile Include="'),¨d,¨⊂'">'
              z,[1.5]←(⊂'<DependentUpon>'),¨(¯3↓¨d),¨⊂'</DependentUpon>'
              z,←⊂'</Compile>'
              x,←,z
              b c/⍨←⊂~m
          :EndIf
          :If ∨/m←'.CS'∘≡¨¯3↑¨c
              d←m/b
              x,←(⊂'<Compile Include="'),¨d,¨⊂'" />'
              b c/⍨←⊂~m
          :EndIf
          :If 0≠≢d←GetFiles BaseDir,name,'\Working\',name,'\Properties\*.cs'
              x,←(⊂'<Compile Include="Properties\'),¨d,¨⊂'" />'
          :EndIf
          :If ∨/m←'.CS'∘≡¨¯3↑¨c
              d←m/b
              x,←(⊂'<Compile Include="'),¨d,¨⊂'" />'
              b c/⍨←⊂~m
          :EndIf
          :If 0≠×/⍴x
              a,←(⊂'<ItemGroup>'),x,⊂'</ItemGroup>'
          :EndIf
          x←0⍴⊂''
          :If ∨/m←'.XAML'∘≡¨¯5↑¨c
              d←m/b
              z←(⊂'<Content Include="'),¨d,¨⊂'">'
              z,[1.5]←⊂'<SubType>Designer</SubType>'
              z,←⊂'<Generator>MSBuild:Compile</Generator>'
              z,←⊂'</Content>'
              x,←,z
              b c/⍨←⊂~m
          :EndIf
          :If 0≠×/⍴x
              a,←(⊂'<ItemGroup>'),x,⊂'</ItemGroup>'
          :EndIf
     
          types←'Images\' 'scripts\' 'themes\' 'fonts\' 'scrollbars\' 'scrollbars\'
          exts←('png' 'ico')'js' 'css' 'woff' 'css' 'js'
          dirs←GetDirs BaseDir,name,'\Working\',name,'\'
          d1←0⍴⊂''
          :For dir :In ∪(⊂name),dirs
              d←0⍴⊂''
              sz←⍴bd←BaseDir,name,'\Working\',dir,'\'
              custom←GetAllFiles bd,'mjhcustom\'
              :For t :In ⍳≢types
                  type←t⊃types
                  d,←GetAllFiles bd,type
                  m1←(t⊃exts)GetTypes custom
                  d,←m1/custom
              :EndFor
              d,←GetAllFiles bd,'Config\'
              :If 0≠≢d
                  d←sz↓¨d
                  d←(⊂'<Content Include="'),¨d,¨⊂'"><CopyToOutputDirectory>Always</CopyToOutputDirectory></Content>'
              :EndIf
              d1,←d
          :EndFor
          x←d1
          :For j :In ⍳≢types←'*.dws' '*.dcf' '*.mjh'
              :If 0≠≢d←GetFiles BaseDir,name,'\Working\',name,'\',j⊃types
                  x,←(⊂'<None Include="'),¨d,¨⊂'"><CopyToOutputDirectory>Always</CopyToOutputDirectory></None>'
              :EndIf
          :EndFor
          x←∪x
          :If 0≠≢x
              a,←(⊂'<ItemGroup>'),x,⊂'</ItemGroup>'
          :EndIf
          :If 0≠≢c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\',name,'\',name,'.csproj'
              c←rlb¨c
              i←⌈/⍸((≢d)↑¨c)∊⊂d←'</ItemGroup>'
              c←(i↑c),a,i↓c
              :If ~'QWC'≡Upper name
                  m←⍸∨/¨(⊂'MJHSoftware.Common')⍷¨c
                  m←~(⍳≢c)∊0 1 2 3+1↑m
                  c←m/c
                  m←⍸∨/¨(⊂'APLControls')⍷¨c
                  m←~(⍳≢c)∊0 1 2 3+1↑m
                  c←m/c
              :EndIf
              (1⊃b)←c
              b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\',name,'\',name,'.csproj'
          :EndIf
      :EndIf
      x←a←0⍴⊂''
     
      :If 0≠≢b←GetFiles BaseDir,name,'\Working\DataBinding\*.*'
          c←Upper b
          :If ∨/m←'.XAML.CS'∘≡¨¯8↑¨c
              d←m/b
              z←(⊂'<Compile Include="'),¨d,¨⊂'">'
              z,[1.5]←(⊂'<DependentUpon>'),¨(¯3↓¨d),¨⊂'</DependentUpon>'
              z,←⊂'</Compile>'
              x,←,z
              b c/⍨←⊂~m
          :EndIf
          :If ∨/m←'.CS'∘≡¨¯3↑¨c
              d←m/b
              n←(≢d)⍴0
              n←~n
              :If ∨/n
                  x,←(⊂'<Compile Include="'),¨(n/d),¨⊂'" />'
                  x←(~(x~¨' ')∊c~¨' ')/x
              :EndIf
              b c/⍨←⊂~m\n
          :EndIf
          :If 0≠≢d←GetFiles BaseDir,name,'\Working\DataBinding\Properties\*.cs'
              x,←(⊂'<Compile Include="Properties\'),¨d,¨⊂'" />'
          :EndIf
          :If ∨/m←'.CS'∘≡¨¯3↑¨c
              d←m/b
              x,←(⊂'<Compile Include="'),¨d,¨⊂'" />'
              b c/⍨←⊂~m
          :EndIf
          :If 0≠×/⍴x
              a,←(⊂'<ItemGroup>'),x,⊂'</ItemGroup>'
          :EndIf
          x←0⍴⊂''
          :If ∨/m←'.XAML'∘≡¨¯5↑¨c
              d←m/b
              z←(⊂'<Content Include="'),¨d,¨⊂'">'
              z,[1.5]←⊂'<SubType>Designer</SubType>'
              z,←⊂'<Generator>MSBuild:Compile</Generator>'
              z,←⊂'</Content>'
              x,←,z
              b c/⍨←⊂~m
          :EndIf
          :If 0≠×/⍴x
              a,←(⊂'<ItemGroup>'),x,⊂'</ItemGroup>'
          :EndIf
          :If 0≠≢c←1⊃b←⎕NGET 1,⍨⊂BaseDir,name,'\Working\DataBinding\DataBinding.csproj'
              c←rlb¨c
              i←⌈/⍸((≢d)↑¨c)∊⊂d←'</ItemGroup>'
              c←(i↑c),a,i↓c
              (1⊃b)←c
              b ⎕NPUT 1,⍨⊂BaseDir,name,'\Working\DataBinding\DataBinding.csproj'
          :EndIf
      :EndIf
    ∇

    ∇ qwc InsertVersionToCSPROJ name;a;b;c;file;d;i;j;e;dir;x;nugetpack
      a←GetDirs BaseDir,name,'\Working\'
      :For i :In ⍳≢a
          dir←BaseDir,name,'\Working\',(i⊃a),'\'
          :If ~⎕NEXISTS file←dir,(i⊃a),'.csproj'
              :Continue
          :Else
              x←dir(⎕NCOPY⍠('Wildcard' 1)('IfExists' 'Replace'))WSDir,'packages.config'
              c←1⊃b←⎕NGET 1,⍨⊂file
              c←qwc SetCorrectVersion c
              c←rlb¨c
              d←'<ItemGroup>'
              j←¯1+⍬⍴⍸(⊂d)∊⍨(⍴d)↑¨c
              nugetpack←'MJHNuget'qPickSafe MJHProperties
              e←⊂'<ItemGroup>'
              e,←⊂'<Reference Include="Bridge">'
              e,←⊂'<HintPath>..\packages\',nugetpack,'\lib\net40\Bridge.dll</HintPath>'
              e,←⊂'<Private>True</Private>'
              e,←⊂'</Reference>'
              e,←⊂'<Reference Include="CSHTML5">'
              e,←⊂'<HintPath>..\packages\',nugetpack,'\lib\net40\CSHTML5.dll</HintPath>'
              e,←⊂'<Private>True</Private>'
              e,←⊂'</Reference>'
              e,←⊂'<Reference Include="CSHTML5.Stubs">'
              e,←⊂'<HintPath>..\packages\',nugetpack,'\lib\net40\CSHTML5.Stubs.dll</HintPath>'
              e,←⊂'<Private>True</Private>'
              e,←⊂'</Reference>'
              e,←⊂'</ItemGroup>'
              e,←⊂'<ItemGroup>'
              x←dir(⎕NCOPY⍠('Wildcard' 1)('IfExists' 'Replace'))WSDir,'packages\',nugetpack,'\content\bridge.json'
              e,←⊂'<None Include="bridge.json" />'
              e,←⊂'<None Include="packages.config" />'
              e,←⊂'</ItemGroup>'
              e,←⊂'<Import Project="..\packages\',nugetpack,'\build\CSHTML5.targets" Condition="Exists(''..\packages\',nugetpack,'\build\CSHTML5.targets'')" />'
              e,←⊂'<Target Name="EnsureNuGetPackageBuildImports" BeforeTargets="PrepareForBuild">'
              e,←⊂'<PropertyGroup>'
              e,←⊂'<ErrorText>This project references NuGet package(s) that are missing on this computer. Use NuGet Package Restore to download them.  For more information, see http://go.microsoft.com/fwlink/?LinkID=322105. The missing file is {0}.</ErrorText>'
              e,←⊂'</PropertyGroup>'
              e,←⊂'<Error Condition="!Exists(''..\packages\',nugetpack,'\build\CSHTML5.targets'')" Text="$([System.String]::Format(''$(ErrorText)'', ''..\packages\',nugetpack,'\build\CSHTML5.targets''))" />'
              e,←⊂'</Target>'
              c←(j↑c),e,j↓c
              (1⊃b)←c
              b ⎕NPUT 1,⍨⊂file
          :EndIf
      :EndFor
    ∇

    ∇ oldfile replaceAll newfile;a;i;props
      a←⎕NGET oldfile  ⍝ text vector with nl/lf delimiters
      (1⊃a)←replacetext 1⊃a
      a ⎕NPUT newfile 1
    ∇

    ∇ r←replacetext text;i;j;old;new
      i←⊂⍒≢¨1⊃MJHProperties
      r←(((i⌷1⊃MJHProperties)⎕R(⍕¨i⌷2⊃MJHProperties))⍠'Regex' 0)text
    ⍝  :For i :In ⍒≢¨1⊃MJHProperties
    ⍝      old new←i⊃¨MJHProperties
    ⍝      r←r replace old new
    ⍝  :EndFor
    ∇

    ∇ r←text replace(old new);ind;m;a;newind
      r←((old ⎕R new)⍠'Regex' 0)text
      ⍝:If 0≠⍴ind←⍸old⍷r
      ⍝    m←(⍴r)⍴1
      ⍝    m[ind∘.+⍳¯1+⍴old]←0
      ⍝    r/⍨←m
      ⍝    a←ind-+\0,(¯1+⍴ind)⍴¯1+⍴old
      ⍝    m←(⍴r)⍴1
      ⍝    m[a]←⍴new
      ⍝    r/⍨←m
      ⍝    :If 0≠≢new
      ⍝        newind←a++\0,(¯1+⍴a)⍴¯1+⍴new
      ⍝        r[newind∘.+0,⍳¯1+⍴new]←((⍴a),⍴new)⍴new
      ⍝    :EndIf
      ⍝:EndIf
    ∇

    ∇ source CopyAll target;files;i;dirs;j;f;a
      files←GetFiles source,'*.*'
      :For i :In ⍳≢files
          f←i⊃files
          :If 1=1⊃'INDEX'⍷Upper f  ⍝ If index is first character
              a←⎕NGET 1,⍨⊂source,f
              a ⎕NPUT 1,⍨⊂target,'I',Lower 1↓f
          :Else
              (source,f)CopyFile target,f
          :EndIf
      :EndFor
      dirs←GetDirs source
      :For j :In ⍳≢dirs
          3 ⎕MKDIR target,j⊃dirs
          (source,(j⊃dirs),'\')CopyAll target,(j⊃dirs),'\'
      :EndFor
    ∇

    ∇ debug BuildDebug target;dirs;i;files;next;nfiles;j;rem;a;b;mfiles;cfiles;dfiles
      target,←'/'↑⍨~'\/'∊⍨¯1↑target
      dirs←GetDirs target
⍝ debug←0  ⍝ All files should be min
      :For i :In ⍳≢dirs
          next←'\',⍨target,i⊃dirs
          files←0⍴⊂''
          :If 0≠≢mfiles←GetFiles next,'*.min.js'
              files←GetFiles next,'*.js'
              files~←mfiles
              files/⍨←files∊{w←(-≢'.min.js')↓⍵ ⋄ w,'.js'}¨mfiles
          :EndIf
          cfiles←0⍴⊂''
          :If 0≠≢dfiles←GetFiles next,'*.min.css'
              cfiles←GetFiles next,'*.css'
              cfiles~←dfiles
              cfiles/⍨←cfiles∊{w←(-≢'.min.css')↓⍵ ⋄ w,'.css'}¨dfiles
          :EndIf
          :If debug ⍝ Erase .min.js where .js exists
              :If 0≠≢files
                  files←{w←¯3↓⍵ ⋄ w,'.min.js'}¨files
         ⍝       1 ⎕ndelete¨next∘,¨files
              :EndIf
              :If 0≠≢cfiles
                  cfiles←{w←¯4↓⍵ ⋄ w,'.min.css'}¨cfiles
         ⍝       1 ⎕ndelete¨next∘,¨cfiles
              :EndIf
          :Else ⍝ Release
              :If 0≠≢files
         ⍝       1 ⎕ndelete¨next∘,¨files
              :EndIf
              :If 0≠≢cfiles
         ⍝       1 ⎕ndelete¨next∘,¨cfiles
              :EndIf
          :EndIf
          debug BuildDebug next
      :EndFor
      :If debug
          :If ⎕NEXISTS target,'Index.min.html'
              1 ⎕NDELETE target,'Index.min.html'
          :EndIf
      :Else ⍝ Release
          :If ⎕NEXISTS target,'Index.html'
              1 ⎕NDELETE target,'Index.html'
          :EndIf
          :If ⎕NEXISTS target,'Index.min.html'
              (target,'Index.html')⎕NCOPY target,'Index.min.html'
              1 ⎕NDELETE target,'Index.min.html'
          :EndIf
      :EndIf
    ∇

    ∇ EraseDir file;x
      :Trap 0
 ⍝ x←⎕cmd 'RmDir ',file,' /q /s'
          x←3 ⎕NDELETE file↓⍨-'/\'∊⍨¯1↑file
      :Else
          ⍕'? Failed to erase'(file↓⍨-'/\'∊⍨¯1↑file)
      :EndTrap
    ∇

    ∇ EraseDirX file;x;files;dir;dirs
 ⍝ x←⎕cmd 'RmDir ',file,' /q /s'
      dir←file↓⍨-'/\'∊⍨¯1↑file
      files←GetFiles dir
      x←3 ⎕NDELETE files
      dirs←GetFiles dir
      x←3 ⎕NDELETE dirs
    ∇


    ∇ EraseFile ra;x
  ⍝ Deletes file or files in a directory
  ⍝ ra ←→ File or File names
  ⍝
      x←⎕CMD'del ',ra,'/F/Q'
  ⍝ c mjh 11Mar2014
    ∇

    ∇ r←isNull ra
 ⍝ Checks is ra is a null
 ⍝
      r←0
      :If 0=×/⍴ra
      :OrIf ⎕NULL≡ra
      :OrIf '[NULL]'≡6↑,⍕ra
      :OrIf '(NULL)'≡6↑,⍕ra
          r←1
      :EndIf
 ⍝ c mjh 12Sep2010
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

    ∇ r←args COMCONF eventmsg;⎕ML;⎕IO;commsg;fpath;comcmd;time;addcmd;newargs;org;rch
    ⍝ Callback to confirm the git add and commit (GITSAVE)
      ⎕ML ⎕IO←1
      '#'⎕WS'Coord' 'Pixel'
      args⊆⍨←~args∊' ,'
      commsg←'ch_gitsave.commes'⎕WG'Text'
      :If 0=⍴commsg
          'ch_error'⎕WC'MsgBox' 'No Commit Message' 'Commit Message needed' 'Warn' 'OK'
          ⎕DQ'ch_error'
          r←1
      :Else
     
    ⍝ newargs org ←args
    ⍝ :if org
    ⍝ fpath←FINDPATH newargs
    ⍝ :else ⋄ fpath←newargs
      :EndIf
      :If 3≡|≡args
          fpath rch←⊃args
      :Else ⋄ newargs rch←RCHECK args
          fpath←FINDPATH⊃newargs
      :EndIf
     
     
       ⍝:if 0≠≢fpath
      time←'G⍞ZZZZ-ZZ-ZZ 99:99:99.999⍞'⎕FMT 10000 100 100 100 100 100 1000⊥⎕TS
      addcmd←'git -C ',fpath,' add -A'
      ⎕CMD addcmd
      comcmd←'git -C ',fpath,' commit -m "'time,' ',commsg,'"'
      ⎕CMD⊃,/,¨comcmd
      r←'ch_gitsave' 'Close'
       ⍝:Else
        ⍝    Res←0
      ⍝ :EndIf
   ⍝ :EndIf
      ⎕←rch ROM'Changes saved'
      r←'ch_gitsave' 'Close'
    ∇

    ∇ r←CUNSAVED args;fpath;statuscmd;msg;rch;aaa
  ⍝ Checks if their are uncommited changes
      '#'⎕WS'Coord' 'Pixel'
      fpath rch←args
      statuscmd←'git -C ',fpath,' status'
      msg←⎕CMD statuscmd
      :If 'nothing to commit, working tree clean'≢⊃¯1↑msg
          :With 'cunf'⎕WC'Form' 'Save or revert'('Size'(300 350))('Data' 'ok')('Event' 'Close' 1)
              'lb'⎕WC'label' 'Unsaved changes please save or revert'(10 10)(50 340)
              'sb'⎕WC'Button' 'Save'(150 25)(30 60)('Event' 'Select' '##.CS_OSOR'('S'fpath rch))
              'rb'⎕WC'Button' 'Revert'(150 105)(30 60)('Event' 'Select' '##.CS_OSOR'('R'fpath rch))
              'rc'⎕WC'Button' 'Cancel'(150 195)(30 60)('Event' 'Select' '##.CS_OSOR'('C'fpath rch))
          :EndWith
          ⎕DQ'cunf'
          :If 'ok'≡⎕SE.MJHSoftware.Git.Text
              r←'ok'
          :Else ⋄ r←'cancel'
          :EndIf
      :Else ⋄ r←'ok'
      :EndIf
    ∇

    ∇ r←ButP CS_OSOR evtmsg;ccase;fpath;rch;xclose
      INTNS
      ccase fpath rch←ButP
      :Select ccase
      :Case 'S'
          RunGitSave fpath rch
          ⎕SE.MJHSoftware.Git.Text←'ok'
          r←'cunf' 'Close'
      :Case 'R'
          xclose←1 RunGitRevert fpath rch
          :If xclose≡'yes'
              ⎕SE.MJHSoftware.Git.Text←'ok'
              r←'cunf' 'Close'
          :Else
              ⎕SE.MJHSoftware.Git.Text←'cancel'
              r←'cunf' 'Close'
          :EndIf
      :Case 'C'
          'cunf'⎕WS'Data' 'Cancel'
          ⎕SE.MJHSoftware.Git.Text←'cancel'
          r←'cunf' 'Close'
      :EndSelect
    ∇
    ∇ res←ENTERBRANCH ltext
      '#'⎕WS'Coord' 'Pixel'
      :With 'f'⎕WC'Form' 'Choose branch name'('Size' 300 300)('Data' 'ok')
          'l'⎕WC'Label'ltext(70 20)(50 280)
          'e'⎕WC'Edit'('Posn' 140 20)(50 200)('Event' 'KeyPress' '##.pressok')
          'b'⎕WC'Button' 'Ok'(210 110)(50 70)('Event' 'Select' 1)
      :EndWith
      ⎕NQ'f.e' 'GotFocus'
      ⎕DQ'f'
      res←⊂('f.e'⎕WG'Text')
    ∇
    ∇ pressok evtmsg
      :If evtmsg[3]≡⊂'ER'
          ⎕NQ'f.b' 'Select'
      :EndIf
    ∇
    ∇ r←RunCreateBranch args;p;newbranch;⎕IO;⎕ML;fpath;newbcmd;roml;RCargs;RC;stcmd;stsmsg;curpath;errmsg;cunans;EB
   ⍝ Creates a new branch
   ⍝ args {filepath or ref letter from CSV file} new branch name
   ⍝ if filepath blank use ⎕WSID to use current location as filepath
      ⎕IO ⎕ML←1
      :Trap 0
          args⊆⍨←~args∊' ,'
          RCargs RC←RCHECK args
          '#'⎕WS'Coord' 'Pixel'
          :If ~RC
              EB←ENTERBRANCH'Please name the new branch'
              RCargs,←EB
          :EndIf
          p newbranch←¯2↑(⊂''),RCargs    ⍝ if no path given, attempt to use ⎕wsid
          fpath←FINDPATH p
          :If fpath≡'<<er>>'
              :If RC
                  r←'Error'
                  :Return
              :Else
                  :With 'fnb2'⎕WC'Form' 'Error'('Size' 200 200)
                      'l'⎕WC'Label' 'No Git Repository'(25 25)
                      'b'⎕WC'Button' 'Ok'(125 75)(50 50)('Event' 'Select' 1)
                  :EndWith
                  ⎕NQ'fnb2.b' 'GotFocus'
                  ⎕DQ'fnb2'
                  r←''
                  :Return
              :EndIf
          :EndIf
          stcmd←'git -C ',fpath,' branch'  ⍝  use git Branch to find current branchs
          stsmsg←⎕CMD stcmd
          :If ~RC
              :If ∨/(2↓¨stsmsg)∊⊂'f.e'⎕WG'Text'
                  :With 'fnb3'⎕WC'Form' 'Error'('Size' 200 200)
                      'l'⎕WC'Label' 'Branch already exists'(25 25)
                      'b'⎕WC'Button' 'Ok'(125 75)(50 50)('Event' 'Select' 1)
                  :EndWith
                  ⎕NQ'fnb3.b' 'GotFocus'
                  ⎕DQ'fnb3'
                  r←0 0⍴''
                  :Return
              :EndIf
          :Else
              :If ∨/(2↓¨stsmsg)∊⊂newbranch
                  r←'Branch already exists'
                  :Return
              :EndIf
          :EndIf
          cunans←CUNSAVED fpath RC
          :If 'ok'≢cunans
              :Return
          :EndIf
          newbcmd←'git -C ',fpath,' checkout -b ',newbranch
          ⎕CMD newbcmd
          roml←'Branch ',newbranch,' created'
          RC ROM roml
      :Else
          ERRBOX
      :EndTrap
      r←0 0⍴''
    ∇

    ∇ Res←FINDPATH rha;dircmd;dirlist;dirx;loc;csvpath;aaa;pos;⎕IO;p;FPS
⍝ rha ←→ Short name to look up in csv file
⍝        Long name to lookup in csv file, only as much as in csv is needed, rest is ignored
⍝        Empty, Use ⎕wsid, using same rules as Long name
⍝
      ⎕IO←1
      rha←rlb rtb rha
      :If 0=≢rha ⍝ Use ⎕wsid
          rha←⎕WSID
          rha←('*'=1↑rha)↓rha
      :EndIf
      dircmd←⎕SE.UCMD'settings cmddir'
      dirlist←dircmd⊆⍨';'≠dircmd
      loc←''
      :For dirx :In ⍳⍴dirlist
          :Trap 0
              csvpath←(⊃dirlist[dirx]),'\CSHTML5.csv'
              loc←⎕CSV csvpath
          :Else
          :EndTrap
      :EndFor
      :If 0≠≢loc
          FPS←{r←⍵ ⋄ ((r∊'/\')/r)←⍺ ⋄ r}
          rha←'/'FPS rha
          loc[;2]←'/'FPS¨loc[;2]
          :If 0=≢pos←⍸(Upper,¨,loc[;1])≡¨⊂Upper,rha
              pos←⍸(Upper,¨,loc[;2])≡¨(≢¨Upper,¨,loc[;2])↑¨⊂Upper,rha
          :EndIf
          :If 1≠≢pos
              'Zero or multiple entries found for <',rha,'>'
              Res←'<<er>>'
          :Else
              Res←⊃,/loc[pos;2]
          :EndIf
      :Else
          'CSV file not located or empty'
          Res←'<<er>>'
      :End
    ∇

    ∇ r←RunGitBranch args;⎕IO;⎕ML;stsmsg;fpath;statuscmd;romm
    ⍝ result is the current active git branch
      ⎕IO ⎕ML←1
      :Trap 0
          fpath←FINDPATH args
          statuscmd←'git -C ',fpath,' status'
          stsmsg←⎕CMD statuscmd
          r←10↓1⊃stsmsg
      :Else
          ERRBOX
          r←0 0⍴''
      :EndTrap
    ∇

    ∇ r←RunGitPull args;⎕IO;⎕ML;fpath;pullcmd;rha;p;romm;Nargs;rch;cunr;EB;cline;brns;scmd
    ⍝ rha is the branch you want to pull
      ⎕IO ⎕ML←1
      :Trap 0
          args⊆⍨←~args∊' ,'
          Nargs rch←RCHECK args
          :If rch≡0
              EB←ENTERBRANCH'Enter the branch you wish to pull'
              Nargs,←EB
          :Else ⋄ EB←2⌷Nargs
          :EndIf
          p rha←¯2↑(⊂''),Nargs
          fpath←FINDPATH p
          cunr←CUNSAVED fpath rch
          :If cunr≡'ok'
              :If rha≡'master'
                  pullcmd←'git -C ',fpath,' pull origin ',rha
              :Else ⋄ scmd←'git -C ',fpath,' branch'
                  cline←⎕CMD scmd
                  brns←2↓¨cline
                  :If EB∊brns
                      rch ROM'Branch already exists locally'
                      :Return
                  :EndIf
                  pullcmd←'git -C ',fpath,' fetch origin ',rha,':',rha
                  ⎕CMD pullcmd
                  cline←⎕CMD scmd
                  brns←2↓¨cline
                  :If ~EB∊brns
                      rch ROM'Error, not pulled'
                      :Return
                  :EndIf
                  pullcmd←'git -C ',fpath,' checkout ',rha
              :EndIf
              ⎕CMD pullcmd
              romm←'Pulled ',rha,' from github'
              rch ROM romm
              r←0 0⍴''
          :Else ⋄ rch ROM'Cancelled'
              r←0 0⍴''
          :EndIf
      :Else
          ERRBOX
          r←0 0⍴''
      :EndTrap
    ∇

    ∇ r←RunGitPush args;⎕IO;⎕ML;fpath;pushcmd;curbran;romm;Nargs;rch;CH
      ⎕IO ⎕ML←1
      :Trap 0
          args⊆⍨←~args∊' ,'
          Nargs rch←RCHECK args
          fpath←FINDPATH⊃Nargs
          CH←CUNSAVED fpath rch
          curbran←RunGitBranch⊃Nargs
          :If CH≡'ok'
              :If curbran≢'master'
                  pushcmd←'git -C ',fpath,' push origin ',curbran
                  ⎕CMD pushcmd
                  romm←'Pushed ',curbran,' to github'
                  rch ROM romm
                  r←0 0⍴''
              :Else
                  romm←'Current branch is master, please create new branch before pushing'
                  rch ROM romm
                  r←0 0⍴''
              :EndIf
          :Else ⋄ rch ROM'Cancelled'
              r←0 0⍴''
          :EndIf
      :Else
          ERRBOX
          r←0 0⍴''
      :EndTrap
    ∇


    ∇ r←RunGitSave args;⎕ML;⎕IO;ch_gitsave;org
    ⍝ Performs git add and commit all files on current branch
      ⎕ML ⎕IO←1
      :Trap 0
          '#'⎕WS'Coord' 'Pixel'
          :With 'ch_gitsave'⎕WC'Form' 'Commit Message'('Size'(150 400))
              'cancelb'⎕WC'Button' 'Cancel'(100 250)(30 70)('Event' 'Select' 1)
              'confb'⎕WC'Button' 'Confirm'(100 100)(30 70)('Event' 'Select' '##.COMCONF'args)
              'commes'⎕WC'Edit'('Posn'(50 50))(30 300)
          :EndWith
          ⎕DQ'ch_gitsave'
      :Else
          ERRBOX
      :EndTrap
      r←''
    ∇

    ∇ r←RunGitStatus args;⎕IO;⎕ML;fpath;statuscmd;romm;rha;rch;msg
      ⎕ML ⎕IO←1
      :Trap 0
          args⊆⍨←~args∊' ,'
          rha rch←RCHECK args
          fpath←FINDPATH⊃rha
          statuscmd←'git -C ',fpath,' status'
          msg←⎕CMD statuscmd
          :If rch≡0
              '#'⎕WS'Coord' 'Pixel'
              :With 'fs'⎕WC'Form' 'Status'('Size'(400 600))
                  'e'⎕WC'Edit'msg(20 20)(280 560)'Multi'('VScroll' ¯1)
                  'b'⎕WC'Button' 'Ok'(330 260)(40 60)('Event' 'Select' 1)
              :EndWith
              ⎕DQ'fs'
          :Else
              ⎕←↑msg
          :EndIf
      :Else
          ERRBOX
      :EndTrap
      r←0 0⍴''
    ∇

    ∇ r←{lha}RunGitCheckout args;⎕IO;⎕ML;fpath;cmdline;brns;star;cline;curbr;lmes;obrn;starbol;Nargs;rch;RC;del;lmsg
    ⍝ including a lha deletes the chosen branch
      ⎕ML ⎕IO←1
      :Trap 0
          :If 900⌶0
              del←0
          :Else ⋄ del←1
          :EndIf
          args⊆⍨←~args∊' ,'
          Nargs rch←RCHECK args
          fpath←FINDPATH⊃Nargs
          RC←CUNSAVED fpath rch
          :If RC≡'ok'
              cmdline←'git -C ',fpath,' branch'
              cline←⎕CMD cmdline
              brns←2↓¨cline
              star←2↑¨cline
              starbol←(⊂'* ')≡¨star
              curbr←⊃starbol/brns
              lmes←'Your current branch is ',curbr
              obrn←brns/⍨~starbol
              :If del≡1
                  obrn←obrn/⍨~obrn∊⊂'master'
              :EndIf
              '#'⎕WS'Coord' 'Pixel'
              :If 0=≢obrn
                  'f'⎕WC'Form' 'No other branches'('Size'(200 500))
                  'f.l1'⎕WC'Label' 'No other branches'(25 100)(30 400)
                  'f.b'⎕WC'Button' 'Ok'(75 200)(30 50)('Event' 'Select' 1)
                  ⎕DQ'f'
              :Else
                  :If del≡0
                      lmsg←'Please select the branch you wish to checkout to.'
                  :Else ⋄ lmsg←'Please select the branch you wish to delete.'
                  :EndIf
                  :With 'f'⎕WC'Form' 'Select branch'('Size'(200 500))
                      'l1'⎕WC'Label'lmsg(25 50)(30 400)
                      'l2'⎕WC'Label'lmes(50 50)(30 400)
                      'cb'⎕WC'Combo'obrn('Posn' 100 100)(40 200)
                      'b1'⎕WC'Button' 'Ok'(150 150)(30 60)('Event' 'Select' '##.checkbrn'(fpath rch del))
                      'b2'⎕WC'Button' 'Cancel'(150 350)(30 60)('Event' 'Select' 1)
                  :EndWith
                  ⎕DQ'f'
              :EndIf
          :Else ⋄ rch ROM'Cancelled'
          :EndIf
      :Else
          ERRBOX
      :EndTrap
      r←0 0⍴''
    ∇

    ∇ res←rha checkbrn evntmsg;brn;cmdline;fpath;rch;bmsg;na;del
      fpath rch del←rha
      brn←'f.cb'⎕WG'Text'
      :If del≡0
          cmdline←'git -C ',fpath,' checkout ',brn
          bmsg←'Checkout to branch ',brn
      :Else ⋄ cmdline←'git -C ',fpath,' branch -D ',brn
          bmsg←brn,' deleted'
      :EndIf
      ⎕CMD cmdline
      na←rch ROM bmsg
      res←'f' 'close'
    ∇

    ∇ res←RCHECK args;Rbol;rch
      Rbol←(Upper args)∊(⊂Upper'-shell')
      :If ∨/Rbol
          args←args/⍨~Rbol
          rch←0
      :Else ⋄ rch←1
      :EndIf
      res←args rch
    ∇
    ∇ r←{lha}RunGitRevert args;fpath;brn;rch;⎕IO;⎕ML;pargs
 ⍝ reverts changes back to last commit
      ⎕IO ⎕ML←1
      :Trap 0
          INTNS
          :If 900⌶0
              args⊆⍨←~args∊' ,'
              pargs rch←RCHECK args
              fpath←FINDPATH⊃pargs
          :Else ⋄ fpath rch←args
          :EndIf
          brn←RunGitBranch fpath
          '#'⎕WS'Coord' 'Pixel'
          :With 'rus'⎕WC'Form' 'REVERT!'('Size' 250 400)
              'La'⎕WC'Label' 'REVERT CHANGES, are you sure?'(10 10)(50 390)
              'yb'⎕WC'Button' 'Yes'(100 70)(50 70)('Event' 'Select' '##.RGR_CSURE'('Y'rch fpath))
              'nb'⎕WC'Button' 'No'(100 180)(50 70)('Event' 'Select' '##.RGR_CSURE'('N'rch fpath))
          :EndWith
          ⎕DQ'rus'
          r←⎕SE.MJHSoftware.Git.Text2
      :Else
          ERRBOX
          r←0 0⍴''
      :EndTrap
     
    ∇

    ∇ INTNS
      :If 0=⎕NC'⎕SE.MJHSoftware.Git'
          '⎕SE.MJHSoftware.Git'⎕NS''
      :EndIf
    ∇


    ∇ r←rha RGR_CSURE evntmsg;cmdl;fpath;rch;usure
      usure rch fpath←rha
      :Select usure
      :Case 'Y'
          cmdl←'git -C ',fpath,' reset --hard'
          ⎕CMD cmdl
          cmdl←'git -C ',fpath,' clean -fd'
          ⎕CMD cmdl
          rch ROM'Reverted changes'
          ⎕SE.MJHSoftware.Git.Text2←'yes'
          r←'rus' 'close'
      :Case 'N'
          ⎕SE.MJHSoftware.Git.Text2←'no'
          r←'rus' 'close'
      :EndSelect
    ∇

    ∇ r←buffer FixSysVars name;m;k;a;n;q
      name←name↓⍨'⎕'=1↑name
      r←buffer
      m←(Upper(≢name)↑¨buffer)≡¨⊂n←Upper name
      :If 0≠+/m
          k←⍬⍴¯1↑⍸m
          q←((⊂n)∊'LX' 'WSID')/''''
          ⍎'#.⎕',n,'←',q,q,⍨{⍵↓⍨+/∧\⍵∊' ='}(≢n)↓k⊃r
          r⌿⍨←~m
      :EndIf
    ∇

    ∇ {r}←DorS ROM msgdis
 ⍝ msgdis is the message to be displayed
 ⍝ DorS is a boolean 1 = Workspace 0 = desktop
      :If DorS
          ⎕←msgdis
          r←0 0⍴''
      :Else
          'c'⎕WC'Form'('Size'(200 500))
          'c.l'⎕WC'Label'msgdis
          'c.b1'⎕WC'Button' 'Ok'(150 225)(30 50)('Event' 'Select' 1)
          ⎕NQ'c.b1' 'GotFocus'
          ⎕DQ'c'
          r←0 0⍴''
      :EndIf
    ∇
    ∇ r←RunGitLoad file;extn;name;dir;f;a;i;b;c;d;m;k;root
 ⍝ Loads the dws as represented by the workspace.lws directory
 ⍝ workspace = dws workspace name
 ⍝             .lws indicates this is a linked ws
 ⍝ file ←→ full name to workspace.lws, .lws is assumed if not given
 ⍝
 ⍝ Builds a linked workspace using a .defn file in the directory
 ⍝ this file contains the lines needed to build ws if more complicated than default
 ⍝ original BindingWS.dws is build from directories
 ⍝ BindingWS.lws
 ⍝ Compiler.lws
 ⍝ The directory BindingWS.lws contains a .defn file which contains
 ⍝           #.MJH_WS   .
 ⍝ as non-standard link command . means the parent directory
 ⍝ If no .defn file is found the link is assumed to be
 ⍝            #   .
 ⍝
     file←file↓⍨+/∧\file='"'  
     file←file↓⍨-+/∧\⌽file='"'
      file←rtb rlb file        ⍝ Removes any leading trailing blanks from ] command line
      dir name extn←1 ⎕NPARTS file
      :If (Upper extn)≢'.LWS'
          name,←extn
          extn←'.lws'
      :EndIf
      :If ⎕NEXISTS f←dir,name,extn    ⍝ Directory exists
          :If ⎕NEXISTS f,'/.Defn'     ⍝ There is a .Defn file
              ⎕WSID←'*',¯4↓f
              a←,1⊃⎕NGET 1,⍨⊂f,'/.Defn'
              a←{⍵↓⍨'-⎕'∊⍨1↑⍵}¨a
              a←{⍵↓⍨+/∧\' '=⍵}¨a
              a/⍨←~((≢'VERSION')↑¨⊆Upper a)∊⊆'VERSION'
              a←a FixSysVars'LX'
              a←a FixSysVars'PP'
              a←a FixSysVars'IO'
              a←a FixSysVars'ML'
              a←a FixSysVars'WSID'
              a←(0≠≢¨a~¨' ')/a
              a/⍨←'LOCK'∘≢¨4↑¨Upper a
              :If 0=≢a     ⍝ perform the default linkage
                  root←'#'
                  ⎕SE.UCMD'Link.Create # ',f,' -source=dir '
                  ⎕WSID←'*',¯4↓f
              :Else
                  :For i :In ⍳≢a
                      b←i⊃a
                      c←b⍳' '
                      d←(c-1)↑b
                      b←rlb rtb c↓b
                      :If b≡,'.'
                      :OrIf 0=≢b
                          b←f
                      :EndIf
                      root←d
                      ⎕SE.UCMD'Link.Create ',d,' ',b,' -source=dir '
                  :EndFor
              :EndIf
          :Else    ⍝ perform the default linkage
              root←'#'
              (⎕JSON'{"source":"dir"}')⎕SE.Link.Create'#'f
              ⎕WSID←'*',¯4↓f
          :EndIf
          (⎕IO ⎕ML ⎕PP)SetSysVars f root
          r←'* Linked ws ',(¯4↓f),' loaded'
      :Else
          r←'? Linked ws ',(¯4↓f),' NOT found'
      :EndIf
    ∇

    ∇ ERRBOX;err
      :With 'err'⎕WC'Form' 'Error'('Size'(200 200))
          'lb'⎕WC'Label' 'APL Error'('Size'(150 150))
          'eb'⎕WC'Button' 'Ok'(150 120)(30 60)('Event' 'Select' 1)
      :EndWith
      ⎕DQ'err'
    ∇

    ∇ {la}SetSysVars fr;d;dir;f;r;a;io;ml;pp;root
      :If 900⌶0 ⋄ (io ml pp)←1 3 10
      :Else ⋄ (io ml pp)←la
      :EndIf
      (f root)←fr
      :If ⎕NEXISTS f,'/.Defn'     ⍝ There is a .Defn file
          a←,1⊃⎕NGET 1,⍨⊂f,'/.Defn'
          a←{⍵↓⍨'-⎕'∊⍨1↑⍵}¨a
          a←{⍵↓⍨+/∧\' '=⍵}¨a
          a←a FixQVars root'IO'
          a←a FixQVars root'ML'
          a←a FixQVars root'PP'
      :EndIf
      :If 0≠≢d←GetDirs f
          :For dir :In (⊂f,'/'),¨d
              (io ml pp)SetSysVars(f,'/',dir)(root,'.',dir)
          :EndFor
      :EndIf
    ∇

    ∇ r←buffer FixQVars(root name);m;k;a;n
     ⍝
      name←name↓⍨'⎕'=1↑name
      r←buffer
      m←(Upper(≢name)↑¨buffer)≡¨⊂n←Upper name
      :If 0≠+/m
          k←⍬⍴¯1↑⍸m
          ⍎(Lower name),'←',root,'.⎕',n,'←',{⍵↓⍨+/∧\⍵∊' ='}(≢n)↓k⊃r
          r⌿⍨←~m
      :EndIf
    ∇

:EndNamespace
