// JScript File


var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_"; 
 
    var cboPropertyGroup;
    var cboPropertyName;
   

  
       

         function fnElements()
         {
               cboPropertyGroup=document.getElementById(ctrlstr+"cboPGroup");
               cboPropertyName=document.getElementById(ctrlstr+"cboPName");              
               hid_valueruturn=document.getElementById(ctrlstr+"hid_valueruturn");
         }
                        
          
         function fnvalidate()
            {
                    var strerrmsg="";
                    fnElements();
                                      
                                    
                    if(trimAll(cboPropertyName.value)=="-1") 
                        strerrmsg+="Property Name\n";
                   
                    if(trimAll(cboPropertyGroup.value)=="-1") 
                        strerrmsg+="Property Group\n";
                   
                    if(strerrmsg!="")
                        {
                            alert("Select\n" +strerrmsg);
                            hid_valueruturn.value="0"; 
                            return false;
                            
                        }
                    else
                        {
                         hid_valueruturn.value="1";  
                         return true;
                        }
                       
                        
            }
        
 
function fnGroupSelect()
{
     fnElements();
  
     document.getElementById(ctrlstr+"hid_pg").value = cboPropertyGroup.value;
     postBackHiddenField(ctrlstr+'hid_pg');
}


function fnPropSelect()
{

     fnElements();
     document.getElementById(ctrlstr+"hidpg").value = cboPropertyGroup.value;
     postBackHiddenField(ctrlstr+'hid_PName');

}

function fnclear()
{
    fnElements(); 
    hid_valueruturn.value="0"; 
    return true;  
}

function fncboPGroup()
{
     fnElements();
     
//     if(trimAll(cboPropertyName.value)=="-1") 
//        strerrmsg+="Property Name\n";
//        
//        if(strerrmsg!="")
//        {
//            alert("Enter Valid Data for.\n" +strerrmsg);
//            return false;
//        }
//        else
//        {
            document.getElementById(ctrlstr+"hid_pg").value = cboPropertyGroup.value;
            postBackHiddenField(ctrlstr+'hid_PName');
            //return true;
            
//        }
}
