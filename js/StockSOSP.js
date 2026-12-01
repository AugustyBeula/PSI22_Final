// JScript File

    var strService="StockSOSPService";
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";


        var hid_id;
        var txt_VNO;
        var txt_Date;
        var txt_Reference;
        var cbo_Incharge;
        var cbo_StockPoint;
        var cbo_StockPointT0;
        var txt_Remarks;
        var gv_ID;
        var hid_year;
        var btn_item;
        var hid_Date;
        var hidqtyoverridable;
       /// var btn_Item;
        var ModeF="";
        
    function fnservice()
        {
            return strService;
        }

    function fnElements()
        {

        hidqtyoverridable = document.getElementById(pageCtrlStr + "hidqtyoverridable");
        hid_id = document.getElementById(pageCtrlStr + "hidid");
        txt_VNO = document.getElementById(pageCtrlStr + "txtVNO");
        txt_Date = document.getElementById(pageCtrlStr + "txtDate");
        txt_Reference = document.getElementById(pageCtrlStr + "txtReference");
        cbo_Incharge = document.getElementById(pageCtrlStr + "cboIncharge");
        cbo_StockPoint=document.getElementById(pageCtrlStr+"cboStockPoint");
        cbo_StockPointT0 = document.getElementById(pageCtrlStr + "cboStockPointT0");
        txt_Remarks = document.getElementById(pageCtrlStr + "txtRemarks");
        hid_year = document.getElementById(pageCtrlStr + "hidyear");
        hid_Date = document.getElementById(pageCtrlStr + "hiddate");
        btn_Item = document.getElementById(ctrlstrgridbtn + "btn_Item");
        btn_SerialNo = document.getElementById(ctrlstrgridbtn + "btn_SerialNo"); 
        hidStkOutSPPack = document.getElementById(pageCtrlStr + "hidStkOutSPPack");
        HidSerialFlag = document.getElementById(pageCtrlStr + "HidSerialFlag");

        gv_ID = document.getElementById(ctrlstrgrid + "GV_IdeaGrid"); 
        //btn_item = document.getElementById(ctrlstrgridbtn + "btn_item");
        hidSessionId = document.getElementById(pageCtrlStr + "hidGID");
    }

    function fnvalidate()

        { 
            var strerrmsg="";
            if(fnRestrictSplChars()==false)
             return false;
            fnElements();


            if(trimAll(txt_Date.value)=="")
                strerrmsg="Date \n";
                
            if(cbo_StockPoint.value=="-1")
                strerrmsg+="Stock Point \n";
                
            if(cbo_StockPointT0.value=="-1")
                strerrmsg+="Stock Point TO \n";
                
            if(cbo_StockPoint.value!="-1" && cbo_StockPointT0.value!="-1")
                if(cbo_StockPoint.value==cbo_StockPointT0.value)
                    strerrmsg+="Choose Different Stock Point\n";
                
            if(cbo_Incharge.value=="-1")
                strerrmsg+="Incharge \n";
                
            if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
            if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
            strerrmsg+="Stock Outward Date should be Less than or Equal to Current Date\n";
            else
            {
            var strErrdt=fnChkFinDate(txt_Date.value,"Stock Outward");
            if(strErrdt!="1")
            strerrmsg +=strErrdt;
            } 
                 
                 
                 
                 
            if(gv_ID.rows.length<=1 || gv_ID==null )
                strerrmsg+="Item Details \n";
             
             var intRemLen= txt_Remarks.value.length;
                    if(intRemLen>1000) 
                     strerrmsg+="Remarks length should be with in 1000 Characters";       
            if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
            else
                    return true;
    }


    function fnStockPointChange() {
        fnElements();
        postBackHiddenField(pageCtrlStr + 'hidBAChange');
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
                            ModeF=1;
                            strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                            strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                            strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                            strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                            strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cbo_Incharge.value,1);
                            strparam += fnconcat("ToStockPointID" , OleDbTypeInteger  , cbo_StockPointT0.value,1);
                            strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "TQty",1);
                            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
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
                            ModeF=1;
                            strparam = fnconcat("StockOutSPID" , OleDbTypeBigInt  ,hid_id.value,1);
                            strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                            strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                            strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                            strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                            strparam += fnconcat("Incharge_ExecutiveID" , OleDbTypeInteger  , cbo_Incharge.value,1);
                            strparam += fnconcat("ToStockPointID" , OleDbTypeInteger  , cbo_StockPointT0.value,1);
                            strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric  , "TQty",1);
                            strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                            return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;;
                            break;
                             }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                } 

                        case "delete":
                            ModeFlag=true;
                            ModeF=1;
                            strparam = fnconcat("StockOutSPID" , OleDbTypeBigInt  ,hid_id.value,0);
                            return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;;
                            break;

                        case "Search":
                            return "../Search/Search2005.aspx?tgnm=sr_StockOutSP";
                            break;
                        case "Report":
                          window.open("../Reports/RP_StockoutSP_Reg.aspx");
                            break;
                        case "print":
                            window.open("../Reports/RP_StockOutSP.aspx?StockOutSPID="+hid_id.value);
                            break;
                    case "clear":
                        return  hidSessionId.value;
                        break;

                    }

        }
               
                 function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtitem.value)=="")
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
                    fnDisErr("StockOut Stockpoint:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("StockOut StockPoint",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    if(result.indexOf(":")!="-1")
                    {
                    var ponoid= result.split(":");
                        if(fnIsValidNumber(ponoid[1])==true)
                        {
                            txt_VNO=document.getElementById(pageCtrlStr+"txtVNO");   
                            txt_VNO.value = ponoid[1];
                            hid_id=document.getElementById(pageCtrlStr+"hidid");
                            hid_id.value =  ponoid[0];
                            lblMsg.innerHTML ="<b>New  StockOut StockPoint :"+ ponoid[1]+ " </b>  Successfully Saved."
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
                    fnDisErr("StockOut StockPoint", result, "Updation", "Updated",lblMsg  );
                    fnusrctrl_moddelBlock();
                }
                else
                {
                    if(fnIsValidNumber(result)==true)
                    {
                        if(parseInt(result)> 0)
                        {
                            fnDisErr("StockOut StockPoint", result, "Updation", "Updated",lblMsg  );
                            fnctrlSetting();
                        }
                        else
                        {
                            divamod.style.display = "table-cell";
                            lblMsg.innerText=result;
                        }
                    }
                    else
                    {
                        divamod.style.display = "table-cell";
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
                     fnDelDisErr("StockOut StockPoint", result, "Deletion", "Deleted",lblMsg  );

              }

            
//            function fnclear()
//                {    

//                    fnElements();
//                    
//                    if(ModeF=="")
//                        {
//                            txt_VNO.value="";
//                            hid_id.value="0";
//                            postBackHiddenField(ctrlBasestr+"hidSessclr");
//                        }
//                    
//                    ModeF="";
//                    
//                    if(ModeFlag==false) 
//                        {
//                        hid_id.value="";
//                        txt_VNO.value="";
//                        txt_Date.value=hid_date.value; 
//                        txt_Reference.value="";
//                        cbo_Incharge.value="-1";
//                        cbo_StockPoint.value="-1";
//                        cbo_StockPointT0.value="-1";
//                        txt_Remarks.value="";
//                        hid_year.value="";
//                      
//                        cbo_StockPoint.disabled=false;
//                        cbo_StockPointT0.disabled=false;
//                       ModeFlag=true;
//                        }
// 
//                 btn_item.style.display="none";


//                 var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
//                 if(GridBtnAdd!=null)
//                 GridBtnAdd.style.display="none";
//                 
//                 var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
//                 if(GridBtnUpdate!=null)
//                 GridBtnUpdate.style.display="none";
//                 
//                 var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
//                 if(GridBtnClear!=null)
//                 GridBtnClear.style.display="none";
//                 
//                 
//                    
//                    for(i=0;i<gv_ID.rows.length;i++)
//                    {
//                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
//                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
//                    }
//                    
//                    gv_ID.disabled=true;
//                    
//                    var divaadd=document.getElementById("divadd");
//                    divadd.style.display ="table-cell";
//                    fnusctrl_Clear();
//                }

       function fnclear()
                {    
       
                    fnElements();
                    
                    if(ModeF=="")
                        {
                            txt_VNO.value="";
                            hid_id.value="0";
                            postBackHiddenField(ctrlBasestr+"hidSessclr");
                        }
                    
                    ModeF="";
                    
                    if(ModeFlag==false) 
                        {
                        hid_id.value="";
                        txt_VNO.value="";
                        txt_Date.value=hid_Date.value; 
                        txt_Reference.value="";
                        cbo_Incharge.value="-1";
                     //   cbo_StockPoint.value="-1";
                        cbo_StockPointT0.value="-1";
                        txt_Remarks.value="";
                      //  hid_year.value="";
                        cbo_StockPoint.disabled=false;
                        cbo_StockPointT0.disabled=false;
                        hid_id.value = "0";
                        hidStkOutSPPack.value = "";
                        HidSerialFlag.value = "";
                        postBackHiddenField(ctrlBasestr+"hidSessclr");
                        ModeFlag=true;
                        }
 
                  //  btn_Item.style.display = "none";
                    btn_SerialNo.style.display = "none";

                 var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
                    
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
                    }
                    
                    gv_ID.disabled=true;
                    
                    var divaadd=document.getElementById("divadd");
                    divadd.style.display ="table-cell";
                    fnusctrl_Clear();
                }

                    
            function fnFormatGrid()
                {
                        
                    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                    if(trimAll(hid_GridFormat.value)!="")
                        {
                            var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                            fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                        }
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fnload(1);
                        
                }
             
         function fnGeneral()
                {
                  
                }   
    function fnOpenPopUp(selindex)
        {
            fnElements();

            if(trimAll(txt_Date.value)=="")
                {
                    alert("Enter Valid StockOut Stockpoint Date");
                    return false;
                }
            window.open("../Search/GN_StockOut_Search.aspx?DtNm=SessSOSP&ModIndex=0&Dt="+txt_Date.value);
        }          