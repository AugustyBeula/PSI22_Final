// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var Gridctrlstrloc=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStroc =masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var usrcomplaint;
var usrcomplaintid;
var txtcomplaintidpopup;
var hid_complaintid;    
var gvcomp;
 
function fnAssignComplaints()
{

                       usrcomplaint = document.getElementById(Gridctrlstrloc+"usrctrl_Complaint_txtsearch");
                       usrcomplaintid = document.getElementById(Gridctrlstrloc+"usrctrl_Complaint_id");
                       txtcomplaintidpopup = document.getElementById(Gridctrlstrloc+"txt_ComplaintIdpopup");
                       hid_complaintid=document.getElementById(pageCtrlBaseStr+"hidcomplaintid");
                       gvcomp=document.getElementById(pageCtrlStroc +"GV_IdeaGrid");

                        if (usrcomplaint!=null && usrcomplaintid!=null)
                        {
                           txtcomplaintidpopup.value = usrcomplaintid.value; 
                        }
                     
                       
                        
}


 
function fnGridValidateComplaints()
            {
         
                    fnAssignComplaints();
                     var strerrmsg="";
                     
          
                        
                      if(trimAll(usrcomplaint.value)=="") 
                         strerrmsg+="Complaints\n";
          
                     
                      if(trimAll(usrcomplaint.value)!="") 
                      if(trimAll(usrcomplaintid.value)=="") 
                         strerrmsg+="Complaints\n";
                     
                             
                             
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                     //   hid_complaintid.value= hid_complaintid.value + "," + usrcomplaintid.value;  
                        return true;
            }
            
            
      
            