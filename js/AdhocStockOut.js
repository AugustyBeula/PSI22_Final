    var strService="AdhocStockOutService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
    var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
    var GridctrlstrPage=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_"; 
      
 
        var hid_GridFormat;
        var hid_Year;
        var hid_Date;
        var hid_id;
        var hid_SupplierID;
        var hid_SupplierChange;
        var hid_Delgrid;
        var hid_GenINNO;
        var txt_Supplier;
        var txt_SupplierID;
        var txtDate;
        var btnDate;
        var txtReference;
        var txtName;
        var txtSupplier;
        var cboDeliveryTo;
        var cboType;
        var txtPartyRefNo;
        var cboGenINWNo;
        var cboIncharge;
        var cboPurpose;
        var gv_ID;
        var txtTransport;
        var txtDuration;
        var txtNatureProcess;
        var txtNarration;
        var txtDCNo;          
        var btnSearch;
        var btnNew;
        var cboGenINWNoUpdate;
        var cboStockpoint;
        var btn_Item;
        var btnFormJJ;
        var btnForm57f3;
        var chkFormJJ;
        var chkForm57f3;
        var hid_Formjj;
        var hid_Form57F3;
        var txtFormJJ;
        var txtForm57f3;
        var txtTransportRefNo;
        var hidreateoverride;
        var hidqtyoverridable;
        var usrctrlNameExec;
        var usrctrlNameExecID;
        var hid_NameExe;
        var hid_NameExeID;
        var txtNumber;
        var txtEmail;
        var txtNoofPacks;
        var txtNameExec;
        var strcount;
        var txtAddress;
        var PreparedbyName;
        var PreparedbyID;
        
         var BtnManageimg;
         var ImgBtnItem;
         var DivIMG;
         var BtnPdfItem;
         var Btnpdfview;
         var DivPDF;

         var btn_SerialNo;
         var HidUpv;

  
            function fnElements()
            {    
                txtDCNo=document.getElementById(pageCtrlBaseStr+"txtDCNo");
                hid_GridFormat=document.getElementById(pageCtrlBaseStr+"hid_GridFormat");
                hid_Year=document.getElementById(pageCtrlBaseStr+"hid_Year");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hid_Date");
                hid_id=document.getElementById(pageCtrlBaseStr+"hid_ID");
                hid_SupplierID=document.getElementById(pageCtrlBaseStr+"hid_SupplierID");
                hid_SupplierChange=document.getElementById(pageCtrlBaseStr+"hid_SupplierChange");
                hid_Delgrid=document.getElementById(pageCtrlBaseStr+"hid_Delgrid");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
                btnDate=document.getElementById(pageCtrlBaseStr+"btnDate");
                txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");
                txtName=document.getElementById(pageCtrlBaseStr+"txtName");
                txtSupplier=document.getElementById(pageCtrlBaseStr+"txtSupplier");
                cboDeliveryTo=document.getElementById(pageCtrlBaseStr+"cboDeliveryTo");
                cboType=document.getElementById(pageCtrlBaseStr+"cboType");
                txtPartyRefNo=document.getElementById(pageCtrlBaseStr+"txtPartyRefNo");
                cboGenINWNo=document.getElementById(pageCtrlBaseStr+"cboGenINWNo");
                cboGenINWNoUpdate=document.getElementById(pageCtrlBaseStr+"cboGenINWNoUpdate");
                cboIncharge=document.getElementById(pageCtrlBaseStr+"cboIncharge");
                cboPurpose=document.getElementById(pageCtrlBaseStr+"cboPurpose");
                cboStockpoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                txtNarration=document.getElementById(pageCtrlBaseStr+"txtNarration");
                txtDuration=document.getElementById(pageCtrlBaseStr+"txtDuration");
                txtNatureProcess=document.getElementById(pageCtrlBaseStr+"txtNatureProcess");
                txtTransport=document.getElementById(pageCtrlBaseStr+"txtTransport");
                txtTransportRefNo=document.getElementById(pageCtrlBaseStr+"txtTransportRefNo");
                btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                btnNew=document.getElementById(pageCtrlBaseStr+"btnNew");
                btn_Item=document.getElementById(GridctrlstrPage+"btn_Item");
                btn_SerialNo=document.getElementById(GridctrlstrPage+"btn_SerialNo");
                chkFormJJ=document.getElementById(pageCtrlBaseStr+"chkFormJJ");
                chkForm57f3=document.getElementById(pageCtrlBaseStr+"chkForm57f3");
                hid_Formjj=document.getElementById(pageCtrlBaseStr+"hid_Formjj");
                hid_Form57F3=document.getElementById(pageCtrlBaseStr+"hid_Form57F3");
                btnFormJJ=document.getElementById(pageCtrlBaseStr+"btnFormJJ");
                btnForm57f3=document.getElementById(pageCtrlBaseStr+"btnForm57f3");
                txtFormJJ=document.getElementById(pageCtrlBaseStr+"txtFormJJ");
                txtForm57f3=document.getElementById(pageCtrlBaseStr+"txtForm57f3");
                hidreateoverride=document.getElementById(pageCtrlBaseStr+"hidreateoverride");
                hidqtyoverridable=document.getElementById(pageCtrlBaseStr+"hidqtyoverridable");
                txtNameExec = document.getElementById(pageCtrlBaseStr + "txtNameExec");
                txtNumber = document.getElementById(pageCtrlBaseStr + "txtNumber");
                txtEmail = document.getElementById(pageCtrlBaseStr + "txtEmail");
                txtNoofPacks=document.getElementById(pageCtrlBaseStr + "txtNoofpacks");
                usrctrlNameExec =  document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_txtsearch");
                usrctrlNameExecID = document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id");
                hid_NameExe = document.getElementById(pageCtrlBaseStr + "hidNameExe");
                hid_NameExeID = document.getElementById(pageCtrlBaseStr + "hidNameExeID");
                btnPrintWithValue=document.getElementById(pageCtrlBaseStr+"btnPrintWithValue");
                txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
                PreparedbyName=document.getElementById(pageCtrlBaseStr+"Preparedby_txtsearch");
                PreparedbyID=document.getElementById(pageCtrlBaseStr+"Preparedby_id");
    
                BtnManageimg = document.getElementById(pageCtrlBaseStr+"BtnManageimg");
                ImgBtnItem = document.getElementById(pageCtrlBaseStr + "ImgBtnItem");
                DivIMG = document.getElementById(pageCtrlBaseStr + "DivIMG");
                BtnPdfItem = document.getElementById(pageCtrlBaseStr + "BtnPdfItem");
                Btnpdfview = document.getElementById(pageCtrlBaseStr + "Btnpdfview");
                DivPDF = document.getElementById(pageCtrlBaseStr + "DivPDF");
                HidUpv = document.getElementById(pageCtrlBaseStr + "HidUpv");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            }

             function fnAddress(result)
        {                           
            var res = result;
            var det = res.split("^");
            var txtAddress=document.getElementById(pageCtrlBaseStr+"txtAddress");
            if (det.length !=0)
            {
                txtAddress.value= det[0] + "\n" + det[1] + "\n" + det[2] + " - " + det[3]+ "\n" + det[6] + "\n" + det[7];
                
            }
        }
             function fnPrintNew()
        {
            hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
            window.open("../Reports/RP_AdhocStockOutWithValue.aspx?ID="+hid_id.value);
            
        }
 function fnNameExeSelected() 
        {
                fnElements();
                hid_NameExe.value = usrctrlNameExec.value;
                hid_NameExeID.value = usrctrlNameExecID.value;
                var strparam="";
    //panelVNO.style.display="none";
                if (cboDeliveryTo.value != "-1")
        {
        //panelVNO.style.display="table-cell";
        
        strparam = fnconcat("searchdelivery", OleDbTypeInteger, cboDeliveryTo.value, 1);
        strparam +=fnconcat("Supid",OleDbTypeInteger,usrctrlNameExecID.value,0);

       fnCallWS("AdhocStockOutService", strparam, "GetContactdtl", "retLastVNo") 
    }
   // Against_Change();
 //postBackHiddenField(PagectrlBasestr + 'hidtransactiontypechange');
 //document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").focus();
    //postBackHiddenField(ctrlBasestr+"hidFillPropertyGroup");
}   

function retLastVNo(result)
 {
    
    fnElements();

        var strEmailPH = result.split("$");
        txtEmail.value = strEmailPH[0];
        txtNumber.value = strEmailPH[1];
        strcount = strEmailPH[2];
        txtEmail.disabled =true;
        txtNumber.disabled = true;

//        if (strcount = 1) {

//            usrctrlNameExec.disabled = true;

//        }
//        else {
//            usrctrlNameExec.disabled = false;
//        }
        
  
  
}
                
               
            function fnValidateNameExe() {
                
                 
                var strerrmsg = "";
                fnElements();

                txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlNameExe_webfnparam");
                
                if (trimAll(usrctrlNameExecID.value) == "" || trimAll(usrctrlNameExecID.value) == "0") {
                  
                    hid_NameExe.value = "";
                        hid_NameExeID.value = "";
                    txtEmail.value="";
                    txtNumber.value = "";
                  
                   }
                   if (trimAll(cboDeliveryTo.value)=="")
                     strerrmsg += "Delivery To\n";

                 if (trimAll(cboDeliveryTo.value) != 4)

                     if (trimAll(txt_SupplierID.value) == "" || trimAll(txt_SupplierID.value) == "0") {

                         strerrmsg += "Name \n";
                            txt_Supplier.focus();
                     
                     }
                      
                
             if (strerrmsg != "") {
                    alert("Enter Valid Data for.\n" + strerrmsg);
                    return false;
                }
                else
                {
                    txt_Param.value = "," + cboDeliveryTo.value + "," + txt_SupplierID.value
                    return true;
                }
}


            function fnvalidate()

            { 
                
                var strerrmsg="";

                if(fnRestrictSplChars()==false)
                    return false;

                fnElements();
                fnGetGridElements();
                
                if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                        strerrmsg+="Ad-hoc Stock Out Date should be Less than or Equal to Current Date\n";
                    else
                    {
                        var strErrdt=fnChkFinDate(txtDate.value,"Ad-hoc Stock OUT");
                        if(strErrdt!="1")
                         strerrmsg +=strErrdt;
                    }

                if(cboDeliveryTo.value=="-1") 
                    strerrmsg+="Delivery To\n";

                if(cboDeliveryTo.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Supplier Name\n";

                if(cboDeliveryTo.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Customer Name\n";

                if(cboDeliveryTo.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Executive Name\n";

                if(cboDeliveryTo.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";

                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";

                if(cboType.value=="1") 
                    if(cboGenINWNo.value=="-1") 
                        strerrmsg+="Ad-hoc INW No \n";
                        
                if(chkFormJJ.checked==true)
                    if(cboPurpose.value=="-1")
                        strerrmsg+="Purpose \n";

                if(chkForm57f3.checked==true)
                    if(trimAll(txtNatureProcess.value)=="")
                        strerrmsg+="ProcessToDo \n";
                        
                  if (cboDeliveryTo.value != "4")
                        if (trimAll(usrctrlNameExecID.value) == "0" || trimAll(usrctrlNameExecID.value) == "")
                       // if (trimAll(usrctrlNameExec.value) == "")
                 strerrmsg += "Kind Attention \n";
                     
                if(cboDeliveryTo.value=="4")
                    if(trimAll(txtNameExec.value)=="")
                        strerrmsg += "Kind Attention \n";

                if(cboStockpoint.value=="-1")
                    strerrmsg+="Stock Point \n";

                if(gv_ID!=null) 
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                        strerrmsg+="Item Details \n";

                if(cboIncharge.value=="-1") 
                    strerrmsg+="Incharge \n";
                    
                var tr= txtNarration.value.length
                if(tr>1000) 
                    strerrmsg+="Narration length with in 1000 Characters";
                
                     if (!isEmpty(trimAll(txtEmail.value)))
                    if (isEmail(txtEmail.value) == false)
                    strerrmsg += "Email\n";
                    
//              if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
//              {
//              if (parseFloat(txt_qty.value) != parseFloat(HidAllowedSNQty.value))
//              {
//                 strerrmsg+="Qty must be match with SerialNo Qty\n";
//              }
//              }
                
                 if(trimAll(PreparedbyID.value)=="")
                    strerrmsg+="Prepared By \n";
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }     
                       
            function fndeliveryto()
            {
                fnElements();

                if(hid_id.value=="0")
                {
                    hid_SupplierID.value="";
                    txt_Supplier.value="";
                    txtAddress.value = "";
                }

                if(cboDeliveryTo.value==4)
                {
//                    txtName.style.display="table-cell";
//                    txtName.disabled=false;
//                    txt_Supplier.style.display="none";
//                    btnSearch.style.display="none";
//                    btnNew.style.display="none";
                      txtName.style.display="table-cell";
                    txtName.disabled=false;
                    txt_Supplier.style.display="none";
                    btnSearch.style.display="none";
                    btnNew.style.display = "none";
                    txtNameExec.disabled = false;
                    txtNameExec.style.display = "table-cell";
                    usrctrlNameExec.style.display = "none";
                    txtNumber.disabled = false;
                    txtEmail.disabled = false;
                }
                else
                {
//                    txtName.style.display="none";
//                    txt_Supplier.style.display="table-cell";
//                    btnSearch.style.display="table-cell";
//                    btnNew.style.display="table-cell";
                     txtName.style.display="none";
                    txt_Supplier.style.display = "table-cell";
                    txtNumber.disabled = true;
                    txtEmail.disabled = true;
                    usrctrlNameExec.style.display = "table-cell";
                    btnSearch.style.display="table-cell";
                    btnNew.style.display = "table-cell";
                    txtNameExec.style.display = "none";
                    txtNameExec.disabled = true;
                }

                if(cboDeliveryTo.value==3)
                {
                    btnNew.style.display="none";
                }

                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                    }
                }
                if(trimAll(hid_id.value)!="0")
                {
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
                }
            }   
            
            function fningridfill()
            {
                postBackHiddenField(pageCtrlBaseStr+"hid_GenINNO");
            }
                
            function fntype()
            {
     
                fnElements();

                cboGenINWNo.value="-1";
                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(cboType.value==1)
                {
                    if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="none";
                    cboGenINWNo.disabled=false;
                    if (gv_ID!=null)
                    {  
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-11].style.display="none";
                        }
                    }        // postBackHiddenField(pageCtrlBaseStr+"hid_GenINNO");
                }
                else
                {
                    if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="table-cell";
                        cboGenINWNo.disabled=true;
                    if (gv_ID!=null)
                    {  
                            for(i=0;i<gv_ID.rows.length;i++)
                            {
                                gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-11].style.display="none";
                            }
                    }
                }
                if(cboType.value==2)
                {
                    if (gv_ID!=null)
                    {  
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-11].style.display="table-cell";
                        }
                    }
                }
                
                if(cboType.value=="-1" || cboType.value=="")
                {
                    cboGenINWNoUpdate.value="-1";
                }

                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                    }
                }
                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');

            }    
                                     
            function fnOpenPopUp()
            {
                fnElements();
                txt_Date=document.getElementById(ctrlBasestr+"txtDate");
                var strerrmsg="";
                if(cboDeliveryTo.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Supplier Name\n";

                if(cboDeliveryTo.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Customer Name\n";

                if(cboDeliveryTo.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Executive Name\n";

                if(cboDeliveryTo.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";

                if(cboType.value=="-1")
                    strerrmsg+="Type \n";
                    
                if(cboType.value!="-1")
                if(cboType.value=="1") 
                    strerrmsg+="Type Should not be Return Delivery  \n";

                if(trimAll(txtDate.value)=="")
                    strerrmsg+="Date \n";
                
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                    return false;
                }
                
                window.open("../Search/GN_AdhocStockOut.aspx?DtNm=SessAdhocStockOUT&DetailFieldNm=AdhocStockOutDetailID&ModIndex=2&Dt="+txtDate.value);
            }
     
     
            function fnservice()
            {    
                return strService;
            }
            

//            function fnSupplierSearch(flag)
//            {
//                fnElements();
//                if(cboDeliveryTo.value==1)
//                {
//                    if(flag==1)
//                        window.open("../General/GN_SupplierPopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Supplier.aspx?popup=1&Suppliername=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value);
//                }
//                if(cboDeliveryTo.value==2)
//                {
//                    if(flag==1)
//                        window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Customer.aspx?popup=1&custname="+ document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value);
//                }
//                if(cboDeliveryTo.value==3)
//                {
//                    if(flag==1)
//                        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Executive.aspx?popup=1"); 
//                }
//            }
//  
//            function fnsupplierAssign(result)
//            {
//                var strsupplierid= result.split(":");
//                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
//                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
//                hidSupplierID.value=strsupplierid[0];
//                txt_Supplier.value=strsupplierid[1];
//                fnSupplierselected();
//                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
//            }
//            function fncustomerAssign(result)
//            {
//                var strsupplierid= result.split(":");
//                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
//                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
//                hidSupplierID.value=strsupplierid[0];
//                txt_Supplier.value=strsupplierid[1];
//                fnSupplierselected();
//                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
//            }
//        
//            function fnExecutiveAssign(result)
//            {
//                var strsupplierid= result.split(":");
//                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
//                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
//                hidSupplierID.value=strsupplierid[0];
//                txt_Supplier.value=strsupplierid[1];
//                fnSupplierselected();
//                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
//            }   
//            
//            function fnSuCuExe()
//            {
//                txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
//                if(cboDeliveryTo.value=="4")
//                {
//                //   txt_Param.value="";
//                }
//                else
//                {
//                    txt_Param.value="," + cboDeliveryTo.value;
//                }
//                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
//            }            
//  
//            function fnSupplierselected()
//            {
//                fnElements();


//                if (gv_ID!=null)
//                {  
//                    if (gv_ID.rows.length > 1)
//                    {
//                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
//                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
//                    }   
//                    else
//                    {
//                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
//                        postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
//                    }

//                } 
//            }

 function fnSupplierSearch(flag)
            {
                fnElements();
                if(cboDeliveryTo.value==1)
                {
                    if(flag==1)
                        window.open("../General/GN_SupplierPopup.aspx?pathflag=1"); 
                                           
                    if(flag==2)
                        {
                            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="")
                            window.open("../Masters/Supplier.aspx?popup=1&Suppliername=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value);
                            else
                            window.open("../Masters/Supplier.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value+"&popup="+1);
                        }
                }
                if(cboDeliveryTo.value==2)
                {
                    if(flag==1)
                        window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
                   
                    if(flag==2)
                        {
                            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="")
                            window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
                            else
                            window.open("../Masters/Customer.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value+"&popup="+1);
                        }
                }
                if(cboDeliveryTo.value==3)
                {
                    if(flag==1)
                        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
                    
                         if(flag==2)
                        {
                            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="")
                            window.open("../Masters/Executive.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
                            else
                            window.open("../Masters/Executive.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value+"&PopID="+1);
                        } 
                }
            }
            function fnSupplierValidate()
        {
            var btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
            txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
            txt_Param.value = "," + cboDeliveryTo.value 
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
            {
             usrctrlNameExec.value = "";
                usrctrlNameExecID.value = "";
                txtNumber.value = "";
                txtEmail.value = "";
                txtAddress.value="";
            }
        }   
        function fnSupplierselected() {
               fnElements();
            var strparam="";
            var strSupplier =document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
            strparam = fnconcat("DeliveryTo", OleDbTypeInteger, cboDeliveryTo.value, 1);
            strparam +=fnconcat("ContactID",OleDbTypeInteger,strSupplier,0);
            fnCallWS("AdhocStockOutService",strparam,"GetCustSupAddress","fnAddress")
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)!="")
                usrctrlNameExec.value = "";
                usrctrlNameExecID.value = "";
                txtNumber.value = "";
                txtEmail.value = "";
//                if (gv_ID!=null)
//                {  
//                    if (gv_ID.rows.length > 1)
//                    {
//                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
//                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
//                    }   
//                    else
//                    {
//                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id").value;

//                        usrctrlNameExec.value = "";
//                        usrctrlNameExecID.value = "";
//                        txtNumber.value = "";
//                        txtEmail.value = "";
//                        postBackHiddenField(pageCtrlBaseStr + 'hid_GenChange');
//                    }
//                } 
            }

            function fnsupplierAssign(result)
            {
                var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
            }
            function fncustomerAssign(result)
            {
                var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
            }
        
            function fnExecutiveAssign(result)
            {
                 var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
            }   
            
            function fnSuCuExe()
            {
                txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
                if(cboDeliveryTo.value=="4")
                {
                //   txt_Param.value="";
                }
                else
                {
                    txt_Param.value="," + cboDeliveryTo.value;
                }
                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
            }            
  
            
            function Masterlist() {
            
            
            }
 
        
            function CallWebMethod(methodType)
            {

                lblMsg=document.getElementById("lblmsg");
                lblMsg.innerText ="";

                fnElements();

                var strparam="";

                switch(methodType)
                {
                    case "insert":
                    
                     if(updateChecking()==true)
                       {
                        ModeFlag=true;
                        strparam = fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                        strparam += fnconcat("Year" , OleDbTypeInteger  , hid_Year.value,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);
                        strparam += fnconcat("ReceivedFrom" , OleDbTypeTinyInt  , cboDeliveryTo.value,1);      
                        if(cboDeliveryTo.value==1)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==2)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==3)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  txt_SupplierID.value,1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==4)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , txtName.value,1);
                        }
                        strparam += fnconcat("PartyReference" , OleDbTypeVarChar  , txtPartyRefNo.value,1);
                        strparam += fnconcat("AdhocStockOutType" , OleDbTypeTinyInt  , cboType.value,1);
                        if(cboType.value!="1")
                            strparam += fnconcat("AdhocStockInID" , OleDbTypeBigInt  , "",1);
                            else
                            strparam += fnconcat("AdhocStockInID" , OleDbTypeBigInt  , cboGenINWNo.value,1);
                        strparam += fnconcat("StockPoint" , OleDbTypeInteger  , cboStockpoint.value,1);
                        strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                        strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                        if(cboPurpose.value=="-1")
                            strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,"",1);
                        else
                            strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,cboPurpose.options[cboPurpose.selectedIndex].text,1);
                        strparam += fnconcat("ProcessToDo" , OleDbTypeVarChar  ,txtNatureProcess.value,1);
                        strparam += fnconcat("Duration" , OleDbTypeVarChar  ,txtDuration.value,1);
                        strparam += fnconcat("Transport" , OleDbTypeVarChar  ,txtTransport.value,1);
                        strparam += fnconcat("TransportRefNo" , OleDbTypeVarChar  ,txtTransportRefNo.value,1);
                        if (cboDeliveryTo.value == "4") {
                                strparam += fnconcat("Name", OleDbTypeVarChar, txtNameExec.value, 1);
                            }
                            else {
                                strparam += fnconcat("Name", OleDbTypeVarChar, usrctrlNameExec.value, 1);
                            
                             }
  
                            strparam += fnconcat("Number", OleDbTypeVarChar, txtNumber.value, 1);
                            strparam += fnconcat("EMail", OleDbTypeVarChar, txtEmail.value, 1);
                            strparam += fnconcat("NoofPacks", OleDbTypeVarChar, txtNoofPacks.value, 1);
                            strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                        if(chkFormJJ.checked==true)
                            strparam +="^1^0";
                        else
                            strparam +="^0^0";
                        
                        if(chkForm57f3.checked==true)
                            strparam +="^1^0";
                        else
                            strparam +="^0^0";

                        return strparam + "^" + cboIncharge.options[cboIncharge.selectedIndex].text + "^" + hidSessionId.value;
                        break;
                             }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   

                    case "update":
                    
                    if(updateChecking()==true)
                    {
                        ModeFlag=true;
                        strparam = fnconcat("AdhocStockOutID" , OleDbTypeBigInt ,hid_id.value,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);
                        strparam += fnconcat("ReceivedFrom" , OleDbTypeTinyInt  , cboDeliveryTo.value,1);      
                        if(cboDeliveryTo.value==1)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==2)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==3)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  txt_SupplierID.value,1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                        }
                        else if(cboDeliveryTo.value==4)
                        {
                            strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                            strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,"",1);
                            strparam += fnconcat("OtherName" , OleDbTypeVarChar  , txtName.value,1);
                        }
                        strparam += fnconcat("PartyReference" , OleDbTypeVarChar  , txtPartyRefNo.value,1);
                        strparam += fnconcat("AdhocStockOutType" , OleDbTypeTinyInt  , cboType.value,1);
                        if(cboType.value!="1")
                            strparam += fnconcat("AdhocStockInID" , OleDbTypeBigInt  , "",1);
                            else
                            strparam += fnconcat("AdhocStockInID" , OleDbTypeBigInt  , cboGenINWNoUpdate.value,1);
                        strparam += fnconcat("StockPoint" , OleDbTypeInteger  , cboStockpoint.value,1);
                        strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                        strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                        if(cboPurpose.value=="-1")
                            strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,"",1);
                        else
                            strparam += fnconcat("Purpose" , OleDbTypeVarChar  ,cboPurpose.options[cboPurpose.selectedIndex].text,1);
                        strparam += fnconcat("NatureProcess" , OleDbTypeVarChar  ,txtNatureProcess.value,1);
                        strparam += fnconcat("Duration" , OleDbTypeVarChar  ,txtDuration.value,1);
                        strparam += fnconcat("Transport" , OleDbTypeVarChar  ,txtTransport.value,1);
                        strparam += fnconcat("TransportRefNo" , OleDbTypeVarChar  ,txtTransportRefNo.value,1);
                          if (cboDeliveryTo.value == "4") {
                            strparam += fnconcat("Name", OleDbTypeVarChar, txtNameExec.value, 1);
                        }
                        else {
                            strparam += fnconcat("Name", OleDbTypeVarChar, usrctrlNameExec.value, 1);

                        }
                        strparam += fnconcat("Number", OleDbTypeVarChar, txtNumber.value, 1);
                        strparam += fnconcat("EMail", OleDbTypeVarChar, txtEmail.value, 1);
                        strparam += fnconcat("NoofPacks", OleDbTypeVarChar, txtNoofPacks.value, 1);
                        strparam += fnconcat("PreparedBy" , OleDbTypeInteger  ,PreparedbyID.value,1);
                        strparam += "^" + hid_Delgrid.value;
                        
                        if(chkFormJJ.checked==true)
                            strparam +="^1^"+ hid_Formjj.value;
                        else                 
                            strparam +="^0^"+ hid_Formjj.value;
                        
                        if(chkForm57f3.checked==true)
                            strparam +="^1^"+ hid_Form57F3.value;
                        else
                            strparam +="^0^"+ hid_Form57F3.value;

                        return strparam + "^" + hid_Delgrid.value + "^" + txtDCNo.value + "^" + cboIncharge.options[cboIncharge.selectedIndex].text + "^" + hidSessionId.value;
                        break;
                         }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   

                    case "delete":
                        ModeFlag=true;
                        strparam = fnconcat("AdhocStockOutID" ,OleDbTypeBigInt,hid_id.value,0);
                        return strparam + "^" + txtDCNo.value + "^" + hidSessionId.value;
                        break;

                    case "Search":
                        return "../Search/Search2005.aspx?tgnm=sr_AdhocStockOut";
                        break;
                    case "Report":
                        window.open("../Reports/RP_AdhocStockOutReg.aspx");
                        break;
                        case "print":
                       // window.open("../Reports/RP_AdhocStockOut.aspx?ID=" + hid_id.value);
                        window.open("../Reports/RP_AdhocStockOutRated.aspx?ID=" + hid_id.value);
                        break;
//                    case "print":
//                        window.open("../Reports/RP_AdhocStockOut.aspx?ID="+hid_id.value);
                            //                        break;
                    case "clear":
                        return  hidSessionId.value;
                        break;

                }

            }
              
              
            function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txt_Item.value)=="")
                return true;
              else
                return false;
            }

              
                
            
            function fnGeneral()
            {

            }

          
            function fnInsert(result)
            {
                
                var lblMsg = document.getElementById("lblmsg");
                var divaadd=document.getElementById("divadd");
                var lblAlertMsg = document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(result== -1  ||  result==-100)
                {
                    divadd.style.display ="table-cell";
                    if(result!="-1")
                    fnDisErr("Ad-hoc Stock Out Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Ad-hoc Stock Out Details",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    if(result.indexOf(":")!="-1")
                    {
                    var rnoid= result.split(":");
                    txtDCNo=document.getElementById(pageCtrlBaseStr+"txtDCNo");
                        if(fnIsValidNumber(rnoid[1])==true)
                        {
                            txtDCNo.value = rnoid[1];
                            hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                            hid_id.value = rnoid[0];
                            
                            var strMailMsg="";
                            if(rnoid.length>2)
                            {
                            if(rnoid[2]=="1")
                            {
                                strMailMsg ="And mail has been sent.";
                            }
                            else if(rnoid[2]=="2")
                            {
                            strMailMsg =" And mail not sent because Supplier has no Email Address.";
                            }
                            else if(rnoid[2]=="3")
                            {
                            strMailMsg =" And mail not sent because Customer has no Email Address.";
                            }
                            else
                            {
                                strMailMsg =" And problem in sending mail.";
                            }
                            }
                            lblMsg.innerHTML ="<b>New Ad-hoc Stock Out Details :"+ rnoid[1]+ " </b>  Successfully Saved." + strMailMsg;
                            fnclear();
                            fnAddctrlSetting();
                            //fnBtnManageImg();
                             btnPrintWithValue.style.display ="table-cell";
                            if(chkFormJJ.checked==true)
                                btnFormJJ.style.display ="table-cell";
                            else
                                btnFormJJ.style.display ="none";
                            if(chkForm57f3.checked==true)
                                btnForm57f3.style.display ="table-cell";
                            else
                                btnForm57f3.style.display ="none";
                        }
                        else
                        {
                            divadd.style.display ="table-cell";
                            lblMsg.innerText=result;
                        }
                    }
                    else
                    {
                        divadd.style.display ="table-cell";
                        lblMsg.innerText=result;
                    }
                }
            }
              

            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");
                var divamod=document.getElementById("divmod");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(result== -1  ||  result==-100)
                {
                    divamod.style.display="table-cell";
                    fnDisErr("Ad-hoc Stock Out", result, "Updation", "Updated",lblMsg  );
                    fnusrctrl_moddelBlock();
                }
                else
                {
//                    if(result=="1")
                    if(parseInt(result)> 0)
                    {
                        fnDisErr("Ad-hoc Stock Out", result, "Updation", "Updated",lblMsg  );
                        fnctrlSetting();
                        HidUpv.value = 1;
                        btnPrintWithValue.style.display ="table-cell";
                        if(chkFormJJ.checked==true)
                            btnFormJJ.style.display ="table-cell";
                        else
                            btnFormJJ.style.display ="none";
                        if(chkForm57f3.checked==true)
                            btnForm57f3.style.display ="table-cell";
                        else
                            btnForm57f3.style.display ="none";
                    }
                    else if(result.indexOf(":")!="-1")
                     {
                            var mdsnoid= result.split(":");
                            if(fnIsValidNumber(mdsnoid[0])==true)
                            {
                                var strMailMsg="";
                                if(mdsnoid.length>1)
                                {
                                    if(mdsnoid[1]=="1")
                                    {
                                    strMailMsg ="And mail has been sent.";
                                    }
                                    else if(mdsnoid[1]=="2")
                                    {
                                    strMailMsg =" And mail not send because Supplier has no Email Address.";
                                    }
                                    else if(mdsnoid[1]=="3")
                                    {
                                    strMailMsg =" And mail not send because Customer has no Email Address.";
                                    }
                                    else
                                    {
                                    strMailMsg =" And problem in sending mail.";
                                    }
                                }
                                lblMsg.innerHTML ="<b>Ad-hoc Stock Out Updated Successfully. " + strMailMsg;
                                fnclear();
                                fnctrlSetting();
                                if(chkFormJJ.checked==true)
                                btnFormJJ.style.display ="table-cell";
                                else
                                btnFormJJ.style.display ="none";
                                if(chkForm57f3.checked==true)
                                btnForm57f3.style.display ="table-cell";
                                else
                                btnForm57f3.style.display ="none";
                            }
                            else
                            {
                               divamod.style.display="table-cell";
                               lblMsg.innerText=result;
                            }
                     }
                    else
                    {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
                }
            }

            function fnDelete(result)
            {
                lblMsg = document.getElementById("lblmsg");

                if (result.includes("already deleted")) {
                    lblMsg.innerHTML = result
                    return;
                }
                fnDelDisErr("Ad-hoc Stock Out", result, "Deletion", "Deleted",lblMsg  );
                btnPrintWithValue.style.display ="none";
            }

        
            function fnclear()
            {    

                fnElements();
                BtnManageimg.style.display = "none";
                btnPrintWithValue.style.display = "none";
                var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
                if(ImgBtnItem != null)
                    ImgBtnItem.style.display = "none";
                if (DivIMG != null)
                    DivIMG.style.display = "none";
                if (DivPDF != null)
                    DivPDF.style.display = "none";

                if (HidUpv.value = 1) {

                    if (DivIMG != null)
                        DivIMG.style.display = "none";
                    if (DivPDF != null)
                        DivPDF.style.display = "none";
                }
                if(ModeFlag==false) 
                {
                     txtAddress.value="";
                    txtDate.value=hid_Date.value;
                    txtDCNo.value="";
                    hid_id.value="0";
                    hid_SupplierID.value="";
                    txt_Supplier.value="";
                    txt_SupplierID.value="";
                    usrctrlNameExec.value = "";
                    usrctrlNameExecID.value = "";
                    txtReference.value="";
                    txtName.value="";
                    cboDeliveryTo.value="4";
                    cboType.value="3";
                    txtPartyRefNo.value="";
                    cboIncharge.value="-1";
                    cboPurpose.value="-1";
                    txtDuration.value="";
                    txtNatureProcess.value=""; 
                    cboStockpoint.disabled=false;
                 //   cboStockpoint.value="-1";
                    cboGenINWNo.value="";
                    txtNarration.value="";
                    txtNoofPacks.value = "";
                    PreparedbyName.value="";
                    PreparedbyID.value="";
        
                    txtTransport.value="";
                    txtTransportRefNo.value="";
                    cboDeliveryTo.disabled=false;
                    cboType.disabled=false;
                    cboGenINWNo.disabled=false;
                    txtNumber.disabled = false;
                    txtEmail.disabled = false;
                    txtNumber.value = "";
                    txtEmail.value = "";
                    txtNameExec.value = "";
                    txtNameExec.disabled = false;
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled=false;
                    txt_SupplierListID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_SupplierListID.disabled=false;
                    btnSearch.disabled=false;
                    btnNew.disabled=false;
                    chkFormJJ.checked=false;
                    chkForm57f3.checked=false;
                    hid_Formjj.value="0";
                    hid_Form57F3.value="0";
                    btnFormJJ.style.display="none";
                    btnForm57f3.style.display="none";
                    txtFormJJ.value="";
                    txtForm57f3.value="";
                    btnSearch.style.display="table-cell";
                    btnNew.style.display="table-cell";
                    btn_SerialNo.style.display="table-cell";
                    postBackHiddenField(pageCtrlBaseStr+"hid_SupplierChange");
                    
                    fntype();
                    fndeliveryto();
                    fnSuCuExe();
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                     cboGenINWNo.value="";
                    cboGenINWNoUpdate.value="";
                    
                    
                  //document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                   //txtName.focus();    `
                    //ModeFlag=true;
                }
                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                    GridBtnAdd.style.display="none";

                GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";

                GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                if(GridBtnClear!=null)
                    GridBtnClear.style.display="none";
                if (gv_ID!=null) 
                {         
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    gv_ID.disabled=true;
                }
                if(ModeFlag==true)
                {
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
                    btn_SerialNo.style.display="none";
                    cboDeliveryTo.disabled=true;
                    cboType.disabled=true;
                    cboGenINWNo.disabled=true;
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled=true;
                    txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_SupplierID.disabled=true;
                    btn_Item=document.getElementById(GridctrlstrPage+"btn_Item");
                     if (btn_Item != null) 
                    btn_Item.style.display="none";
                  
                }
                fnusctrl_Clear();
//                if(ModeFlag==false) 
//                {
//                    fnSeeClearSet();
//                }
                                
            }

   function fnSeeClearSet()
   {
        fnElements();
        fndeliveryto();
        cboDeliveryTo.value="4";
        cboType.value="3";
        txtName
        txtName.focus();
   }
                
            function fnFormatGrid()
            {
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                    if(trimAll(hid_GridFormat.value)!="")
                    {
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                            fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                    }
                }
               
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                fnload(1);
            }

                 
           function fnFormJJPrint()
            {
               hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                window.open("../Reports/RP_FormJJ.aspx?ID="+hid_id.value + "&SQL=ASOB");
            }
            
            function fnForm57Print()
            {
                hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                window.open("../Reports/RP_Challan57.aspx?ID="+hid_id.value + "&SQL=ASOB");
            }      
                
            function SelectChange()
            {
                //postBackHiddenField(pageCtrlBaseStr+"hidSPChange");
                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                    }
                }
                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
            }
            
             function fnManageImage(){        
        var hid_id=document.getElementById(pageCtrlBaseStr+"hid_ID");
        var hid_ModID = document.getElementById(pageCtrlBaseStr+"hid_ModID");
        var txtSONO=document.getElementById(pageCtrlBaseStr+"txtDCNo");
        var txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        var txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
        if (hid_id.value>0){   
            if(cboDeliveryTo.value=="1")     
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock Out^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Supplier Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else if(cboDeliveryTo.value=="2")
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock Out^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Customer Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else if(cboDeliveryTo.value=="3")
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock Out^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Executive Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock Out^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Others Name^" + txtName.value + "&GUID=" + hidSessionId.value);
            return false;
        }
        else{  
            alert("Permissions not granted for Manage image"); 
            return false;
        }
    }    
    
    function fnBtnManageImg(){
            var hid_id=document.getElementById(pageCtrlBaseStr+"hid_ID");
            var BtnManageimg = document.getElementById(pageCtrlBaseStr+"BtnManageimg");
            if (hid_id.value>0)
                BtnManageimg.style.display="table-cell";
            else
                BtnManageimg.style.display="none";
        }   
        
        function fnEnlargeView(){
    
            var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
            var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");            
            var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
            var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");
            var ht = parseInt(hid_Imght.value) + 20;
            var wid = parseInt(hid_ImgWidth.value) + 20;
            window.open("../Masters/ImageEnlarger.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');
        }
        function fnEnlargeSave() {
            
            var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
            var hid_PImgURL = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_PImgURL");
            var hid_Imght = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_Imght");
            var hid_ImgWidth = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hid_ImgWidth");


            var ht = parseInt(hid_Imght.value) + 20;
            var wid = parseInt(hid_ImgWidth.value) + 20;

            window.open("../FA/IMAGEDownloader.aspx?&PImgURL=" + hid_PImgURL.value, '_blank', 'noopener, noreferrer');

        }

        function fnImageAssign() {
            postBackHiddenField(pageCtrlBaseStr + 'hidImage');
        }

        function fnpdfview() {
            // window.open("ADOPDFViewer.aspx");
            window.open("../Sales/SOPDFViewer.aspx?Guid=" + hidSessionId.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
        }

        function fnpdfdownload() {
            window.open("ADOPDFDownload.aspx?Guid=" + hidSessionId.value);
        }