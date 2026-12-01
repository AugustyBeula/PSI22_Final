// JScript File
  
    var strService="ItemService";
    var masterctrl="IdeatecMaster";
    var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"$" + contentholder+"$";
    var ctrlstr2="IdeatecMaster_ContentPlaceHolder1_"
    var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";

    var lblMsg;
    
    
    var BranchCount=0;
    var CurrentBranchIndex;
    var PropertyResult;
    var AttributeResult;
    
    var cboVAT;
    var txtDiscount;
    var txtRack;
    var txtRow;
    var txtColumn;
    var txtMin;
    var txtMax;
    var txtReOrder;
    var txtMinPurchaseQty;
    var txtBin;
    
    var txtcode;
    var txtDisplayName;
    var cboUOM;
    var CboPropertyGroup;
    var CboAttributeGroup;
    var cboAlternativeUOM;
    var cboSerialNoType;
    //var cboType;
    var hid_SngMlt;
    var gv_ID;
    var txtItemDescription;
    var txtBPartNo;
    var txtBPartNoID;
    var hid_ComodityPropertyID;
    var chkService;
    var hidUnload;
    var chkConsolidateditems;

    var BtnManageimg;
    var hidSessionId;
 
        function RefreshParent() {
       
        fnElements();
            if (window.opener != null && !window.opener.closed) {
          
             if(hidUnload.value==1)
             {
              
//                 hidLoad=window.opener.document.getElementById('hidLoad');
//                 hidLoad.value="1";
                 window.opener.fnload();
                 }
            }
        }
 
        function fnservice()
           {
                return strService;
           }
           

         function fnElements()
         {
             txtBPartNo = document.getElementById(ctrlstr2 + "txtBPartNo_txtsearch");
             txtBPartNoID = document.getElementById(ctrlstr2 + "txtBPartNo_id");
            CboPropertyGroup=document.getElementById(ctrlstr2+"cboPropertyGroup");
            CboAttributeGroup=document.getElementById(ctrlstr2+"cboAttributeGroup");
            txtcode=document.getElementById(ctrlstr2+"txtcode");
            txtDisplayName = document.getElementById(ctrlstr2 + "txtdisplayName");
            cboUOM=document.getElementById(ctrlstr2+"cboUOM");
    
            lblMsg=document.getElementById("lblmsg");
            //Commented By Panneer On 5-May-2009
            //cboVAT=document.getElementById(ctrlstr2+"cboVAT");
            txtDiscount = document.getElementById("txtdiscount");
            txtRack=document.getElementById("txtRack");
            txtRow=document.getElementById("txtRow");
            txtColumn=document.getElementById("txtColumn");
            txtMin=document.getElementById("txtMin");
            txtMax=document.getElementById("txtMax");
            txtReOrder=document.getElementById("txtReOrder");
            txtMinPurchaseQty=document.getElementById("txtMinPurchaseQty");
            cboAlternativeUOM=document.getElementById(ctrlstr2+"cboAlternativeUOM");
            chkExcise=document.getElementById(ctrlstr2+"chkExcise");
            cboSerialNoType=document.getElementById(ctrlstr2+"cboSerialNoType");
            //cboType=document.getElementById(ctrlstr2+"cboType");
            hid_SngMlt=document.getElementById(ctrlstr2+"hid_SngMlt");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            txtItemDescription=document.getElementById(ctrlstr2+"txtItemDescription");
            hid_ComodityPropertyID=document.getElementById(ctrlstr2+"hid_ComodityPropertyID");
            chkService=document.getElementById(ctrlstr2+"chkService"); 
            txtBin =document.getElementById("txtBin");
            hidUnload = document.getElementById(ctrlstr2 + "hidUnload");
            chkConsolidateditems = document.getElementById(ctrlstr2 + "chkConsolidateditems");
            hidSessionId = document.getElementById(ctrlstr2 + "hidGID");
            BtnManageimg = document.getElementById(ctrlstr2 + "BtnManageimg");
         }
          
         function fnvalidate()
            {
             var strerrmsg = "";

             if (fnRestrictSplChars() == false)
                 return false;

                    fnElements();
                     
                  //Commented By Panneer On 5-May-2009
                  /*
                  if (cboVAT.value=="-1")
                    {
                        strerrmsg+="Vat\n";
                    }
                  */
                  
                   strerrmsg += ValidateTaxArea();
                   strerrmsg += ValidateCommodityCode();
                  
                   if (CboPropertyGroup.value=="-1")
                    {
                        strerrmsg+="Property Group\n";
                    }
                    
                    if(trimAll(cboSerialNoType.value)=="-1")
                        strerrmsg+="SerialNo Type \n";
                     
//                    if(CboAttributeGroup.value=="-1")
//                        strerrmsg+="Attribute Group\n";
                   //Selvakumar
                   if(hid_SngMlt.value==1) //Selvakumar
                   {     
                        if (trimAll(txtcode.value)=="")
                        {
                            strerrmsg+="code\n";
                        }
                        if (trimAll(txtDisplayName.value)=="")
                        {
                            strerrmsg+="Display Name\n";
                        }
                   }
                   if(hid_SngMlt.value==2)
                   {
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                     strerrmsg+="Items Details \n";
                   }
                   //Selvakumar 
                    if (cboUOM.value=="-1")
                    {
                        strerrmsg+="UOM\n";
                    }
                    
                    if (cboAlternativeUOM.value!="-1")
                    {
                        if (cboUOM.value==cboAlternativeUOM.value)
                        {
                            strerrmsg+="UOM & AlternativeUOM Both are Same \n";
                        }
                    }

                                                           
                    if (ValidateBranchesEntry()==false) 
                    {
                        strerrmsg+="Details for any of the branches have not been entered. Please enter details and save them to continue\n";
                    }
                    
                    if (ValidatePropertyDetails()==false)    
                        strerrmsg+="Details for any of the properties have not been entered. Please enter details\n";
                        
                    if(CboAttributeGroup.value!="-1")
                    if(ValidateAttributeDetails()==false)
                       strerrmsg+="Details for any of the Attributes have not been entered. Please enter details\n";
                        //strerrmsg+="Value of All Attributes Should be >0. Please Check.\n";
                    
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
       
     function ValidateBranchesEntry()
     {
        for (var intcnt = 0;intcnt <= BranchCount; intcnt++)
        {
//            var bdata = document.getElementById("h_br_data"+intcnt);
//            if (bdata.value=="")
//            {
//                return false;
//            }
        
        }     
        return true;
     }  
     
     
      function ValidateAttributeDetails()
     {
    
    var res = AttributeResult;
    var arrprop = new Array();
    var cboDropdown;
    var txtNumber;
    var txtText;
        
    arrprop = res.split("#");
    
     
     fnElements() 
     
     if (CboAttributeGroup.value !="-1" && AttributeResult != "")
     {
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cbodd" + prope);
            txtNumber= document.getElementById(ctrlstr2+"txtNum" + prope);
            txtText= document.getElementById(ctrlstr2+"txtTxt" + prope);
                    
            
            var arrdet = new Array(); 
            var strdet = arrprop[prope-1];           
            arrdet = strdet.split("^");
                        
            switch(arrdet[1])
            {
                case "1":
                    if (trimAll(txtText.value) =="0")
                   { 
                        return false;
                   }
            
                    
                    
                    break;                    
                case "2":
                
                    if(cboDropdown.value=="-1")
                    {
                        return false;
                    }
                    
                    
                    break;
                case "3":
                
                    if (trimAll(txtNumber.value)== "0")
                    {
                       return false;
                    }
                    
                    break;
            }

            
         }
         return true;
     }
     else
     {
        return false;
     
     }
          
     }  
     
     
     function ValidatePropertyDetails()
     {
    
    var res = PropertyResult;
    var arrprop = new Array();
    var cboDropdown;
    var txtNumber;
    var txtText;
        
    arrprop = res.split("#");
    
     
     fnElements() 
     
     if (CboPropertyGroup.value !="-1" && PropertyResult != "")
     {
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr2+"txtText" + prope);
                    
            
            var arrdet = new Array(); 
            var strdet = arrprop[prope-1];           
            arrdet = strdet.split("^");
                        
            switch(arrdet[1])
            {
                case "1":
                    if(hid_SngMlt.value==1)
                    {
                        if (trimAll(txtText.value) =="")
                       { 
                            return false;
                       }
                    }                  
                    
                    break;                    
                case "2":
                
                    if(cboDropdown.value=="-1")
                    {
                        return false;
                    }
                    
                    
                    break;
                case "3":
                
                    if (trimAll(txtNumber.value)== "")
                    {
                       return false;
                    }
                    
                    break;
            }

            
         }
         return true;
     }
     else
     {
        return false;
     
     }
          
     }  

     //P.Panneer On 6-May-2009     
     function ValidateTaxArea()
     {
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var i;
        var cboVAT;
        var strErrMsg;
        var strPrefix;
        strErrMsg="";
            for(i=1;i<gvwVAT.rows.length;i++)
            {
               if((i+1) < 10)
                 strPrefix = "gvwVAT_ctl0";
               else
                 strPrefix="gvwVAT_ctl";
                 
               cboVAT = document.getElementById(ctrlstr2 + strPrefix + (i + 1) + "_cboVAT");
               if (cboVAT.value == "-1")
               {
                 strErrMsg += "GST % for Tax Area: '" + gvwVAT.rows[i].cells[1].innerText + "'\n";
               }
           }
        return strErrMsg;
     }
     
     //Shanmuga on 7-Aug-2014
     function ValidateCommodityCode()
     {
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var i;
        var cboComCode;
        var strErrMsg;
        var strPrefix;
        strErrMsg="";
            for(i=1;i<gvwVAT.rows.length;i++)
            {
               if((i+1) < 10)
                 strPrefix = "gvwVAT_ctl0";
               else
                 strPrefix="gvwVAT_ctl";
                 
               cboComCode = document.getElementById(ctrlstr2 + strPrefix + (i + 1) + "_cboComodityCode");
               if (cboComCode.value == "-1")
               {
                 strErrMsg += "Select HSN/SAC Code for '" + gvwVAT.rows[i].cells[1].innerText + "'\n";
               }
           }
        return strErrMsg;
     }

/*     
     function hideColumn()
     {
           col_num = document.getElementById("TaxAreaID").value;
           rows = document.getElementById("gvwVAT").rows;
           for(i=0;i <rows.length;i++)
           { 
             rows[i].cells[col_num].style.display="none";
           }
    }
*/    
     
     //P.Panneer On 6-May-2009
     function GetTaxID(TaxAreaID)
     {
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var inti;
        var cboVAT;
        var strPrefix;
        
        for(inti=1;inti<gvwVAT.rows.length;inti++)
        {
           if((inti + 1) < 10)
             strPrefix = "gvwVAT_ctl0";
           else
             strPrefix="gvwVAT_ctl";
        
           cboVAT = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_cboVAT");
           if (gvwVAT.rows[inti].cells[0].innerText == TaxAreaID)
           {
             return cboVAT.value;
             break;
           }
        }
        return 0;
     }
     // Shanmuga 30-Jul-2014
     function GetComodityID(TaxAreaID)
     {
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var inti;
        var cboVAT;
        var strPrefix;
        
        for(inti=1;inti<gvwVAT.rows.length;inti++)
        {
           if((inti + 1) < 10)
             strPrefix = "gvwVAT_ctl0";
           else
             strPrefix="gvwVAT_ctl";
        
           cboComodityCode = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_cboComodityCode");
           if (gvwVAT.rows[inti].cells[0].innerText == TaxAreaID)
           {
             return cboComodityCode.value;
             break;
           }
        }
        return 0;
     }
     
     //P.Panneer On 6-May-2009
     function ClearTaxAreaGrid()
     {
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var inti;
        var cboVAT;
        var strPrefix;
        
        for(inti=1;inti<gvwVAT.rows.length;inti++)
        {
            if((inti+1) < 10)
              strPrefix = "gvwVAT_ctl0";
            else
              strPrefix = "gvwVAT_ctl";

           cboVAT = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_cboVAT");
           cboVAT.value = "-1";
        }
     }
     
     function CallWebMethod(methodType)
            {
             
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 lblMsg.innerText =""; 

                 var strparam="";
             
                  switch(methodType)
                      {

                          case "insert":
                              ModeFlag = true;
                              var strdata;

                              var Attributes_2 = 0;
                              var Properties_2 = 0;
                              var mxItems = 0;


                              strdata = fnconcat("ItemID", OleDbTypeInteger, "0", 1);
                              if (hid_SngMlt.value == 1) //Selvakumar - 3-Feb-2011
                              {
                                  strdata += fnconcat("ItemCode", OleDbTypeVarChar, txtcode.value, 1);
                                  strdata += fnconcat("Name", OleDbTypeVarChar, trimAll(txtDisplayName.value), 1);
                              }
                              else {
                                  strdata += fnconcat("ItemCode", OleDbTypeVarChar, "Code", 1);
                                  strdata += fnconcat("Name", OleDbTypeVarChar, "Name", 1);
                              }
                              strdata += fnconcat("UOMID", OleDbTypeInteger, cboUOM.value, 1);
                              if (cboAlternativeUOM.value == "-1")
                                  strdata += fnconcat("AlternativeUOMID", OleDbTypeInteger, "", 1);
                              else
                                  strdata += fnconcat("AlternativeUOMID", OleDbTypeInteger, cboAlternativeUOM.value, 1);
                              strdata += fnconcat("PropertyGroup", OleDbTypeVarChar, CboPropertyGroup.value, 1);


                              if (CboAttributeGroup.value != "-1") {
                                  strdata += fnconcat("AttributeGroup", OleDbTypeVarChar, CboAttributeGroup.value, 1);
                              }
                              else {
                                  strdata += fnconcat("AttributeGroup", OleDbTypeVarChar, "-1", 1);
                              }

                              strdata += fnconcat("SerialNo_Type", OleDbTypeTinyInt, cboSerialNoType.value, 1);
                              strdata += fnconcat("IsActive", OleDbTypeInteger, "1", 1);
                              strdata += fnconcat("Description", OleDbTypeVarChar, fnNewLineChar(trimAll(txtItemDescription.value)), 1);
                              if (trimAll(txtBPartNoID.value) != "") {
                                  strdata += fnconcat("BaseItemID", OleDbTypeInteger, txtBPartNoID.value, 1);
                              }
                              else {
                                  strdata += fnconcat("BaseItemID", OleDbTypeInteger, "", 1);
                              }
                              strdata += fnconcat("Mode", OleDbTypeVarChar, "I", 1);
                              if (chkService.checked == true)
                                  strdata += fnconcat("isservice", OleDbTypeTinyInt, 1, 1);
                              else
                                  strdata += fnconcat("isservice", OleDbTypeTinyInt, 0, 1);

                              if (chkConsolidateditems.checked == true)
                                  strdata += fnconcat("isConsolidatedItem", OleDbTypeTinyInt, 1, 0);
                              else
                                  strdata += fnconcat("isConsolidatedItem", OleDbTypeTinyInt, 0, 0);

                              //-------------------------------------------------------------------------------------------------------                 


                              strdata += "|"
                              strdata += fnconcat("ItemID", OleDbTypeInteger, "autonumid", 1);
                              for (var intpropid = 1; intpropid <= 50; intpropid++) {


                                  var bolatt = false;

                                  for (var attr = 1; attr <= 10; attr++) {
                                      var cboDropdown = document.getElementById(ctrlstr2 + "cbodd" + attr);
                                      var txtNumber = document.getElementById(ctrlstr2 + "txtNum" + attr);
                                      var txtText = document.getElementById(ctrlstr2 + "txtTxt" + attr);
                                      var txtData = document.getElementById(ctrlstr2 + "txtattdata" + attr);

                                      if (txtData.value != "") {
                                          var strpropdata = txtData.value;
                                          var arrdata = new Array();
                                          arrdata = strpropdata.split("`");
                                          var PropID = parseInt(arrdata[1]);

                                          if (intpropid == PropID) {
                                              if (cboDropdown.length > 1) {
                                                  if (cboDropdown.value != "-1" && cboDropdown.value != "")
                                                      strdata += fnconcat("Attribute" + intpropid, OleDbTypeVarChar, cboDropdown.options[cboDropdown.selectedIndex].text, 1);
                                                  else
                                                      strdata += fnconcat("Attribute" + intpropid, OleDbTypeVarChar, "", 1);
                                              }
                                              else if (txtNumber.value != "") {
                                                  strdata += fnconcat("Attribute" + intpropid, OleDbTypeVarChar, txtNumber.value, 1);
                                              }
                                              else if (txtText.text != "") {
                                                  strdata += fnconcat("Attribute" + intpropid, OleDbTypeVarChar, txtText.value, 1);
                                              }
                                              bolatt = true;
                                              break;
                                          }
                                      }
                                  }

                                  if (bolatt == false) {
                                      strdata += fnconcat("Attribute" + intpropid, OleDbTypeVarChar, "", 1);
                                  }
                              }

                              strdata += fnconcat("Mode", OleDbTypeVarChar, "I", 0);

                              //-------------------------------------------------------------------------------------------------
                              for (var prope = 1; prope <= 10; prope++) {
                                  var cboDropdown = document.getElementById(ctrlstr2 + "cbodd" + prope);
                                  var txtNumber = document.getElementById(ctrlstr2 + "txtNum" + prope);
                                  var txtText = document.getElementById(ctrlstr2 + "txtTxt" + prope);
                                  var txtData = document.getElementById(ctrlstr2 + "txtattdata" + prope);

                                  if (txtData.value != "") {

                                      var strpropdata = txtData.value;
                                      var arrdata = new Array();
                                      arrdata = strpropdata.split("`");
                                      var PropID = parseInt(arrdata[1]);



                                      Attributes_2++;

                                      strdata += "|"
                                      strdata += fnconcat("ItemAttributeID", OleDbTypeInteger, "0", 1);
                                      strdata += fnconcat("ItemID", OleDbTypeInteger, "autonumid", 1);
                                      strdata += fnconcat("AttributeID", OleDbTypeInteger, PropID, 1);

                                      if (cboDropdown.length > 1) {
                                          if (cboDropdown.value != "-1" && cboDropdown.value != "")
                                              strdata += fnconcat("Value", OleDbTypeVarChar, cboDropdown.options[cboDropdown.selectedIndex].text, 0);
                                          else
                                              strdata += fnconcat("Value", OleDbTypeVarChar, "", 0);
                                      }
                                      else if (txtNumber.value != "") {
                                          strdata += fnconcat("Value", OleDbTypeVarChar, txtNumber.value, 0);
                                      }
                                      else if (txtText.text != "") {
                                          strdata += fnconcat("Value", OleDbTypeVarChar, txtText.value, 0);
                                      }


                                  }
                              }

                              //--------------------------------------------------------------------------------------


                              strdata += "|"
                              strdata += fnconcat("ItemID", OleDbTypeInteger, "autonumid", 1);
                              for (var intpropid = 1; intpropid <= 50; intpropid++) {


                                  var bolatt = false;

                                  for (var prope = 1; prope <= 10; prope++) {
                                      var cboDropdown = document.getElementById(ctrlstr2 + "cboDropdowm" + prope);
                                      var txtNumber = document.getElementById(ctrlstr2 + "txtNumber" + prope);
                                      var txtText = document.getElementById(ctrlstr2 + "txtText" + prope);
                                      var txtData = document.getElementById(ctrlstr2 + "txtdata" + prope);

                                      if (txtData.value != "") {
                                          var strpropdata = txtData.value;
                                          var arrdata = new Array();
                                          arrdata = strpropdata.split("`");
                                          var PropID = parseInt(arrdata[1]);

                                          if (intpropid == PropID) {
                                              if (cboDropdown.length > 1) {
                                                  strdata += fnconcat("Property" + intpropid, OleDbTypeVarChar, cboDropdown.options[cboDropdown.selectedIndex].text, 1);
                                              }
                                              else if (txtNumber.value != "") {
                                                  strdata += fnconcat("Property" + intpropid, OleDbTypeVarChar, txtNumber.value, 1);
                                              }
                                              else if (txtText.text != "") {
                                                  strdata += fnconcat("Property" + intpropid, OleDbTypeVarChar, txtText.value, 1);
                                              }
                                              bolatt = true;
                                              break;
                                          }
                                      }
                                  }

                                  if (bolatt == false) {
                                      strdata += fnconcat("Property" + intpropid, OleDbTypeVarChar, "", 1);
                                  }
                              }

                              strdata += fnconcat("Mode", OleDbTypeVarChar, "I", 0);
                              //--------------------------------------------------------------------------------------
                              for (var prope = 1; prope <= 10; prope++) {
                                  var cboDropdown = document.getElementById(ctrlstr2 + "cboDropdowm" + prope);
                                  var txtNumber = document.getElementById(ctrlstr2 + "txtNumber" + prope);
                                  var txtText = document.getElementById(ctrlstr2 + "txtText" + prope);
                                  var txtData = document.getElementById(ctrlstr2 + "txtdata" + prope);

                                  if (txtData.value != "") {

                                      var strpropdata = txtData.value;
                                      var arrdata = new Array();
                                      arrdata = strpropdata.split("`");
                                      var PropID = parseInt(arrdata[1]);



                                      Properties_2++;

                                      strdata += "|"
                                      strdata += fnconcat("ItemPropertyID", OleDbTypeInteger, "0", 1);
                                      strdata += fnconcat("ItemID", OleDbTypeInteger, "autonumid", 1);
                                      strdata += fnconcat("PropertyID", OleDbTypeInteger, PropID, 1);

                                      if (cboDropdown.length > 1) {
                                          strdata += fnconcat("Value", OleDbTypeVarChar, cboDropdown.options[cboDropdown.selectedIndex].text, 0);
                                      }
                                      else if (txtNumber.value != "") {
                                          strdata += fnconcat("Value", OleDbTypeVarChar, txtNumber.value, 0);
                                      }
                                      else if (txtText.text != "") {
                                          strdata += fnconcat("Value", OleDbTypeVarChar, txtText.value, 0);
                                          //strdata += fnconcat("Value", OleDbTypeVarChar  , "Val",0);
                                      }


                                  }
                              }
                              //--------------------------------------------------------------------------------------

                              var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch");
                              var inti;
                              var strPrefix;
                              var txtDiscount;
                              var txtRack;
                              var txtRow;
                              var txtCol;
                              var txtMinStockLevel;
                              var txtMaxStockLevel;
                              var txtROL;
                              var txtMinPurQty;
                              var BranchID;
                              var TaxAreaID;
                              var CommodityID;
                              var txtBin;


                              for (inti = 1; inti < gvwBranch.rows.length; inti++) {
                                  if ((inti + 1) < 10)
                                      strPrefix = "gvwBranch_ctl0";
                                  else
                                      strPrefix = "gvwBranch_ctl";
                                  //                                
                                  txtDiscount = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtdiscount");
                                  txtRack = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRack");
                                  txtRow = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRow");
                                  txtCol = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtCol");
                                  txtBin = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtBin");
                                  txtMinStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinStockLevel");
                                  txtMaxStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMaxStockLevel");
                                  txtROL = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtROL");
                                  txtMinPurQty = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinPurQty");
                                  BranchID = gvwBranch.rows[inti].cells[1].innerText;
                                  TaxAreaID = gvwBranch.rows[inti].cells[2].innerText;
                                  //                                   
                                  //                                var hidTaxArea = document.getElementById("hid_TaxAreaID"+intbcnt);
                                  mxItems++;
                                  strdata += "|"
                                  strdata += fnconcat("ItemDetailsID", OleDbTypeInteger, "0", 1);
                                  strdata += fnconcat("ItemID", OleDbTypeInteger, "autonumid", 1);
                                  strdata += fnconcat("BranchID", OleDbTypeInteger, BranchID, 1);
                                  //P.Panneer On 06-May-2009
                                  arrdata[0] = arrdata[0] = GetTaxID(TaxAreaID);
                                  strComID = GetComodityID(TaxAreaID);
                                  strdata += fnconcat("TaxID", OleDbTypeInteger, arrdata[0], 1);
                                  strdata += fnconcat("CommodityID", OleDbTypeInteger, strComID, 1);
                                  strdata += fnconcat("DiscountPercent", OleDbTypeNumeric, txtDiscount.value, 1);
                                  strdata += fnconcat("BL_Rack", OleDbTypeVarChar, txtRack.value, 1);
                                  strdata += fnconcat("BL_Row", OleDbTypeVarChar, txtRow.value, 1);
                                  strdata += fnconcat("BL_Column", OleDbTypeVarChar, txtCol.value, 1);
                                  strdata += fnconcat("SL_Min", OleDbTypeNumeric, txtMinStockLevel.value, 1);
                                  strdata += fnconcat("SL_Max", OleDbTypeNumeric, txtMaxStockLevel.value, 1);
                                  strdata += fnconcat("SL_Reorder", OleDbTypeNumeric, txtROL.value, 1);
                                  strdata += fnconcat("SL_MinPurchase", OleDbTypeNumeric, txtMinPurQty.value, 1);
                                  strdata += fnconcat("SL_Bin", OleDbTypeVarChar, txtBin.value, 0);

                              }


                              //                          

                              strparam = String(Attributes_2) + "," + String(Properties_2) + "," + String(mxItems) + "^" + strdata + "?" + hid_SngMlt.value + "#" + hidSessionId.value; //3-Feb-2011 - Selvakumar                               


                              return strparam;
                              break;
                              
                      case "update":

                          
                                ModeFlag=true;
                                var strdata;
                                var h_PropIds = document.getElementById(ctrlstr2+"h_PropIds")
                                var chkActive= document.getElementById(ctrlstr2+"chkActive")
                                var Attributes_2=0;
                                var Properties_2=0;
                                var mxItems=0;
                                var chkval1;
   
                                strdata = fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                strdata += fnconcat("ItemCode" , OleDbTypeVarChar  , txtcode.value,1);
                                strdata += fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtDisplayName.value),1);
                                strdata += fnconcat("UOMID" , OleDbTypeInteger  , cboUOM.value,1);
                                if(cboAlternativeUOM.value=="-1")
                                strdata += fnconcat("AlternativeUOMID" , OleDbTypeInteger  , "",1);                                
                                else
                                strdata += fnconcat("AlternativeUOMID" , OleDbTypeInteger  , cboAlternativeUOM.value,1);
                                strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , CboPropertyGroup.value,1);
                                
                                //P.Panneer On 8-May-2009
                              
                                if (CboAttributeGroup.value != "-1")
                                {
                                    strdata += fnconcat("AttributeGroup" , OleDbTypeVarChar  , CboAttributeGroup.value,1);
                                }
                                else
                                {
                                    strdata += fnconcat("AttributeGroup" , OleDbTypeVarChar  , "",1);
                                }
                               

                                if (chkActive.checked == false)
                                    {
                                        chkval1 = 0;
                                    }
                                    else
                                    {
                                        chkval1 = 1;
                                    }
                                    
                                strdata += fnconcat("SerialNo_Type" , OleDbTypeTinyInt  , cboSerialNoType.value,1);    
                                strdata += fnconcat("IsActive" , OleDbTypeInteger  , chkval1,1);
                                strdata += fnconcat("Description", OleDbTypeVarChar, fnNewLineChar(trimAll(txtItemDescription.value)), 1);
                                if (trimAll(txtBPartNoID.value) != "") {
                                    strdata += fnconcat("BaseItemID", OleDbTypeInteger, txtBPartNoID.value, 1);
                                }
                                else {
                                    strdata += fnconcat("BaseItemID", OleDbTypeInteger, "", 1);
                                }
                                strdata += fnconcat("Mode" , OleDbTypeVarChar  , "U",1);
                              if (chkService.checked == true)
                              strdata += fnconcat("isservice", OleDbTypeTinyInt, 1, 1);
                              else
                                  strdata += fnconcat("isservice", OleDbTypeTinyInt, 0, 1);

                              if (chkConsolidateditems.checked == true)
                                  strdata += fnconcat("isConsolidatedItem", OleDbTypeTinyInt, 1, 0);
                              else
                                  strdata += fnconcat("isConsolidatedItem", OleDbTypeTinyInt, 0, 0);

               //-------------------------------------------------------------------------------------------------------                 
                                                               
                                 strdata += "|"
                                    strdata += fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                    for (var intpropid = 1;intpropid<=50;intpropid++)
                                    {
                                    
                                        
					                    var bolatt = false;
					                    
                                        for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr2+"cbodd" + prope);
                                                var txtNumber= document.getElementById(ctrlstr2+"txtNum" + prope);
                                                var txtText= document.getElementById(ctrlstr2+"txtTxt" + prope);
                                                var txtData=document.getElementById(ctrlstr2+"txtattdata" + prope);
                                                                                                                   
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
                                                            if(cboDropdown.value!="-1" && cboDropdown.value!="")
                                                                strdata += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,1);
                                                            else
                                                                strdata += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , "",1);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                            strdata += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtNumber.value,1);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strdata += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , txtText.value,1);
                                                        }
                                                        bolatt = true;
                                                        break;
                                                    }
                                                }
                                             }
                                         
                                         if (bolatt ==false)
                                            {
                                                strdata += fnconcat("Attribute" + intpropid , OleDbTypeVarChar  , "",1);
                                            }    
                                    }   
                                    
                                     strdata += fnconcat("Mode" , OleDbTypeVarChar  , "U",0);
                        
                        //-------------------------------------------------------------------------------------------------
                                   for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr2+"cbodd" + prope);
                                                var txtNumber= document.getElementById(ctrlstr2+"txtNum" + prope);
                                                var txtText= document.getElementById(ctrlstr2+"txtTxt" + prope);
                                                var txtData=document.getElementById(ctrlstr2+"txtattdata" + prope);
                                                var hid_Amode=document.getElementById(ctrlstr2+"hid_Amode" + prope);
                                                 
                                                if (txtData.value != "")
                                                {
                                                    
                                                   var strpropdata = txtData.value;
                                                    var arrdata = new Array();
                                                    arrdata = strpropdata.split("`");
                                                    var PropID = parseInt(arrdata[1]); 
                                                    
                                                    var strhmode = hid_Amode.value;
                                                    var arrhmode = new Array();
                                                    arrhmode = strhmode.split("`")
                                                    
                                                    if (arrhmode[1] != "N")
                                                    {                                                           
                                                                                       
                                                        Attributes_2++;
                                                        
                                                        strdata += "|"
                                                        strdata += fnconcat("ItemAttributeID" , OleDbTypeInteger  , arrhmode[0],1);
                                                        strdata += fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                                        strdata += fnconcat("AttributeID", OleDbTypeInteger  , PropID,1);               
                                                        
                                                        if (cboDropdown.length > 1)
                                                        {
                                                            if(cboDropdown.value!="-1" && cboDropdown.value!="")
                                                                strdata += fnconcat("Value", OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,0);
                                                            else
                                                                strdata += fnconcat("Value", OleDbTypeVarChar  , "",0);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                           strdata += fnconcat("Value", OleDbTypeVarChar  , txtNumber.value,0);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strdata += fnconcat("Value", OleDbTypeVarChar  , txtText.value,0);
                                                        }
                                                        
                                                    }
                                                }
                                             }
                        
                        //--------------------------------------------------------------------------------------
                                
                                
                                    strdata += "|"
                                    strdata += fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                    for (var intpropid = 1;intpropid<=50;intpropid++)
                                    {
                                    
                                        
					                    var bolatt = false;
					                    
                                        for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
                                                var txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
                                                var txtText= document.getElementById(ctrlstr2+"txtText" + prope);
                                                var txtData=document.getElementById(ctrlstr2+"txtdata" + prope);
                                                                                                                   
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
                                                            strdata += fnconcat("Property" + intpropid , OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,1);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                            strdata += fnconcat("Property" + intpropid , OleDbTypeVarChar  , txtNumber.value,1);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strdata += fnconcat("Property" + intpropid , OleDbTypeVarChar  , txtText.value,1);
                                                        }
                                                        bolatt = true;
                                                        break;
                                                    }
                                                }
                                             }
                                         
                                         if (bolatt ==false)
                                            {
                                                strdata += fnconcat("Property" + intpropid , OleDbTypeVarChar  , "",1);
                                            }    
                                    }   
                                    
                                     strdata += fnconcat("Mode" , OleDbTypeVarChar  , "U",0);
                        //--------------------------------------------------------------------------------------
                                            for (var prope = 1 ;prope<= 10;prope++)
                                            {
                                                var cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
                                                var txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
                                                var txtText= document.getElementById(ctrlstr2+"txtText" + prope);
                                                var txtData=document.getElementById(ctrlstr2+"txtdata" + prope);
                                                var hid_Pmode=document.getElementById(ctrlstr2+"hid_Pmode" + prope);
                                                 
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
                                                        
                                                        strdata += "|"
                                                        strdata += fnconcat("ItemPropertyID" , OleDbTypeInteger  , arrhmode[0],1);
                                                        strdata += fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                                        strdata += fnconcat("PropertyID", OleDbTypeInteger  , PropID,1);               
                                                        
                                                        if (cboDropdown.length > 1)
                                                        {
                                                            strdata += fnconcat("Value", OleDbTypeVarChar  , cboDropdown.options[cboDropdown.selectedIndex].text,0);
                                                        }
                                                        else if(txtNumber.value != "")
                                                        {
                                                           strdata += fnconcat("Value", OleDbTypeVarChar  , txtNumber.value,0);
                                                        }
                                                        else if(txtText.text != "")
                                                        {
                                                            strdata += fnconcat("Value", OleDbTypeVarChar  , txtText.value,0);
                                                        }
                                                        
                                                    }
                                                }
                                             }
                            //--------------------------------------------------------------------------------------
                            
                              //Commmented by UMA-10-7-09
//                            for (var intbcnt = 0; intbcnt <= BranchCount;intbcnt++)
//                            {
//                                var bid = document.getElementById("h_branchid"+intbcnt);
//                                var bdata = document.getElementById("h_br_data"+intbcnt);
//                                var hid_itemdetailsid = document.getElementById("hid_itemdetailsid"+intbcnt);
//                                var hid_mode= document.getElementById("hid_mode"+intbcnt);
//                                var hidTaxArea = document.getElementById("hid_TaxAreaID"+intbcnt);
//                                                             
//                               //Commented by P.Panneer On 06-May-2009                                                                    
//                               // if (hid_mode.value != "N")
//                               // {
//                                    mxItems++;
//                                    
//                                    strdata += "|"
//                                    strdata += fnconcat("ItemDetailsID" , OleDbTypeInteger  , hid_itemdetailsid.value,1);
//                                    strdata += fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
//                                    strdata += fnconcat("BranchID", OleDbTypeInteger  , bid.value,1);   
//                                                                        
//                                    var arrdata = new Array();
//                                    var dat = bdata.value;
//                                    arrdata = dat.split("@");
//                                    
//                                   //P.Panneer On 06-May-2009
//                                    arrdata[0] = GetTaxID(hidTaxArea.value);
//            
//                                    strdata += fnconcat("TaxID", OleDbTypeInteger  , arrdata[0],1);
//                                    strdata += fnconcat("DiscountPercent", OleDbTypeNumeric  , arrdata[1],1);
//                                    strdata += fnconcat("BL_Rack", OleDbTypeVarChar  , arrdata[2],1);
//                                    strdata += fnconcat("BL_Row", OleDbTypeVarChar  , arrdata[3],1);
//                                    strdata += fnconcat("BL_Column", OleDbTypeVarChar  , arrdata[4],1);
//                                    strdata += fnconcat("SL_Min", OleDbTypeNumeric  , arrdata[5],1);
//                                    strdata += fnconcat("SL_Max", OleDbTypeNumeric  , arrdata[6],1);
//                                    strdata += fnconcat("SL_Reorder", OleDbTypeNumeric  , arrdata[7],1);
//                                    strdata += fnconcat("SL_MinPurchase", OleDbTypeNumeric  , arrdata[8],0);
//                               // }
//                             
//                            }
                                            
                                var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch");
                                var inti;
                                var strPrefix;
                                var txtDiscount;
                                var txtRack;
                                var txtRow;
                                var txtCol;
                                var txtMinStockLevel;
                                var txtMaxStockLevel;
                                var txtROL;
                                var txtMinPurQty;
                                var BranchID;
                                var TaxAreaID;
                                var ItemDetailID;
                                var ItemID;
                                var CommodityID;
                                var txtBin;
                              
                                
                                for(inti=1;inti<gvwBranch.rows.length;inti++)
                                {
                                        if((inti + 1) < 10)
                                            strPrefix = "gvwBranch_ctl0";
                                        else
                                            strPrefix="gvwBranch_ctl";
                                        txtDiscount = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtdiscount");
                                        txtRack = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRack");
                                        txtRow = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRow");
                                        txtCol = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtCol");
                                        txtBin = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtBin");
                                        txtMinStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinStockLevel");
                                        txtMaxStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMaxStockLevel");
                                        txtROL = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtROL");
                                        txtMinPurQty = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinPurQty");
                                        BranchID=gvwBranch.rows[inti].cells[1].innerText;
                                        TaxAreaID=gvwBranch.rows[inti].cells[2].innerText;
                                        ItemDetailID=gvwBranch.rows[inti].cells[3].innerText;
                                        ItemID=gvwBranch.rows[inti].cells[4].innerText;
                                        
                                        //var hidTaxArea = document.getElementById("hid_TaxAreaID"+intbcnt);
                                        mxItems++;
                                        strdata += "|"
                                        strdata += fnconcat("ItemDetailsID" , OleDbTypeInteger  , ItemDetailID,1);
                                        strdata += fnconcat("ItemID" , OleDbTypeInteger  ,ItemID,1);
                                        strdata += fnconcat("BranchID", OleDbTypeInteger  ,BranchID,1);
                                        //P.Panneer On 06-May-2009
                                        arrdata[0] = arrdata[0] = GetTaxID(TaxAreaID);
                                        strComID = GetComodityID(TaxAreaID);
                                        strdata += fnconcat("TaxID", OleDbTypeInteger  , arrdata[0],1);
                                        strdata += fnconcat("CommodityID", OleDbTypeInteger  , strComID,1);
                                        strdata += fnconcat("DiscountPercent", OleDbTypeNumeric  , txtDiscount.value,1);
                                        strdata += fnconcat("BL_Rack", OleDbTypeVarChar  ,txtRack.value,1);
                                        strdata += fnconcat("BL_Row", OleDbTypeVarChar  , txtRow.value,1);
                                        strdata += fnconcat("BL_Column", OleDbTypeVarChar  ,txtCol.value,1);
                                        strdata += fnconcat("SL_Min", OleDbTypeNumeric  , txtMinStockLevel.value,1);
                                        strdata += fnconcat("SL_Max", OleDbTypeNumeric  ,txtMaxStockLevel.value,1);
                                        strdata += fnconcat("SL_Reorder", OleDbTypeNumeric  ,txtROL.value,1);
                                        strdata += fnconcat("SL_MinPurchase", OleDbTypeNumeric  ,txtMinPurQty.value,1);
                                        strdata += fnconcat("SL_Bin", OleDbTypeVarChar  , txtBin.value,0);
           
                                }
                            
                              
//                            
                                                       
                                strparam = String(Attributes_2) + "," + String(Properties_2) + "," + String(mxItems) + "^" + strdata + "#" + hidSessionId.value;
    
                    
                                                         
                    
                               return strparam;
                               break;
                            
                        case "delete":
                        
                                var strdata;
                                var h_PropIds = document.getElementById(ctrlstr2+"h_PropIds")
                                 ModeFlag=true;
   
                                strdata = fnconcat("ItemID" , OleDbTypeInteger  , h_PropIds.value,1);
                                strdata += fnconcat("ItemCode" , OleDbTypeVarChar  , 0,1);
                                strdata += fnconcat("Name" , OleDbTypeVarChar  , 0,1);
                                strdata += fnconcat("UOMID" , OleDbTypeInteger  , 0,1);
                                strdata += fnconcat("AlternativeUOMID" , OleDbTypeInteger  , cboAlternativeUOM.value,1);
                                strdata += fnconcat("PropertyGroup" , OleDbTypeVarChar  , 0,1);
                                strdata += fnconcat("AttributeGroup" , OleDbTypeVarChar  , 0,1);
                                strdata += fnconcat("IsActive" , OleDbTypeInteger  , 0,1);
                                strdata += fnconcat("Mode" , OleDbTypeVarChar  , "D",0);
                        
                        
    
                            
                                return strparam = strdata + "^" + hidSessionId.value;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_item";
                               break;
                          case "Report":
                             window.open("../Reports/RP_Items.aspx");
                             break;
                      case "clear":
                          return  hidSessionId.value;
                          break;
                      }
        
            }
            
            
//        function fnInsert(result)
//          { 
//          
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Item", result, "Insertion", "Inserted" ,lblMsg );
//          }

function fnInsert(result)
             {
                 
              var lblMsg=document.getElementById("lblmsg");
              var divaadd=document.getElementById("divadd");
                  document.getElementById("lblAlertMsg").innerText="";


              if(result== -1  ||  result==-100)
              {
                 divaadd.style.display ="table-cell";
                 fnDisErr("Item", result, "Insertion", "Inserted" ,lblMsg );
                fnload();
              }
              else
              {
                  if(result.indexOf(":")!="-1")
                  {
                          var hid_popup=document.getElementById(ctrlstr2+"hidpopup");
//                          alert(hid_popup.value);
                          if(hid_popup.value=="1")
                          {
                            window.opener.fnNewItem(result);self.close();
                          }
                          else
                          {
//                            fnDisErr("Item", result, "Insertion", "Inserted" ,lblMsg );
                              lblMsg.innerText = "Item Inserted Successfully";
                            fnAddctrlSetting();
                            fnPrintDisable();
                            fnload();
                            divaadd.style.display = "none";
                                                      }
                   }
                 else
                 {
                    lblMsg.innerText=result;
                    divaadd.style.display ="table-cell";
                 }
              }     
              }    
              

            function fnUpdate(result)
{
                
          
               var hidpopup=document.getElementById(ctrlstr2+"hidpopup"); 
                lblMsg=document.getElementById("lblmsg");
                var divamod=document.getElementById("divmod");
                    document.getElementById("lblAlertMsg").innerText="";
//                if(result=="-1" || result=="-100")
                 if(result=="-1" || result=="-100")
                      {
                        fnDisErr("Item", result, "Updation", "Updated",lblMsg  );
                        RefreshParent();
                      }   
                    else
                      {
                        lblMsg.innerText=result;
                        divamod.style.display ="table-cell";                           
                      } 
//                    divamod.style.display ="table-cell";
                  if(result=="1")
                    {
                     if(hidpopup.value=="1")
                     {
                     fnDisErr("Item", result, "Updation", "Updated",lblMsg  );
                     RefreshParent();
                     //fnload();
//                      self.close();
                      }
//                       
                     else
                     {
                         fnDisErr("Item", result, "Updation", "Updated",lblMsg  );
                        
                         }
                  }
                  var BtnManageimg = document.getElementById(ctrlstr2 + "BtnManageimg");

                  if (BtnManageimg != null)
                      BtnManageimg.style.display = "none";
//                  else
//                    {
//                         lblMsg.innerText=result;
//                         divamod.style.display ="table-cell";
//                    }  
                   
                     
            }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Item", result, "Deletion", "Deleted",lblMsg  );
//          }
        
       
       function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblmsg");
                    document.getElementById("lblAlertMsg").innerText="";
                if(!isNaN(result))
                fnDelDisErr("Item", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Item",lblMsg);
            }
       
       
function fnTabColor(lindex,Count,introw,boxindex)
        
	 {
//	    var introwloop=0;
//	    var intcellindex = 0;	    
//	    var tbl_head = document.getElementById(ctrlstr2+"tblbranch");
//	    BranchCount = Count;
//	    CurrentBranchIndex = boxindex;
//	    for(i=0;i<Count;i++)
//	    {
//	        intcellindex++;  
//	        if (intcellindex == 6)
//	        {
//	            introwloop ++;	            
//	            intcellindex = 0;	           	            
//	        }
//	        
//	       tbl_head.rows(introwloop).cells(intcellindex).bgColor="#3C7FAF"; 	       	      
//	    }
// 	    tbl_head.rows(0).cells(0).bgColor="#3C7FAF";
//	    tbl_head.rows(introw).cells(lindex).bgColor="32A7FA";
//        var bid = document.getElementById("h_branchid"+boxindex);
//        var bdata = document.getElementById("h_br_data"+boxindex);
//         
//            fnElements();
//        
//            //Commented By Panneer On 5-May-2009
//            //cboVAT.value="-1";
//                        
//            txtDiscount.value="";
//            txtRack.value="";
//            txtRow.value="";
//            txtColumn.value="";
//            txtMin.value="";
//            txtMax.value="";
//            txtReOrder.value="";
//            txtMinPurchaseQty.value="";
//            
//        if (bdata.value != "")
//        {
//            var arrdata = new Array();
//            var dat = String(bdata.value);
//            arrdata = dat.split("@");
//        
//            fnElements();
//            //Commented By Panneer On 5-May-2009
//            //cboVAT.value=arrdata[0];
//            txtDiscount.value=arrdata[1];
//            txtRack.value=arrdata[2];
//            txtRow.value=arrdata[3];
//            txtColumn.value=arrdata[4];
//            txtMin.value=arrdata[5];
//            txtMax.value=String(arrdata[6]);         
//            txtReOrder.value=arrdata[7];
//            txtMinPurchaseQty.value=arrdata[8];
//        }
        
	 }

function SaveBrClick()
{

    
     fnElements();
        
//    if (cboVAT.value=="-1" || trimAll(txtDiscount.value)=="" || trimAll(txtRack.value)=="" || trimAll(txtRow.value)=="" || trimAll(txtColumn.value)=="" || trimAll(txtMin.value)=="" || trimAll(txtMax.value)=="" || trimAll(txtReOrder.value)=="" || trimAll(txtMinPurchaseQty.value)=="")
//    {
//        alert ("Enter Vat,Discount Percent, bin location & stock levels to save");
//        return false;
//    
//    }   

//Commented By Panneer On 5-May-2009    
/*    
    if (cboVAT.value=="-1")
    {
        alert ("Select Vat First");
        return false;    
    }   
*/    
    
    var bdata1 = document.getElementById("h_br_data"+CurrentBranchIndex);
    hid_mode= document.getElementById("hid_mode"+CurrentBranchIndex);
    if(hid_mode.value=="N")
    {
        hid_mode.value = "U" ;
    }    
    
    if (trimAll(txtDiscount.value) == "")
    {
        txtDiscount.value = "0"
    }
    
    //Commented By Panneer On 5-May-2009
    //bdata1.value = cboVAT.value + "@" + txtDiscount.value + "@" + txtRack.value + "@" + txtRow.value + "@" + txtColumn.value + "@" + txtMin.value + "@" + txtMax.value + "@" + txtReOrder.value + "@" + txtMinPurchaseQty.value;
     bdata1.value = "0@" + txtDiscount.value + "@" + txtRack.value + "@" + txtRow.value + "@" + txtColumn.value + "@" + txtBin.value + "@" + txtMin.value + "@" + txtMax.value + "@" + txtReOrder.value + "@" + txtMinPurchaseQty.value;
}
 
function AddItem(objListBox, strText,strId)
    {
      var newOpt;
      newOpt = document.createElement("OPTION");
      newOpt = new Option(strText,strId);
      newOpt.id = strId;
      objListBox.add(newOpt);
    }

function RemoveAllFromlist(objListBox)
{
  for (var i = objListBox.length - 1; i>=0; i--) 
  {    
    objListBox.remove(i);
  }
}

function LoadAttributes()
{
    fnElements(); 
    
    ItemService.fnGetAttributes(CboAttributeGroup.value,fnGetAttributesResult);
}

////function fnGetAttributesResult(result)
////{

////    var res = result;
////    var arratt = new Array();
////    var lblaName;
////    var chkAtt;
////    var h_Att;
////    arratt = res.split("#");
////    
////    AttributeResult = result;
////    
////    hid_attributeData=document.getElementById(ctrlstr2+"hid_attributeData");
////    
////    for (var intatt = 1;intatt<=10;intatt++)
////    {
////        lblaName=document.getElementById(ctrlstr2+"lblaName" + intatt);
////        chkAtt=document.getElementById(ctrlstr2+"chkAtt" + intatt);
////        h_Att=document.getElementById(ctrlstr2+"h_Att" + intatt);
////        hid_Amode=document.getElementById(ctrlstr2+"hid_Amode"+ intatt);
////        pnlAttribute=document.getElementById(ctrlstr2+"pnlAttribute"+ intatt);
////        
////        lblaName.innerText = "";
////        chkAtt.checked = false;
////        h_Att.value="";
////        hid_Amode.value="";
////        
////        chkAtt.style.visibility = "hidden";        
////        pnlAttribute.style.display= "none";
////    
////    }
////    
////    fnElements(); 
////    
////    if (CboAttributeGroup.value != "-1" && AttributeResult != "")
////    {
////        for (var intatt = 1;intatt<=arratt.length ;intatt++)
////            {
////                lblaName=document.getElementById(ctrlstr2+"lblaName" + intatt);
////                chkAtt=document.getElementById(ctrlstr2+"chkAtt" + intatt);
////                h_Att=document.getElementById(ctrlstr2+"h_Att" + intatt);
////                hid_Amode=document.getElementById(ctrlstr2+"hid_Amode"+ intatt);
////                pnlAttribute=document.getElementById(ctrlstr2+"pnlAttribute"+ intatt);
////                
////                                
////                chkAtt.style.visibility = "visible";        
////                pnlAttribute.style.display= "table-cell";
////                
////                                
////                var arrdet = new Array(); 
////                var strdet = arratt[intatt-1];           
////                arrdet = strdet.split("^");
////                lblaName.innerText = arrdet[0];
////                h_Att.value=arrdet[2];
////                
////                var strpid = arrdet[2];
////                var arrpid = new Array();
////                arrpid = strpid.split("`")
////                 
////                 hid_Amode.value = "0`I";
////                 
////                if (hid_attributeData.value != "")
////                    {
////                        var propdata = hid_attributeData.value;
////                        var arrpropid = new Array();
////                        arrpropid = propdata.split("`");
////                        for (var i = 0;i<=arrpropid.length -1;i++)
////                        {
////                            var arrgpropid = new Array();
////                            var strgpropid = arrpropid[i];
////                            arrgpropid = strgpropid.split("~")                           
////                            if(arrpid[1]==arrgpropid[1])
////                            {
////                                if(arrgpropid[2]=="0")
////                                {
////                                    chkAtt.checked = false;
////                                }
////                                else
////                                {
////                                    chkAtt.checked = true;
////                                }
////                                hid_Amode.value = arrgpropid[0] + "`N";
////                                break;                            
////                            }

////                        }

////                    }
////            
////            }
////    
////    }
////    
////    
////    
////}



function fnGetAttributesResult(result)
{
    var res = result;
    var arratt = new Array();
    var cboDropdown;
    var txtNumber;
    var txtText;
    var lblName;
    var txtData;
    var divdd;
    var divnum;
    var divtxt;
    var hid_Amode;
    
    AttributeResult = result;
    
    arratt = res.split("#");
    
    hid_attributeData=document.getElementById(ctrlstr2+"hid_attributeData");

        
    
     for (var attr = 1 ; attr<=10;attr++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cbodd" + attr);
            txtNumber= document.getElementById(ctrlstr2+"txtNum" + attr);
            txtText= document.getElementById(ctrlstr2+"txtTxt" + attr);
            lblName =document.getElementById(ctrlstr2+"lblaName" + attr);
            txtData=document.getElementById(ctrlstr2+"txtattdata" + attr);
            lblDetail = document.getElementById(ctrlstr2+"lblattdetail" + attr);
            hid_Amode = document.getElementById(ctrlstr2+"hid_Amode" + attr);
            pnlProperty=document.getElementById(ctrlstr2+"pnlAttribute" + attr);
            pnlspace=document.getElementById(ctrlstr2+"pnlaspace" + attr);
            
            lblDetail.innerText = "";
            lblName.innerText = "";
            txtData.value = "";
            cboDropdown.style.visibility = "hidden";
            txtNumber.style.visibility = "hidden";
            txtText.style.visibility = "hidden";
            pnlProperty.style.display = "none";            
            pnlspace.style.display = "none";            
            RemoveAllFromlist(cboDropdown);
            txtNumber.value="";
            txtText.value="";
            hid_Amode.value = "";
                        
         
        }
    
     fnElements() 
     
     if (CboAttributeGroup.value !=-1)
     {
        for (var attr = 1 ;attr<= arratt.length;attr++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cbodd" + attr);
            txtNumber= document.getElementById(ctrlstr2+"txtNum" + attr);
            txtText= document.getElementById(ctrlstr2+"txtTxt" + attr);
            lblName =document.getElementById(ctrlstr2+"lblaName" + attr);
            txtData=document.getElementById(ctrlstr2+"txtattdata" + attr);
            lblDetail = document.getElementById(ctrlstr2+"lblattdetail" + attr);
            hid_Amode = document.getElementById(ctrlstr2+"hid_Amode" + attr);
            pnlProperty=document.getElementById(ctrlstr2+"pnlAttribute" + attr);
            pnlspace=document.getElementById(ctrlstr2+"pnlaspace" + attr);
            
           
            
            cboDropdown.style.visibility = "visible";
            txtNumber.style.visibility = "visible";
            txtText.style.visibility = "visible";
            pnlProperty.style.display = "table-cell";
            pnlspace.style.display = "table-cell";
            
            var arrdet = new Array(); 
            var strdet = arratt[attr-1];           
            arrdet = strdet.split("^");
            lblName.innerText = arrdet[0];
            txtData.value=arrdet[2];
            
          
             
            hid_Amode.value = "0`I"
            
          
            
            divdd= document.getElementById(ctrlstr2+"pnlDD" + attr);            
            divnum= document.getElementById(ctrlstr2+"pnlNum" + attr);
            divtxt= document.getElementById(ctrlstr2+"pnlTxt" + attr);
            
            
                       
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
                    //lblDetail.innerText = "[Max " + strdtdd + " Chars]";                    
                    lblDetail.innerText = "[" + strdtdd + "]";                    
                    if (hid_attributeData.value != "")
                    {
                        var propdata = hid_attributeData.value;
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
                                hid_Amode.value = arrgpropid[0] + "`N";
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
                    
                   if (hid_attributeData.value != "")
                    {
                        var propdata = hid_attributeData.value;
                        var arrpropid = new Array();
                        arrpropid = propdata.split("`");
                        for (var i = 0;i<=arrpropid.length -1;i++)
                        {
                            var arrgpropid = new Array();
                            var strgpropid = arrpropid[i];
                            arrgpropid = strgpropid.split("~")
                            if(strpropid==arrgpropid[1])
                            {                                
                                cboDropdown.value = arrgpropid[2];
                                hid_Amode.value = arrgpropid[0] + "`N";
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
                    lblDetail.innerText = "[(F) " + strdtdd + "]";
                    
                    if (hid_attributeData.value != "")
                    {
                        var propdata = hid_attributeData.value;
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
                                hid_Amode.value = arrgpropid[0] + "`N";
                                break;                            
                            }

                        }

                    }
                    
                    
                    
                    break;
            }
           
         
         }
     }
}
////Nathan DisplayName not generation...  13-Nov-2009
function PropertiesOnChange(pcount) {

    var strDroptext="";
                                          
    hid_Pmode = document.getElementById(ctrlstr2+"hid_Pmode" + pcount);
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
     
     
     
     if (CboPropertyGroup.value !="-1" && PropertyResult != "")
     {
     
       // txtDisplayName.value = ""
     
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr2+"txtText" + prope);
            txtDataPro = document.getElementById(ctrlstr2 + "txtdata" + prope);

        if (txtDataPro.value != "") {
        var strpropdataPro = txtDataPro.value;
        var arrdataPro = new Array();
        arrdataPro = strpropdataPro.split("`");
        var PropIDPro = parseInt(arrdataPro[1]);
        }
                    
            
            var arrdet = new Array(); 
            var strdet = arrprop[prope-1];           
            arrdet = strdet.split("^");
                        
            switch(arrdet[1])
            {
                case "1":
                    if (trimAll(txtText.value) !="")
                   { 
//                        txtDisplayName.value += "_" + arrdet[0] + "_" + txtText.value
                          //txtDisplayName.value += "_" + txtText.value
                   }
            
                    
                    
                    break;                    
                case "2":
                
                    if(cboDropdown.value !="-1") {
                    if(PropIDPro==2)
                        strDroptext = cboDropdown.value;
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
        var dis = txtDisplayName.value 
        //txtDisplayName.value = dis.substring(1,100);
    }

    var txtData = document.getElementById(ctrlstr2 + "txtdata" + pcount);

    if (txtData.value != "") {
        var strpropdata = txtData.value;
        var arrdata = new Array();
        arrdata = strpropdata.split("`");
        var PropID = parseInt(arrdata[1]);
        if (PropID == hid_ComodityPropertyID.value) 
        {
            ItemService.fnGetComodityCode(strDroptext,fnGetComodityCodeResult);
//             postBackHiddenField(ctrlstr2+"hid_ComodityPropertyID");
        }
        
    }
}
function fnGetComodityCodeResult(result)
{


    
        var gvwVAT = document.getElementById(ctrlstr2 + "gvwVAT");
        var inti;
        var cboComodityCode;
        var cboVAT;
        var strPrefix;
        var strResult = result;
        var intCodeRows;
        var strCodeRows = strResult.split("#");
       for(intCodeRows=0;intCodeRows<strCodeRows.length; intCodeRows++)
       {
       var strdata = strCodeRows[intCodeRows].split("^");
       var intData;
           for(inti=intCodeRows+1;inti<gvwVAT.rows.length;inti++)
           {
              if((gvwVAT.rows[inti].cells[0].innerText)==strdata[0])
              {
                if((inti+1) < 10)
                  strPrefix = "gvwVAT_ctl0";
                else
                  strPrefix = "gvwVAT_ctl";
                cboComodityCode = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_cboComodityCode");
                cboComodityCode.value = strdata[1];
               }
               else
               {
                if((inti+1) < 10)
                  strPrefix = "gvwVAT_ctl0";
                else
                  strPrefix = "gvwVAT_ctl";
                cboComodityCode = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_cboComodityCode");
                cboComodityCode.value = -1;
               }
            }
       }
}

function AttributesOnChange(acount)
{
    hid_Amode=document.getElementById(ctrlstr2+"hid_Amode"+ acount);
    if (hid_Amode != "")
    {
        var strpmode = hid_Amode.value;
        var arrpmode = new Array();
        arrpmode = strpmode.split("`");
        
        if(arrpmode[1]=="N")
        {
            hid_Amode.value = arrpmode[0] + "`U" ;
        }    
    }
}



function LoadProperties()
{
    fnElements() 
    
    ItemService.fnGetProperties(CboPropertyGroup.value,fnGetPropertiesResult);
    
}

function fnGetPropertiesResult(result)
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
    
    PropertyResult = result;
    
    arrprop = res.split("#");
    
    hid_propertyData =document.getElementById(ctrlstr2+"hid_propertyData");
    
     for (var prope = 1 ; prope<=10;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr2+"txtText" + prope);
            lblName =document.getElementById(ctrlstr2+"lblName" + prope);
            txtData=document.getElementById(ctrlstr2+"txtdata" + prope);
            lblDetail = document.getElementById(ctrlstr2 + "lblDetail" + prope);
            hid_Pmode = document.getElementById(ctrlstr2+"hid_Pmode" + prope);
            pnlProperty=document.getElementById(ctrlstr2+"pnlProperty" + prope);
            pnlspace=document.getElementById(ctrlstr2+"pnlspace" + prope);
            
            lblDetail.innerText = "";
            lblName.innerText = "";
            txtData.value = "";
            cboDropdown.style.visibility = "hidden";
            txtNumber.style.visibility = "hidden";
            txtText.style.visibility = "hidden";
            pnlProperty.style.display = "none";            
            pnlspace.style.display = "none";            
            RemoveAllFromlist(cboDropdown);
            txtNumber.value="";
            txtText.value="";
            hid_Pmode.value = "";
                        
         
        }
    
     fnElements() 
     
     if (CboPropertyGroup.value !=-1)
     {
        for (var prope = 1 ;prope<= arrprop.length;prope++)
        {
            cboDropdown = document.getElementById(ctrlstr2+"cboDropdowm" + prope);
            txtNumber= document.getElementById(ctrlstr2+"txtNumber" + prope);
            txtText= document.getElementById(ctrlstr2+"txtText" + prope);
            lblName =document.getElementById(ctrlstr2+"lblName" + prope);
            txtData=document.getElementById(ctrlstr2+"txtdata" + prope);
            lblDetail = document.getElementById(ctrlstr2+"lblDetail" + prope);
            hid_Pmode = document.getElementById(ctrlstr2+"hid_Pmode" + prope);
            pnlProperty=document.getElementById(ctrlstr2+"pnlProperty" + prope);
            pnlspace=document.getElementById(ctrlstr2+"pnlspace" + prope);
            
           
            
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
            
          
            
            divdd= document.getElementById(ctrlstr2+"divdd" + prope);            
            divnum= document.getElementById(ctrlstr2+"divnum" + prope);
            divtxt= document.getElementById(ctrlstr2+"divtxt" + prope);
            
            
                       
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
                    //lblDetail.innerText = "[Max " + strdtdd + " Chars]";                    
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
                                cboDropdown.value = arrgpropid[2];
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
    
           
        function fnclear()
        {
            fnElements();
//            if(ModeFlag==false)
//            {
            //cboType.value=1;
            
            cboUOM.value="-1";
            cboAlternativeUOM.value="-1";
            //CboPropertyGroup.value="-1";
            //P.Panneer On 8-may-2009
            //CboAttributeGroup.value = "-1";
            CboPropertyGroup.disabled=false;
            CboAttributeGroup.disabled = false;
            cboSerialNoType.disabled = false;
            txtcode.disabled=false;
            
            var h_PropIds=document.getElementById(ctrlstr2+"h_PropIds");
            var h_PropIds2=document.getElementById(ctrlstr2+"h_PropIds2");
            h_PropIds.value = "";
            h_PropIds2.value = "";
            var divaActive=document.getElementById("divActive");
            divaActive.style.display="none";
            document.getElementById(ctrlstr2+"hid_attributeData").value="";
            document.getElementById(ctrlstr2+"hid_propertyData").value="";
            
            //Selvakumar - 7-Mar-2011
            if(hid_SngMlt.value==2)
            {
            
            //postBackHiddenField(ctrlstr2+"hidSessClear");
            window.open('../Masters/Item.aspx?SngMltid=2','_self') 
//                if (gv_ID!=null) 
//                {         
//                for(i=0;i<gv_ID.rows.length;i++)
//                {
//                gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
//                gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
//                }
//                gv_ID.disabled=true;
//                }
            
            }
            else if(ModeFlag==false)
            {
            txtcode.value= "";
            txtDisplayName.value="";
            txtItemDescription.value="";
            txtcode.focus();
            window.open('../Masters/Item.aspx?SngMltid=1','_self');
            chkService.checked = false;
            chkConsolidateditems.checked = false;
            }
      
            //Panneer On 5-May-2009
            ClearTaxAreaGrid();
            fnBranchClear();
            PropertyResult= "";
            AttributeResult= "";
            fnusctrl_Clear();
//            }
            if(ModeFlag==false)
            {
             //window.open('../Masters/Item.aspx?SngMltid=1;','_self')
//                postBackHiddenField(ctrlstr2+'hid_DefaultValue');
//                fnDefaultValueCall();
//                LoadProperties();
            }
        }
             

        function fnDefaultValueCall()
        {
            var hid_PropertyDft=document.getElementById(ctrlstr2+"hid_PropertyDft");
            var CboPropertyGroup=document.getElementById(ctrlstr2+"cboPropertyGroup");
            for(var i=1;i<CboPropertyGroup.options.length;i++)
            {
               if(CboPropertyGroup.options[CboPropertyGroup.selectedIndex].text==hid_PropertyDft.value)
               CboPropertyGroup.selectedIndex=i;
            }
            LoadAttributes();
            LoadProperties();
            return true;
        }             
              
     function KeyValidateDelimiters( textBox, textEvent )
            {
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {                  
                  code = textEvent.keyCode;//IE 4 Method                  
               }
               
                              
                //, * | ^ ~ $ ` ? @
            if( code != 44 && code != 42 && code != 124 && code != 94 && code != 126 && code != 36 && code != 96 && code != 63 && code != 64)
               {
                   return true;
               }
               else
               return false;
               
            }
            
            
            function fnvaluechange()
            {
//               hid_valuechanged=document.getElementById(ctrlstr2+"hid_valuechanged");
//               hid_valuechanged.value=1;
//               postBackHiddenField(ctrlstr2+"hid_valuechanged");
            
            
            }
            
            function fnvatchange()
            {
//               hid_vat=document.getElementById(ctrlstr2+"hid_vat");
//               hid_vat.value=1;
//               postBackHiddenField(ctrlstr2+"hid_vat");
//            
            
            }
            
            function fnBranchClear()
            {
                var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch");
                var inti;
                var strPrefix;
                var txtDiscount;
                var txtRack;
                var txtRow;
                var txtCol;
                var txtMinStockLevel;
                var txtMaxStockLevel;
                var txtROL;
                var txtMinPurQty;
                var BranchID;
                var TaxAreaID;
                var ItemDetailID;
                var ItemID; 
                var txtBin;
                
                for(inti=1;inti<gvwBranch.rows.length;inti++)
                {
                        if((inti + 1) < 10)
                            strPrefix = "gvwBranch_ctl0";
                        else
                            strPrefix="gvwBranch_ctl";
                        txtDiscount = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtdiscount");
                        txtRack = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRack");
                        txtRow = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtRow");
                        txtCol = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtCol");
                        txtBin = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtBin");
                        txtMinStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinStockLevel");
                        txtMaxStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMaxStockLevel");
                        txtROL = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtROL");
                        txtMinPurQty = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinPurQty");
//                        BranchID=gvwBranch.rows(inti).cells(1).innerText;
//                        TaxAreaID=gvwBranch.rows(inti).cells(2).innerText;
//                        ItemDetailID=gvwBranch.rows(inti).cells(3).innerText;
//                        ItemID=gvwBranch.rows(inti).cells(4).innerText;
                        txtDiscount.value="0";
                        txtRack.value="";
                        txtRow.value="";
                        txtCol.value="";
                        txtBin.value="";
                        txtMinStockLevel.value="";
                        txtMaxStockLevel.value="";
                        txtROL.value="";
                        txtMinPurQty.value="";
                }
            
            }
            
            function fnDisValidate()
            {
                 var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch"); 
                 var txtDiscount;  
                 var strerrmsg="";
                 for(inti=1;inti<gvwBranch.rows.length;inti++)
                {
                        if((inti + 1) < 10)
                            strPrefix = "gvwBranch_ctl0";
                        else
                            strPrefix="gvwBranch_ctl";
                        txtDiscount = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtdiscount");
                        if(parseFloat(txtDiscount.value)>=100)
                        {   
                           txtDiscount.value="0";
                           txtDiscount.focus();
                           strerrmsg+="Discount Should be Less than 99.99\n";
                                                     
                        }
                            
                }
                    if(strerrmsg!="")
                             {
                                  alert("Enter Valid Data for.\n" +strerrmsg);
                                  return false;
                                 
                             }
                             else
                             {   
                                 fndisround();
                                 return true;   
                             }    
                           
            
            }
            
            function fndisround()
            {
                 var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch"); 
                 var txtDiscount;  
                 var strerrmsg="";
                 for(inti=1;inti<gvwBranch.rows.length;inti++)
                 {
                    if((inti + 1) < 10)
                            strPrefix = "gvwBranch_ctl0";
                        else
                            strPrefix="gvwBranch_ctl";
                    txtDiscount = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtdiscount");
                    txtDiscount.value=custRound(txtDiscount.value,2);  
                 }       
            
            }
            function fnroundvalues()
            {
                 var gvwBranch = document.getElementById(ctrlstr2 + "gvwBranch"); 
                 var txtDiscount;  
                 var strerrmsg="";
                 for(inti=1;inti<gvwBranch.rows.length;inti++)
                 {
                    if((inti + 1) < 10)
                            strPrefix = "gvwBranch_ctl0";
                        else
                            strPrefix="gvwBranch_ctl";
                        txtMinStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinStockLevel");
                        txtMaxStockLevel = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMaxStockLevel");
                        txtROL = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtROL");
                        txtMinPurQty = document.getElementById(ctrlstr2 + strPrefix + (inti + 1) + "_txtMinPurQty");
                        if(fnIsValidNumber(txtMinStockLevel.value)==false)
                        {
                            txtMinStockLevel.value="";
                        }    
                        else
                        {
                            txtMinStockLevel.value =custRound(txtMinStockLevel.value,0);
                            if(txtMinStockLevel.value =="0")
                            txtMinStockLevel.value="";
                             
                        }    
                        if(fnIsValidNumber(txtMaxStockLevel.value)==false)
                        {
                            txtMaxStockLevel.value="";
                        } 
                        else
                        {
                             txtMaxStockLevel.value =custRound(txtMaxStockLevel.value,0);
                             if(txtMaxStockLevel.value =="0")
                             txtMaxStockLevel.value="";
                        }
                         if(fnIsValidNumber(txtROL.value)==false)
                        {
                            txtROL.value="";
                        } 
                        else
                        {
                             txtROL.value =custRound(txtROL.value,0);
                             if(txtROL.value =="0")
                             txtROL.value="";
                        }
                          if(fnIsValidNumber(txtMinPurQty.value)==false)
                        {
                            txtMinPurQty.value="";
                        } 
                        else
                        {
                              txtMinPurQty.value =custRound(txtMinPurQty.value);
                              if(txtMinPurQty.value =="0")
                              txtMinPurQty.value="";
                              
                        }
                                
                 }       
            
            }
            function fnroundoff(numvalue)
            {
                    var  roundvalue=numvalue;
                    var strSplit = new Array();
                    var result;
                    strSplit = roundvalue.split(".");
                    if(strSplit[1]>50)
                    {
                        result=parseInt(strSplit[0])+1;
                    }    
                    else
                    {
                        result=strSplit[0];
                    }
                    return result
            
            }
            
//function cboType_Change()
//{
//postBackHiddenField(ctrlstr2+'hidTypeChanged');
//}            
            
            
function fnAltUomChange()
{
  if(cboAlternativeUOM.value =="-1")
   {
    if(chkService.checked == false) 
    {
    cboSerialNoType.value="-1";
    cboSerialNoType.disabled=false;
    }
   } 
  else
   {
    cboSerialNoType.value="0";
    cboSerialNoType.disabled=true;    
    
   }
}   

function fnSnoChange()
{ 
 if(cboSerialNoType.value=="-1" || cboSerialNoType.value=="0")
  cboAlternativeUOM.disabled=false;
 else
  cboAlternativeUOM.disabled=true;
}



function fn_ChkPartNo() {
    fnElements();
    var Itemcode = new Array();
    var strtxt = txtBPartNo.value;
    Itemcode = strtxt.split(",");
    txtBPartNo.value = Itemcode[0];
}

function ServiceChange()
{     
   fnElements();
   var h_PropIds = document.getElementById(ctrlstr2+"h_PropIds");
   if (chkService.checked == true)
   {
      cboSerialNoType.value="0";
      cboSerialNoType.disabled=true;
   }
   else{
      if(cboAlternativeUOM.value == "-1")
      {
      if (h_PropIds.value == 0 || h_PropIds.value == "")
      {
      cboSerialNoType.value="-1";
      cboSerialNoType.disabled=false;
      }
      }
   }
}

function fnManageImage() {
  
    fnElements();
    
    var h_PropIds = document.getElementById(ctrlstr2 + "h_PropIds");
    var hidModuleID = document.getElementById(ctrlstr2 + "hidModuleID");
    if (h_PropIds.value>0) {
        window.open("../Masters/ImageUploadManager.aspx?TransModID=Item Master^" + hidModuleID.value + "&TransRefID=" + h_PropIds.value + "&TransDesp=Part No^" + txtcode.value);
    }
    else {
        alert("Permissions not granted for Manage image");
        return false;
    }
}
function fnEnlargeView() {
   
    var ImgBtnItem = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ImgBtnItem");
    var hid_PImgURL = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_PImgURL");
    //var ImageEnlargerView = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImageEnlargerView");
    var hid_Imght = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_Imght");
    var hid_ImgWidth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_ImgWidth");


    var ht = parseInt(hid_Imght.value) + 20;
    var wid = parseInt(hid_ImgWidth.value) + 20;
    //window.showModalDialog("../Masters/ImageEnlarger.aspx?&PImgURL="+ hid_PImgURL.value,"#1","dialogHeight:"+ht+"px; dialogWidth:"+wid+"px;" +  
    //                       "edge: Raised; center: Yes;" + 
    //                       "help: No;resizable: Yes;status: No;");

    window.open("../Masters/ImageEnlarger.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

}
function fnEnlargeSave() {
    var ImgBtnItem = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ImgBtnItem");
    var hid_PImgURL = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_PImgURL");
    var hid_Imght = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_Imght");
    var hid_ImgWidth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_ImgWidth");

    
    var ht = parseInt(hid_Imght.value) + 20;
    var wid = parseInt(hid_ImgWidth.value) + 20;

    window.open("../FA/IMAGEDownloader.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

}
function fnpdfview() {
    fnElements();
    // window.open("PRPDFViewer.aspx?hidGUID=" + hidSessionId.value);
    window.open("../Sales/SOPDFViewer.aspx?Guid=" + hidSessionId.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
}

function fnpdfdownload() {
    fnElements();
    window.open("../Purchase/PRPDFDownload.aspx?hidGUID=" + hidSessionId.value);
}
function fnImageAssign() {
    location.reload();

}
function fnGeneral() {
    fnload(1);
    fnBtnManageImg();
}