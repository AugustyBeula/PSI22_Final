
var ddStage;
var hidid;
  
 function RequestHandlerload()
    {
    }
 function fnGeneral()
    {
      
    } 
 function fnElements()
    {
        ddStage = document.getElementById("ddStage");
        hidid = document.getElementById("hidid");
    }
  
 function fnSelectStageDetails() 
    { 
    
     fnElements(); 
     var Stage=ddStage.value;
//     window.opener.fnFindStage(Stage);
     //     self.close();
     window.open("../Reports/RP_JobCardNewPrint.aspx?ID=" + hidid.value + "&StageID=" + Stage);
     window.close();
    }
    
function fnreturn()
{
 fnElements();
 var Stage=ddStage.value;
 if(Stage=="-1")
 window.returnValue = "";
}    


         
   
    
