// JScript File

var strService="UOMService";
 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"_" + contentholder+"_";

var txt_UOM;
var comboBasic_UOM;
var txt_Precision;
var txt_BUom1;
var txt_BUom2;
var txthi_txtid;
var hidid;
function fnservice()
            {
                return strService;
            }
            

function fnElements()
            {
                
    txt_UOM = document.getElementById(ctrlstr + "txtUOM");
    comboBasic_UOM = document.getElementById(ctrlstr + "comboBasicUOM");
    txt_Precision = document.getElementById(ctrlstr + "txtPrecision");
    txt_BUom1 = document.getElementById(ctrlstr + "txtBUom1");
    txt_BUom2 = document.getElementById(ctrlstr + "txtBUom2");
    hidid = document.getElementById(ctrlstr + "hid_id");
                

                
            }


        
            function fnMakeFormat()
            {
             var strFmt;
             var lngCnt;
             var intloop;
             var txt_Precision=document.getElementById(ctrlstr+"txtPrecision");
             var lbl_Temp=document.getElementById(ctrlstr+"lblTemp");
             intloop=txt_Precision.value;
           if (trimAll(txt_Precision.value)=="")
              {
                strFmt = "9";
              }
              else
              {
                strFmt = "9.";
              }
              
             for(lngCnt=0;lngCnt<txt_Precision.value;lngCnt++)
              {
                  strFmt = strFmt + "9";
              }
                lbl_Temp.innerText=strFmt;
                    
            }
            
function fntxtBUom2Changed()
            {
    
    fnElements();
  if(trimAll(txt_BUom1.value)=="")
  {
      txt_BUom2.value="0";
  }
  else
  {
      if (txt_BUom1.value == "0")
          txt_BUom2.value = "0"
      else
          txt_BUom2.value = (1 / txt_BUom1.value);
      
  }
  }
  
  function fntxtBUom1Changed()
{
      
    fnElements();

  if(trimAll(txt_BUom2.value)=="")
  {
      txt_BUom1.value="0";
  }
  else
  {
      if (txt_BUom2.value == "0")
          txt_BUom1.value = "0"
      else
          txt_BUom1.value=(1 /txt_BUom2.value);
  }
}
            
function fnUomChange()
{
 
  lbl_RadioUm1=document.getElementById(ctrlstr+"lblRadioUm1");
  lbl_Radiobuom1=document.getElementById(ctrlstr+"lblRadiobuom1");
  lbl_RadioBUm2=document.getElementById(ctrlstr+"lblRadioBUm2");
  lbl_RadioUom2=document.getElementById(ctrlstr+"lblRadioUom2");
  txt_UOM=document.getElementById(ctrlstr+"txtUOM");
  comboBasic_UOM=document.getElementById(ctrlstr+"comboBasicUOM");
   txt_BUom1=document.getElementById(ctrlstr+"txtBUom1");
    lbl_RadioUm1.innerText ="";
    lbl_Radiobuom1.innerText="";
   lbl_RadioUom2.innerText ="";
    lbl_RadioBUm2.innerText="";
   lbl_RadioUm1.innerText ="1 "  + txt_UOM.value;  
   lbl_Radiobuom1.innerText =  comboBasic_UOM.options[comboBasic_UOM.selectedIndex].text ;
   lbl_RadioUom2.innerText= txt_UOM.value;
    lbl_RadioBUm2.innerText= "1 " +comboBasic_UOM.options[comboBasic_UOM.selectedIndex].text;

  
}


        
            
        
        function fnvalidate()
            {
                var strerrmsg="";
                if(fnRestrictSplChars()==false)
                  return false;
                fnElements();
                    
                var lblMsg=document.getElementById("lblmsg");
                lblMsg.innerText = "";

                if (txt_BUom1.value == "")
                    txt_BUom1.value = "0"

                if (txt_BUom2.value == "")
                    txt_BUom2.value = "0"

                if (txt_Precision.value == "")
                    txt_Precision.value = "0"

                    if(trimAll(txt_UOM.value)=="") 
                        strerrmsg+="UOM Name\n";
                    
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
                 
                var strparam=""

            switch(methodType)
                
                {                       
                
                         case "insert":
                               
                               ModeFlag=true;
                               strparam=fnconcat("uname" , OleDbTypeVarChar  , trimAll(txt_UOM.value),1);
                               //strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , comboBasic_UOM.value, 1);
                               if(comboBasic_UOM.value=="-1")
                                strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , "0", 1);
                               else
                                strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , comboBasic_UOM.value, 1); 
                               strparam += fnconcat("Scale" , OleDbTypeInteger  , txt_Precision.value,1);
                               strparam += fnconcat("Ratio" , OleDbTypeNumeric  , txt_BUom1.value,1);
                               strparam += fnconcat("BasicRatio" , OleDbTypeNumeric  , txt_BUom2.value,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);


                               return strparam;
                               break;
                              
                         case "update":
                               ModeFlag=true;
                               strparam = fnconcat("UOMID" , OleDbTypeInteger , hidid.value, 1);
                               strparam +=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txt_UOM.value),1);
                               //strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , comboBasic_UOM.value, 1);
                               if(comboBasic_UOM.value=="-1")
                                strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , "0", 1);
                               else
                                strparam += fnconcat("BasicUOMID" , OleDbTypeInteger , comboBasic_UOM.value, 1); 
                               strparam += fnconcat("Scale" , OleDbTypeInteger  , txt_Precision.value,1);
                               strparam += fnconcat("Ratio" , OleDbTypeNumeric  , txt_BUom1.value,1);
                               strparam += fnconcat("BasicRatio" , OleDbTypeNumeric  , txt_BUom2.value,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                               strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                               
                               return strparam;
                               break;
                            
                        case "delete":
                              
                              ModeFlag=true; 
                              strparam = fnconcat("UOMID" , OleDbTypeInteger  ,hidid.value,0);
                                                          
                               return strparam;
                               break;
                             
                        case "Search":
                              return "../Search/Search2005.aspx?tgnm=sr_UOM";
                               break;
                               
                        case "Report":
                             window.open("../Reports/RP_UOM.aspx");
                              break;
                }
        
            }
            
            
            
  function fnInsert(result)
            { 
            
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                   
                fnDisErr("Unit of Measurement:", result, "Duplication", "Duplication", lblMsg);
                    else
                  fnDisErr("Unit of Measurement", result, "Insertion", "Inserted", lblMsg);
                }
                else
                {
                    lblMsg.innerHTML ="Unit of Measurement Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                   
                    fnDisErr("Unit of Measurement:", result, "Duplication", "Duplication", lblMsg);
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Unit of Measurement", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }

            
            
            
            
//        function fnInsert(result)
//            { 
//                var lblMsg=document.getElementById("lblmsg");
//                fnDisErr("Unit of Measurement", result, "Insertion", "Inserted" ,lblMsg );
//            }

//        function fnUpdate(result)
//            {
//                var lblMsg=document.getElementById("lblmsg");
//                fnDisErr("Unit of Measurement", result, "Updation", "Updated",lblMsg  );
//            }

//        function fnDelete(result)
//            {
//                var lblMsg=document.getElementById("lblmsg");
//                fnDelDisErr("Unit of Measurement", result, "Deletion", "Deleted",lblMsg  );
//            }
       

        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Unit of Measurement", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Unit of Measurement",lblMsg);
            } 
    
        function fnclear()
            {
                fnElements();
                if(ModeFlag==false)
                  {
                txt_UOM.value="";
                comboBasic_UOM.value="-1";
                txt_Precision.value="0";
                txt_BUom1.value="0";
                txt_BUom2.value="0";
                fnusctrl_Clear();
                txt_UOM.focus();
                }
                  if(ModeFlag==true)
                 {
                 var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                 }
                
            }
            
            
            function fnFormatGrid()
            {

            fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                fnload(1);
            }