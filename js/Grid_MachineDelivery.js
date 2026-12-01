// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
  var txtJobNo;
  var txtJobNoid;
  var txtItemId;
  var txtMachine;
  var txtMachineid;
  var txtSerialNo;
  var txtMDDetailID;
  var lblMsg;
  var gv_ID;
  var txtMRNNo;
  var txtDelFlg;
  var Hid_PopUp;
  var txtMRNId;
  var txtMRNDate;
  var txtInvNo;
  var txtInvId;
  var txt_Date;
  var txtJobNoID;
 
  
 
 function fnGetGridElements()
         {
     
                    txtJobNo=document.getElementById(PageGridCtrl+"txt_JobNo_txtsearch");
                    txtJobNoID=document.getElementById(PageGridCtrl+"txt_JobNo_id");
                    txtJobNoid=document.getElementById(PageGridCtrl+"txt_JobNoid");
                    txtMachine=document.getElementById(PageGridCtrl+"txt_Machine");
                    txtMachineid=document.getElementById(PageGridCtrl+"txt_Machineid");
                    txtSerialNo=document.getElementById(PageGridCtrl+"txt_SerialNo");
                    txtMDDetailID=document.getElementById(PageGridCtrl+"txt_MDDetailID");
                    txtMRNNo=document.getElementById(PageGridCtrl+"txt_MRNNo");
                    txtMRNId=document.getElementById(PageGridCtrl+"txt_MRNId");
                    txtMRNDate=document.getElementById(PageGridCtrl+"txt_MRNDate");
                    txtInvNo=document.getElementById(PageGridCtrl+"txt_InvNo");
                    txtInvId=document.getElementById(PageGridCtrl+"txt_InvId");
                    txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                   
              
          }
         function fnGridValidate()
            {
            
           
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, pageCtrlStr);
                    
                    if(trimAll(txtJobNoID.value)=="")
                      strerrmsg+="Job No\n";
                                 
                     if(trimAll(txtMachine.value)=="") 
                        strerrmsg+="Machine Name\n";
             
                     if(trimAll(txtSerialNo.value)=="") 
                        strerrmsg+="Serial No\n";
               
 
                       
                    if(strerrmsg!="")
                        {
                            //txtPartnumber.focus();
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStr);
                            return false;
                        }
                    else
                    {
                        return true;
                        
                        }
            }
        
        
        function fnChange()
        {
        
               var strerrmsg="";
               fnGetGridElements();
             
                             if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                           else
                           {
                           
                                return true;
                            }
        }
        
 
  
                 
                 function fnSelectItem()
                   {
                   
                      fnGetGridElements();
                      if(trimAll(txtJobNo.value)=="")
                        {  
                            alert("Enter Job Number");
                            return false;
                        }
             
                   //     postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
                        var Itemcode = new Array();
//                        var strtxt=txtJobNo.value;
//                        Itemcode = strtxt.split("/");
//                        txtJobNo.value = Itemcode[0];    
                
                        strParam=fnconcat("Jobid" , OleDbTypeInteger  ,txtJobNoID.value,0);
                 
                        fnCallWS("MachineDeliveryService",strParam,"fn_GetMachineDelivery","fn_MachineDet")
                     }
                     
                         
                  function fn_MachineDet(result)
                  {
                   fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
               
                 if (stritems.length !=0)
                    {
                    txtJobNoid.value = stritems[0];
                    txtMachine.value = stritems[1];
                    txtMachineid.value = stritems[2];
                    txtSerialNo.value = stritems[3];
                    txtMRNNo.value = stritems[4];
                    txtMRNId.value = stritems[5];
                    txtMRNDate.value = stritems[6];
                    txtInvNo.value = stritems[7];
                    txtInvId.value = stritems[8];
                   // fnreplacezero(txtRate);
               
                    }
                  }
                  
                  
                     
                     



    function fn_ValidateJobNo()
      {
       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
        return true;
    }
      
      }
 
 
 
   function fnFormatGrid()
        {
        
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
            var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData=hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
                }
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fnload(1);
              
      }
  
  
  
   