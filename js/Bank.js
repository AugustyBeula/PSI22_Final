// JScript File
var strService="BankService";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlstr = masterctrl + "_"  + contentholder + "_";

    var txt_Name;
    var txt_Address1;
    var txt_Address2;
    var txt_Address3;
    var txt_city;
    var cbo_Countryid;
    var cbo_Customerid;
    var txt_Pincode;
    var txthi_id;
    var chk_Active;
 
        function fnservice()
            {
                return strService;
            }

        function fnElements()
        {
         
            txt_Name = document.getElementById(ctrlstr + "txtName");
            txt_Address1 = document.getElementById(ctrlstr + "txtAddress1");
            txt_Address2 = document.getElementById(ctrlstr + "txtAddress2");
            txt_Address3 = document.getElementById(ctrlstr + "txtAddress3");
            txt_city = document.getElementById(ctrlstr + "txtcity");
            txt_Pincode = document.getElementById(ctrlstr + "txtPincode");
            cbo_Countryid = document.getElementById(ctrlstr + "cboCountryid");
            cbo_Customerid = document.getElementById(ctrlstr + "cboCustomerid");
            chk_Active = document.getElementById(ctrlstr + "chkActive");
            txthi_id = document.getElementById(ctrlstr + "hid_id");
            }


        function fnvalidate()
        {
           
                var strerrmsg="";
                 if(fnRestrictSplChars()==false)
                  return false;
                fnElements();
                lblMsg=document.getElementById("lblmsg");
                lblMsg.innerText ="";              
                if(trimAll(txt_Name.value)=="") 
                    strerrmsg+="Name \n";

                if(trimAll(txt_Address1.value)=="") 
                    strerrmsg+="Address1 \n";

                if(trimAll(txt_Pincode.value)=="") 
                    strerrmsg+="Pincode \n";

                if(trimAll(txt_city.value)=="0")
                    strerrmsg+="City \n";

                if(cbo_Countryid.selectedIndex=="0")
                    strerrmsg+="Country \n";

                if(cbo_Customerid.selectedIndex=="0")
                    strerrmsg+="Customer \n";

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
                                strparam += fnconcat("Address1" , OleDbTypeVarChar , txt_Address1.value, 1);
                                strparam += fnconcat("Address2" , OleDbTypeVarChar , txt_Address2.value, 1);
                                strparam += fnconcat("Address3" , OleDbTypeVarChar , txt_Address3.value, 1);
                                strparam += fnconcat("City" , OleDbTypeVarChar  , txt_city.value,1);
                                strparam += fnconcat("Pincode" , OleDbTypeVarChar , txt_Pincode.value, 1);
                                strparam += fnconcat("CountryID" , OleDbTypeInteger  , cbo_Countryid.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , cbo_Customerid.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,1);
                                strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);

                                return strparam;
                                break;

                            case "update":
                                ModeFlag=true;
                                strparam = fnconcat("BankID" , OleDbTypeInteger  ,txthi_id.value,1);
                                strparam +=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                                strparam += fnconcat("Address1" , OleDbTypeVarChar , txt_Address1.value, 1);
                                strparam += fnconcat("Address2" , OleDbTypeVarChar , txt_Address2.value, 1);
                                strparam += fnconcat("Address3" , OleDbTypeVarChar , txt_Address3.value, 1);
                                strparam += fnconcat("City" , OleDbTypeVarChar  , txt_city.value,1);
                                strparam += fnconcat("Pincode" , OleDbTypeVarChar , txt_Pincode.value, 1);
                                strparam += fnconcat("CountryID" , OleDbTypeInteger  , cbo_Countryid.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , cbo_Customerid.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , chk_Active.checked,1);
                                strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)

                                return strparam;
                                break;

                            case "delete":
                                ModeFlag=true;
                                strparam = fnconcat("BankID" , OleDbTypeInteger  ,txthi_id.value,0);
                                return strparam;
                                break;
                                
                            case "clear":
                                strparam = "clear";
                                return strparam;
                                break;    
                                
                            case "Search":
                            
                                return "../Search/Search2005.aspx?tgnm=sr_Bank";
                                break;
                                
                            case "Report":
                            
                                window.open("../Reports/RP_Bank.aspx");
                                break;
                    }

            }
            
            
              function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Bank:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Bank",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Bank Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Bank", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Bank", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }


            
//        function fnInsert(result)
//            { 
//                var lblMsg=document.getElementById("lblmsg");
//                fnDisErr("Bank", result, "Insertion", "Inserted" ,lblMsg );
//            }

//        function fnUpdate(result)
//            {
//                var lblMsg=document.getElementById("lblmsg");
//                fnDisErr("Bank", result, "Updation", "Updated",lblMsg  );
//            }

        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Bank", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Bank",lblMsg);
            }

        function fnclear()
            {
                fnElements();
                 if(ModeFlag==false)
                   {
                txt_Name.value="";
                txt_Address1.value="";
                txt_Address2.value=""; 
                txt_Address3.value="";
                txt_city.value="";
                txt_Pincode.value="";
                cbo_Countryid.selectedIndex="0";
                cbo_Customerid.selectedIndex="0";
                txthi_id.value="";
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

                //  fnCall('clear');
            }
            
            
             function fnFormatGrid()
            {

                fnPrintDisable();
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fnload(1);
            }