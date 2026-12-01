    var strService="PurchaseOrderService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
   
   var cboFinYear;
   var txtCurrentFinYear;
    
   
   function fnElements()
         {         
         cboFinYear=document.getElementById(ctrlBasestr+"cboFinYear");
         //txtCurrentFinYear=document.getElementById(ctrlBasestr+"txtCurrentFin");
         lblErrorMsg=document.getElementById(ctrlBasestr+"lblErrorMsg");
         }
          

function fnFinvalidate()
       
           { 
          
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                return false;
                fnElements();
              
               if(cboFinYear.value=="-1") 
                      strerrmsg+="FinYear \n";
                      
                                     
                   if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        var intIndex =1;
                        //txtCurrentFinYear.value=cboFinYear.value + "-" + (parseFloat(cboFinYear.value)+parseFloat(intIndex));
                        //lblErrorMsg.innerText="FinYear Successfully Changed"
                        return true;
                        
     
          }
                    
          function fnFormatGrid()
   {
//               var ctrlBasestr=masterctrl +"_" + contentholder+"_";
//               var divamod=document.getElementById(ctrlBasestr + "AMDVC");
//                        divamod.disabled=true;
   }
   function fnGeneral()
   {
//   var ctrlBasestr=masterctrl +"_" + contentholder+"_";
//               var divamod=document.getElementById(ctrlBasestr + "AMDVC");
//                        divamod.disabled=true;
   }
   
   function fnclear()
            {    
                fnElements();
                cboFinYear.value="-1";
             }