
// JScript File
  var strService="PhysicalST";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
 
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var pageGridStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  //var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";  
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtuom;
  var Item_OpenStockID;
  var txtPhysical;
  var ddp_Branch;
  var ddp_PhyStock;
  var lblMsg;
  var grdload;
  var txt_Date;
  var Hid_ChangeIndex;
  var txtItemPhysicalStockID;
  var hid_year;
  var txtUOMScale;
  var hid_Date;
  var ModeF="";
  var hid_div;
  var div_dt;
  var txt_PartNumberID;
  var btnLoadList;
  var btn_Item;
  var txt_BranchID;
  var txt_StockPointID;


//        function fn_ItemPopup()
//        {
//            var strerrmsg="";
//            fnElements();
//            
//            if(ddp_Branch.value=="-1")
//                strerrmsg+="Branch\n";
//                
//            if(ddp_Branch.value!="-1")
//                if(ddp_PhyStock.value=="-1")
//                    strerrmsg+="Stock Point\n";             
//                    
//            if(strerrmsg!="")
//            {
//                alert("Enter Valid Data for.\n" +strerrmsg);
//                return false;
//            }
//            else
//                window.open("../Search/GN_PhysicalStockItem.aspx?DtNm=SessPS&DetailFieldNm=SessPSID&chkRQ=0&ModIndex=1&Dt="+txt_Date.value+"&branchid="+ddp_Branch.value+"&SPid="+ddp_PhyStock.value+"&dtFieldNm="+"Physicalstock");
//        }
 
        function fnElements()
  {
           
            txtPartnumber = document.getElementById(ctrlstr + "txt_PartNumber_txtsearch");
            txt_PartNumberID = document.getElementById(ctrlstr + "txt_PartNumber_id");
            txtItem = document.getElementById(ctrlstr + "txt_Item");
            txtPhysical = document.getElementById(ctrlstr + "txt_Physical");
            txtItemId = document.getElementById(ctrlstr + "txt_Itemid");
            txtuom = document.getElementById(ctrlstr + "txt_uom");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            ddp_Branch=document.getElementById(ctrlBasestr+"ddpBranch");
            ddp_PhyStock = document.getElementById(ctrlBasestr + "ddpPhyStock");
            
            txt_Date = document.getElementById(ctrlBasestr + "txtreqdt");
            Hid_ChangeIndex = document.getElementById(ctrlBasestr + "HidChangeIndex");
            txtItemPhysicalStockID = document.getElementById(ctrlstr + "txt_ItemphysicalStockID");
            hid_year = document.getElementById(ctrlBasestr + "hidyear");
            hid_Date = document.getElementById(ctrlBasestr + "hidDate");
            txtUOMScale=document.getElementById(ctrlstr+"txt_UOMScale");
            hid_div = document.getElementById(ctrlBasestr + "hiddiv");
            div_dt = document.getElementById(ctrlBasestr + "divdt");
            btnLoadList = document.getElementById(ctrlBasestr + "btnLoadList");
            btn_Item = document.getElementById(ctrlstr + "btn_Item");
            txt_BranchID = document.getElementById(ctrlstr + "txt_BranchID");
            txt_StockPointID = document.getElementById(ctrlstr + "txt_StockPointID");
            hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");

        }
          
        function fnvalidate()
        {
            var strerrmsg="";
            fnElements();
            if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                strerrmsg+="Physical Stock Date should be Less than or Equal to Current Date\n";
                else
                    {
                        var strErrdt=fnChkFinDate(txt_Date.value,"Physical Stock");
                        if(strErrdt!="1")
                         strerrmsg +=strErrdt;
                    }
                
            if(trimAll(ddp_PhyStock.value)=="-1")
                strerrmsg+="Stock Point\n";
                
            if(gv_ID.rows.length<=1 || gv_ID==null )
                strerrmsg+="Item Details\n";
                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else   
                return true;
        }
          

        function fnChange()
        {
            var strerrmsg="";
            fnElements();
            if(fnIsValidNumber(txtPhysical.value)==false)
            txtPhysical.value="";

//            if(trimAll(txtPhysical.value) < "0") 
//            strerrmsg+="Physical Stock Should be Greater than or Equal to 0 \n";

            if(strerrmsg!="")
            {
                fnreplacezero(txtPhysical);
                if(fnIsValidNumber(txtPhysical.value)==false)
                    txtPhysical.value="";
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            if(strerrmsg=="")
            {
                txtPhysical.value=custRound(txtPhysical.value,txtUOMScale.value);
                //fnreplacezero(txtPhysical);
//                if(fnIsValidNumber(txtPhysical.value)==false)
//                    txtPhysical.value="";
                return true;
            }
        }
        
        function fnGridValidate()
        {
            var strerrmsg="";
            fnElements();
            fnGridBtnCtrl(false, pageCtrlStr);
//            fnreplacezero(txtPhysical);
//            if(fnIsValidNumber(txtPhysical.value)==false)
//                txtPhysical.value="";
                    
            if(trimAll(txt_PartNumberID.value)=="") 
                strerrmsg+="Part Number\n";
                
            if(trimAll(txtItem.value)=="") 
                strerrmsg+="Item \n";
                
            if(trimAll(txt_PartNumberID.value)!="") 
                if(trimAll(txtPhysical.value)=="")
                strerrmsg+="Phy Stock\n";
                
            if(parseFloat(txtPhysical.value)>=0)
                txtPhysical.value=custRound(txtPhysical.value,txtUOMScale.value);
                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStr);
                return false;
            }
            else
                return true;
        }
        
        function fnservice()
        {
            return strService;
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

                    return strparam ;
                break;
                
                case "update":
                    ModeFlag=true;
                    strparam=fnconcat("PDate" , OleDbTypeVarChar  , txt_Date.value,1);
                    strparam += fnconcat("BranchID" , OleDbTypeVarChar , ddp_Branch.value, 1);
                    strparam += fnconcat("StockPointID" , OleDbTypeVarChar , ddp_PhyStock.value, 1);
                    strparam += fnconcat("Year" , OleDbTypeInteger  ,hid_year.value,1);
                    strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0); 
                    return strparam + "^" + hidSessionId.value;
                break;
                
                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("BranchID" , OleDbTypeVarChar , ddp_Branch.value, 1);
                    strparam += fnconcat("StockPointID" , OleDbTypeVarChar , ddp_PhyStock.value, 1);
                    strparam +=fnconcat("PDate" , OleDbTypeVarChar  , txt_Date.value,0);
                    return strparam ;
                break;
                
                case "Search":
                    return "../Search/Search2005_NoSort.aspx?tgnm=sr_PhysicalStock";
                break;
                
                case "view":
                    return strparam;
                break;
                
                case "clear":
                    
                    return hidSessionId.value;;
                break;
            }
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

        function fnGeneral()
        {

        }
            
        function fnInsert(result)
        {
           
            var lblMsg=document.getElementById("lblmsg");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result==1)
            {
            fnDisErr("Physcial Stock:",result, "Insertion", "Inserted" ,lblMsg );
            fnclear();
            }
            else
            {
            var divaadd=document.getElementById("divadd");
            divadd.style.display ="table-cell";
            fnDisErr("Physcial Stock:",result, "Insertion", "Inserted" ,lblMsg );
            fnclear();
            }
        }

        function fnUpdate(result)
        {
            
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result==1)
            {
            var lblMsg=document.getElementById("lblmsg");
            fnDisErr("Physcial Stock:",result, "Insertion & Updation", "Inserted & Updated" ,lblMsg );
            }
            else
            {
            var divamod=document.getElementById("divmod");
            divamod.style.display="table-cell";
            var lblMsg=document.getElementById("lblmsg");
                //fnDisErr("Physcial Stock:",result, "Insertion & Updation", "Inserted & Updated" ,lblMsg );
            lblMsg.innerText = result;
            }
        }

        function fnDelete(result)
        {
           
            var lblMsg=document.getElementById("lblmsg");
            if(result!="-1")
                fnDisErr("Physcial Stock:",result, "Deletion", "Deleted" ,lblMsg );
            else
                fnDelDisErr("Physcial Stock", "Deletion", "Deleted",lblMsg  );
        }

        function fnclear()
        {
            
            fnElements();
           
            if(ModeFlag==false)
            {
                txt_Date.value = hid_Date.value;
                div_dt.style.display = "table-cell";
          //      ddp_PhyStock.value="-1";
                //ddp_Branch.value="-1";
                ddp_PhyStock.disabled=false;
                if(btnLoadList!=null)
//                btnLoadList.style.display="table-cell";
                    postBackHiddenField(ctrlBasestr + "hidSessclr");
                postBackHiddenField(ctrlBasestr + "hidSTkclr");
            }
            
            if(ModeFlag==true)
                {
                for(i=0;i<gv_ID.rows.length;i++)
                {
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
                }
                gv_ID.disabled=true;
                
                var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                    GridBtnAdd.style.display="none";
                    
                var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";
                    
                var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                if(GridBtnClear!=null)
                    GridBtnClear.style.display="none";
                    
                ddp_PhyStock.disabled=true;
                //btnLoadList.style.display="none";
                //btn_Item.style.display="none";
                ModeFlag=false;
            }
        }        
            
        function fnView(result)
        {
        }
                 
        function fnSelectItem(selIndex)
        {
            var strerrmsg="";
            fnElements();
            if(selIndex==1)
                {
            if(ddp_Branch.value=="-1")
                strerrmsg+="Branch\n";
                
            if(ddp_Branch.value!="-1")
                if(ddp_PhyStock.value=="-1")
                strerrmsg+="Stock Point\n";  
                
            if(trimAll(txtPartnumber.value)=="")
                strerrmsg+="Part Number \n";
                
            if(strerrmsg!="")
            {
                txtPartnumber.value="";
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            var Itemcode = new Array();
            var strtxt=txtPartnumber.value;
            Itemcode = strtxt.split(",");
            txtPartnumber.value = Itemcode[0];                            
            var strParam="";
            strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,Itemcode[0],1);
            strParam +=fnconcat("StockPointid" , OleDbTypeInteger  ,ddp_PhyStock.value,1);
            strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
            fnCallWS("PhysicalST",strParam,"GetItemData",fndirectresult)   
            }
        }
        
        function fndirectresult(result)
        {
            fnElements();
            var stritemdet = result;
            var stritems = stritemdet.split("^");

            if (stritems.length !=0)
            {
            fnTruncateDecimal(txtPhysical);
           
            txt_BranchID.value=stritems[0];
            txtItem.value=stritems[1];
            txtItemId.value=stritems[2];
            txtuom.value=stritems[3];;
            txtPhysical.value=custRound(stritems[4],stritems[6]);  
            txtItemPhysicalStockID.value=stritems[5];
            txtUOMScale.value=stritems[6];
            txt_StockPointID.value=ddp_PhyStock.value;
            fnTruncateDecimal(txtPhysical);
            fnreplacezero(txtPhysical);
            }
        }
            
        function fnclearCtrl()
        {
            txtPartnumber.value="";
            txt_PartNumberID.value="";
            txtItem.value="";
            txtItemId.value="0";
            txtuom.value="";
            txtPhysical.value="";
            txtItemPhysicalStockID.value="0";
        }
        
        function fnvalidatepartnumber()
        {
            var strerrmsg="";
            fnElements();
            if(ddp_Branch.value=="-1")
                strerrmsg+="Branch\n";

            if(ddp_Branch.value!="-1")
                if(ddp_PhyStock.value=="-1")
                    strerrmsg+="Stock Point\n"; 
                    
            if(strerrmsg!="")
            {
            txtPartnumber.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            ddp_PhyStock.focus();
            return false;
            }
            return true;
        }
        
        function fnOpenPopUp()
            {      
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                return false;
                
                txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
                ddp_Branch=document.getElementById(pageCtrlBaseStr+"ddpBranch");
                ddp_PhyStock=document.getElementById(pageCtrlBaseStr+"ddpPhyStock");
                                
                if (ddp_Branch.value=="-1")
                    strerrmsg+="Branch\n";

                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n";

                if(ddp_Branch.value!="-1")
                    if(ddp_PhyStock.value=="-1")
                        strerrmsg+="Stock Point\n"; 
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    window.open("../Search/GN_PhysicalStockItemSearch.aspx?DtNm=SessSP&DetailFieldNm=ItemPhysicalStockID&chkRQ=1&ModIndex=1&Dt="+txt_Date.value+"&StockPointID="+ddp_PhyStock.value);
            return true;
            }  
            
            function fngridClear()
            {
                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length > 1)
                    {
                        postBackHiddenField(ctrlBasestr+"hidSessclr");
                        fnclearCtrl();
                    }
                }
            }
            
           