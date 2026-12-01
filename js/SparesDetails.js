// JScript File
 var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
   

  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;


function fnopenissue()
{
    var hid_id=document.getElementById(pageCtrlBaseStr+"hidpb");
    window.open("../Service/TN_Spares_Issues.aspx?id=0&jobid=" + hid_id.value);

}

function fnopenreturn()
{
    var hid_id=document.getElementById(pageCtrlBaseStr+"hidpb");
    window.open("../Service/TN_Spares_Return.aspx?id=0&jobid=" + hid_id.value);

}

function fnrefresh()
{
    postBackHiddenField(pageCtrlBaseStr+"hidrefresh")
}

 function fnClick(linkIndex)
{
    
    hid_id=document.getElementById(pageCtrlBaseStr+"hidpb");

if(linkIndex=="1")
window.location.href="../Service/TN_Job_Card.aspx?id=" + hid_id.value;
if(linkIndex=="2")
window.location.href="../Service/TN_Spares_Details.aspx?id="  + hid_id.value;
if(linkIndex=="3")
window.location.href="../Service/TN_Job_Completion.aspx?id=" + hid_id.value;
}
 
  function fnFormatGrid()
                {
                        
                   
                }
             
         function fnGeneral()
                {
                  
                }   
                
                
     function RequestHandlerload() 
                {
              
                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
             fnFormatGrid();
                } 
            
            function fnpageload()
                {
                 
                 
                fnFormatGrid();
                }