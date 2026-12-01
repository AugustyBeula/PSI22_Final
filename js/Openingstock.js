  var strService="OpeningST";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_"+ "GV_IdeaGrid_ctl01_";
  var pageGridStr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtuom;
  var txtuomid;
  var Item_OpenStockID;
  var txtOpeningStock;
  var dd_Branch;
  var dd_OpenStock;
  var lblMsg;
  var grdload;
  var gv_ID;
  var Hid_ChangeIndex;
  var hid_year;
  var hid_date;
  var btn_item;
  var txtUOMScale;
  
  function fnOpenPopUp()
  {
     fnElements();
     strerrmsg="";
    if(dd_Branch.value=="-1")
      strerrmsg="Branch\n";
    
     if(dd_Branch.value!="-1")
     if(dd_OpenStock.value=="-1")
     strerrmsg+="Opening Stock\n";  
       
                                                      
           if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        else
            window.open("GN_ItemSearch.aspx?FormId=OpenStock&bid="+dd_Branch.value+"&sid="+dd_OpenStock.value);

  }
 function fnElements()
         {
                txtPartnumber=document.getElementById(ctrlstr+"txt_Partnumber");
                txtItem=document.getElementById(ctrlstr+"txt_Item");
                txtItemId=document.getElementById(ctrlstr+"txt_ItemId");
                txtuom=document.getElementById(ctrlstr+"txt_uom");
                dd_Branch=document.getElementById(ctrlBasestr+"ddBranch");
                dd_OpenStock=document.getElementById(ctrlBasestr+"ddOpenStock");
                Hid_ChangeIndex=document.getElementById(ctrlBasestr+"HidChangeIndex"); 
                gv_ID=document.getElementById(pageGridStr+"GV_IdeaGrid");
                Item_OpenStockID=document.getElementById(ctrlstr+"ItemOpenStockID");
                txtOpeningStock=document.getElementById(ctrlstr+"txt_OpeningStock");
                hid_year=document.getElementById(ctrlBasestr+"hidyear");
                hid_date=document.getElementById(ctrlBasestr+"Hiddate");
                btn_item=document.getElementById(ctrlstr+"btn_Item");
                txtUOMScale=document.getElementById(ctrlstr+"txt_UOMScale");
          }
          
          function fnvalidate()
          {
                 
                var strerrmsg="";
                fnElements();

                if(dd_Branch.value=="-1")
                strerrmsg+="Branch\n";

                if(dd_Branch.value!="-1")
                if(dd_OpenStock.value=="-1")
                strerrmsg+="Stock Point\n";

                if (gv_ID==null)
                strerrmsg+="Add atleast one Item Detail\n";

                if(strerrmsg!="")
                {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
                }
                else   

                return true;
                }
          
         function fnGridValidate()
            {
         
                var strerrmsg="";
                fnElements();

                if(trimAll(txtPartnumber.value)=="") 
                strerrmsg+="Part Number\n";

                if(trimAll(txtItem.value)=="") 
                strerrmsg+="Item \n";

                if(trimAll(txtPartnumber.value)!="") 
                if(trimAll(txtOpeningStock.value)=="") 
                strerrmsg+="Opening Stock\n";


                if(parseFloat(txtOpeningStock.value)!=0)
                txtOpeningStock.value=custRound(txtOpeningStock.value,txtUOMScale.value);     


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
          fnElements();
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
        
                              return strparam;
                               break;
                              
                        case "update":
   
                                strparam=fnconcat("branchid" , OleDbTypeInteger  , dd_Branch.value,1);
                                strparam += fnconcat("Description" , OleDbTypeInteger , dd_OpenStock.value, 1);
                                strparam += fnconcat("PDate" , OleDbTypeDBDate , hid_date.value, 1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  ,hid_year.value,1);
                                strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0); 
                          
                               return strparam;
                               break;
                      
                        case "delete":

                               return strparam;
                               break;
                         
                          case "Search":

                               break;
                               
                          case "view":
                                
 
                               return strparam;
                               break;
                          case "clear":
                              strparam="";
                              return strparam;                 
                               break;
                          case "Report":
                             window.open("../Reports/RP_OPeningStockStatement.aspx?RepType=OPSTOCK");
                              break;
                      }
        
            }
            
            
            
            function fnFormatGrid()
            {
            }
        function fnInsert(result)
          { 
          
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Opening Stock:", 1, "Insertion", "Inserted" ,lblMsg );
              fnclear();
              
              
          }

        function fnUpdate(result)
          {
         
            var lblMsg=document.getElementById("lblmsg");
            fnDisErr("Opening Stock:", 1, "Insertion & Updation", "Inserted & Updated" ,lblMsg );
          }

        function fnDelete(result)
          {
      
              var lblMsg=document.getElementById("lblMsg");
              if(result!="-1")
              fnDisErr("Opening Stock:", 1, "Deletion", "Deleted" ,lblMsg );
              else
              fnDisErr("Opening Stock", "Deletion", "Deleted" ,lblMsg );
          }
        
             function fnclear()
           {
                 fnElements();
                 
                if(ModeFlag==false)
              {
                 
                    dd_OpenStock.value="-1";
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                    ModeFlag=true;
                 }
                if(ModeFlag==true)
                {
                for(i=0;i<gv_ID.rows.length;i++)
                {
                gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                }
                gv_ID.disabled=true;



                var  GridBtnAdd =document.getElementById( pageGridStr + "GridView_btnAdd");
                if(GridBtnAdd!=null)
                GridBtnAdd.style.display="none";

                var GridBtnUpdate =document.getElementById( pageGridStr + "GridView_btnUpdate");
                if(GridBtnUpdate!=null)
                GridBtnUpdate.style.display="none";

                var GridBtnClear=document.getElementById( pageGridStr + "btnClear");
                if(GridBtnClear!=null)
                GridBtnClear.style.display="none";
                 
                 
        
                ModeFlag=false;
                }
             }            
                  
              
               function fnBranchStockValidate()
            {
         
                     var strerrmsg="";
                     fnElements();
                    
                     if(dd_Branch.value=="-1")
                       strerrmsg+="Branch\n";
                    
                    if(dd_Branch.value!="-1")
                    if(dd_OpenStock.value=="-1")
                       strerrmsg+="Stock Point\n";             
                     
                    
                                                                   
                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
                
                function fnView(result)
                {
                  
             
                }
                       
                       
       
          function fnGeneral()
         {
            fnload(1);
            fnElements();
       
        }         
                 
                function fnSelectItem()
                   {

                      if(fnBranchStockValidate())
                      {
                      if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
                       Hid_ChangeIndex.value="1";
                       postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                      return true;
                      }

                  }
                  
      
                    function fn_BranchChange()
                    {
                        fnElements();
                        if(dd_Branch.value!="-1")
                        {
                            Hid_ChangeIndex.value="2";
                           postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                            return true;

                        }
                      return false;
                    }
  
      

                    function fn_StockPointChange(flag)
                    {

                    fnElements();


                    if (flag==4)
                    {
                    if(fnBranchStockValidate()==false)
                    return false;
                    }
                    Hid_ChangeIndex.value=flag;
                    postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                    return true;

                    }
