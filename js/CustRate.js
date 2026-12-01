  var strService="CustRateService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

var hid_GridFormat;
var hid_Year;
var hid_Date;
var hid_id;
var hid_CustomerID;
var hid_CustomerChange;
var txt_Customer;
var txtDate;
var btnDate;
//var txtCustomer;
var cboBranch;
var gv_ID;
var lblGridError;
var btnsearch;
var btnNew;
var btnLoadList;
var divdt;
  
        function fnElements()
            {    
                hid_GridFormat=document.getElementById(pageCtrlBaseStr+"hid_GridFormat");
                hid_Year=document.getElementById(pageCtrlBaseStr+"hid_Year");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hid_Date");
                hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
                hid_CustomerID=document.getElementById(pageCtrlBaseStr+"hid_CustomerID");
                hid_CustomerChange=document.getElementById(pageCtrlBaseStr+"hid_CustomerChange");
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
                btnDate=document.getElementById(pageCtrlBaseStr+"btnDate");
                //txtCustomer=document.getElementById(pageCtrlBaseStr+"txtCustomer");
                cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                lblGridError=document.getElementById(pageCtrlBaseStr+"lblGridError");
                btn_item=document.getElementById(Gridctrlstr+"btn_Item");
                btnsearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                btnNew=document.getElementById(pageCtrlBaseStr+"btnNew");
                btnLoadList=document.getElementById(pageCtrlBaseStr+"btnLoadList");
                divdt=document.getElementById(pageCtrlBaseStr+"divdt");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            }

             
        function fnLoadall()

            { 

                var strerrmsg="";
                fnElements();
                
                   
                    
                if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                    strerrmsg+="Customer Rate Date should be Less than or Equal to Current Date\n";


                if(cboBranch.value=="-1") 
                    strerrmsg+="Branch\n";

                if(trimAll(hid_CustomerID.value)=="")
                    hid_CustomerID.value="0";
                    
                if(trimAll(hid_CustomerID.value)=="0")
                    strerrmsg+="Customer Name\n";
                
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                else
                    return true;
            }         
        function fnvalidate()

            { 

                var strerrmsg="";
                
                fnElements();
                
                  if(fnRestrictSplChars()==false)
                        return false;
                
                 lblGridError.innerText="";
                
                if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                strerrmsg+="Customer Rate Date should be Less than or Equal to Current Date\n";
                 else
                    {
                    var strErrdt=fnChkFinDate(txtDate.value,"Customer Rate");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }

                if(cboBranch.value=="-1") 
                    strerrmsg+="Branch\n";

                if(trimAll(hid_CustomerID.value)=="")
                    hid_CustomerID.value="0";
                    
                if(trimAll(hid_CustomerID.value)=="0")
                    strerrmsg+="Customer Name\n";
                                  
                if(gv_ID!=null) 
                if(gv_ID.rows.length<=1 || gv_ID==null )
                    strerrmsg+="Customer Rate Item Details \n";

                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                else
                    fnreplacezero(txt_NCustRate);
                    return true;
            }     
                       
        function fnservice()
            {    
                return strService;
            }
            

        function fnCustomerSearch(flag)
            {
                fnElements();

                if(flag==1)
                    window.open("../General/GN_CustomerPopup.aspx?pathflag=9"); 
                if(flag==2)
                    window.open("../Masters/Customer.aspx?popup=1"); 
            }
  
        
        function fncustomerAssign(result)
            {
                var strsupplierid= result.split(":");
                hid_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                hid_CustomerID.value=strsupplierid[0];
                txt_Customer.value=strsupplierid[1];
                fnCustomerselected();
            }
         
         function fnCustomerselected()
            {
                fnElements();

                lblGridError.innerText="";
                if (gv_ID!=null)
                    {  
                        if (gv_ID.rows.length > 1)
                            {
                                        hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                                        postBackHiddenField(pageCtrlBaseStr+'hid_CustomerChange');
                            }   
                        else
                            {
                                hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                                //postBackHiddenField(pageCtrlBaseStr+'hid_GenChange');
                            }

                    } 
                    hid_CustomerID.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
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
                                ModeFlag=true;
                                
                                                                
                                return strparam;
                                break;
                         
                              
                        case "update":
                                ModeFlag=true;
                                
                                strparam = fnconcat("CustomerID" , OleDbTypeInteger ,hid_CustomerID.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate ,txtDate.value,1);
                                
                                return strparam + "^" + hidSessionId.value;

                                break;
                         
                        case "delete":
                                ModeFlag=true;
//                                strparam = fnconcat("GeneralOutID" ,OleDbTypeBigInt,hid_id.value,0);
                                return strparam;
                                break;
                              
                        case "Search":
                                 return "../Search/Search2005_NoSort.aspx?tgnm=sr_CustitemRate";
                                 break;
                        case "Report":
//                                 window.open("../Reports/RP_PurchaseOrderReg.aspx");
                                break;
                        case "print":
//                               hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
//                               window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value);
                               break;
                               
                      }
        
            }
            
            
        function fnGeneral()
            {

            }
            
            function fnInsert(result)
            { 
                var  lblMsg=document.getElementById("lblmsg");
                var divaadd=document.getElementById("divadd");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(result== -1  ||  result==-100)
                {
                    divadd.style.display ="block";
                    fnDisErr("Customer Item Rate", result, "Updation", "Updated",lblMsg  );
                    fnusrctrl_moddelBlock();
                }
                else
                {
                    if(result=="1")
                    {
                        fnDisErr("Customer Item Rate", result, "Updation", "Updated",lblMsg  );
                        fnctrlSetting();
                    }
                    else
                    {
                        divadd.style.display ="block";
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
                divamod.style.display="block";
                fnDisErr("Customer Item Rate", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Customer Item Rate", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
                }
                else
                {
                    divamod.style.display="block";
                    lblMsg.innerText=result;
                }
            }
        }

        function fnDelete(result)
            {
                lblMsg=document.getElementById("lblmsg");
                fnDelDisErr("Customer Item Rate", result, "Deletion", "Deleted",lblMsg  );
            }

        
         function fnBtnDisp()
            {
                fnElements();
                btnsearch.style.display="none";
                btnNew.style.display="none";
                btnLoadList.style.display="none";
                divdt.style.display="none";
            }
         function fnclear()
           {    
      
                   fnElements();
                   if(ModeFlag==false) 
                   {
                         
                        hid_id.value="0";
                        hid_CustomerID.value="0";
                        txt_Customer.value="";
                        txtDate.value=hid_Date.value;
                        txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                        txt_Customer.value="";
                        txt_Customer.disabled=false;
                        txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                        txt_CustomerID.disabled=false;
                        hid_CustomerID.value="";
                        btnsearch.style.display="block";
                        btnNew.style.display="block";
                        btnLoadList.style.display="block";
                        divdt.style.display="block";
                        postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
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
                    if(btnsearch!=null)
                    btnsearch.style.display="none";
                    if(btnNew!=null)
                    btnNew.style.display="none";
                    if(btnLoadList!=null)
                    btnLoadList.style.display="none";
                    //divdt.style.display="none";
                    if(btn_item!=null)
                    btn_item.style.display="none";
                    txt_Customer.disabled=true;
                   }
            fnusctrl_Clear();
             }

   
                
        function fnFormatGrid()
            {
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
                if(trimAll(hid_GridFormat.value)!="")
                    {
                        var strData =hid_GridFormat.value;
                        fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,2);
                    }
          
             //   var hidActiveCtrlColorReQ =document.getElementById(pageCtrlBaseStr +"FocusColoring1_hid_ActiveCtrlColorReQ");
             //  if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fnload(1);
                  
                    
            }

      /*  function fnOpenPopUp()
            {
             fnElements();
             if(trimAll(hid_CustomerID.value)=="")
                {
                alert("Select Customer and try again");
                return false;                
                }
            window.open("../Search/InvoiceDirectItemSearch.aspx?DtNm=SessSI&DetailFieldNm=InvDetailId&ModIndex=2&chkRQ=1&customerid=" + hidcustomerid.value + "&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value );
            }*/
        
     function fnOpenPopUp()
     {      
            var strerrmsg="";
             fnElements();
           /* txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            ddp_Branch=document.getElementById(pageCtrlBaseStr+"ddpBranch");*/
            
             lblGridError.innerText="";
             
            if (cboBranch.value=="-1")
                strerrmsg+="Branch\n";
                
            if(trimAll(txtDate.value)=="")
                strerrmsg+="Date \n";

            if(trimAll(hid_CustomerID.value)=="")
                hid_CustomerID.value="0";
                
            if(trimAll(hid_CustomerID.value)=="0")
                strerrmsg+="Customer Name\n";
                    
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
   
            window.open("../Search/GN_CustItemRateSearch.aspx?DtNm=SessCustRate&DetailFieldNm=CustomerItemRateID&chkRQ=1&ModIndex=1&Dt=" + txtDate.value + "&CID=" + hid_CustomerID.value + "&GUID=" + hidSessionId.value);
   
     }  