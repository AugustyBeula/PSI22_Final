// JScript File
var strService="CountryService";
 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr = masterctrl + "_" + contentholder + "_";

var txt_Name;
var txt_Alias;
var cbo_CurrencyID;
var txthi_txtid;
var chk_Active;

        function fnservice()
            {
                return strService;
            }

        function fnElements()
        {
            
                txt_Name=document.getElementById(ctrlstr+"txtName");
                txt_Alias=document.getElementById(ctrlstr+"txtAlias");
                cbo_CurrencyID=document.getElementById(ctrlstr+"cboCurrencyID");
                chk_Active=document.getElementById(ctrlstr+"chkActive");
                txthi_txtid=document.getElementById(ctrlstr+"hid_id");
            }


        function fnvalidate()
        {
            
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                    var lblMsg=document.getElementById("lblmsg");
                    lblMsg.innerText ="";                  
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Country Name\n";
                        
                    if(cbo_CurrencyID.selectedIndex=="0")
                       strerrmsg+="Currency\n";
                    
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    
                            return true;
            }
        
        function CallWebMethod(methodType)
            {
          
                var lblMsg=document.getElementById("lblmsg");
                    lblMsg.innerText ="";
                
                var stractive=true;
                var strinactive=false;
                 
                    fnElements();
                 
                var strparam=""
                     
                    switch(methodType)
                        {
                       
                            case "insert":
                                ModeFlag=true;
                                strparam=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                                strparam += fnconcat("Alias" , OleDbTypeVarChar , txt_Alias.value, 1);
                                strparam += fnconcat("CurrencyID" , OleDbTypeInteger  , cbo_CurrencyID.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,1);
                                strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                                
                                return strparam;
                                break;
                              
                            case "update":
                                ModeFlag=true;
                                strparam = fnconcat("CountryID" , OleDbTypeInteger  ,txthi_txtid.value,1);
                                strparam +=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                                strparam += fnconcat("Alias" , OleDbTypeVarChar , txt_Alias.value, 1);
                                strparam += fnconcat("CurrencyID" , OleDbTypeInteger  , cbo_CurrencyID.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , chk_Active.checked,1);
                                strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                               
                                return strparam;
                                break;
                            
                            case "delete":
                               ModeFlag=true;
                                strparam = fnconcat("CountryID" , OleDbTypeInteger  ,txthi_txtid.value,0);
                               
                                return strparam;
                                break;
                               
                            case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_Country";
                                break;
                                
                            case "Report":
                                window.open("../Reports/RP_Country.aspx");
                                break;
                        }
        
            }
            
            
            
            
        function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Country:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Country",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Country Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Country", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Country", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }


            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Country", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Country", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDelDisErr("Country", result, "Deletion", "Deleted",lblMsg  );
//          }
    
    function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Country", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Country",lblMsg);
            }
            
            
        function fnclear()
           {
                fnElements();
                 if(ModeFlag==false)
                  {
                txt_Name.value="";
                txt_Alias.value="";
                cbo_CurrencyID.selectedIndex="0";
                fnusctrl_Clear();
                
                var divaActive=document.getElementById("divActive");
                divaActive.style.display="none";
                txt_Name.focus();
                }
                 if(ModeFlag==true)
                 {
                 var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                 }
            }
            
            
            function fnFormatGrid()
            {

               fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
               fn_SetCtrlColors();
               fnload(1);
            }