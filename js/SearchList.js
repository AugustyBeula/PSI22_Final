// JScript File


                    function pbeventkeydown(ctrlid,tdelay,e,lst,txt)
                    { 
                        txtsearch=txt;var code = e.which;
                        if (code == null){
                                code = e.keyCode;
                                } 
                        if(  code != 9 && code != 40 && code != 38 && code != 13 ){ 
                          pbctrl = ctrlid;  
                          delay = tdelay;   
                          InitializeTimer(); 
                           return true;}
                        if( code == 40 || code == 38) 
                         {
                          try{
                              document.getElementById(lst).style.display='table-cell';
                              document.getElementById(lst).focus();
                          }catch(err){}}
                          if(code==9){
                            try{
                          `     document.getElementById(lst).style.display='none';
                               }catch(err){}
                            }
                     }  
                           
                           
                    function ItemScroll(ctrlid,txt,lst,id){
                        var ctxt =document.getElementById(txt);
                        var clst=document.getElementById(lst); 
                        var cid=document.getElementById(id);
                        ctxt.value=clst.options[clst.selectedIndex].text;
                        cid.value=clst.options[clst.selectedIndex].value; 
                        }
                        
                    function InitializeTimer(){
                              secs = 1;
                              StopTheClock();
                               StartTheTimer();
                               }
                    function StopTheClock()  
                    {
                     if(timerRunning)clearTimeout(timerID);
                     timerRunning = false;
                     }
                     
                   function StartTheTimer(){
                      if (secs==0){StopTheClock();  
                       postBackHiddenField(pbctrl);
                       }
                       else
                       {
                       secs = secs - 1;
                       timerRunning = true;
                       timerID = self.setTimeout('StartTheTimer()', delay);
                       }
                       } 
                       
        function ItemSelected(textEvent,lst,txt,sel){
                  var code = textEvent.which;
                  if (code == null){code = textEvent.keyCode;}
                  if( code == 9 ){document.getElementById(lst).style.display='none';}
                  if( code == 13 ) 
                    {postBackHiddenField(sel);document.getElementById(lst).style.display='none';document.getElementById(txt).focus();return true;}
                    return false;
                    }
                    
        function ItemSelectedMouse(lst,txt,sel,id)  
                {
                 postBackHiddenField(sel);
                 var ctxt =document.getElementById(txt);
                 var clst=document.getElementById(lst);
                 var cid=document.getElementById(id);  
                 ctxt.value=clst.options[clst.selectedIndex].text;cid.value=clst.value;  
                 clst.style.display='none';ctxt.focus();
                 }
