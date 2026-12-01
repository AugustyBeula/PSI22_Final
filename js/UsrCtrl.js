// JScript File

   function fnusctrl_Clear()
        {
                     
           var divamod=document.getElementById("divmod");
           var divadel=document.getElementById("divdel");
           var divaSearch=document.getElementById("divSearch");
           var divaReport=document.getElementById("divReport");
           var divaprint=document.getElementById("divprint");
 
           divamod.style.display="none";
           divadel.style.display="none";
           divaSearch.style.display="table-cell";
           divaReport.style.display="table-cell";
           divaprint.style.display="none";
           
               if  (ModeFlag==false)
                    {
                    var divaadd=document.getElementById("divadd");
                    divaadd.style.display="table-cell";
                    }
                    else
                    {
                     var divaadd=document.getElementById("divadd");
                     divaadd.style.display="none";
                     }
       }
       
       
        function fnusrctrl_moddelBlock()
        {
            var divamod=document.getElementById("divmod");
            var divadel=document.getElementById("divdel");
            divamod.style.display="table-cell";
            divadel.style.display="table-cell";
        }
 
 
        function fnAddctrlSetting()
         {
              var divaadd=document.getElementById("divadd");
              var divaReport=document.getElementById("divReport");
              var divaprint=document.getElementById("divprint");
            
              divaadd.style.display="none";
              divaReport.style.display="table-cell";
              divaprint.style.display="table-cell";
         }
 
         function fnctrlSetting()
         {
            var divaReport=document.getElementById("divReport");
            var divaprint=document.getElementById("divprint");
            divaReport.style.display="table-cell";
            divaprint.style.display="table-cell";
         }
 
         function RequestHandlerload() {

             Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);

             //             Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(fnpageload);
             //                var prm = Sys.WebForms.PageRequestManager.getInstance();
             //              if (prm.get_isInAsyncPostBack()) {
             //                 arg.set_cancel(true);
             //                }
             fnFormatGrid();
         }

            function fnpageload()
                {
                 
                      var ctrl_mode=document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode");
                      var  strck=ctrl_mode.value;
                   
                       if(strck=="1")
                        { 
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="none";
                        var divamod=document.getElementById("divmod");
                        divamod.style.display="table-cell";
                        var divadel=document.getElementById("divdel");
                        divadel.style.display="table-cell";
                        var divaSearch=document.getElementById("divSearch");
                        divaSearch.style.display="table-cell";
                        var divaReport=document.getElementById("divReport");
                        divaReport.style.display="table-cell";
                         var divaprint=document.getElementById("divprint");
                        divaprint.style.display="table-cell";
                        
                        }
                    
                    strck="0";
                    fnFormatGrid();
                }
                
                
                