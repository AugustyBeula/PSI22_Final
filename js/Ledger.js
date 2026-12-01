// JScript File
  var strService="LedgerService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  
  var txt_id;
  var txt_Name;
  var cbo_GroupName;
  var chk_Group;
  var cbo_LedgerType;
  var cbo_OutStandings;
  var cbo_Branch;
  var txt_Address1;
  var txt_Address2;
  var txt_City;
  var txt_Pincode;
  var txt_Phone;
  var div_Address;
  var btn_Address;
  var hid_PayParty;
  var hid_RecParty;
  var hid_BankAC;
  var hid_Reserved;
  var hid_LAIE;
  var div_Group;
  var hidFillGroupNames;
  var hid_propertyData;
  var chkRequireBR;
  var HidVoucherRaiseFlag;
  
  
  var CboAttributeGroup;//RamaKrishnan 09-Feb-2011
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
       
         {          
             txt_id=document.getElementById(ctrlstr+"hid_id");
             txt_Name=document.getElementById(ctrlstr+"txtName");
             cbo_GroupName=document.getElementById(ctrlstr+"cboGroupName");
             chk_Group=document.getElementById(ctrlstr+"chkGroup");
             cbo_LedgerType=document.getElementById(ctrlstr+"cboLedgerType");
             cbo_OutStandings=document.getElementById(ctrlstr+"cboOutStandings");
             cbo_Branch=document.getElementById(ctrlstr+"cboBranch");
             
             txt_Address1=document.getElementById(ctrlstr+"txtAddress1");
             txt_Address2=document.getElementById(ctrlstr+"txtAddress2");
             txt_City=document.getElementById(ctrlstr+"txtCity");
             txt_Pincode=document.getElementById(ctrlstr+"txtPincode");
             txt_Phone=document.getElementById(ctrlstr+"txtPhone");
             
             div_Address=document.getElementById(ctrlstr+"divaddress");
             btn_Address=document.getElementById(ctrlstr+"btnAddress");
             hid_PayParty=document.getElementById(ctrlstr+"hidPayParty");
             hid_RecParty=document.getElementById(ctrlstr+"hidRecParty");
             hid_BankAC=document.getElementById(ctrlstr+"hidBankAC");
             
             hid_Reserved=document.getElementById(ctrlstr+"hidReserved");   //Sathis - 26-May-2009
             hid_LAIE=document.getElementById(ctrlstr+"hidLAIE");   //Sathis - 26-May-2009
             div_Group=document.getElementById(ctrlstr+"divGroup"); //Sathis - 26-May-2009
             hidFillGroupNames=document.getElementById(ctrlstr+"hidFillGroupNames"); 
             
             CboAttributeGroup=document.getElementById(ctrlstr+"CboAttributeGroup");//RamaKRishnan 09-Feb-2011
              hid_propertyData =document.getElementById(ctrlstr+"hid_propertyData");
              chkRequireBR=document.getElementById(ctrlstr+"chkRequireBR");//RamaKrishnan 08-Sep-2012
              HidVoucherRaiseFlag=document.getElementById(ctrlstr+"HidVoucherRaiseFlag");//RamaKrishnan 18-Mar-2013
            
          }
          
      function fnviewOutAdd()
        {
            fnElements();
            
            if(cbo_LedgerType.value != -1)
            {
                var strLedType = cbo_LedgerType.value;
                var strSplitLedType = strLedType.split(":");
                                
//                if((hid_PayParty.value==strSplitLedType[1])||(hid_RecParty.value==strSplitLedType[1]))
//                    cbo_OutStandings.disabled=false;
//                else
//                    cbo_OutStandings.disabled=true;
                    
                
                if(strSplitLedType[2]==1)
                    btn_Address.disabled=false;
                else
                {
                    fnAddressVisibility();              
                }
            }
            
        }
        
        function fnAddressVisibility()
        {
            txt_Address1.value="";
            txt_Address2.value="";
            txt_City.value="";
            txt_Phone.value="";
            txt_Pincode.value="";
            btn_Address.disabled=true;  
            div_Address.style.display="none";
        }
        
        function fnviewadd()
        {
             fnElements();
             if(div_Address.style.display=="table-cell")
                div_Address.style.display="none";
             else
                div_Address.style.display="table-cell"
        }
        
        function fngroup()
        {
            fnElements();
            if(chk_Group.checked==true)
            {
                cbo_LedgerType.disabled=true;
                cbo_LedgerType.value=-1;
                cbo_Branch.disabled=true;
                cbo_Branch.value=-1;
                //cbo_OutStandings.disabled=true;
                fnAddressVisibility();
            }
            else
            {
                cbo_LedgerType.disabled=false;
                cbo_Branch.disabled=false;
            }
        }  


          
        function fnvalidate()
       
           { 
           
                 var strerrmsg="";
                 fnElements();
                   
                  if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Name\n";


                  if(cbo_GroupName.value=="-1" || cbo_GroupName.length==0 ) 
                        strerrmsg+="Group Name\n";
                  else
                  {
                    var strGrpDet = cbo_GroupName.value;
                    var strGrpNm =strGrpDet.split(":");
                     if((parseInt(strGrpNm[1])+1)>=255)
                       strerrmsg+="Maximum of Only 255 Levels Allowed Under Each Group\n";
                       
                    //Sathis - 26-May-2009
                    if(hid_Reserved.value == '2')
                        if(hid_LAIE.value != parseInt(strGrpNm[2]))
                            if(hid_LAIE.value == 65)
                                strerrmsg+='ReGrouping allowed with in Asset only. Select any Asset Group\n';
                            else if(hid_LAIE.value == 69)
                                strerrmsg+='ReGrouping allowed with in Expense only. Select any Expense Group\n';
                            else if(hid_LAIE.value == 73)
                                strerrmsg+='ReGrouping allowed with in Income only. Select any Income Group\n';
                            else if(hid_LAIE.value == 76)
                                strerrmsg+='ReGrouping allowed with in Liability only. Select any Liability Group\n';
                            
                    if(cbo_LedgerType.value!="-1" && cbo_LedgerType.length!=0 )
                    { 
                        var strLedType = cbo_LedgerType.value;
                        var strSplitLedType = strLedType.split(":");
                
                        if((strSplitLedType[1]==1 || strSplitLedType[1]==2 || strSplitLedType[1]==4 || strSplitLedType[1]==8) && parseInt(strGrpNm[2])!=65)
                            strerrmsg+='Ledger Type "' + cbo_LedgerType.options[cbo_LedgerType.selectedIndex].text + '" can be set only for Asset\n';
                        else if((strSplitLedType[1]==3 || strSplitLedType[1]==5) && parseInt(strGrpNm[2])!=76)
                            strerrmsg+='Ledger Type "' + cbo_LedgerType.options[cbo_LedgerType.selectedIndex].text + '" can be set only for Liability\n';
                        else if((strSplitLedType[1]==6) && parseInt(strGrpNm[2])!=69)
                            strerrmsg+='Ledger Type "' + cbo_LedgerType.options[cbo_LedgerType.selectedIndex].text + '" can be set only for Expense\n';
                        else if((strSplitLedType[1]==7) && parseInt(strGrpNm[2])!=73)
                            strerrmsg+='Ledger Type "' + cbo_LedgerType.options[cbo_LedgerType.selectedIndex].text + '" can be set only for Income\n';
                    }
                  }     
                  
                  
                    //Commented By Sathis - 25-May-2009    
//                  if(chk_Group.checked==false)             
//                  if(cbo_LedgerType.value=="-1" || cbo_LedgerType.length==0 ) 
//                        strerrmsg+="Ledger Type\n";
//                        
//                  if(cbo_Branch.value=="-1" || cbo_Branch.length==0 ) 
//                        strerrmsg+="Branch\n";
                    //Commented By Sathis - 25-May-2009
         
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
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText = "";
                 
                
                 var stractive=true;
                 var strinactive=false;
                 var strGLP;
                 var strparam="";
                 var Properties_2=0;
                 fnElements();
                 
                  switch(methodType)
                      {
                      case "insert":
                          
                                ModeFlag=true;
                              var ParentGroupId="" ;
                               strparam = fnconcat("Fa_LedgeID" , OleDbTypeInteger  ,  0,1);
                               strparam += fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_Name.value),1);
                               
                               //Sathis - 25-May-2009
                               if (cbo_Branch.value != -1)
                                    strparam += fnconcat("FA_BranchID" , OleDbTypeTinyInt  , cbo_Branch.value,1);  
                               else
                                    strparam += fnconcat("FA_BranchID" , OleDbTypeTinyInt  , 0,1);
                               
//                               if(cbo_GroupName.value=="-1")
//                                   {
//                                      strparam += fnconcat("ParentGroupId" , OleDbTypeTinyInt  ,"",1);
//                                      strparam += fnconcat("GroupLevel" , OleDbTypeTinyInt  ,0,1);
//                                      strparam += fnconcat("LAIE" , OleDbTypeTinyInt  ,"",1);
//                                      strparam += fnconcat("ParentTree" , OleDbTypeVarChar  ,"",1);
//                                    }
//                               else
                               //     {
                                      strGLP = cbo_GroupName.value.split(":");
                                       parentGroupId=strGLP[0];
                                       strparam += fnconcat("ParentGroupId" , OleDbTypeInteger  ,strGLP[0],1); //Parent Group ID
                                       strparam += fnconcat("GroupLevel" , OleDbTypeInteger  ,parseInt(strGLP[1])+1,1); // Parent Group Level
                                       strparam += fnconcat("LAIE" , OleDbTypeTinyInt  ,strGLP[2],1);  //Parent LAIE
//                                       if(trimAll(strGLP[3])=="")
//                                       strparam += fnconcat("ParentTree" , OleDbTypeVarChar  ,"",1);
//                                       else
                                       strparam += fnconcat("ParentLedgerID" , OleDbTypeInteger  ,strGLP[3],1); //Parent Ledger ID
                               //     }
//                                                                           alert(cbo_GroupName.value);
//                                       return false;

                               if(chk_Group.checked)
                                    strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  , 1,1);
                               else
                                    strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  ,0,1);
                               //NAthan
                               /*strparam += fnconcat("FALedgerTypeID" , OleDbTypeInteger  ,cbo_LedgerType.value,1);
                               strparam += fnconcat("BasicFALedgerTypeID" , OleDbTypeTinyInt  ,cbo_LedgerType.value,1);*/
                               
                               //Sathis - 27-May-2009
                               if(cbo_LedgerType.value!="-1")
                               {
                                    var strLedType = cbo_LedgerType.value;
                                    var strSplitLedType = strLedType.split(":");
                        
                                    strparam += fnconcat("FALedgerTypeID" , OleDbTypeInteger  ,strSplitLedType[0],1);
                                    strparam += fnconcat("BasicFALedgerTypeID" , OleDbTypeInteger  ,strSplitLedType[1],1);
                               }
                               else
                               {
                                    strparam += fnconcat("FALedgerTypeID" , OleDbTypeInteger  ,0,1);
                                    strparam += fnconcat("BasicFALedgerTypeID" , OleDbTypeInteger  ,0,1);
                               }
                                                                   
                               
                               strparam += fnconcat("Reserved" , OleDbTypeTinyInt  ,0,1);
                               
                               strparam += fnconcat("FA_LedgerID_Parent" , OleDbTypeInteger  ,strGLP[3],1);  //Sathis - 26-May-2009
                               //Ramakrishnan Begin- 08-Sep-2012
                               if(chkRequireBR.checked)
                                 strparam += fnconcat("RequiresBR" , OleDbTypeInteger  ,1,1);  
                               else
                                 strparam += fnconcat("RequiresBR" , OleDbTypeInteger  ,0,1);  
                               //Ramakrishnan End - 08-Sep-2012   
                   
                   
                             var strAddress="";
                              strAddress = fnconcat("Fa_LedgerID" , OleDbTypeInteger  , "autonumid",1);
                              strAddress += fnconcat("Address1" , OleDbTypeVarChar  ,txt_Address1.value,1);
                              strAddress += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                              strAddress += fnconcat("City" , OleDbTypeVarChar  ,txt_City.value,1);
                              strAddress += fnconcat("Pin" , OleDbTypeVarChar  ,txt_Pincode.value,1);
                              strAddress += fnconcat("Phone" , OleDbTypeVarChar  ,txt_Phone.value,0);
                              //alert(strAddress);
                              strparam = strparam  + "^" +strAddress;
//                              return strparam;
//                              break;  

                               //--------------------------------------------------------------------------------------
                                //Add Param list for Ledger Attribute1 RamaKrishnan 12-Feb-2011
                                    strparam += "^"
                                    strparam += fnconcat("Fa_LedgerID" , OleDbTypeInteger  , "autonumid",1);
                                    for (var intpropid = 1;intpropid<=50;intpropid++)
                                    {
                                    
                                        
					                    var bolatt = false;
					                    
                                        for (var prope = 1 ;prope<= 10;prope++)
                                            {   
                                                var cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
                                                var txtNumber= document.getElementById(ctrlstr+"txtNumber" + prope);
                                                var txtText= document.getElementById(ctrlstr+"txtText" + prope);
                                                var txtData=document.getElementById(ctrlstr+"txtdata" + prope);
                                                                                                                   
                                                if (txtData.value != "")
                                                {
                                                   var strpropdata = txtData.value;
                                                    var arrdata = new Array();
                                                    arrdata = strpropdata.split("`");
                                                    var PropID = parseInt(arrdata[1]); 
                                                    
                                                    if (intpropid == PropID)
                                                    {
                                                        if (cboDropdown.length > 1)
                                                        {
                                                            strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,1);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                            strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtNumber.value,1);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtText.value,1);
                                                        }
                                                        bolatt = true;
                                                        break;
                                                    }
                                                }
                                             }
                                         
                                         if (bolatt ==false)
                                            {
                                                strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , "",1);
                                            }    
                                    }   
                                    
                                     strparam += fnconcat("Mode" , OleDbTypeVarChar  , "I",0);
                        //--------------------------------------------------------------------------------------
                        //Add Param list for Ledger Attribute2 RamaKrishnan 12-Feb-2011
                                            for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
                                                var txtNumber= document.getElementById(ctrlstr+"txtNumber" + prope);
                                                var txtText= document.getElementById(ctrlstr+"txtText" + prope);
                                                var txtData=document.getElementById(ctrlstr+"txtdata" + prope);
                                                 
                                                if (txtData.value != "")
                                                {
                                                    
                                                   var strpropdata = txtData.value;
                                                    var arrdata = new Array();
                                                    arrdata = strpropdata.split("`");
                                                    var PropID = parseInt(arrdata[1]);
                                                                                       
                                                        Properties_2++;
                                                        
                                                        strparam += "^"
                                                        strparam += fnconcat("FAAttributeID" , OleDbTypeInteger  , "0",1);
                                                        strparam += fnconcat("FA_LedgerID" , OleDbTypeInteger  , "autonumid",1);
                                                        strparam += fnconcat("AttributeID", OleDbTypeInteger  , PropID,1);               
                                                        
                                                        if (cboDropdown.length > 1)
                                                        {
                                                            strparam += fnconcat("Value", OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,0);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                           strparam += fnconcat("Value", OleDbTypeVarChar  , txtNumber.value,0);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strparam += fnconcat("Value", OleDbTypeVarChar  , txtText.value,0);
                                                        }

                                                }
                                             }
                            //--------------------------------------------------------------------------------------
                            
                return strparam;
                break; 
                              
                        case "update":
                            
                             ModeFlag=true;
                             var ParentGroupId="" ;
                               strparam = fnconcat("Fa_LedgerID" , OleDbTypeInteger  ,  txt_id.value,1);
                               strparam += fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_Name.value),1);
                               
                               //Sathis - 26-May-2009
                               if (cbo_Branch.value != -1)
                                   strparam += fnconcat("FA_BranchID", OleDbTypeTinyInt, cbo_Branch.value, 1);  
                               else
                                   strparam += fnconcat("FA_BranchID", OleDbTypeTinyInt, 0, 1);  
                               //Sathis - 26-May-2009
                               
                                    
                                      strGLP = cbo_GroupName.value.split(":");
                                       parentGroupId=strGLP[0];
                                       strparam += fnconcat("ParentGroupId", OleDbTypeInteger, strGLP[0], 1); //Parent Group ID
                                       strparam += fnconcat("GroupLevel" , OleDbTypeInteger  ,parseInt(strGLP[1])+1,1); // Parent Group Level
                                       strparam += fnconcat("LAIE" , OleDbTypeTinyInt  ,strGLP[2],1);  //Parent LAIE
                                       strparam += fnconcat("ParentLedgerID", OleDbTypeInteger, strGLP[3], 1); //Parent Ledger ID
                                    //  alert( cbo_GroupName.value);
                                 //   return false;
                               if(chk_Group.checked)
                                    strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  , 1,1);
                               else
                                    strparam += fnconcat("IsGroup" , OleDbTypeTinyInt  ,0,1);
                            
//                               strparam += fnconcat("FALedgerTypeID" , OleDbTypeInteger  ,cbo_LedgerType.value,1);
//                               strparam += fnconcat("BasicFALedgerTypeID" , OleDbTypeTinyInt  ,cbo_LedgerType.value,1);

                               //Sathis - 27-May-2009
                               if(cbo_LedgerType.value!="-1")
                               {
                                    var strLedType = cbo_LedgerType.value;
                                    var strSplitLedType = strLedType.split(":");
                        
                                    strparam += fnconcat("FA_LedgerTypeID" , OleDbTypeInteger  ,strSplitLedType[0],1);
                                    strparam += fnconcat("Basic_FA_LedgerTypeID", OleDbTypeInteger, strSplitLedType[1], 1);
                               }
                               else
                               {
                                    strparam += fnconcat("FA_LedgerTypeID" , OleDbTypeInteger  ,0,1);
                                    strparam += fnconcat("Basic_FA_LedgerTypeID", OleDbTypeInteger, 0, 1);
                               }
                               
                               
                               
                               strparam += fnconcat("Reserved" , OleDbTypeTinyInt  ,0,1);
                               
                               strparam += fnconcat("FA_LedgerID_Parent" , OleDbTypeInteger  ,strGLP[3],1);   //Sathis - 26-May-2009
                               //Ramakrishnan Begin- 08-Sep-2012
                               if(chkRequireBR.checked)
                                 strparam += fnconcat("RequiresBR" , OleDbTypeInteger  ,1,1);  
                               else
                                 strparam += fnconcat("RequiresBR" , OleDbTypeInteger  ,0,1);  
                               //Ramakrishnan End - 08-Sep-2012   
                               
                              var strAddress="";
                              strAddress = fnconcat("Fa_LedgerID" , OleDbTypeInteger  , txt_id.value,1);
                              strAddress += fnconcat("Address1" , OleDbTypeVarChar  ,txt_Address1.value,1);
                              strAddress += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                              strAddress += fnconcat("City" , OleDbTypeVarChar  ,txt_City.value,1);
                              strAddress += fnconcat("Pin" , OleDbTypeVarChar  ,txt_Pincode.value,1);
                              strAddress += fnconcat("Phone" , OleDbTypeVarChar  ,txt_Phone.value,0);
                              strparam  =strparam  + "^" +strAddress;
                              
                              //--------------------------------------------------------------------------------------
                            //Add Param list for Ledger Attribute1 RamaKrishnan 14-Feb-2011
                              
                                    strparam += "^"
                                    strparam += fnconcat("Fa_LedgerID" , OleDbTypeInteger  ,txt_id.value,1);
                                    for (var intpropid = 1;intpropid<=50;intpropid++)
                                    {   
					                    var bolatt = false;
					                    
					                    for (var prope = 1 ;prope<= 10;prope++)
					                    {
                                            
					                        var cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
					                        var txtNumber = document.getElementById(ctrlstr + "txtNumber" + prope);

					                        var txtText= document.getElementById(ctrlstr+"txtText" + prope);
					                        var txtData = document.getElementById(ctrlstr + "txtData" + prope);
                                                
					                        if(txtData!=null)
                                           {
					                        if (txtData.value != "")
					                        {

					                            var strpropdata = txtData.value;
					                            var arrdata = new Array();
					                            arrdata = strpropdata.split("`");

					                            var PropID = parseInt(arrdata[1]);

                                                    
					                            if (intpropid == PropID)
					                            {
					                                if (cboDropdown.length > 1)
					                                {
					                                    strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,1);
					                                }
					                                else if(txtNumber.value != "")
					                                {
					                                    strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtNumber.value,1);
					                                }
					                                else if(txtText.text != "")
					                                {
					                                    strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtText.value,1);
					                                }
					                                bolatt = true;
					                                break;
					                            }

					                        }
					                       }

                                           }
                                         
                                         if (bolatt ==false)
                                            {
                                                strparam += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , "",1);
                                            }    
                                    }   
                                    
                                     strparam += fnconcat("Mode" , OleDbTypeVarChar  , "U",0);
                        //--------------------------------------------------------------------------------------
                                            for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
                                                var txtNumber=  document.getElementById(ctrlstr+"txtNumber" + prope);
                                                var txtText=  document.getElementById(ctrlstr+"txtText" + prope);
                                                var txtData= document.getElementById(ctrlstr+"txtdata" + prope);
                                                var hid_Pmode= document.getElementById(ctrlstr+"hid_Pmode" + prope);
                                                 
                                                if (txtData.value != "")
                                                {
                                                    
                                                   var strpropdata = txtData.value;
                                                    var arrdata = new Array();
                                                    arrdata = strpropdata.split("`");
                                                    var PropID = parseInt(arrdata[1]); 
                                                    
                                                    var strhmode = hid_Pmode.value;
                                                    var arrhmode = new Array();
                                                    arrhmode = strhmode.split("`")
                                                   
                                                    if (arrhmode[1] != "N")
                                                    {                                                           
                                                                                       
                                                        Properties_2++;
                                                        
                                                        strparam += "^"
                                                        strparam += fnconcat("FAAttributeID" , OleDbTypeInteger  , arrhmode[0],1);
                                                        strparam += fnconcat("FA_LedgerID" , OleDbTypeInteger  , txt_id.value,1);
                                                        strparam += fnconcat("AttributeID", OleDbTypeInteger  , PropID,1);               
                                                        
                                                        if (cboDropdown.length > 1)
                                                        {
                                                            strparam += fnconcat("Value", OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,0);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                           strparam += fnconcat("Value", OleDbTypeVarChar  , txtNumber.value,0);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strparam += fnconcat("Value", OleDbTypeVarChar  , txtText.value,0);
                                                        }
                                                        
                                                    }
                                                }
                                             }
                            //--------------------------------------------------------------------------------------
                            
                return strparam;
                break;
                              
                            
                          case "delete":
                              
                               strparam = fnconcat("ExecutiveID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/SearchLedger.aspx";
                               break;
                          case "view":
                               strparam = txt_Password.value;
                               return strparam;
                               break;
                               
                          case "Report":
                             //window.open("../Reports/RP_Executive.aspx");
                              break;     
                      }
        
            }
            
     
        
         function fnInsert(result)
          { 
              lblMsg=document.getElementById("lblmsg");
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              var divaadd=document.getElementById("divadd");
              if(!isNaN(result))
                fnDisErr("Ledger", result, "Insertion", "Inserted" ,lblMsg );
              else
              {
                divadd.style.display ="table-cell";
                lblMsg.innerText =result;
              }
          }

        function fnUpdate(result)
          {
              lblMsg=document.getElementById("lblmsg");
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              var divamod=document.getElementById("divmod");
              if(!isNaN(result))
                fnDisErr("Ledger", result, "Updation", "Updated",lblMsg  );
              else
              {
                divamod.style.display="table-cell";
                lblMsg.innerText =result;
              }
          }
         function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Ledger", result, "Deletion", "Deleted",lblMsg);
                else
                    fnDelErr("Ledger", lblMsg);
            }

        function fnclear()
           {
              
            fnElements();

            //
                if(ModeFlag==false) 
                {

                 HidVoucherRaiseFlag.value=0;
                 txt_id.value=0;
                 txt_Name.value="";
                 cbo_Branch.value=-1;
                 chk_Group.checked=false;
                 cbo_LedgerType.value=-1;
                 cbo_GroupName.value="-1";
                 txt_Address1.value="";
                 txt_Address2.value="";
                 txt_City.value="";
                 txt_Phone.value="";
                 txt_Pincode.value="";
                 cbo_LedgerType.disabled=false;
                 txt_Name.disabled=false;
                 cbo_GroupName.disabled=false;
                 chkRequireBR.checked=false;
                 chkRequireBR.disabled=false;
                 
                 hid_propertyData.value="";
                 btn_Address.disabled = true;

                 lblMsg = document.getElementById("lblmsg");
                 lblMsg.innerHTML = "";

                 div_Address.style.display = "none";
                 div_Group.disabled=false;
                 cbo_Branch.disabled=false;
                 
                 CboAttributeGroup.value="-1";
                 CboAttributeGroup.disabled=false;
                 postBackHiddenField(ctrlstr+"hidFillGroupNames");
                 fnusctrl_Clear();
                 txt_Name.focus();
                 LoadAttributes();
                 

                 }

                fnusctrl_Clear();
                
            
             }
             function fnLedgerselected()
            {
                //fnElements();
                hid_LedgerID=document.getElementById(ctrlstr+"hid_LedgerID");
                hid_LedgerID.value=document.getElementById(ctrlstr+"usrctrlLedger_id").value;
//                var strLedID=strsplit.split(":");
//                hid_LedgerID.value = strLedID[2];
            }
            
            

            function fnFormatGrid()
                {
                    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                    //var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
                    if(trimAll(hid_GridFormat.value)!="")
                        {
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                         fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,RatePrecision.value);
                        }
                   var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                   if(hidActiveCtrlColorReQ.value=="1")
                        fn_SetCtrlColors();
                   
                   fnload(1);        
                }
                
            
          function fnValidateSelect()
          {
                if(document.getElementById(ctrlstr+"usrctrlLedger_id").value=="")
                {
                    alert('Please select any Ledger');
                    return false;
                }
                return true;
          }
  
//RamaKrishnan 09-Feb-2011  
function LoadAttributes()
{

    fnElements(); 
    
    LedgerService.fnGetAttributes(CboAttributeGroup.value,fnGetAttributesResult);
    if(parseInt(HidVoucherRaiseFlag.value)>=1)
    {
    chkRequireBR.disabled=true;
    }
}

function fnGetAttributesResult(result)
{
var res = result;
    var arrprop = new Array();
    var cboDropdown;
    var txtNumber;
    var txtText;
    var lblName;
    var txtData;
    var divdd;
    var divnum;
    var divtxt;
    var hid_Pmode;
    var txt_Uid;
    
    PropertyResult = result;
    arrprop = res.split("#");
    
    hid_propertyData =document.getElementById(ctrlstr+"hid_propertyData");
    CboAttributeGroup=document.getElementById(ctrlstr+"CboAttributeGroup")
    txt_Uid=document.getElementById(ctrlstr+"hid_id");
    
     for (var prope = 1 ; prope<=10;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr+"txtText" + prope);
            lblName =document.getElementById(ctrlstr+"lblName" + prope);
            txtData=document.getElementById(ctrlstr+"txtdata" + prope);
            lblDetail = document.getElementById(ctrlstr+"lblDetail" + prope);
            hid_Pmode = document.getElementById(ctrlstr+"hid_Pmode" + prope);
            pnlProperty=document.getElementById(ctrlstr+"pnlProperty" + prope);
            pnlspace=document.getElementById(ctrlstr+"pnlspace" + prope);
            
            lblDetail.innerText = "";
            lblName.innerText = "";
            cboDropdown.style.visibility = "hidden";
            txtNumber.style.visibility = "hidden";
            txtText.style.visibility = "hidden";
            pnlProperty.style.display = "none";
            pnlspace.style.display = "none";
            RemoveAllFromlist(cboDropdown);
            txtData.value = "";
            txtNumber.value="";
            txtText.value="";
            hid_Pmode.value = "";
        }
    
     fnElements() 
     
     if (CboAttributeGroup.value !=-1)
     {
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr+"txtText" + prope);
            lblName =document.getElementById(ctrlstr+"lblName" + prope);
            txtData=document.getElementById(ctrlstr+"txtdata" + prope);
            lblDetail = document.getElementById(ctrlstr+"lblDetail" + prope);
            hid_Pmode = document.getElementById(ctrlstr+"hid_Pmode" + prope);
            pnlProperty=document.getElementById(ctrlstr+"pnlProperty" + prope);
            pnlspace=document.getElementById(ctrlstr+"pnlspace" + prope);
            
            cboDropdown.style.visibility = "visible";
            txtNumber.style.visibility = "visible";
            txtText.style.visibility = "visible";
            pnlProperty.style.display = "table-cell";
            pnlspace.style.display = "table-cell";
            
            var arrdet = new Array(); 
            var strdet = arrprop[prope-1];           
            arrdet = strdet.split("^");
            lblName.innerText = arrdet[0];
            txtData.value=arrdet[2];
             
            hid_Pmode.value = "0`I"
            
            divdd= document.getElementById(ctrlstr+"divdd" + prope);            
            divnum= document.getElementById(ctrlstr+"divnum" + prope);
            divtxt= document.getElementById(ctrlstr+"divtxt" + prope);
                       
            switch(arrdet[1])
            {
                case "1":
                                     
                    divdd.style.display="none";
                    divdd.width = 0;                    
                    divnum.style.display="none";                    
                    divnum.width = 0;
                    divtxt.style.display="table-cell";
                    
                    var arrdtdd = new Array();
                    var strdtdd = arrdet[2];
                    
                    arrdtdd = strdtdd.split("`");
                    strdtdd = arrdtdd[0];
                    
                    txtText.maxLength = parseInt(strdtdd);
                    lblDetail.innerText = "[" + strdtdd + "]";
                    
                    if (hid_propertyData.value != "")
                    {
                        var propdata = hid_propertyData.value;
                        var arrpropid = new Array();
                        arrpropid = propdata.split("`");
                        for (var i = 0;i<=arrpropid.length -1;i++)
                        {
                            var arrgpropid = new Array();
                            var strgpropid = arrpropid[i];
                            arrgpropid = strgpropid.split("~")
                            if(arrdtdd[1]==arrgpropid[1])
                            {
                                txtText.value = arrgpropid[2];
                                hid_Pmode.value = arrgpropid[0] + "`N";
                                break;                            
                            }
                        }
                    }
                    
                    
                    break;                    
                case "2":
                
                    divdd.style.display="table-cell";
                    divnum.style.display="none";
                    divnum.width = 0;
                    divtxt.style.display="none";
                    divtxt.width = 0;
                    
                    var arrdtdd = new Array();
                    var strdtdd = arrdet[2];
                    
                    arrdtdd = strdtdd.split("`");
                    strdtdd = arrdtdd[0];
                    var strpropid = arrdtdd[1];
                    var arrdtdd = new Array();
                    arrdtdd = strdtdd.split(",")
                    
                    RemoveAllFromlist(cboDropdown);
                    AddItem(cboDropdown, "Select","-1");
                    
                    for(intcnt=0; intcnt<= arrdtdd.length-1; intcnt++)
                    {
                        var dditems = new Array();
                        var strdditems = arrdtdd[intcnt];
                        dditems = strdditems.split("?");                        
                        AddItem(cboDropdown, dditems[1],dditems[1]);
                    }
                    
                    lblDetail.innerText = "[...]"
                    
                   if (hid_propertyData.value != "")
                    {
                    
                        var propdata = hid_propertyData.value;
                        var arrpropid = new Array();
                        arrpropid = propdata.split("`");
                        for (var i = 0;i<=arrpropid.length -1;i++)
                        {
                            var arrgpropid = new Array();
                            var strgpropid = arrpropid[i];
                            arrgpropid = strgpropid.split("~")
                            if(strpropid==arrgpropid[1])
                            {   
                                
                                if(arrgpropid[2]!="Select")
                                {
                                cboDropdown.value = arrgpropid[2];
                                }
                                else
                                {
                                cboDropdown.value = "-1";
                                }
                                
                                hid_Pmode.value = arrgpropid[0] + "`N";                                
                                break;                            
                            }

                        }

                    }
                    
                    
                    break;
                case "3":
                          
                    divdd.style.display="none";
                    divdd.width = 0;
                    divnum.style.display="table-cell";
                    divtxt.style.display="none";
                    divtxt.width = 0;
                    
                     var arrdtdd = new Array();
                    var strdtdd = arrdet[2];
                    
                    arrdtdd = strdtdd.split("`");
                    strdtdd = arrdtdd[0];
                    var strpropid = arrdtdd[1];
                    
                    
                    var arrdtdd = new Array();
                    arrdtdd = strdtdd.split(",")
                    strdtdd = "";
                    
                    
                    for (intcnt=1;intcnt<=parseInt(arrdtdd[0]);intcnt++)
                    {
                        
                        
                        if (intcnt == (parseInt(arrdtdd[0]) - parseInt(arrdtdd[1]))+1)
                        {
                            strdtdd +=  "."
                        }
                        strdtdd += "9";
                    
                    }
                    
                    txtNumber.maxLength = parseInt(arrdtdd[0])+1;
                    lblDetail.innerText = "[Format " + strdtdd + "]";
                    
                    if (hid_propertyData.value != "")
                    {
                        var propdata = hid_propertyData.value;
                        var arrpropid = new Array();
                        arrpropid = propdata.split("`");
                        for (var i = 0;i<=arrpropid.length -1;i++)
                        {
                            var arrgpropid = new Array();
                            var strgpropid = arrpropid[i];
                            arrgpropid = strgpropid.split("~")                           
                            if(strpropid==arrgpropid[1])
                            {
                                txtNumber.value = arrgpropid[2];
                                hid_Pmode.value = arrgpropid[0] + "`N";
                                break;                            
                            }

                        }

                    }
                    
                    
                    
                    break;
            }
           
         
         }
     }
}


function PropertiesOnChange(pcount)
{
    CboAttributeGroup=document.getElementById(ctrlstr+"CboAttributeGroup") 
    hid_Pmode = document.getElementById(ctrlstr+"hid_Pmode" + pcount);
    if(hid_Pmode != "")
    {
        var strpmode = hid_Pmode.value;
        var arrpmode = new Array();
        arrpmode = strpmode.split("`");
        
        if(arrpmode[1]=="N")
        {
            hid_Pmode.value = arrpmode[0] + "`U" ;
        }
    }
    
    var res = PropertyResult;
    var arrprop = new Array();
    var cboDropdown;
    var txtNumber;
    var txtText;
        
    arrprop = res.split("#");
     
     fnElements()
     
     if (CboAttributeGroup.value !="-1" && PropertyResult != "")
     {  
     
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown =document.getElementById(ctrlstr+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr+"txtText" + prope);
                    
            
            var arrdet = new Array(); 
            var strdet = arrprop[prope-1];           
            arrdet = strdet.split("^");
                        
            switch(arrdet[1])
            {
                case "1":
                    if (trimAll(txtText.value) !="")
                   { 
//                        txtDisplayName.value += "_" + arrdet[0] + "_" + txtText.value
//                          txtDisplayName.value += "_" + txtText.value
                   }
            
                    
                    
                    break;                    
                case "2":
                
                    if(cboDropdown.value !="-1")
                    {
//                        txtDisplayName.value += "_" + arrdet[0] + "_" + cboDropdown.value
                          ////txtDisplayName.value += "_" + cboDropdown.value
                    }
                    
                    
                    break;
                case "3":
                
                    if (trimAll(txtNumber.value) != "")
                    {
//                       txtDisplayName.value += "_" + arrdet[0] + "_" + txtNumber.value
                        ////txtDisplayName.value += "_" + txtNumber.value
                    }
                    
                    break;
            }

            
        }    
        
    }
    
}

function KeyValidateDelimiters(textBox,textEvent)
            {
              var code = textEvent.which; // Netscape Method
               if (code == null)
               {                  
                  code = textEvent.keyCode;//IE 4 Method                  
               }              
                // * | ^ ~ $ ` ? 
//              if( code != 44 && code != 42 && code != 124 && code != 94 && code != 126 && code != 36 && code != 96 && code != 63)
              if( code != 42 && code != 124 && code != 94 && code != 126 && code != 36 && code != 96 && code != 63)
               {
                   return true;
               }
               else
               return false;
               
            }
            
            
//            function KeyValidateDelimiters(textBox,textEvent)
//            {
//              var code = textEvent.which; // Netscape Method
//               if (code == null)
//               {                  
//                  code = textEvent.keyCode;//IE 4 Method                  
//               }              
//                //, * | ^ ~ $ ` ? @
//              if( code != 44 && code != 42 && code != 124 && code != 94 && code != 126 && code != 36 && code != 96 && code != 63 && code != 64)
//               {
//                   return true;
//               }
//               else
//               return false;
//               
//            }