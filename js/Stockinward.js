// JScript File

  var strService="STInService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
 
  var txt_VNO;
  var txt_Date;
  var hid_Date;
  var txt_Reference;
  var txt_Incharge;
  var txt_ReferenceNo;
  var txt_InchargeFrom;
  var txt_Remarks;
  var cbo_StockPoint;
  var cbo_StockPointFrom;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var hid_po;
  var gv_ID;
  var hid_Date;
  var hid_year;
  var hid_sisp;
  var btnitem;
  var hid_inchargeid;
  var Hid_stockoutspid;
  var hid_StockPoint;
  var hid_Date;

    function fnservice()
           {    
                return strService;
           }
            function fnElements()
    {
               
                txt_VNO = document.getElementById(pageCtrlBaseStr + "txtVNO");
                txt_Date = document.getElementById(pageCtrlBaseStr + "txtreqdt");
                hid_year = document.getElementById(pageCtrlBaseStr + "hidyear");
                hid_sisp = document.getElementById(pageCtrlBaseStr + "hidsisp");
                txt_Reference = document.getElementById(pageCtrlBaseStr + "txtReference");
                txt_Incharge = document.getElementById(pageCtrlBaseStr + "cboIncharge");
                txt_ReferenceNo = document.getElementById(pageCtrlBaseStr + "txtReferenceNo");
                txt_InchargeFrom = document.getElementById(pageCtrlBaseStr + "txtInchargeFrom");
                cbo_StockPoint = document.getElementById(pageCtrlBaseStr + "cboStockPoint");
                cbo_StockPointFrom = document.getElementById(pageCtrlBaseStr + "cboStockPointFrom");
                txt_Remarks = document.getElementById(pageCtrlBaseStr + "txtRemarks");
                gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
                hid_inchargeid = document.getElementById(pageCtrlBaseStr + "hidinchargeid");
                Hid_stockoutspid = document.getElementById(pageCtrlBaseStr + "Hidstockoutspid");
                btnitem = document.getElementById(PageGridCtrl + "btn_item");
                hid_StockPoint = document.getElementById(pageCtrlBaseStr + "hidStockPoint");
                hid_Date = document.getElementById(pageCtrlBaseStr + "hidDate");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

                }
          function fnvalidate()
       
           { 
                    var strerrmsg="";
                    if(fnRestrictSplChars()==false)
                    return false;
                    
                    fnElements();
                    if(trimAll(txt_Date.value)=="") 
                    strerrmsg+="Date\n"; 

                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="Stock Inward Date should be Less than or Equal to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Stock Inward");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
                     
                       
                    if(trimAll(cbo_StockPoint.value)=="-1") 
                        strerrmsg+="Stock Point\n";
                    if(trimAll(cbo_StockPointFrom.value)=="-1") 
                        strerrmsg+="Stock Point From\n";
 
                    if(trimAll(txt_Incharge.value)=="-1") 
                        strerrmsg+="Incharge\n"; 
                        
                   if(cbo_StockPoint.value!="-1" && cbo_StockPointFrom.value!="-1")
                   if(cbo_StockPoint.value==cbo_StockPointFrom.value)
                    strerrmsg+="Choose Different StockPoint\n";
                                         
                   if(gv_ID.rows.length<=1 || gv_ID==null )
                     strerrmsg+="Item Details \n";
                   
                    var tr= txt_Remarks.value.length
                    if(tr>1000) 
                     strerrmsg+="Remarks length with in 1000 Characters";
 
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
                                ModeFlag=true;
                                strparam = fnconcat("StockInSPID" , OleDbTypeInteger  ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger , cbo_StockPoint.value,1);
                                strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger ,txt_Incharge.value,1);
                                strparam += fnconcat("FromStockPointID" , OleDbTypeInteger ,cbo_StockPointFrom.value,1);
                                strparam += fnconcat("StockOutSPID" , OleDbTypeBigInt  ,Hid_stockoutspid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  ,  "totalQty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                 strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"EID",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"EID",0);
                                return strparam + "^" + hidSessionId.value;;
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
                                strparam = fnconcat("StockInSPID" , OleDbTypeInteger  ,hid_sisp.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger , cbo_StockPoint.value,1);
                                strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger ,txt_Incharge.value,1);
                                strparam += fnconcat("FromStockPointID" , OleDbTypeInteger ,cbo_StockPointFrom.value,1);
                                strparam += fnconcat("StockOutSPID" , OleDbTypeBigInt  ,Hid_stockoutspid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  ,  "totalQty",1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"EID",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"EID",0);
                                return strparam + "#" + hid_StockPoint.value + "#" + txt_VNO.value + "^" + hidSessionId.value;;
                                break;
                                 }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   

                         
                        case "delete":
                               ModeFlag=true;
                               strparam = fnconcat("StockInSPID" , OleDbTypeInteger  ,hid_sisp.value,0);
                               return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;;
                               break;
                              
                        case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_StockInSP";
                               break;
                        case "Report":
                              window.open("../Reports/RP_StockinSP_Reg.aspx");
                              break;
                        case "print":
                              window.open("../Reports/RP_StockInSP.aspx?StockInSPID="+hid_sisp.value);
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
                    fnDisErr("Stock Transfer In:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Stock Transfer In",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    if(result.indexOf(":")!="-1")
                    {
                        var stonoid= result.split(":");
                        if(fnIsValidNumber(stonoid[1])==true)
                        {
                            txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");   
                            txt_VNO.value = stonoid[1];
                            hid_sisp=document.getElementById(pageCtrlBaseStr+"hidsisp");
                            hid_sisp.value =  stonoid[0];
                            lblMsg.innerHTML ="<b>New  Stock Transfer In :"+ stonoid[1]+ " </b>  Successfully Saved."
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
                    fnDisErr("Stock Transfer In", result, "Updation", "Updated",lblMsg  );
                    fnusrctrl_moddelBlock();
                }
                else
                {
                    if (fnIsValidNumber(result) == true) {
                        if (parseInt(result) >= 1) {
                            fnDisErr("Stock Transfer In", result, "Updation", "Updated", lblMsg);
                            fnctrlSetting();
                        }
                        else {
                            divamod.style.display = "table-cell";
                            lblMsg.innerText = result;
                        }
                    }
                    else
                    {
                        if(result.indexOf(",")!="-1")  //Stock Success - Item Deletion Checking 
                        {
                            var arRetData = new Array();
                            arRetData= result.split(",");
                            if(arRetData[0]=VOUCHERRELOAD)
                            lblMsg.innerText=arRetData[1];
                            fnclear();
                            fnAddctrlSetting();
                            return;
                        }
                        else
                        {
                            divamod.style.display="table-cell";
                            lblMsg.innerText=result;
                        }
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
                 fnDelDisErr("Stock Transfer In", result, "Deletion", "Deleted",lblMsg  );

          }

        
         function fnclear()
           {    
      
                   fnElements();
                   if(ModeFlag==false) 
                   {
                    txt_VNO.value="";
                   txt_Date.value="";
                  // hid_year.value="";
                   hid_sisp.value="";
                   txt_Reference.value="";
                   txt_Incharge.value="";
                   txt_ReferenceNo.value="";
                   txt_InchargeFrom.value="";
                   cbo_StockPoint.value="";
                   cbo_StockPointFrom.value="";
                   
                   txt_Remarks.value="";
                   ModeFlag=true;
                //   window.location.href="../Search/pendoutsearch2005.aspx?tgnm=sr_Stocktransferin";
                
                    window.location.href="../stock/TN_StockInbranch.aspx?pathflag=1";
                   }
//                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
//                 if(GridBtnAdd!=null)
//                 GridBtnAdd.style.display="none";
//                 GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
//                 if(GridBtnClear!=null)
//                 GridBtnClear.style.display="none";
           //  //     btnitem.style.display="none";
             
             
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
                 
                 if (gv_ID!=null) 
                   {         
                  for(i=0;i<gv_ID.rows.length;i++)
                   {
                  // gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
                  // gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display="none";
                    }
                      gv_ID.disabled=true;
                   }
                    fnusctrl_Clear();
             }

   
                
//        function fnFormatGrid()
//        {
//        
//            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
//              var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
//         //     alert(hid_GridFormat.value)
//              if(trimAll(hid_GridFormat.value)!="")
//              {
//                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
//                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
//              }
//        }
//                



    function fnFormatGrid()
            {
               
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
                }
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
 
                fnload(1);
            }
                 
                
                