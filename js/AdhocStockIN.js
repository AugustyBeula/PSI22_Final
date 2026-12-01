    var strService="AdhocStockINService";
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
        var cboReceivedFrom;
        var cboType;
        var txtPartyRefNo;
        var cboAdhocDCNo;
        var cboIncharge;
        var gv_ID;
        var txtNarration;
        var txtDCNo;          
        var btnSearch;
        var btnNew;
        var cboAdhocDCNoUpdate;
        var cboStockpoint;
        var btn_Item;
        var txt_Item;
        
         var usrctrlNameExec;
        var usrctrlNameExecID;
        var hid_NameExe;
        var hid_NameExeID;
        var txtNumber;
        var txtEmail;
  
        var BtnManageimg;
        var ImgBtnItem;
        var BtnPdfItem;
        var DivIMG;
        var Btnpdfview;
        var DivPDF;
        var btn_SerialNo;
        var HidUpv;

               
            function fnElements()
            {   
           
                txtDCNo = document.getElementById(pageCtrlBaseStr + "txtDCNo");
                hid_GridFormat = document.getElementById(pageCtrlBaseStr + "hid_GridFormat");
                hid_Year = document.getElementById(pageCtrlBaseStr + "hid_Year");
                hid_Date = document.getElementById(pageCtrlBaseStr + "hid_Date");
                hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                hid_SupplierID = document.getElementById(pageCtrlBaseStr + "hid_SupplierID");
                hid_SupplierChange = document.getElementById(pageCtrlBaseStr + "hid_SupplierChange");
                hid_Delgrid = document.getElementById(pageCtrlBaseStr + "hid_Delgrid");
                txt_Supplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
                txt_SupplierID = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
                txtDate = document.getElementById(pageCtrlBaseStr + "txtDate");
                btnDate = document.getElementById(pageCtrlBaseStr + "btnDate");
                txtReference = document.getElementById(pageCtrlBaseStr + "txtReference");
                txtName = document.getElementById(pageCtrlBaseStr + "txtName");
                txtSupplier=document.getElementById(pageCtrlBaseStr+ "txtSupplier");
                cboReceivedFrom = document.getElementById(pageCtrlBaseStr + "cboReceivedFrom");
                cboType = document.getElementById(pageCtrlBaseStr + "cboType");
                txtPartyRefNo = document.getElementById(pageCtrlBaseStr + "txtPartyRefNo");
                cboAdhocDCNo = document.getElementById(pageCtrlBaseStr + "cboAdhocDCNo");
                cboAdhocDCNoUpdate = document.getElementById(pageCtrlBaseStr + "cboAdhocDCNoUpdate");
                cboIncharge = document.getElementById(pageCtrlBaseStr + "cboIncharge");
                cboStockpoint = document.getElementById(pageCtrlBaseStr + "cboStockPoint");
                gv_ID=document.getElementById(pageCtrlStr+ "GV_IdeaGrid");
                txtNarration = document.getElementById(pageCtrlBaseStr + "txtNarration");
                btnSearch = document.getElementById(pageCtrlBaseStr + "btnSearch");
                btnNew = document.getElementById(pageCtrlBaseStr + "btnNew");
                btn_Item = document.getElementById(GridctrlstrPage + "btn_Item");
                btn_SerialNo = document.getElementById(GridctrlstrPage + "btn_SerialNo");
                txt_Item = document.getElementById(GridctrlstrPage + "txt_Item_txtsearch");
                
                txtNumber = document.getElementById(pageCtrlBaseStr + "txtNumber");
                txtEmail = document.getElementById(pageCtrlBaseStr + "txtEmail");
                usrctrlNameExec = document.getElementById(pageCtrlBaseStr + "usrctrlNameExe_txtsearch");
                usrctrlNameExecID = document.getElementById(pageCtrlBaseStr + "usrctrlNameExe_id");
                hid_NameExe = document.getElementById(pageCtrlBaseStr + "hidNameExe");
                hid_NameExeID = document.getElementById(pageCtrlBaseStr + "hidNameExeID");
                
                BtnManageimg = document.getElementById(pageCtrlBaseStr+ "BtnManageimg");
                ImgBtnItem = document.getElementById(pageCtrlBaseStr + "ImgBtnItem");
                BtnPdfItem = document.getElementById(pageCtrlBaseStr + "BtnPdfItem");
                DivIMG = document.getElementById(pageCtrlBaseStr + "DivIMG");
                //BtnPdfItem = document.getElementById(pageCtrlStr + "BtnPdfItem");
                Btnpdfview = document.getElementById(pageCtrlBaseStr + "Btnpdfview");
                DivPDF = document.getElementById(pageCtrlBaseStr + "DivPDF");
                HidUpv = document.getElementById(pageCtrlBaseStr + "HidUpv");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            }

             
            function fnvalidate()

            { 
                
                var strerrmsg="";
                                
                if(fnRestrictSplChars()==false)
                    return false;

                fnElements();

                if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                        strerrmsg+="Ad-hoc Stock IN Date should be Less than or Equal to Current Date\n";
                    else
                    {
                        var strErrdt=fnChkFinDate(txtDate.value,"Ad-hoc Stock IN");
                        if(strErrdt!="1")
                         strerrmsg +=strErrdt;
                    }

                if(cboReceivedFrom.value=="-1") 
                    strerrmsg+="Received From\n";

                if(cboReceivedFrom.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Supplier Name\n";

                if(cboReceivedFrom.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Customer Name\n";

                if(cboReceivedFrom.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Executive Name\n";

                if(cboReceivedFrom.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";

                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";

                if(trimAll(txtPartyRefNo.value)=="")
                    strerrmsg+="Party's Ref No \n";

                if(cboType.value=="1") 
                    if(cboAdhocDCNo.value=="-1") 
                        strerrmsg+="Ad-hoc DC No \n";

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

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }     
                   
            function fnReceivedFrom()
            {
                fnElements();

                if(hid_id.value=="0")
                {
                    hid_SupplierID.value="";
                    txt_Supplier.value="";
                }

                if(cboReceivedFrom.value==4)
                {
                    txtName.style.display="table-cell";
                    txtName.disabled=false;
                    txt_Supplier.style.display="none";
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
                }
                else
                {
                    txtName.style.display="none";
                    txt_Supplier.style.display="table-cell";
                    btnSearch.style.display="table-cell";
                    btnNew.style.display="table-cell";
                }

                if(cboReceivedFrom.value==3)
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

                cboAdhocDCNo.value="-1";
                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(cboType.value==1)
                {
                    if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="none";
                    cboAdhocDCNo.disabled=false;
                    if (gv_ID!=null)
                    { 
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-8].style.display="none";
                        }
                         //postBackHiddenField(pageCtrlBaseStr+"hid_GenINNO");
                    }
                }
                else
                {
                    if(GridBtnAdd!=null)
                    GridBtnAdd.style.display="table-cell";
                    cboAdhocDCNo.disabled=true;
                    if (gv_ID!=null)
                    { 
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-8].style.display="none";
                        }
                    }
                }
                if(cboType.value==2)
                {
                    if (gv_ID!=null)
                    { 
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-8].style.display="table-cell";
                        }
                    }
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
                
//            function fntype()
//            {
//         
//                fnElements();

//                cboAdhocDCNo.value="-1";
//                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                if(cboType.value==1)
//                {
//                    if(GridBtnAdd!=null)
//                        GridBtnAdd.style.display="table-cell";
//                    cboAdhocDCNo.disabled=true;
////                    if (gv_ID!=null)
////                    { 
////                        for(i=0;i<gv_ID.rows.length;i++)
////                        {
////                            gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-5).style.display="none";
////                        }
////                        // postBackHiddenField(pageCtrlBaseStr+"hid_GenINNO");
////                    }
//                }
//                else
//                {
//                    if(GridBtnAdd!=null)
//                    GridBtnAdd.style.display="table-cell";
//                    cboAdhocDCNo.disabled=true;
//                    if (gv_ID!=null)
//                    { 
//                        for(i=0;i<gv_ID.rows.length;i++)
//                        {
//                            gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-5).style.display="table-cell";
//                        }
//                    }
//                }
//                if(cboType.value==2)
//                {
//                    if (gv_ID!=null)
//                    { 
//                        for(i=0;i<gv_ID.rows.length;i++)
//                        {
//                            gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-5).style.display="table-cell";
//                        }
//                    }
//                }

//                if (gv_ID!=null)
//                {  
//                    if (gv_ID.rows.length > 1)
//                    {
//                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
//                    }
//                }
//                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');

//            }    
                                     
            function fnOpenPopUp()
            {
                fnElements();
                txt_Date=document.getElementById(ctrlBasestr+"txtDate");
                var strerrmsg="";
                if(cboReceivedFrom.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Supplier Name\n";

                if(cboReceivedFrom.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Customer Name\n";

                if(cboReceivedFrom.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="")
                        strerrmsg+="Executive Name\n";

                if(cboReceivedFrom.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";

                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";
                    
                if(cboType.value!="-1") 
                if(cboType.value=="1") 
                    strerrmsg+="Type Should not be Return Receipt  \n";

                if(trimAll(txtDate.value)=="")
                    strerrmsg+="Date \n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus(); 
                    return false;
                }
                
                window.open("../Search/GN_AdhocStockIN.aspx?DtNm=SessAdhocStockIN&DetailFieldNm=AdhocStockINDetailID&ModIndex=2&Dt="+txtDate.value);
            }
 
     
            function fnservice()
            {    
                return strService;
            }
            

            function fnSupplierSearch(flag)
            {
                fnElements();
                if(cboReceivedFrom.value==1)
                {
                    if(flag==1)
                        window.open("../General/GN_SupplierPopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Supplier.aspx?popup=1&Suppliername=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value );  
//                        
                          if(flag==2)
                        {
                            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="")
                            window.open("../Masters/Supplier.aspx?popup=1&Suppliername=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value);
                            else
                            window.open("../Masters/Supplier.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value+"&popup="+1);
                        }
                }
                if(cboReceivedFrom.value==2)
                {
                    if(flag==1)
                        window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
                        //window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value );
                     if(flag==2)
                        {
                            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="")
                            window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
                            else
                            window.open("../Masters/Customer.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value+"&popup="+1);
                        } 
                }
                if(cboReceivedFrom.value==3)
                {
                    if(flag==1)
                        window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
//                    if(flag==2)
//                        window.open("../Masters/Executive.aspx?popup=1"); 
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
            txt_Param.value = "," + cboReceivedFrom.value 
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
            {
            btnNew.value="New";
             usrctrlNameExec.value = "";
                usrctrlNameExecID.value = "";
                txtNumber.value = "";
                txtEmail.value = "";
            }    
            else
            {
            btnNew.value="View"
            }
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
                //var strBranchID=strsupplierid.split("-");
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
                if(cboReceivedFrom.value=="4")
                {
                //   txt_Param.value="";
                }
                else
                {
                    txt_Param.value="," + cboReceivedFrom.value;
                }
                postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
            }            
  
            function fnSupplierselected()
            {
                fnElements();

            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)=="0")
            btnNew.value="New";
            else
            btnNew.value="View"
            
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value)!="")
            {
                usrctrlNameExec.value = "";
                usrctrlNameExecID.value = "";
                txtNumber.value = "";
                txtEmail.value = "";
           }     
                
                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                    }   
                    else
                    {
                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                        postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
                    }

                } 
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
                            strparam += fnconcat("ReceivedFrom" , OleDbTypeTinyInt  , cboReceivedFrom.value,1);      
                            if(cboReceivedFrom.value==1)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==2)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==3)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  txt_SupplierID.value,1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==4)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , txtName.value,1);
                            }
                            strparam += fnconcat("PartyReference" , OleDbTypeVarChar  , txtPartyRefNo.value,1);
                            strparam += fnconcat("AdhocStockInType" , OleDbTypeTinyInt  , cboType.value,1);
                            if(cboType.value!="1")
                                strparam += fnconcat("AdhocStockOutID" , OleDbTypeBigInt  , "",1);
                                else
                                strparam += fnconcat("AdhocStockOutID" , OleDbTypeBigInt  , cboAdhocDCNo.value,1);
                            strparam += fnconcat("StockPoint" , OleDbTypeInteger  , cboStockpoint.value,1);
                            strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                            if(document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value =="" || document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value =="0")
                            strparam += fnconcat("PartyInchargeID" , OleDbTypeInteger  ,"",1);
                            else
                            strparam += fnconcat("PartyInchargeID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value,1);

                            return strparam + "^" + hidSessionId.value;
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
                            strparam = fnconcat("AdhocStockInID" , OleDbTypeBigInt ,hid_id.value,1);
                            strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);
                            strparam += fnconcat("ReceivedFrom" , OleDbTypeTinyInt  , cboReceivedFrom.value,1);      
                            if(cboReceivedFrom.value==1)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==2)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , txt_SupplierID.value,1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==3)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  txt_SupplierID.value,1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                            }
                            else if(cboReceivedFrom.value==4)
                            {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , txtName.value,1);
                            }
                            strparam += fnconcat("PartyReference" , OleDbTypeVarChar  , txtPartyRefNo.value,1);
                            strparam += fnconcat("AdhocStockInType" , OleDbTypeTinyInt  , cboType.value,1);
                            if(cboType.value!="1")
                                strparam += fnconcat("AdhocStockOutID" , OleDbTypeBigInt  , "",1);
                                else
                                strparam += fnconcat("AdhocStockOutID" , OleDbTypeBigInt  , cboAdhocDCNoUpdate.value,1);
                            strparam += fnconcat("StockPoint" , OleDbTypeInteger  , cboStockpoint.value,1);
                            strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                             if(document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value =="" || document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value =="0")
                            strparam += fnconcat("PartyInchargeID" , OleDbTypeInteger  ,"",1);
                            else
                            strparam += fnconcat("PartyInchargeID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_id").value,1);
                            
                             return strparam + "^" + txtDCNo.value + "^" + hidSessionId.value;
                            break;
                             }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                            

                        case "delete":
                            ModeFlag=true;
                            strparam = fnconcat("AdhocStockInID" ,OleDbTypeBigInt,hid_id.value,0);
                            return strparam + "^" + txtDCNo.value + "^" + hidSessionId.value;
                            break;

                        case "Search":
                            return "../Search/Search2005.aspx?tgnm=sr_AdhocStockIN";
                            break;
                        case "Report":
                            window.open("../Reports/RP_AdhocStockInReg .aspx");
                            break;
                        case "print":
                             window.open("../Reports/RP_AdhocStockIn.aspx?ID="+hid_id.value);
                             break;
                    case "clear":
                        return hidSessionId.value;
                        break;
                    }

            }
               
            function updateChecking()
            {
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
                var divadd = document.getElementById("divadd");
                var lblAlertMsg = document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(result== -1  ||  result==-100)
                {
                    divadd.style.display ="table-cell";
               if(result ==-1)
                fnDisErr("Ad-hoc Stock IN Details",result, "Insertion", "Inserted" ,lblMsg );
              else if(result ==-100)
                fnDisErr("Serial No",result, "Insertion", "Inserted" ,lblMsg );
               else
               fnDisErr("Ad-hoc Stock IN Details :"+result, 1, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    if(result.indexOf(":")!="-1")
                    {
                    var rnoid= result.split(":");
                    txtDCNo=document.getElementById(pageCtrlBaseStr+ "txtDCNo");
                        if(fnIsValidNumber(rnoid[1])==true)
                        {
                            txtDCNo.value = rnoid[1];
                            hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                            hid_id.value = rnoid[0];
                            lblMsg.innerHTML ="<b>New Ad-hoc Stock IN Details :"+ rnoid[1]+ " </b>  Successfully Saved."
                            fnclear();
                            fnAddctrlSetting();
//                            fnBtnManageImg();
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
//                    fnDisErr("Ad-hoc Stock IN", result, "Updation", "Updated",lblMsg  );
                  if(result ==-1)
                    fnDisErr("Ad-hoc Stock IN",result, "Updation", "Updated" ,lblMsg );
                  else if(result ==-100)
                     fnDisErr("Serial No",result, "Updation", "Updated" ,lblMsg );        

                    fnusrctrl_moddelBlock();
                }
                else
                {
//                    if(result=="1")
                if(parseInt(result)> 0)
                    {
                        fnDisErr("Ad-hoc Stock IN", result, "Updation", "Updated",lblMsg  );
                        fnctrlSetting();
                        HidUpv.value = 1;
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
                
                lblMsg=document.getElementById("lblmsg");

                if (fnIsValidNumber(result) == true)
                {
                    fnDelDisErr("Ad-hoc Stock IN", result, "Deletion", "Deleted", lblMsg);
                }
                else
                {
                    lblMsg.innerText = result;
                }

            }

        
            function fnclear()
            {        
                fnElements();
                BtnManageimg.style.display="none";
                var ImgBtnItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_ImgBtnItem");
                var BtnPdfItem = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_BtnPdfItem");
                if(ImgBtnItem != null)
                ImgBtnItem.style.display="none";
                
                if(BtnPdfItem != null)
                    BtnPdfItem.style.display = "none";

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
                    txtDate.value=hid_Date.value;
                    txtDCNo.value="";
                    hid_id.value="0";
                    hid_SupplierID.value="";
                    txt_Supplier.value="";
                    txt_SupplierID.value="";
                    txtReference.value="";
                    txtName.value="";
                    cboReceivedFrom.value="1";
                    cboType.value="-1";
                    txtPartyRefNo.value="";
                    cboAdhocDCNo.value="";
                    cboIncharge.value="-1";
                    cboStockpoint.disabled=false;
                  //  cboStockpoint.value="-1";
                    txtNarration.value="";
                    cboReceivedFrom.disabled=false;
                    cboType.disabled=false;
                    cboAdhocDCNo.disabled=false;
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled=false;
                    txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_SupplierID.disabled=false;
                    btnSearch.disabled=false;
                    btnNew.disabled=false;
                    btnSearch.style.display="table-cell";
                    btnNew.style.display="table-cell";
                    btn_SerialNo.style.display="table-cell";
                    txt_Name=document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_txtsearch");
                    txt_Name.disabled=false;
                    txt_NameID=document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_lstitems");
                    txt_NameID.disabled=false;
                    usrctrlNameExec.value="";
                    usrctrlNameExecID.value="";
                    txtNumber.value="";
                    txtEmail.value="";
                    postBackHiddenField(pageCtrlBaseStr+"hid_SupplierChange");
                    fntype();
                    fnReceivedFrom();
                    fnSuCuExe();
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                    //ModeFlag=true;
                    cboAdhocDCNo.value="";
                    cboAdhocDCNoUpdate .value ="";
                    btnNew.value ="New";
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
                    cboReceivedFrom.disabled=true;
                    cboType.disabled=true;
                    cboAdhocDCNo.disabled=true;
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled=true;
                    txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_SupplierID.disabled=true;
                    txt_Name=document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_txtsearch");
                    txt_Name.disabled=true;
                    txt_NameID=document.getElementById(pageCtrlBaseStr+"usrctrlNameExe_lstitems");
                    txt_NameID.disabled=true;
                    if(btn_Item!=null)
                    btn_Item.style.display="none";
                }
                fnusctrl_Clear();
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

//   
//function fnFormatGrid()
//{              
//}                 

//function fnGetGridElements();
//{
//}
 function fnNameExeSelected() 
             {
                fnElements();
                hid_NameExe.value = usrctrlNameExec.value;
                hid_NameExeID.value = usrctrlNameExecID.value;
                var strparam="";
    //panelVNO.style.display="none";
                if (cboReceivedFrom.value == "1" || cboReceivedFrom.value == "2")
              {
        //panelVNO.style.display="table-cell";
        
            strparam = fnconcat("searchdelivery", OleDbTypeInteger, cboReceivedFrom.value, 1);
            strparam +=fnconcat("Supid",OleDbTypeInteger,usrctrlNameExecID.value,0);

            fnCallWS("AdhocStockINService", strparam, "GetContactdtl", "retLastVNo") 
           }
   // Against_Change();
 //postBackHiddenField(PagectrlBasestr + 'hidtransactiontypechange');
 //document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").focus();
    //postBackHiddenField(ctrlBasestr+"hidFillPropertyGroup");
}   


function fnValidateNameExe() 
          {  
                var strerrmsg = "";
                fnElements();

                txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlNameExe_webfnparam");
                
                if (trimAll(usrctrlNameExecID.value) == "" || trimAll(usrctrlNameExecID.value) == "0") {
                  
                    hid_NameExe.value = "";
                        hid_NameExeID.value = "";
                    txtEmail.value="";
                    txtNumber.value = "";
                  
                   }
                   if (trimAll(cboReceivedFrom.value)=="")
                     strerrmsg += "Received From\n";

                 if (trimAll(cboReceivedFrom.value) != 4 && trimAll(cboReceivedFrom.value) != 3)
                  
                     if (trimAll(txt_SupplierID.value) == "" || trimAll(txt_SupplierID.value) == "0") 
                     {
                         strerrmsg += "Name \n";
                         txt_Supplier.focus();
                     }
                     
                     if (trimAll(cboReceivedFrom.value) == 4 || trimAll(cboReceivedFrom.value) == 3)
                      strerrmsg += "Party Incharge not Applicable for this Received Form \n";
                
             if (strerrmsg != "") {
                    alert("Enter Valid Data for.\n" + strerrmsg);
                    return false;
                }
                else
                {
                    txt_Param.value = "," + cboReceivedFrom.value + "," + txt_SupplierID.value
                    return true;
                }


         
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
}

 function fnManageImage(){        
     var hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
        var hid_ModID = document.getElementById(pageCtrlBaseStr+"hid_ModID");
        var txtSONO=document.getElementById(pageCtrlBaseStr+"txtDCNo");
        var txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        var txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
        if (hid_id.value>0){        
            if(cboReceivedFrom.value=="1")
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock IN^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Supplier Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else if(cboReceivedFrom.value=="2")
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock IN^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Customer Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else if(cboReceivedFrom.value=="3")
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock IN^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Executive Name^" + txt_Customer.value + "&GUID=" + hidSessionId.value);
            else
                window.open("../Masters/ImageUploadManager.aspx?TransModID=Ad-hoc Stock IN^" + hid_ModID.value + "&TransRefID=" + hid_id.value + "&TransRef=Voucher No^" + txtSONO.value + " &TransDesp=Others Name^" + txtName.value + "&GUID=" + hidSessionId.value);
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
                
  function fnImageAssign()
        {
        postBackHiddenField(pageCtrlBaseStr+'hidImage');
        }
  //function fnpdfview() {
  //    window.open("ADOPDFViewer.aspx");
  //}

  //function fnpdfdownload() {
  //    window.open("ADOPDFDownload.aspx");
//}


  function fnpdfview() {
      // window.open("ADOPDFViewer.aspx");
      window.open("../Sales/SOPDFViewer.aspx?Guid=" + hidSessionId.value + "&ImgID=0" + "&Form=1" + "&Rowwindex=0");
  }

  function fnpdfdownload() {
      window.open("ADOPDFDownload.aspx?Guid=" + hidSessionId.value);
  }
