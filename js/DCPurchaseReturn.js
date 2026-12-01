    var strService="DcPurReturnService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

        var txt_Vno;
        var txt_Supplier;
        var txt_Reference;
        var cbo_StockPoint;
        var txt_reqdt;
        var hid_datemode;
        var txt_Remarks;
        var hid_year;
        var hid_id;
        var gv_ID;
        var hid_sid;
        var txt_ChangeIndex;
        var btn_item;
        var hidqtyoverridable;
        var hid_StockPoint;
        var txt_Supplierid;
        var btnSearch;
        var ModeF="";
        var hid_Date;
        var btnNew;
        var hidMultiUomController;
         
        function fnservice()
            {
                return strService;
            }

        function fnElements()
            {

                txt_Vno=document.getElementById(pageCtrlStr+"txtVNO");
              // txt_Supplier=document.getElementById(pageCtrlStr+"txtSupplier");
                txt_Supplier=document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch");
                txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
              
                hid_sid=document.getElementById(pageCtrlStr+"hidsid");
                txt_Reference=document.getElementById(pageCtrlStr+"txtReference");
                cbo_StockPoint=document.getElementById(pageCtrlStr+"cboStockPoint");
                txt_reqdt=document.getElementById(pageCtrlStr+"txtreqdt");
                hid_datemode=document.getElementById(pageCtrlStr+"HidDatemode");
                txt_Remarks=document.getElementById(pageCtrlStr+"txtRemarks");
                hid_StockPoint=document.getElementById(pageCtrlStr+"hidStockPoint");
                hid_year=document.getElementById(pageCtrlStr+"hidyear");
                hid_id=document.getElementById(pageCtrlStr+"hidid");
                btn_item=document.getElementById(ctrlstrgridbtn+"btn_item");
                gv_ID=document.getElementById(ctrlstrgrid+"GV_IdeaGrid");
                txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                hidqtyoverridable=document.getElementById(pageCtrlStr+"hidqtyoverridable");
                btnSearch=document.getElementById(pageCtrlStr+"btnSearch");
                //btnNew=document.getElementById(pageCtrlStr+"btnNew");
                hid_Date=document.getElementById(pageCtrlStr+"hidDate");
                hidMultiUomController = document.getElementById(pageCtrlStr + "hidMultiUomController");
                hidSessionId = document.getElementById(pageCtrlStr + "hidGID");
               
            }


        function fnvalidate()
            {
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                 return false;
                fnElements();
                               
                if(trimAll(txt_Supplierid.value)=="") 
                    strerrmsg+="Supplier \n";
                    
                                                                
                if(cbo_StockPoint.value=="-1") 
                    strerrmsg+="StockPoint \n";

                if(trimAll(txt_reqdt.value)=="") 
                    strerrmsg+="Date \n";
                    
                    
                if(trimAll(hid_Date.value)!="" && trimAll(txt_reqdt.value)!="" ) 
                if(fnCompareDt(txt_reqdt.value,hid_Date.value)==1)
                strerrmsg+="DCPurchase return Date should be Less than or Equal to Current Date\n";
                else
                {
                var strErrdt=fnChkFinDate(txt_reqdt.value,"DCPurchase Return");
                if(strErrdt!="1")
                strerrmsg +=strErrdt;
                }
                            
                    
                    
                    
                var tc= txt_Remarks.value.length;
                if(trimAll(txt_Remarks.value)!="")
                if(tc>1000) 
                    strerrmsg+="Remarks length with in 1000 Characters\n";

                if(gv_ID.rows.length<=1 || gv_ID==null )
                    strerrmsg+="Item Grid Details\n";
                     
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
                 
                var strparam="";
                     
                    switch(methodType)
                        {
                       
                            case "insert":
                              if(updateChecking()==true)
                               { 
                                ModeF=1;
                                ModeFlag=true;
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("PRYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("PRDate" , OleDbTypeDBDate  , txt_reqdt.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_Supplierid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,txt_Remarks.value,1);
                                strparam += fnconcat("CreatedExecutiveID" , OleDbTypeInteger  ,"EID",0);
                                return strparam + "^" + hidqtyoverridable.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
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
 
                                ModeF=1;
                                ModeFlag=true;
                                strparam = fnconcat("DCPurchaseReturnID" , OleDbTypeInteger  ,hid_id.value,1);
                                strparam += fnconcat("PRYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("PRDate" , OleDbTypeDBDate  , txt_reqdt.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_Supplierid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,txt_Remarks.value,1);
                                strparam +=fnconcat("UpdatedOn",OleDbTypeDBDate, "dbdt", 1);
                                strparam +=fnconcat("Updated_ExecutiveID", OleDbTypeInteger,"EXID", 0);
                                strparam += "^" + hidqtyoverridable.value + "#" +   hid_StockPoint.value  ;
                                return strparam + "^" + txt_Vno.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
                                break;
                                }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   

                                
                                                                                   
                            case "delete":
                                 ModeF=1;
                                ModeFlag=true;
                                strparam = fnconcat("DCPurchaseReturnID" , OleDbTypeInteger  ,hid_id.value,0);
                                
                                return strparam + "^" + txt_Vno.value + "^" + hidSessionId.value;
                                break;
                                
                           case "clear":
                           
                               strparam = hidSessionId.value;
                                return strparam;
                                break;                                    
                              
                           case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_DCPurRet";
                                break;
                               
                        case "print":
                               window.open("../Reports/RP_DcPurReturn.aspx?DcPurchaseReturnID="+hid_id.value);
                               break;
                         case "Report":
                                  window.open("../Reports/RP_DcPurchaseReturnReg.aspx");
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
                fnDisErr("DC Purchase Return:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("DC Purchase Return",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var ponoid= result.split(":");
                    if(fnIsValidNumber(ponoid[1])==true)
                    {
                        txt_Vno=document.getElementById(pageCtrlStr+"txtVNO");   
                        txt_Vno.value = ponoid[1];
                        hid_id=document.getElementById(pageCtrlStr+"hidid");
                        hid_id.value =  ponoid[0];
                        lblMsg.innerHTML ="<b>New  DC Purchase Return :"+ ponoid[1]+ " </b>  Successfully Saved.";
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
                fnDisErr("DC Purchase Return", result, "Updation", "Updated",lblMsg);
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("DC Purchase Return", result, "Updation", "Updated",lblMsg);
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
                     
            var lblMsg = document.getElementById("lblmsg");
            if (result.includes("already deleted")) {
                lblMsg.innerHTML = result
                return;
            }
            fnDelDisErr("DC Purchase Return", result, "Deletion", "Deleted",lblMsg);
            }
        
        function fnclear()
           {
                 fnElements();            
            if  (ModeFlag==false)
                   {
                        txt_Vno.value="";
                        txt_Supplier.value="";
                        txt_Reference.value="";
                        cbo_StockPoint.disabled=false;
                       // cbo_StockPoint.value="-1";
                        txt_reqdt.value=hid_Date.value;
                        txt_Remarks.value="";
                        txt_Supplier=document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch");
                        txt_Supplier.value="";
                        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_lstitems");
                        txt_Supplierid.value="";
                        txt_Supplier.disabled=false;
                        txt_Supplierid.disabled=false;
                        hid_id.value="0";
                          cbo_StockPoint.disabled=false;
                   
                   postBackHiddenField(pageCtrlStr+"hid_SessionClear");
                   }    
                    if(ModeFlag==true) 
                    {
                    cbo_StockPoint.disabled=true;
                    txt_Supplier=document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled = true;
                    txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_lstitems");
                    txt_Supplierid.disabled = true;
                    btnSearch.style.display="none";
                    //hid_id.value="0";
               //     btnNew.style.display="none";
                    }
                   
                   //btn_item.style.display="none";
                 
                   for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
 
                  if(ModeF=="")
                  {
                   txt_reqdt.value=hid_Date.value;
                   txt_Supplier=document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch");
                   txt_Supplier.value="";
                   txt_Supplier.disabled=false;
                   cbo_StockPoint.disabled=false;
                   txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
                   txt_Supplierid.value="";
                   txt_Supplierid.disabled = false;
                   document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").disabled=false;
                   document.getElementById(pageCtrlStr+"usrctrlSupplier_id").disabled=false;
                   btnSearch.style.display="table-cell";
                   hid_id.value="0";
               //    btnNew.style.display="table-cell";
                   postBackHiddenField(pageCtrlStr+"hid_SessionClear");
                  }
                    
                  ModeF="";
                  
                 var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";               
                    if( ModeF!=1)
                    {
                         
                    }                
            }            
           
    function fnGeneral()
        {
        }
                
    function fnOpenPopUp()
        {
            var strerrmsg="";
             fnElements();
              txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
               txt_reqdt=document.getElementById(pageCtrlStr+"txtreqdt");
               
                    if(trimAll(txt_Supplierid.value)=="")
                         strerrmsg+="Supplier\n";

                    if(strerrmsg!="")
                    {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    }
                    else
                    { 
                    
                    if(trimAll(txtDCPurchaseID.value)=="")
                      {
                        if(parseFloat(hidMultiUomController.value)==1) 
                            window.open("../Search/GN_DCPurReturn_UsrCtrl.aspx?dtnm=SessPurReturn&tgnm=sr_DCPurRet1&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA22__dcpurchasedetailid_id&uomscale=IA10__Uomscale&Dt=" + txt_reqdt.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                        else
                            window.open("../Search/GN_DCPurReturn_UsrCtrl.aspx?dtnm=SessPurReturn&tgnm=sr_DCPurRet&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA22__dcpurchasedetailid_id&uomscale=IA10__Uomscale&Dt=" + txt_reqdt.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                      }
                      else
                       {
                         if(parseFloat(hidMultiUomController.value)==1) 
                             window.open("../Search/GN_DCPurReturn_UsrCtrl.aspx?dtnm=SessPurReturn&tgnm=sr_DCPurRet1&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA22__dcpurchasedetailid_id&uomscale=IA10__Uomscale&Dt=" + txt_reqdt.value + "&supplierid=" + txt_Supplierid.value + "&DCPurchaseid=" + txtDCPurchaseID.value + "&GUID=" + hidSessionId.value);
                         else
                             window.open("../Search/GN_DCPurReturn_UsrCtrl.aspx?dtnm=SessPurReturn&tgnm=sr_DCPurRet&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA22__dcpurchasedetailid_id&uomscale=IA10__Uomscale&Dt=" + txt_reqdt.value + "&supplierid=" + txt_Supplierid.value + "&DCPurchaseid=" + txtDCPurchaseID.value + "&GUID=" + hidSessionId.value);
                       }     
                }
        }
         
//     function fnFormatGrid()
//        {
//        
//            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
//              var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
//         //     alert(hid_GridFormat.value)
//              if(trimAll(hid_GridFormat.value)!="")
//              {
//                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
//                fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
//              }
//        }
        
        
        
        
        
         
        
                
                   function fnSupplierSearch(flag)
        {
            if(flag==1)
            window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
            if(flag==2)
            window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").value);
            if(flag==3)
            window.open("../Masters/Item.aspx?popup=1"); 
        }
  
        function fnsupplierAssign(result)
        {
       
            var strsupplierid= result.split(":");
            txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
            txt_Supplier=document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch");
            txt_Supplierid.value=strsupplierid[0];
            txt_Supplier.value=strsupplierid[1];
            fnSupplierselected();
        }

        function fnSupplierselected()
        {
      
            fnElements();
//             fnclearCtrl();
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                {
                    txt_Supplierid.value = document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value;
                    postBackHiddenField(pageCtrlStr+'hidSupplierselect');
                }   
                else
                {
                    txt_Supplierid.value = document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value;
                }
            }
           txt_Supplierid.value = document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value; 
           postBackHiddenField(pageCtrlStr+"hidSupplierselect");
           fnclearCtrl();
        }   
 
 
 
 
         function fnclearCtrl()
        {
             
                fnGetGridElements();
             //   txtDCPurchaseNo.value="";
                ddDCPurItemPurDetailId.value="";
                txtItem.value="";
                txtItemId.value="0";
                txtRate.value="";
                txtQty.value="";
                txtuom.value="";
                txtuomid.value="0";
                txtAmount.value="";
                txt_Uomscale.value = "0";
                txt_BaseRate.value = "";
                txt_BaseQty.value = "";
                txt_BaseUomId.value = "";
                txt_Baseuomscale.value = "";
                txt_BaseUom.value = "";
                txt_SerialNoType.value = "";
                txt_SerialNoName.value = "";
                txt_Packing.value = "";
                txt_PORef.value = "";
                //txtreturnableqty.value="0";
              
            }



 function fnclearCtrl1()
            {
                fnGetGridElements();
                txtItem.value="";
                txtItemId.value="0";
                txtRate.value="";
                txtQty.value="";
                txtuom.value="";
                txtuomid.value="0";
                txtAmount.value="";
                txtUOMScale.value="0";
                //txtreturnableqty.value="0";
              
            }


      function fnStockPointChanged(){
            
         //   postBackHiddenField(pageCtrlStr+"hid_SessionClear");
      }