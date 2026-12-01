// JScript File
 
  var strService="DespatchAdvice";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  
  var txt_hidCurrentDt;
  var txt_hidSaleID;
  var txt_Customer;
  var txt_InvoiceDate;
  var usrctrlInvoiceNo;
  var usrctrlInvoiceNoID;
  var txt_DespatchRefNo;
  var txt_DespatchDate;
  var txt_DespatchThru;
  var txt_empid;
  
    function fnservice()
    {    
        return strService;
    }

    function fnElements()
    {    
        txt_hidaleID = document.getElementById(pageCtrlBaseStr + "hidSaleID");
        txt_hidCurrentDt = document.getElementById(pageCtrlBaseStr + "hidCurrentDt");
        txt_empid = document.getElementById(pageCtrlBaseStr + "hidempid");
        txt_Customer = document.getElementById(pageCtrlBaseStr + "txtCustomer");
        txt_InvoiceDate = document.getElementById(pageCtrlBaseStr + "txtDate");
        txt_DespatchRefNo = document.getElementById(pageCtrlBaseStr + "txtDespatchRefNo");
        txt_DespatchDate = document.getElementById(pageCtrlBaseStr + "txtDespatchDate");
        txt_DespatchThru = document.getElementById(pageCtrlBaseStr + "txtDespatchThru");
        usrctrlInvoiceNo = document.getElementById(pageCtrlBaseStr + "usrctrlInvoiceNo_txtsearch");
        usrctrlInvoiceNoID=document.getElementById(pageCtrlBaseStr+"usrctrlInvoiceNo_id");
    }
  
    function fnFormatGrid()
    {
        fnload(1);
    }
    
    function fnGeneral()
    {

    }

    function fninvoicenoselected()
    {
        fnElements();
        txt_hidSaleID.value=usrctrlInvoiceNoID.value
        fnCallWS("DespatchAdvice",txt_hidSaleID.value,"fnCustomer",fn_Cust)
    }

                         
    function fn_Cust(result)
    {
        fnElements();
        var stritemdet = result;
        var stritems = stritemdet.split("^");
        if (stritems.length !=0)
        {
            txt_Customer.value=stritems[0];
            txt_InvoiceDate.value=stritems[1];
        }
    }
    
    
    function fnvalidate()
    {
        
         fnElements();
        
          var strerrmsg="";
          if(trimAll(usrctrlInvoiceNoID.value)=="") 
          strerrmsg+="Invoice No\n";
          if(trimAll(txt_DespatchRefNo.value)=="") 
          strerrmsg+="Despatch Reference\n";
          if(trimAll(txt_DespatchDate.value)=="") 
          strerrmsg+="Despatch Date\n";
          if(trimAll(txt_DespatchThru.value)=="") 
          strerrmsg+="Despatch Thru\n";
          
          if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
                    
          if(trimAll(txt_InvoiceDate.value)!="" && trimAll(txt_DespatchDate.value)!="" ) 
          if(fnCompareDt(txt_InvoiceDate.value,txt_DespatchDate.value)==1)
            strerrmsg+="Despatch Date should be greater than or Equal to Invoice Date\n";

          var strErrdt=fnChkFinDate(txt_DespatchDate.value,"Despatch Advice");
          if(strErrdt!="1")
          strerrmsg +=strErrdt;
                                               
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
                                                       
                 fnElements();
                                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                               ModeFlag=true;
                               strparam = fnconcat("DespatchDate" , OleDbTypeDBDate  ,  trimAll(txt_DespatchDate.value),1);
                               strparam += fnconcat("DespatchThrough" , OleDbTypeVarChar  , trimAll(txt_DespatchThru.value),1);
                               strparam += fnconcat("DespatchRefNo" , OleDbTypeVarChar  ,trimAll(txt_DespatchRefNo.value),1);
                               strparam += fnconcat("SaleID" , OleDbTypeInteger  , txt_hidSaleID.value,1);
                               strparam += fnconcat("UpdatedDt" , OleDbTypeDBDate  , txt_hidCurrentDt.value,1);
                               strparam += fnconcat("UpdatedBy" , OleDbTypeInteger  , txt_empid.value,0);
                               return strparam;
                               break;  
                                                       
                        case "update":
                        
                               ModeFlag=true;
                               strparam = fnconcat("DespatchDate" , OleDbTypeDBDate  ,  trimAll(txt_DespatchDate.value),1);
                               strparam += fnconcat("DespatchThrough" , OleDbTypeVarChar  , trimAll(txt_DespatchThru.value),1);
                               strparam += fnconcat("DespatchRefNo" , OleDbTypeVarChar  ,trimAll(txt_DespatchRefNo.value),1);
                               strparam += fnconcat("SaleID" , OleDbTypeInteger  , txt_hidSaleID.value,1);
                               strparam += fnconcat("UpdatedDt" , OleDbTypeDBDate  , txt_hidCurrentDt.value,1);
                               strparam += fnconcat("UpdatedBy" , OleDbTypeInteger  , txt_empid.value,0);
                               return strparam;
                               break;
                                                      
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_DespAdvice";//
                                   //return "../Search/Search2005INSTR.aspx?tgnm=sr_DespatchAdvice";
                               break;
                          case "view":
                               break;
                               
                          case "Report":
                               break;     
                      }
        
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
                  fnDisErr("Despatch Advice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                  else
                  fnDisErr("Despatch Advice ",result, "Insertion", "Inserted" ,lblMsg );
              }
              
              else
              {
                  
                  var mailmsg= result.split(":");
                  if(mailmsg[0]=="1")
                  {
                     var strMailMsg="";
                     if(mailmsg[1]=="1")
                      {
                         strMailMsg ="And mail has been sent.";
                      }
                      else
                      {
                         strMailMsg =" And problem in sending mail.";
                      }
                  
                      lblMsg.innerHTML ="Despatch Advice Successfully Saved." + " <br> " + strMailMsg;
                      fnclear();
                      fnAddctrlSetting();
                      fnPrintDisable();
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
              var lblMsg=document.getElementById("lblmsg");
              var divaadd=document.getElementById("divadd");
              var lblAlertMsg=document.getElementById("lblAlertMsg");
              if(lblAlertMsg!=null)
              lblAlertMsg.innerHTML="";
               
                if(result== -1  ||  result==-100)
              {
                  divadd.style.display ="table-cell";
                  if(result!="-1")
                  fnDisErr("Despatch Advice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                  else
                  fnDisErr("Despatch Advice ",result, "Insertion", "Inserted" ,lblMsg );
              }
              
              else
              {
                  
                  var mailmsg= result.split(":");
                  if(mailmsg[0]=="1")
                  {
                     var strMailMsg="";
                     if(mailmsg[1]=="1")
                      {
                         strMailMsg ="And mail has been sent.";
                      }
                      else
                      {
                         strMailMsg =" And problem in sending mail.";
                      }
                  
                      lblMsg.innerHTML ="Despatch Advice Successfully Saved." + " <br> " + strMailMsg;
                      fnclear();
                      fnAddctrlSetting();
                      fnPrintDisable();
                 }   
                 else
                 {
                 divadd.style.display ="table-cell";
                 lblMsg.innerText=result;
                 }
              }
             

           }


        function fnclear()
        {
            fnElements();
            if(ModeFlag==false)
            
            {
            
                txt_hidSaleID="";
                txt_Customer.value="";
                txt_InvoiceDate.value="";
                txt_DespatchRefNo.value="";
                txt_DespatchDate.value="";
                txt_DespatchThru.value="";
                document.getElementById(pageCtrlBaseStr+"usrctrlInvoiceNo_txtsearch").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlInvoiceNo_id").disabled=false;
                document.getElementById(pageCtrlBaseStr+"usrctrlInvoiceNo_lstitems").disabled=false;
                usrctrlInvoiceNoID=document.getElementById(pageCtrlBaseStr+"usrctrlInvoiceNo_id");
                usrctrlInvoiceNoID.value="";
                usrctrlInvoiceNo.value="";
                var divaadd=document.getElementById("divadd");
                divadd.style.display ="table-cell";
                var divamod=document.getElementById("divmod");
                divamod.style.display="none";
                fnPrintDisable();
                
            }
             
        }