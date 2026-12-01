  var strService="GeneralInwardService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
 
var hid_GridFormat;
var hid_Year;
var hid_Date;
var hid_id;
var hid_SupplierID;
var hid_SupplierChange;
var hid_Delgrid;
var hid_GenDCNO;
var txt_Supplier;
var txtDate;
var btnDate;
var txtReference;
var txtName;
var txtSupplier;
var cboReceivedFrom;
var cboType;
var txtPartyRefNo;
var cboGenDCNo;
var cboIncharge;
var gv_ID;
var txtNarration;
var txtInwNo;          
var btnSearch;
var btnNew;
var cboGenDCNoUpdate;
  
        function fnElements()
{
         
            txtInwNo = document.getElementById(pageCtrlBaseStr + "txtInwNo");
            hid_GridFormat = document.getElementById(pageCtrlBaseStr + "hid_GridFormat");
            hid_Year = document.getElementById(pageCtrlBaseStr + "hid_Year");
            hid_Date = document.getElementById(pageCtrlBaseStr + "hid_Date");
            hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
            hid_SupplierID = document.getElementById(pageCtrlBaseStr + "hid_SupplierID");
            hid_SupplierChange = document.getElementById(pageCtrlBaseStr + "hid_SupplierChange");
            hid_Delgrid = document.getElementById(pageCtrlBaseStr + "hid_Delgrid");
            txt_Supplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
            txtDate = document.getElementById(pageCtrlBaseStr + "txtDate");
            btnDate = document.getElementById(pageCtrlBaseStr + "btnDate");
            txtReference = document.getElementById(pageCtrlBaseStr + "txtReference");
            txtName = document.getElementById(pageCtrlBaseStr + "txtName");
            txtSupplier = document.getElementById(pageCtrlBaseStr + "txtSupplier");
            cboReceivedFrom = document.getElementById(pageCtrlBaseStr + "cboReceivedFrom");
            cboType = document.getElementById(pageCtrlBaseStr + "cboType");
            txtPartyRefNo = document.getElementById(pageCtrlBaseStr + "txtPartyRefNo");
            cboGenDCNo = document.getElementById(pageCtrlBaseStr + "cboGenDCNo");
            cboGenDCNoUpdate = document.getElementById(pageCtrlBaseStr + "cboGenDCNoUpdate");
            cboIncharge = document.getElementById(pageCtrlBaseStr + "cboIncharge");
            gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
            txtNarration = document.getElementById(pageCtrlBaseStr + "txtNarration");
            btnSearch = document.getElementById(pageCtrlBaseStr + "btnSearch");
            btnNew = document.getElementById(pageCtrlBaseStr + "btnNew");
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
                    strerrmsg+="General Inward Date should be Less than or Equal to Current Date\n";
                else
                {
                    var strErrdt=fnChkFinDate(txtDate.value,"General Inward");
                    if(strErrdt!="1")
                        strerrmsg +=strErrdt;
                }

                if(cboReceivedFrom.value=="-1") 
                    strerrmsg+="DeliveryTo\n";

                if(cboReceivedFrom.value=="1") 
                if(trimAll(hid_SupplierID.value)=="")
                    strerrmsg+="Supplier Name\n";
                
                if(cboReceivedFrom.value=="2") 
                if(trimAll(hid_SupplierID.value)=="")
                    strerrmsg+="Customer Name\n";
                    
                if(cboReceivedFrom.value=="3") 
                if(trimAll(hid_SupplierID.value)=="")
                    strerrmsg+="Executive Name\n";
                    
                if(cboReceivedFrom.value=="4") 
                if(trimAll(txtName.value)=="")
                    strerrmsg+="Others Name\n";
                    
                if(trimAll(txtPartyRefNo.value)=="") 
                    strerrmsg+="PartyRefNo \n";
                    
                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";

                if(cboIncharge.value=="-1") 
                    strerrmsg+="Incharge \n";

                if(cboType.value=="1") 
                if(cboGenDCNo.value=="-1") 
                    strerrmsg+="GenDCNO \n";
                    
                if(gv_ID!=null) 
                if(gv_ID.rows.length<=1 || gv_ID==null )
                    strerrmsg+="General Item Details \n";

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
                postBackHiddenField(pageCtrlBaseStr+"hid_GenDCNO");
            }
        function fntype()
        {
          
                fnElements();
                cboGenDCNo.value="-1";
                GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(cboType.value==1)
                    {
                        if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="none";
                        cboGenDCNo.disabled=false;
                        if (gv_ID!=null)
                        { 
                      
                        for(i=0;i<gv_ID.rows.length;i++)
                           {
                               gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-5].style.display="none";
                            }
                        }    // postBackHiddenField(pageCtrlBaseStr+"hid_GenDCNO");
                    }
                    else
                    {
                        if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="table-cell";
                        cboGenDCNo.disabled=true;
                        if (gv_ID!=null)
                        { 
                        for(i=0;i<gv_ID.rows.length;i++)
                           {
                               gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-5].style.display="none";
                            }
                        }
                    }
                if(cboType.value==2)
                    {
                        if (gv_ID!=null)
                            {
                        for(i=0;i<gv_ID.rows.length;i++)
                           {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 5].style.display = "table-cell";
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
                                     
//   function fnOpenPopUp()
//     {
//            fnElements();
////            txt_Date=document.getElementById(ctrlBasestr+"txtDate");
//            var strerrmsg="";
//            if(trimAll(hid_SupplierID.value)=="")
//                strerrmsg+="Supplier \n";
//                
//            if(trimAll(txtDate.value)=="")
//                strerrmsg+="Date \n";
//                
//            if(trimAll(txtAmount.value)=="")
//                strerrmsg+="Amount \n";
//                                
//            if(strerrmsg!="")
//            {
//                alert("Enter Valid Data for.\n" +strerrmsg);
//                return false;
//            }
          
//              // window.open("../Search/GN_ReceiptSearch.aspx?DtNm=SessSpareIss&DetailFieldNm=SessSpareIssID&chkRQ=0&ModIndex=1&Dt="+txt_Date.value);
//               window.open("../Search/GN_PaymentVoucherSearch.aspx?dtnm=SessPayment&tgnm=sr_Payment&dtfieldnm=BillNo_ID&pkfieldnm=IA00__BillNo_ID&txtfieldnm="+'CurrPayment'+"&Supplierid="+hid_SupplierID.value);
//              //+"&customerid="+txt_CustomerID.value);
//               
//     }
//     
//     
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
                        if(flag==2)
                            window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value); 
                    }
                if(cboReceivedFrom.value==2)
                    {
                        if(flag==1)
                            window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
                        if(flag==2)
                            window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value ); 
                    }
                if(cboReceivedFrom.value==3)
                    {
                        if(flag==1)
                            window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
                        if(flag==2)
                            window.open("../Masters/Executive.aspx?popup=1&name=" + document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value );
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
            }
        function fncustomerAssign(result)
            {
                var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
            }
           
        function fnExecutiveAssign(result)
            {
                var strsupplierid= result.split(":");
                hidSupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                hidSupplierID.value=strsupplierid[0];
                txt_Supplier.value=strsupplierid[1];
                fnSupplierselected();
            }       
        
        function fnSuCuExe()
            {
                txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
                if(cboReceivedFrom.value=="4")
                {
                    // txt_Param.value="";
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


                if (gv_ID!=null)
                    {  
                        if (gv_ID.rows.length > 1)
                            {
//                                var r //= confirm("Data Entered will be cleared. Do you want to continue?")
//                                if (r == true)
//                                    {
                                        hid_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                                        postBackHiddenField(pageCtrlBaseStr+'hid_SupplierChange');
                                         
//                                    }
//                                else
//                                    {
//                                        return false;
//                                    }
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
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                                }
                                else if(cboReceivedFrom.value==2)
                                {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                                }
                                else if(cboReceivedFrom.value==3)
                                {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  hid_SupplierID.value,1);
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
                                strparam += fnconcat("GeneralInType" , OleDbTypeTinyInt  , cboType.value,1);
                                if(cboType.value!="1")
                                strparam += fnconcat("GeneralOutID" , OleDbTypeBigInt  , "",1);
                                else
                                strparam += fnconcat("GeneralOutID" , OleDbTypeBigInt  , cboGenDCNo.value,1);
                                strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                                                             
                                return strparam +"^" + hidSessionId.value; 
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
                                strparam = fnconcat("GeneralInID" , OleDbTypeBigInt ,hid_id.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);
                                strparam += fnconcat("ReceivedFrom" , OleDbTypeTinyInt  , cboReceivedFrom.value,1);      
                                if(cboReceivedFrom.value==1)
                                {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                                }
                                else if(cboReceivedFrom.value==2)
                                {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  , hid_SupplierID.value,1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("OtherName" , OleDbTypeVarChar  , "",1);
                                }
                                else if(cboReceivedFrom.value==3)
                                {
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger  , "",1);
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger  ,"",1);
                                strparam += fnconcat("ExecutiveID" , OleDbTypeInteger  ,  hid_SupplierID.value,1);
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
                                strparam += fnconcat("GeneralInType" , OleDbTypeTinyInt  , cboType.value,1);
                                if(cboType.value!="1")
                                strparam += fnconcat("GeneralOutID" , OleDbTypeBigInt  , "",1);
                                else
                                strparam += fnconcat("GeneralOutID" , OleDbTypeBigInt  , cboGenDCNoUpdate.value,1);
                                strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtNarration.value),1);
                                
                                return strparam + "^" + hid_Delgrid.value + "^" + txtInwNo.value + "^" + hidSessionId.value;
                                break;
                              }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   

                         
                        case "delete":
                                ModeFlag=true;
                                strparam = fnconcat("GeneralInID" ,OleDbTypeBigInt,hid_id.value,0);
                                return strparam + "^" + txtInwNo.value + "^" + hidSessionId.value;
                                break;
                              
                        case "Search":
                                 return "../Search/Search2005.aspx?tgnm=sr_GInward";
                                 break;
                        case "Report":
                                 window.open("../Reports/RP_GeneralInwardReg.aspx");
                                break;
                        case "print":
                               window.open("../Reports/RP_GeneralInward.aspx?ID="+hid_id.value);
                               break;
                      case "clear":
                          return hidSessionId.value;
                          break;
                               
                      }
        
            }
            
            function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtItem.value)=="")
              return true;
              else
              return false;
            }
            
            
        function fnGeneral()
            {

            }
            
          
//        function fnagainstgrid()
//            {
//                postBackHiddenField(pageCtrlBaseStr+"hid_against");
//                fntype();
//            }
//                    
//        function fn_Unadjst()
//            {
//                fnElements();
//                if(txt_UnAdjAmt.value>0)
//                    alert("Greater than Zero");
//            }
//           
//               
//        function fntypetest()
//            {
//                fnElements();
//                if(hid_Receiptid.value!=0)
//                    { 
//                        postBackHiddenField(pageCtrlBaseStr+"hidtype");
//                    }
//            }
                    
        function fnInsert(result)
        {
            
            var lblMsg=document.getElementById("lblmsg");
            var divaadd=document.getElementById("divadd");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divadd.style.display ="table-cell";
                if(result!="-1")
                fnDisErr("General Inward Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("General Inward Details",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                var rnoid= result.split(":");
                txtInwNo=document.getElementById(pageCtrlBaseStr+"txtInwNo");
                    if(fnIsValidNumber(rnoid[1])==true)
                    {
                        txtInwNo.value = rnoid[1];
                        hid_id = document.getElementById(pageCtrlBaseStr + "hid_ID");
                        hid_id.value = rnoid[0];
                        lblMsg.innerHTML ="<b>New General Inward Details :"+ rnoid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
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
                fnDisErr("General Inward", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("General Inward", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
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
                fnDelDisErr("General Inward", result, "Deletion", "Deleted",lblMsg  );
            }

        
         function fnclear()
           {    
      
                   fnElements();
                   if(ModeFlag==false) 
                   {
                       //txtDate.value=fnRetLocalDt();
                        txtInwNo.value="";
                        hid_id.value="0";
                        hid_SupplierID.value="";
                        txt_Supplier.value="";
                        txtReference.value="";
                        txtName.value="";
                        cboReceivedFrom.value="1";
                        cboType.value="-1";
                        txtPartyRefNo.value="";
                        txtPartyRefNo.disabled=false;
                        cboGenDCNo.value="-1";
                        cboIncharge.value="-1";
                        txtNarration.value="";
                        cboReceivedFrom.disabled=false;
                        cboType.disabled=false;
                        cboGenDCNo.disabled=false;
                        txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                        txt_Supplier.disabled=false;
                        txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                        txt_SupplierID.disabled=false;
                        btnSearch.disabled=false;
                        btnNew.disabled=false;
                        btnSearch.style.display="table-cell";
                        btnNew.style.display="table-cell";
                        postBackHiddenField(pageCtrlBaseStr+"hid_SupplierChange");
                        fnReceivedFrom();
                        fnSuCuExe();
                        fntype();
                        document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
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
                            cboReceivedFrom.disabled=true;
                            cboType.disabled=true;
                            cboGenDCNo.disabled=true;
                            txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                            txt_Supplier.disabled=true;
                            txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                            txt_SupplierID.disabled=true;
                       }
                    fnusctrl_Clear();
             }



             function fnFormatGrid() {
                 
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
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
                 
                 
                
                
