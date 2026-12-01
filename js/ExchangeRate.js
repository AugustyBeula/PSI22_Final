  var strService="ExchangeRateService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  //var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlsStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

var hid_GridFormat;
var hid_Year;
var hid_Date;
var hid_id;
var txtDate;
var btnDate;
var gv_ID;
var btnLoadList;
  
        function fnElements()
        {    
            hid_GridFormat=document.getElementById(pageCtrlBaseStr+"hid_GridFormat");
            hid_Year=document.getElementById(pageCtrlBaseStr+"hid_Year");
            hid_Date=document.getElementById(pageCtrlBaseStr+"hid_Date");
            hid_id=document.getElementById(pageCtrlBaseStr+"hid_id");
            txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
            btnDate=document.getElementById(pageCtrlBaseStr+"btnDate");
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            btnLoadList=document.getElementById(pageCtrlBaseStr+"btnLoadAll");
        }

             
        function fnLoadall()

        { 
            var strerrmsg="";
            fnElements();

            if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                    strerrmsg+="Exchange Rate Date should be Less than or Equal to Current Date\n";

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

            if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                    strerrmsg+="Exchange Rate Date should be Less than or Equal to Current Date\n";
                else
                {
                    var strErrdt=fnChkFinDate(txtDate.value,"Exchange Rate");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                }
                
                if(gv_ID!=null) 
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                        strerrmsg+="Exchange Rate Details \n";    

            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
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

            lblMsg=document.getElementById("lblmsg");
            lblMsg.innerText ="";

            fnElements();

            var strparam="";

            switch(methodType)
            {
                case "insert":
                    ModeFlag=true;
                    strparam = fnconcat("Date" , OleDbTypeDBDate ,txtDate.value,1);
                    return strparam;
                    break;

                case "update":
                    ModeFlag=true;
                    strparam = fnconcat("Date" , OleDbTypeDBDate ,txtDate.value,1);
                    return strparam;
                    break;

                case "delete":
                    ModeFlag=true;
                    // strparam = fnconcat("GeneralOutID" ,OleDbTypeBigInt,hid_id.value,0);
                    return strparam;
                    break;

                case "Search":
                    return "../Search/Search2005_NoSort.aspx?tgnm=sr_ExchangeRate";
                    break;
                    
                case "Report":
                    // window.open("../Reports/RP_PurchaseOrderReg.aspx");
                    break;
                    
                case "print":
                    // hid_po=document.getElementById(pageCtrlBaseStr+"hidpo");
                    // window.open("../Reports/RP_PurchaseOrder.aspx?PurOrderID="+hid_po.value);
                    break;

            }

        }
        
            
        function fnGeneral()
        {

        }
            
        function fnInsert(result)
        { 
            var  lblMsg=document.getElementById("lblmsg");

            if(result== -1  ||  result==-100)
            {
                fnDisErr("Exchange Rate", result, "Insertion", "Inserted",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Exchange Rate", result, "Insertion", "Inserted",lblMsg  );
                    fnctrlSetting();
                }
                else
                    lblMsg.innerText=result;
            }
        }
              

        function fnUpdate(result)
        {
            lblMsg=document.getElementById("lblmsg");

            if(result== -1  ||  result==-100)
            {
                fnDisErr("Exchange Rate", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Exchange Rate", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
                }
                else
                    lblMsg.innerText=result;
            }
        }

        function fnDelete(result)
        {
            lblMsg=document.getElementById("lblmsg");
            fnDelDisErr("Exchange Rate", result, "Deletion", "Deleted",lblMsg  );
        }

        function fnclear()
        {    

            fnElements();
            if(ModeFlag==false) 
            {

                hid_id.value="0";
                txtDate.value=hid_Date.value;
                if(btnLoadList!=null)
                btnLoadList.style.display="table-cell";
                fnclearCtrl();
                postBackHiddenField(pageCtrlBaseStr+"hid_SessionClear");
                ModeFlag=true;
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
                    gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                    gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                }
                gv_ID.disabled=true;
            }
            if(ModeFlag==true)
            {
                if(btnLoadList!=null)
                    btnLoadList.style.display="none";
            }
            fnusctrl_Clear();
        }

   
                
        function fnFormatGrid()
        {
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
            if(trimAll(hid_GridFormat.value)!="")
            {
                var strData =hid_GridFormat.value
            }
        }


        function fnOpenPopUp()
        {      
            var strerrmsg="";
            fnElements();

            if(trimAll(txtDate.value)=="")
                strerrmsg+="Date \n";

            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }

            //window.open("../Search/GN_CustItemRateSearch.aspx?DtNm=SessCustRate&DetailFieldNm=CustomerItemRateID&chkRQ=1&ModIndex=1&Dt="+txtDate.value+"&CID="+hid_CustomerID.value);
        }  