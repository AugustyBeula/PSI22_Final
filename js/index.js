var txt_Login;
var txt_Password;
var ctrlstr="ctrlLogin_";
var lblErrormsg;

       function fnElements()
            {
                txt_Login=document.getElementById(ctrlstr+"txtLogin");
                txt_Password=document.getElementById(ctrlstr+"txtPassword");
                lblerrmsg=document.getElementById(ctrlstr+"lblerrmsg");
                lblErrormsg=document.getElementById(ctrlstr+"lblErrormsg");
            }
            function fnvalidate() {
            var strerrmsg="";
                    fnElements();
                             lblerrmsg.innerText="";       
                    
                    lblErrormsg.innerText="";
                    
                    if(trimAll(txt_Login.value)=="") 
                        strerrmsg+="Login Name \n";
                    
                    if(trimAll(txt_Password.value)=="") 
                        strerrmsg+="Password \n";
                                                  
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            txt_Login.focus();
                            return false;
                        }
                    else
                    
                            return true;
            }
                    
                 function RequestHandlerload() 
                {
                   
              //      Sys.WebForms.PageRequestManager.getInstance().add_endRequest(Loginclear);
                }
              
/*function Loginclear()
            {
             
            fnElements();
            txt_Login.value="";
            txt_Password.value="";
            txt_Login.focus();
            //alert("Enter Valid Login Details");
            }
             */
        function Loginclear()
            {
                fnElements();
                lblErrormsg.innerText="";
                txt_Login.value="";
                txt_Password.value="";
                txt_Login.focus();
                lblErrormsg.style.display="none";
                return false;
            }
