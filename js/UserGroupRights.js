 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"_" + contentholder+"_";

var dd_users;
var cbo_Modules;
var lbl_errmsg


function fnElements()
{
     
                dd_users=document.getElementById(ctrlstr+"ddusers");
                lbl_errmsg=document.getElementById(ctrlstr+"lblerrmsg");
                cbo_Modules=document.getElementById(ctrlstr+"cbo_Modules");
            }
            
            function fnvalidate(flag)
{
              
                  var strerrmsg="";
                    fnElements();
                                    
                    if(dd_users.value=="-1") 
                        strerrmsg+="UserGroup \n";
                        
                                          
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    {
                        var r;
                        if(flag==1)
                        {
                            r = confirm("Are you sure to Delete ?")
                            if(r==true)
                            return true;
                            else
                            return false;
                         }
                        else
                        return true;
                    }
            }

function fnGridfill()
{
postBackHiddenField(ctrlstr+"hidgridfill");
}

    