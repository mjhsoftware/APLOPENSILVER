:Namespace QWC
    ⎕io ⎕ml←1 3

    Upper←{1(819⌶)⍵}

    ∇ r←ReadConfig ra;a;sf;m
      :If 0=×/⍴ra
          :Trap 0
            ⍝  sf←⎕SE.input.c.SourceFile
              sf←⍎(''##.⎕NS''),'.SourceFile'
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
      :Else
          a←1⊃⎕NGET(ra,'.dcfg')1
          a~←⊂''
          m←~{'{},'∊⍨⍬⍴¯1↑⍵↓⍨-+/∧\⌽⍵=' '}¨a
          m[¯1+⍴m]←0
          a←⊃a,¨m\','
          a←,a
          ((a='\')/a)←'/'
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

    ∇ r←List;desc;cmds
      cmds←'qWCInit' 'Initialises qWC' 'QWCStop' 'Stops QWC' 'QWCWith' 'Runs With tool' 'Fire' 'Loads Fire'
      (cmds desc)←⊂[1]((⌊0.5×⍴cmds),2)⍴cmds
      r←⎕NS¨(⍴cmds)⍴⊂''
      r.Group←((¯1+≢r)⍴⊂'QWC'),⊂'Fire'
      r.Name←cmds
      r.Parse←(≢cmds)⍴⊂''
      r.Desc←desc,(⍴desc)↓(≢cmds)⍴⊂''
    ∇

    ∇ r←Help Cmd
      :Select Upper Cmd
      :Case 'QWCINIT'
          r←'Initialises qWC System'
      :Case 'QWCSTOP'
          r←'Stops qWC System'
      :Case 'QWCWITH'
          r←'Runs the With tool'
      :Case 'FIRE'
          r←'Loads Fire'
      :Else
          r←'?? Unknown help'
      :EndSelect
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

    ∇ r←Run(Cmd Arg);a;ct;ty;path;file;MJHProperties;BaseDir;WSDir;DataDir;UserDir;ConfigDir;PORT;UpArg;ind;pind;cfg;CLIENTPORT;CLIENTFILE;DefaultBrowser;Output;url;qstyle;tokenid;client;m;ns
   ⍝
      r←0 0⍴''
      Arg←'"'~¨⍨Arg⊆⍨~(Arg∊', -=')∧0=2|+\Arg='"'
      UpArg←Upper Arg
     
  ⍝ Finding the directory location
      :Trap 0
          cfg←ReadConfig''
      :Else ⋄ cfg←⎕NS''
      :EndTrap
     
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'OUTPUT' ⋄ Output←(ind+1)⊃Arg
      :Else ⋄ Output←cfg GetConfig'Output' ''
      :EndIf
      Output,←(~'/\'∊⍨¯1↑Output)/'/'
     
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'URL' ⋄ url←(ind+1)⊃Arg
      :Else ⋄ url←cfg GetConfig'Connection' 'localhost'
      :EndIf
     
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'CLIENT' ⋄ client←'Yy'∊⍨1↑(ind+1)⊃Arg
      :Else ⋄ client←0
      :EndIf
     
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'QSTYLE'
          qstyle←(ind+1)⊃Arg ⍝ Is the Queue window (' ' or 'Nor'mal)=Normal, 'Hid'den=Hidden, 'Min'=Minimized, 'Max'=Maximized
      :Else ⋄ qstyle←cfg GetConfig'QStyle' ' '
      :EndIf
      qstyle←0 0 1 2 3 0['   ' 'NOR' 'HID' 'MIN' 'MAX'⍳⊂Upper 3↑qstyle]
     
  ⍝ Get default browser to start
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'DEFAULTBROWSER' ⋄ DefaultBrowser←(ind+1)⊃Arg
      :Else ⋄ DefaultBrowser←cfg GetConfig'DefaultBrowser' ''
      :EndIf
     
  ⍝ Looking for the Application Config file
  ⍝    :If (⍴UpArg)≥1+ind←UpArg⍳⊂'ConfigDir' ⋄ ConfigDir←(ind+1)⊃Arg
  ⍝    :Else ⋄ ConfigDir←cfg GetConfig'ConfigDir' 'ConfigDir/'
  ⍝    :EndIf
  ⍝    ConfigDir,←(~'/\'∊⍨¯1↑ConfigDir)/'/'
     
      ConfigDir←'Config/'
      :If ⎕NEXISTS Output,ConfigDir,'config.dcfg'
          ct←⊃,/';',¨1⊃⎕NGET 1,⍨⊂Output,ConfigDir,'config.dcfg'
          ct←(~ct∊';, =')⊆ct
          ct←((⌊0.5×⍴ct),2)⍴ct
          ct[;1]←Upper ct[;1]
      :Else ⋄ ct←0 2⍴⊂''
      :EndIf
     
  ⍝ Finding clientport from args, config file or default
      :If (⍴UpArg)≥1+ind←UpArg⍳⊂'CLIENTPORT' ⋄ CLIENTPORT←⊃(//)⎕VFI(ind+1)⊃Arg
      :ElseIf (1⊃⍴ct)≥pind←ct[;1]⍳⊂'CLIENTPORT' ⋄ CLIENTPORT←2⊃ct[pind;]
      :Else ⋄ CLIENTPORT←1236
      :EndIf
     
      :Select Upper Cmd
      :Case 'QWCINIT'
          :If 0=≢Output ⋄ Output←'c:/Dyalog/Cmd/QWC/Output/'
          :EndIf
     
          #.⎕EX'MJH_CS'
          #.⎕CY Output,'QWC/Client'
     
          (url CLIENTPORT DefaultBrowser qstyle)#.MJH_CS.RunQWCClient Output
      :Case 'QWCSTOP'
          #.MJH_CS.CSStop←1 
      :Case 'QWCWITH'   
          ns←⍎1⊃Arg
         WithUpdate ns 
      :Case 'FIRE'
         ⎕se.UCMD'Link.Import # C:\Dyalog\cmd\Fire\Fire.lws' 
      ⍝   ⎕se.UCMD'Link.Import # D:\Work\Kai\repo\Fire\Fire.lws'
          #.onLoaded←'#.Fire.r'
          ⎕se.UCMD 'QWCInit'
      :Else
          r←'? Unknown Command'
      :EndSelect
    ∇

    ∇ {lha}WithUpdate rha;a;b;fn;c;d
     
⍝  rha is the starting namespace
⍝ #.Fire.TestCases.Test_acre_002
      :If 0=⎕NC'lha' ⋄ lha←⍬
      :EndIf
      :If rha∊lha ⋄ :Return
      :EndIf
      lha,←rha
      a←rha.⎕NL ¯9.1
      :If 0=≢a
          ⎕←'1'rha
          b←(rha.⎕NL ¯3)~'WithUpdate' 'WithTool'
          :For fn :In b
              c←rha.⎕CR fn 
              d←⍸(∨/'.#.qW'⍷c)∨(∨/'.#.qNEW'⍷c)∨∨/'.#.qNew'⍷c 
              :If 0≠≢d
                  c←↓c
                  c[d]←WithTool¨c[d]
                  ⎕←rha.⎕FX c
              :EndIf
          :EndFor
      :Else
          a←rha~⍨rha.⍎¨a
          (⊂lha)WithUpdate¨a
          b←(rha.⎕NL ¯3)~'WithUpdate' 'WithTool'
          :For fn :In b
              c←rha.⎕CR fn
              d←⍸(∨/'.#.qW'⍷c)∨(∨/'.#.qNEW'⍷c)∨∨/'.#.qNew'⍷c 
              :If 0≠≢d
                  c←↓c
                  c[d]←WithTool¨c[d] 
                  ⎕←rha.⎕FX c
              :EndIf
          :EndFor
      :EndIf
    ∇

    ∇ r←WithTool rha;qPos;e1;e1pos
     
⍝ rha example
     
⍝ n.HitList←⍎var(n.Form.#.qWC) Stuff
      r←rha
      :For qPos :In ⌽⍸'.#.qW'⍷r
          e1←qPos↑r
          e1pos←¯1↑⍸e1∊' ''(←'
     
          r←(e1pos↑e1),'#.qW',((qPos+5)⊃r),' #.qWith ',(¯1↓e1pos↓e1),' ⊢',r↓⍨qPos+5
     
      :EndFor 
      :For qPos :In ⌽⍸'.#.qNew'⍷r
          e1←qPos↑r
          e1pos←¯1↑⍸e1∊' ''(←'
          r←(e1pos↑e1),'#.qNew #.qWith ',(¯1↓e1pos↓e1),' ⊢',r↓⍨qPos+6
     
      :EndFor  
      :For qPos :In ⌽⍸'.#.qNEW'⍷r
          e1←qPos↑r
          e1pos←¯1↑⍸e1∊' ''(←'
          r←(e1pos↑e1),'#.qNEW #.qWith ',(¯1↓e1pos↓e1),' ⊢',r↓⍨qPos+6
     
      :EndFor
    ∇
:EndNamespace
