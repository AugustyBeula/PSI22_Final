  var OleDbTypeVarChar=200;
  var OleDbTypeChar=129;
  var OleDbTypeBoolean = 11;
  var   OleDbTypeInteger = 3;
  var  OleDbTypeDBDate= 133 ;
  var  OleDbTypeDate= 7 ;
  var  OleDbTypeNumeric= 131 ;
  var  OleDbTypeDBTimeStamp= 135 ;
  var OleDbTypeDBBinary=128;
  var OleDbTypeCurrency=6;
  var OleDbTypeBigInt=20;
  var OleDbTypeTinyInt=16;
  var  OleDbTypeSmallInt=2;
 var VOUCHERRELOAD =200;
 
 
  var Defaultdt="1/1/1900";
  var currencyFormat="2"  //2 Decimal places
  var ModeFlag=false;
  var RatePrecision=2;
  var arCtrlNm;
 
 
 
   //Ideatec 29-Jul-2008 Nathan
  var ChangedRate = "usrchange_rate";
  var CustomerRate = "customer_rate";
  var WithOutItemRate = "withoutbranch_rate";
  var ItemRate = "txtbox_color";
  
  var ChangedRateCtrl = "usrchange_ratectrl";
  var CustomerRateCtrl = "customer_ratectrl";
  var WithOutItemRateCtrl = "withoutbranch_ratectrl";
  var ItemRateCtrl = "txtbox";
  
  var ChangedRateCtrl_Bold = "usrchange_ratectrl_bold";
  var CustomerRateCtrl_Bold = "customer_ratectrl_bold";
  var WithOutItemRateCtrl_Bold = "withoutbranch_ratectrl_bold";
  var ItemRateCtrl_Bold = "txtbox_bold";
  //Ideatec 29-Jul-2008 Nathan  
  
  
  
//  var StrRate="99999.99";
//  var StrQty="9999999.99";
  
  var ua = window.navigator.userAgent;
  var msie = ua.indexOf("MSIE");

function fnIsValidNumber(Val)
    {
         if(isNaN(Val))
            return false;
         else
            return true;
     }         
     
  function fnRestrictSplCharsold()
   {
//   for (i=0;i<document.forms[0].length;i++) {
// alert(document.forms[0].elements[i].type);
//    }
//   var bolFlag=false;
//       for (i=0;i<arCtrlNm.length-1;i++)
//       {
//          var strVal =document.getElementById(arCtrlNm[i]).value;
//          var strreg= /~|#|\$|\\|&|\^/ ;
//          var RegPat = new RegExp(strreg);
//            if(RegPat.test(strVal))
//                bolFlag=true;
//       }
//        if(bolFlag==true)
//            {
//              alert("Remove Special Characters $,#,~,&,^,\\");
//              return false;
//            }     
//        else
//            return true;

       var bolFlag=false;
       for (i = 0; i < document.forms.aspnetForm.length; i++)
       {
         if(document.forms[0].elements[i].type=="text" || document.forms[0].elements[i].type=="textarea")
         {
              var strVal =document.getElementById(document.forms[0].elements[i].name).value;
              //var strreg= /~|#|\$|\\|&|\^/ ;
            var strreg= /~|#|\$|\\|\^/ ;
              var RegPat = new RegExp(strreg);
                if(RegPat.test(strVal))
                    bolFlag=true;
          }
       }
        if(bolFlag==true)
            {
              //alert("Remove Special Characters $,#,~,&,^,\\");
                alert("Remove Special Characters $,#,~,^,\\");
              return false;
            }     
        else
            return true;
    }
    

  function fnRestrictSplChars() {
      var bolFlag = false;
      for (i = 0; i < document.forms[0].length; i++) {
          if (bolFlag == true)
              break;
          if (document.forms[0].elements[i].type == "text" || document.forms[0].elements[i].type == "textarea") {
              var strVal = document.forms[0].elements[i].value;
              var iSplChars = "$#~^\\";
              if (strVal != "") {
                  for (var intI = 0; intI < strVal.length; intI++) {
                      if (iSplChars.indexOf(strVal.charAt(intI)) != -1) {
                          bolFlag = true;
                          break;
                      }
                  }
              }
          }
      }

      if (bolFlag == true) {
          alert("Remove Special Characters $,#,~,^,\\");
          return false;
      }
      else
          return true;
  }

//   function fnTruncateDecimal(textbox)
//   {
//  
//    if (textbox.value!="")
//    {
//        var fx = parseFloat(textbox.value);
//       // textbox.value= fx.toFixed(2);
//    }
//    else
//    {
//        textbox.value="0.00"
//    }
//    }  
    
    function fnTruncateDecimal(textbox)
  {
  
    if (trimAll(textbox.value)=="" || trimAll(textbox.value)=="." )
    {
        textbox.value="0.00"
    }
  
  }


    
    function fnreplacezero(textbox)   
    {
        if(textbox!=null)
        if ( parseFloat(textbox.value)==0)
        textbox.value=""
    
    }
  
    
  function fnCallWS(strWSNm,strparam,WSFnNm,retFnNm)
  {
     fnstring=strWSNm+"."+ WSFnNm+"('" + strparam + "',"+ retFnNm+ ",ErrorHandler,TimeOutHandler)";
 //   fnstring=fnservice()+'.fnAdd("'+CallWebMethod(DbMethodType)+ '",fnInsert,ErrorHandler,TimeOutHandler)';
 //alert(fnstring);
 
       if(fnstring!="")
        eval(fnstring);
  }
  
   function fnCallWSParam(strWSNm,strparam,WSFnNm,retFnNm)
  {
     fnstring=strWSNm+"."+ WSFnNm+"(" + strparam + ","+ retFnNm+ ",ErrorHandler,TimeOutHandler)";
 //   fnstring=fnservice()+'.fnAdd("'+CallWebMethod(DbMethodType)+ '",fnInsert,ErrorHandler,TimeOutHandler)';
 //alert(fnstring);
 
       if(fnstring!="")
        eval(fnstring);
  }
  
  function custRound(x,places) {
            if(trimAll(x)!='')
            {
           
         //   if(x.indexOf(".")!=-1)
    
                var num =  parseFloat(x);
           //     alert(num);
               var result = num.toFixed(parseInt(places));
               if (isNaN(result))
               return 0.00 ; 
               else
               return result;
     }
               else
               return 0.00;
}
  
function PrecessKeyNumSlash( textBox, textEvent )
            {
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {
                   //alert("Null code");
                   code = textEvent.keyCode;//IE 4 Method
                  // alert(code);
               }

            //alert("Got It data=" + code +" value="+textBox.value + chr(code));
            if( (code >= 47 && code <= 57) || (code == 8))
               {
              // textBox.value=textBox.value  + chr(code);
                   return true;
               }
               else
               return false;
            }   
       
//function fnDateFrommdmyTomdy(strdt)
//{
//  var ardt =strdt.split("/");
//  //alert(ardt[1] + "/" + ardt[0] + "/" + ardt[2].substring(0,4));
//  return  (ardt[1] + "/" + ardt[0] + "/" + ardt[2].substring(0,4));
//}         
                
             
                

  function fnRetMonthlDt(monthNm)
  {
  
  monthNm= monthNm.toLowerCase();
 // alert(monthNm);
  switch (monthNm)
  {
    case "jan": { tempnm="01"; break }
    case "feb": { tempnm="02"; break }
    case "mar":{ tempnm="03"; break }
    case "apr":{ tempnm="04"; break }
    case "may":{ tempnm="05"; break }
    case "jun":{ tempnm="06"; break }
    case "jul":{ tempnm="07"; break }
    case "aug":{ tempnm="08"; break }
    case "sep":{ tempnm="09"; break }
    case "oct":{ tempnm="10"; break }
    case "nov":{ tempnm="11"; break }
    case "dec":{ tempnm="12"; break }
    default : return "-1";
     
  }
   return   tempnm ;
  }     
          
          
function validateDate(fld) { 
    var RegExPattern = /^((((0?[1-9]|[12]\d|3[01])[\.\-\/](0?[13578]|1[02])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|[12]\d|30)[\.\-\/](0?[13456789]|1[012])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|1\d|2[0-8])[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|(29[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))|(((0[1-9]|[12]\d|3[01])(0[13578]|1[02])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|[12]\d|30)(0[13456789]|1[012])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|1\d|2[0-8])02((1[6-9]|[2-9]\d)?\d{2}))|(2902((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00))))$/;
    var errorMessage = 'Please enter valid date as month, day, and four digit year.\nYou may use a slash, hyphen or period to separate the values.\nThe date must be a real date. 30/2/2000 would not be accepted.\nFormay dd/mm/yyyy.';
    if ((fld.match(RegExPattern)) && (fld!='')) {
   // alert("success");
        return true;
    } else {
  //  alert("failure");
        return false;
    } 
}   

function fn_FirstCharUpperCase(strData)
{
    var x, y;
    if(strData.length>1)
    {
        x = strData.substring(0, 1);
        y = strData.substring(1, strData.length);
        x = x.toUpperCase();
        y = y.toLowerCase();
        return x+y; 
    }
 //   alert(strData);
    return strData;
}


  function validateDateddMMMyyyy(fld) { 
  
 
   var ardt=fld.split("-");
   if(ardt.length!=3)
   return false;
   if(isNaN(ardt[0])==true)
   return false;
   if(isNaN(ardt[2])==true)
   return false;
   if(isNaN(ardt[1])==false)
   return false;
   var strmnth=fn_FirstCharUpperCase(ardt[1]);
  // alert(strmnth);
     strmnth=fnRetMonthlDt(strmnth);
    if(strmnth=="-1")
    return false;
  
   dt =  ardt[0]+"/"+strmnth+"/"+ardt[2] ;
   //alert(dt);
  dt=trimAll(dt);
  var retval=validateDate(dt)
  //alert(retval);
    return retval;
  
  }               
function fnNewLineChar(strdata)
{
strdata = strdata.replace(/\n/g,"<br/>").replace(/\r/g,"");
return strdata;
}

//"4$R$0~5$X$1~8$R$1"

  function fnFormatIdeaGrid(gvId,strData,UomScale)
        {
            var strItem =strData.split("~");
            gv_ID=document.getElementById(gvId);
             if (gv_ID!=null) 
              {         
               for(ii=0;ii<strItem.length;ii++)
               { 
                var strItemFinal =strItem[ii].split("$");
                  if(strItemFinal[1]=="R")
                  {
                      for(i=1;i<gv_ID.rows.length;i++)
                       {
                          if(strItemFinal[2]=="0")
                          {
                               if(i<gv_ID.rows.length-1)
                                gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText=custRound(gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText,currencyFormat);
                          }
                          else
                               gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText=custRound(gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText,currencyFormat);
                       } //end for
                   } //end if
                 else
                   {
                     for(i=1;i<gv_ID.rows.length;i++)
                       {
                          if(strItemFinal[2]=="0")
                          {
                               if(i<gv_ID.rows.length-1)
                                gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText=custRound(gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText,UomScale);
                          }
                          else
                               gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText=custRound(gv_ID.rows[i].cells[parseInt(strItemFinal[0])].innerText,UomScale);
                       }  
                   
                   } //end if
                   
                   
               } //end for
             } //end if
        
        }
//function fnDateFrommdmyTomdy(strdt)
//{
//  var ardt =strdt.split("-");
//  return  (ardt[1] + "/" + ardt[0] + "/" + ardt[2].substring(0,4));
//}



function fnDateFrommdmyTomdy(strdt)
{
  var ardt =strdt.split("/");
  //alert(ardt[1] + "/" + ardt[0] + "/" + ardt[2].substring(0,4));
  return  (ardt[1] + "/" + ardt[0] + "/" + ardt[2].substring(0,4));
}

      function fnDeleteAlert()
  {
       if(Confirm("Are u Sure To Delete?"))
       return true;
       else
       return false;
  } 
  
  
     function postBackHiddenField(hiddenFieldID) {
               
               var hiddenField = $get(hiddenFieldID);
               if (hiddenField) {
                hiddenField.value = (new Date()).getTime();
                __doPostBack(hiddenFieldID,'');
           }
         }
  
   

    function GetLocalTimeOffset()
    {
        var rightNow = new Date();
        var date1 = new Date(rightNow.getFullYear(), 0, 1, 0, 0, 0, 0);
     
        var temp = date1.toGMTString();
        var date2 = new Date(temp.substring(0, temp.lastIndexOf(" ")-1));
      
        var hoursDiffStdTime = (date1 - date2) / (1000 * 60  * 60);
        //   alert("test");
        if (msie > 0) {
            var hid = document.getElementById("ctrlLogin_hidoffset");
            hid.value = hoursDiffStdTime;
        }
        else {
            document.getElementById("ctrlLogin_hidoffset").value = hoursDiffStdTime;
        }
        //document.Form1.ctrlLogin_hidoffset.value=hoursDiffStdTime;
      
        //document.Form1.ctrlLogin_hidoffset.value=0.0;
        //   alert("tset" + document.Form1.ctrlLogin_hidoffset.value);
    }
      
 
  
  function fnRetLocalDt()
  {
  temp =new Date();
  tempmn=""
  switch (temp.getMonth())
  {
    case 0: { tempnm="Jan"; break }
    case 1: { tempnm="Feb"; break }
    case 2:{ tempnm="Mar"; break }
    case 3:{ tempnm="Apr"; break }
    case 4:{ tempnm="May"; break }
    case 5:{ tempnm="Jun"; break }
    case 6:{ tempnm="Jul"; break }
    case 7:{ tempnm="Aug"; break }
    case 8:{ tempnm="Sep"; break }
    case 9:{ tempnm="Oct"; break }
    case 10:{ tempnm="Nov"; break }
    case 11:{ tempnm="Dec"; break }
  
     
  }
   return (temp.getDate() + "-" + tempnm+ "-"+temp.getYear());
  }
  
  function fnStringCompare(str1,str2)
  {
      if(trimAll(str1)==trimAll(str2))
            return 1;
      else
            return 0;
              
  }
  
  function fnRetTodayDtmmddyyyy()
  {
  temp =new Date();
  tempmn=""
  switch (temp.getMonth())
  {
    case 0: { tempnm="01"; break }
    case 1: { tempnm="02"; break }
    case 2:{ tempnm="03"; break }
    case 3:{ tempnm="04"; break }
    case 4:{ tempnm="05"; break }
    case 5:{ tempnm="06"; break }
    case 6:{ tempnm="07"; break }
    case 7:{ tempnm="08"; break }
    case 8:{ tempnm="09"; break }
    case 9:{ tempnm="10"; break }
    case 10:{ tempnm="11"; break }
    case 11:{ tempnm="12"; break }
  
     
  }
 
 if(parseInt(temp.getDate())<9)
 dt ="0" +temp.getDate();
 else
 dt=temp.getDate();
 
   return  (tempnm+ "/" +dt + "/"+temp.getYear());
  }
  
  
 function fnReturnDtddmmmyyyy_mmddyyy(strdt)
 {
 
  var tempdt =strdt.substring(0,strdt.indexOf("-"));
  var tempmn=strdt.substring(strdt.indexOf('-')+1,strdt.indexOf('-')+4);
  var tempyear=strdt.substring(strdt.lastIndexOf('-')+1,strdt.length);
  
  switch (tempmn)
  {
    case "Jan": { tempnm="00"; break }
    case "Feb": { tempnm="01"; break }
    case "Mar": { tempnm="02"; break }
    case "Apr": { tempnm="03"; break }
    case "May":{ tempnm="04"; break }
    case "Jun":{ tempnm="05"; break }
    case "Jul":{ tempnm="06"; break }
    case "Aug":{ tempnm="07"; break }
    case "Sep":{ tempnm="08"; break }
    case "Oct":{ tempnm="09"; break }
    case "Nov":{ tempnm="10"; break }
    case "Dec":{ tempnm="11"; break }
  
     
  }
   //return (tempnm + "/" + tempdt+ "/"+tempyear);
   return new Date(tempyear,tempnm, tempdt);
 
 }
 function fnCompareDt(firstdt,seconddt)
  {
  //firstdt,seconddt
  //alert(fnReturnDtddmmmyyyy_mmddyyy());
//      var strdt=fnRetTodayDtmmddyyyy();
//    alert(firstdt);
//      alert(seconddt);
var dt1=new Date(firstdt);
var dt2=new Date(seconddt);
//    dt1=getDateObject(firstdt,"/");
//       dt2=getDateObject(seconddt,"/");
dt1=fnReturnDtddmmmyyyy_mmddyyy(firstdt);
dt2=fnReturnDtddmmmyyyy_mmddyyy(seconddt);
//     alert(dt1);
//      alert(dt2);
  if(firstdt==seconddt)
       {
     //  alert("equal");
       
       return 0;
       }
   if(dt1>dt2)
        {
 	  //  alert("dt1 is greater than dt2");
 	    
 	    return 1;
 	   }
  if(dt1<dt2)
     {
     //  alert("dt1 is less than dt2")
      return 2;
      }
     
}

 
function getDateObject(dateString,dateSeperator)
{
	//This function return a date object after accepting 
	//a date string ans dateseparator as arguments
	var curValue=dateString;
	var sepChar=dateSeperator;
	var curPos=0;
	var cDate,cMonth,cYear;

	//extract day portion
	curPos=dateString.indexOf(sepChar);
	cDate=dateString.substring(0,curPos);
	
	//extract month portion				
	endPos=dateString.indexOf(sepChar,curPos+1);		
	cMonth=dateString.substring(curPos+1,endPos);

	//extract year portion				
	curPos=endPos;
	endPos=curPos+5;			
	cYear=curValue.substring(curPos+1,endPos);
	
	//Create Date Object
	dtObject=new Date(cYear,cMonth,cDate);	
	return dtObject;
}


   function fnSearchVeh()
            {
 
	    	window.open("TN_VehSearch.aspx","","menubar=no;height=500;width=500");
    }
    function fnReplace(strparam)
    {
      strparam= strparam.replace('"','\"');
     //strparam= strparam.replace("'","''");
     return strparam;
    }
     
function fn2Decimal(inputno){

 var anum=/^\d{0,7}\.?\d{1,2}$/
   if (anum.test(inputno))
   {
        return(true);
        }
    else 
    {
       return(false);
    }
    
}

function fnNDecimalRate(inputno){

 var anum=/^\d{0,4}\.?\d{1,2}$/
   if (anum.test(inputno))
   {
        return(true);
        }
    else 
    {
       return(false);
    }
}

function fnNDecimalQty(inputno){

 var anum=/^\d{0,6}\.?\d{1,2}$/
   if (anum.test(inputno))
   {
        return(true);
        }
    else 
    {
       return(false);
    }
}
function fn2Decimal_2(inputno){

 var anum=/^\d{0,2}\.?\d{1,2}$/
   if (anum.test(inputno))
        return(true);
    else 
    return(false);
    
}

function fn2Decimal_3(inputno){

 var anum=/^\d{0,3}\.?\d{1,2}$/
   if (anum.test(inputno))
        return(true);
    else 
    return(false);
    
}

function fn2Decimal_4(inputno){

 var anum=/^\d{0,4}\.?\d{1,2}$/
   if (anum.test(inputno))
        return(true);
    else 
    return(false);
    
}
   
function PrecessKeyDecimal( textBox, textEvent )
            {
         
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {
                   code = textEvent.keyCode;//IE 4 Method
               }
//   if(isNaN(textBox.value+ String.fromCharCode(code))==true)
//    return false;
              if(code == 46)
               {
                    var val = textBox.value
                    if(trimAll(val)!="")
                    {
                    if(val.indexOf(".")!=-1)
                    return false;
                    }
                    else
                      return false;
                                   
               }
 
            //alert("Got It data=" + code +" value="+textBox.value + chr(code));
            if( (code >= 48 && code <= 57) || (code == 46))
               {
              // textBox.value=textBox.value  + chr(code);
                   return true;
               }
               else
               return false;
            }
  function PrecessKeyNumeric( textBox, textEvent )
            {
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {
                   //alert("Null code");
                   code = textEvent.keyCode;//IE 4 Method
                  // alert(code);
               }

            //alert("Got It data=" + code +" value="+textBox.value + chr(code));
            if( (code >= 48 && code <= 57) )//|| (code == 8))
               {
              // textBox.value=textBox.value  + chr(code);
                   return true;
               }
               else
               return false;
            }
function PrecessKeyAlfaNumeric( textBox, textEvent )
            {
               var code = textEvent.which; // Netscape Method
               if (code == null)
               {
                   //alert("Null code");
                   code = textEvent.keyCode;//IE 4 Method
                  // alert(code);
               }

            //alert("Got It data=" + code +" value="+textBox.value + chr(code));
            if( (code >= 48 && code <= 57) )//|| (code == 8))
               {
              // textBox.value=textBox.value  + chr(code);
                   return true;
               }
               else
               return false;
}

  function fnDisErr( strdesc ,lretval ,  strmsgf  , strmsgs ,lblMsg  )
        {     
     
                if (lretval == -1) 
                  {
                    lblMsg.innerText = "Error During " + strmsgf ;
                    return;
                  }
                if (lretval >= 1)  
                {
                      lblMsg.innerText =  strdesc + " " + strmsgs + " Successfully";
                       fnclear();
                       return;
                 }
                 if (lretval.startsWith("-100"))  
                 {
                    lblMsg.innerText = strdesc + " " + "- Duplication";
                        return;
                 }
                 else
                lblMsg.innerText = strdesc + " " + "-" +strmsgs;
                    
                    
//                if (lretval == -100)  
//                    lblMsg.innerText = strdesc + " " + "- Duplication";
           
        }
        function fnDelDisErr(strdesc,lretval,strmsgf,strmsgs ,lblMsg  )
          {               
          
                if (lretval == -1) 
                    lblMsg.innerText = "Error During "  + strmsgf;
                if (lretval >= 1) 
                {
                   lblMsg.innerText = strdesc + " " + strmsgs + " Successfully";
                   fnclear();
                   }
                if (lretval == -100)  
                    lblMsg.innerText = strdesc + " " + "- " + " Already Referred ";
             }
            function fnDelErr(strdesc,lblMsg  )
            {
               lblMsg.innerText = strdesc + " " + "- " + " Already Referred ";
            
            }   
             
            
function fnconcat(strparam,strdbtype,strval,strflag)
{
var rowdelimiter ="~";
var coldelimiter="$";
var sp="@";
if(strflag==1)
return (sp+strparam +coldelimiter +strdbtype +coldelimiter + strval +rowdelimiter);
else
return (sp+strparam +coldelimiter +strdbtype +coldelimiter + strval);
}


// DEFINE VARIABLES

// whitespace characters
var whitespace = " \t\n\r";


// Trim Functions
/****************************************************************/

function leftTrim(sString) 
	{
		while (sString.substring(0,1) == ' ')
			{
				sString = sString.substring(1, sString.length);
			}
		return sString;
	}

/****************************************************************/


function rightTrim(sString) 
	{
		while (sString.substring(sString.length-1, sString.length) == ' ')
			{
				sString = sString.substring(0,sString.length-1);
			}
		return sString;
	}

/****************************************************************/


function trimAll(sString)
  
	{
         
  		while (sString.substring(0,1) == ' ')
			{
				sString = sString.substring(1, sString.length);
			}

		while (sString.substring(sString.length-1, sString.length) == ' ')
			{
				sString = sString.substring(0,sString.length-1);
			}
		return sString;
	}
/****************************************************************/


  function isEmpty(sString)
      { return ((sString == null) || (sString.length == 0)) }



var whitespace = " \t\n\r";
/****************************************************************/


 function isWhitespace (s)
      {
           var i;

           // Is s empty?
           if (isEmpty(s)) return true;

           // Search through string's characters one by one
           // until we find a non-whitespace character.
           // When we do, return false; if we don't, return true.

           for (i = 0; i < s.length; i++)
           {
                // Check that current character isn't whitespace.
                var c = s.charAt(i);

                if (whitespace.indexOf(c) == -1) return false;
           }

           // All characters are whitespace.
           return true;
      }

      /****************************************************************/

      function ForceEntry(val, str) {
           var strInput = new String(val.value);

           if (isWhitespace(strInput)) {
                alert(str);
                return false;
           } else
                return true;

      }

      /****************************************************************/

      function ValidateRanking() {
           // This function ensures document.forms[0].nRanking.value >=1 && <= 10

           if (parseInt(document.forms[0].nRanking.value) >= 1 && parseInt(document.forms[0].nRanking.value) <=10)
                return true;
           else
                return false;
      }


      /****************************************************************/

// Call Back Feature

  function DoCallback(url, params)
    {
   		var pageUrl = url + "?callback=true&param=" + params;
		var xmlRequest = new ActiveXObject("Microsoft.XMLHTTP");
		xmlRequest.open("POST", pageUrl, false);
        xmlRequest.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
        xmlRequest.send(null);
        return xmlRequest;
    }
    
    
    /****************************************************************/

// PURPOSE:  Check to see if the string passed in is a valid time.
//	A valid time is defined as a string which is postfixed with either
//  "PM" or "AM".  Next it checks to see if there is a colon in the
//  string.  If there is, it makes sure that at least one digit preceeds
//  it and two proceed it.

	function IsTime(strTime)
	{
		var strTestTime = new String(strTime);
		strTestTime.toUpperCase();

		var bolTime = false;

		if (strTestTime.indexOf("PM",1) != -1 || strTestTime.indexOf("AM",1))
			bolTime = true;

		if (bolTime && strTestTime.indexOf(":",0) == 0)
			bolTime = false;

		var nColonPlace = strTestTime.indexOf(":",1);
		if (bolTime && ((parseInt(nColonPlace) + 5) < (strTestTime.length - 1) || (parseInt(nColonPlace) + 4) > (strTestTime.length - 1)))
			bolTime = false;


		return bolTime;
	}

/****************************************************************/

function replaceAll (s, fromStr, toStr)
{
	var new_s = s;
	for (i = 0; i < 100 && new_s.indexOf (fromStr) != -1; i++)
	{
		new_s = new_s.replace (fromStr, toStr);
	}
	return new_s;
}

/****************************************************************/

/* PURPOSE:  Since we are using the single tick mark as the
	string delimiter to construct our SQL queries, a string with
	a tick mark in it will cause a SQL error.  Therefore we replace
	all "'" with "''", which eliminates the possibility of a SQL error.
*/

function sqlSafe (s)
{
	var new_s = s;
	new_s = replaceAll (new_s, "'", "|");
	new_s = replaceAll (new_s, "|", "''");
	new_s = replaceAll (new_s, "\"", "|");
	new_s = replaceAll (new_s, "|", "''");
	return new_s;
}

/****************************************************************/

function makeSafe (i)
{
	i.value = sqlSafe (i.value);
}

/****************************************************************/

// Check whether string s is empty.

function isEmpty(s)
{   return ((s == null) || (s.length == 0))
}

/****************************************************************/

// Returns true if string s is empty or 
// whitespace characters only.

function isWhitespace (s)

{   var i;

    // Is s empty?
    if (isEmpty(s)) return true;

    // Search through string's characters one by one
    // until we find a non-whitespace character.
    // When we do, return false; if we don't, return true.

    for (i = 0; i < s.length; i++)
    {   
	// Check that current character isn't whitespace.
	var c = s.charAt(i);

	if (whitespace.indexOf(c) == -1) return false;
    }

    // All characters are whitespace.
    return true;
}

/****************************************************************/

// isEmail (STRING s [, BOOLEAN emptyOK])
// 
// Email address must be of form a@b.c ... in other words:
// * there must be at least one character before the @
// * there must be at least one character before and after the .
// * the characters @ and . are both required
//
// For explanation of optional argument emptyOK,
// see comments of function isInteger.

function isEmail (s)
{   if (isEmpty(s)) 
       if (isEmail.arguments.length == 1) return defaultEmptyOK;
       else return (isEmail.arguments[1] == true);
   
    // is s whitespace?
    if (isWhitespace(s)) return false;
    
    // there must be >= 1 character before @, so we
    // start looking at character position 1 
    // (i.e. second character)
    var i = 1;
    var sLength = s.length;

    // look for @
    while ((i < sLength) && (s.charAt(i) != "@"))
    { i++
    }

    if ((i >= sLength) || (s.charAt(i) != "@")) return false;
    else i += 2;

    // look for .
    while ((i < sLength) && (s.charAt(i) != "."))
    { i++
    }

    // there must be at least one character after the .
    if ((i >= sLength - 1) || (s.charAt(i) != ".")) return false;
    else return true;
}

/****************************************************************/

// Checks to see if a required field is blank.  If it is, a warning
// message is displayed...

function ForceEntry(objField, FieldName)
{
	var strField = new String(objField.value);
	if (isWhitespace(strField)) {
		alert("You need to enter information for " + FieldName);
		objField.focus();
		objField.select();
		return false;
	}

	return true;
}
		
/****************************************************************/

// Returns true if the string passed in is a valid number
//  (no alpha characters), else it displays an error message

function ForceNumber(objField, FieldName)
{
	var strField = new String(objField.value);
	
	if (isWhitespace(strField)) return true;

	var i = 0;

	for (i = 0; i < strField.length; i++)
		if (strField.charAt(i) < '0' || strField.charAt(i) > '9') {
			alert(FieldName + " must be a valid numeric entry.  Please do not use commas or dollar signs or any non-numeric symbols.");
			objField.focus();
			return false;
		}

	return true;
}

/****************************************************************/

// Returns true if the string passed in is a valid money
//  (no alpha characters except a decimal place), 
//   else it displays an error message

function ForceMoney(objField, FieldName)
{
	var strField = new String(objField.value);
	
	if (isWhitespace(strField)) return true;

	var i = 0;

	for (i = 0; i < strField.length; i++)
		if ((strField.charAt(i) < '0' || strField.charAt(i) > '9') && (strField.charAt(i) != '.')) {
			alert(FieldName + " must be a valid numeric entry.  Please do not use commas or dollar signs or any non-numeric symbols.");
			objField.focus();
			return false;
		}

	return true;
}


/****************************************************************/


/****************************************************************/

// Right trims the string...  Useful for SQL datatypes of CHAR

function RTrim(strTrim)
{
	var str = new String(strTrim);
	var i = 0;
	var c = "";
	var endpos = 0

	for (i = str.length; i >= 0 && endpos == 0; i = i - 1) {
		c = str.charAt(i);
		if (whitespace.indexOf(c) == -1)
			endpos = i;
	}

	return str.substring(0,endpos+1);
}

/****************************************************************/

/* PURPOSE:  Returns true if the string is a valid date number.
	A method is passed in (1 = month, 2 = day).  If the string is
	nonnumeric, false is passed back.  If the day in the date string
	is greater than 31, false is returned.  If the month is greater
	than 12, an error is returned.
*/

function isDateNumber(strNum,method)
{
	var str = new String(strNum);
	var i = 0;

	if (isNaN(parseInt(str)) || parseInt(str) < 0) return false;

	if (method == 2)
		if (parseInt(str) > 31)
			return false;
	if (method == 1)
		if (parseInt(str) > 12)
			return false;

	for (i = 0; i < str.length; i++)
		if (str.charAt(i) < '0' || str.charAt(i) > '9')
			return false;


	return true;
}

/****************************************************************/

// Displays an alert box with the passed in string...

function PromptErrorMsg(Field,strError)
{
	alert("You have entered an invalid date for " + strError + ".  Please make sure your date format is in M/D/Y format.");
	Field.focus();
}

/****************************************************************/

/* PURPOSE: Checks to see if the string is a valid date.  A valid
	date is defined as any of the following:

		MM/DD/YY, MM/DD/YYYY, M/D/YY, M/D/YYYY,
		MM-DD-YY, MM-DD-YYYY, M-D-YY, M-D-YYYY
*/

function ForceDate(strDate,strField)
{
	var str = new String(strDate.value);

	if (isWhitespace(str)) {
		return true;
		// if the field is empty, just return true...
	}

	var i = 0, count = str.length, j = 0;
	while ((str.charAt(i) != "/" && str.charAt(i) != "-") && i < count)
		i++;

	if (i == count || i > 2) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	var addOne = false;
	if (i == 2) addOne = true;

	if (!isDateNumber(str.substring(0,i),1)) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	j = i+1;
	i = 0;

	while ((str.charAt(i+j) != "/" && str.charAt(j+i) != "-") && i+j < count)
		i++;

	if (i+j == count || i > 2) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	if (!isDateNumber(str.substring(j,i+j),2)) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	j = i+3;
	i = 0;

	if (addOne) j++;

	while (i+j < count)
		i++;


	if (i != 2 && i != 4) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	if (!isDateNumber(str.substring(j,i+j),3)) {
		PromptErrorMsg(strDate,strField);
		return false;
	}

	return true;
}

/****************************************************************/

// This function determines if the string passed in is a valid
// US zip code.  It accepts either ##### or #####-####.  If the
// string is valid, it returns true, else false.

function isZipcode(strZip)
{
	var s = new String(strZip);

	if (s.length != 5 && s.length != 10)
		// inappropriate length
		return false;


	for (var i=0; i < s.length; i++)
		if ((s.charAt(i) < '0' || s.charAt(s) > '9') && s.charAt(i) != '-')
			return false;

	return true;
}

/****************************************************************/

// This function ensures that a field is less than or equal to the
// Length passed in.  You must call this function with the element
// name in your form (for example: "ForceLength(document.forms[0].txtElement)"
// as opposed to "ForceLength(document.forms[0].txtElement.value)"
// If the field's value is too large, an error message is displayed
// and false is returned, else true is returned.

function ForceLength(objField, nLength, strWarning)
{
	var strField = new String(objField.value);

	if (strField.length > nLength) {
		alert(strWarning);
		return false;
	} else
		return true;
}

function checknumber(){
var x=document.checknum.pnum.value
var anum=/(^\d+$)|(^\d+\.\d+$)/
if (anum.test(x))
testresult=true
else{
alert("Please input a valid number!")
testresult=false
}
return (testresult)
}

function isValidURL(url){ 
    var RegExp = /^(([\w]+:)?\/\/)?(([\d\w]|%[a-fA-f\d]{2,2})+(:([\d\w]|%[a-fA-f\d]{2,2})+)?@)?([\d\w][-\d\w]{0,253}[\d\w]\.)+[\w]{2,4}(:[\d]+)?(\/([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)*(\?(&?([-+_~.\d\w]|%[a-fA-f\d]{2,2})=?)*)?(#([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)?$/; 
    if(RegExp.test(url)){ 
        return true; 
    }else{ 
        return false; 
    } 
} 


function isValidURLNew(url) {
    var RegExp = /^(http[s]?:\/\/){0,1}(www\.){0,1}[a-zA-Z0-9\.\-]+\.[a-zA-Z]{2,5}[\.]{0,1}/;
    if (RegExp.test(url)) {
        return true;
    } else {
        return false;
    }
}

//Nathan 19-Apr-2011
function ValidWebAddress(incomingString)
{    
var companyUrl = incomingString;     
var RegExp = /^(([\w]+:)?\/\/)?(([\d\w]|%[a-fA-f\d]{2,2})+(:([\d\w]|%[a-fA-f\d]{2,2})+)?@)?([\d\w][-\d\w]{0,253}[\d\w]\.)+[\w]{2,4}(:[\d]+)?(\/([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)*(\?(&?([-+_~.\d\w]|%[a-fA-f\d]{2,2})=?)*)?(#([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)?$/;     
if(RegExp.test(companyUrl))    
{         
return true;    
}    
else    
{         
return false;    
} 
}

//Nathan 19-Apr-2011


////function PrecessKeyNumericDecimal( textBox, textEvent )
////{

////    var code = textEvent.which; // Netscape Method
////    if (code == null)
////    {
////        code = textEvent.keyCode;//IE 4 Method
////    }
////    if(code == 46)
////    {
////        var val = textBox.value
////        if(trimAll(val)!="")
////        {
////            if(val.indexOf(".")!=-1)
////                return false;
////        }
////        else
////            return false;

////    }

////    if( (code >= 48 && code <= 57) || (code == 46) || (code==45))
////    {
////        return true;
////    }
////    else
////        return false;
////}


//RVS Sathish   --- 19-May-2011
function PrecessKeyOperatorsNumeric( textBox, textEvent )
{
    var code = textEvent.which; // Netscape Method
    if (code == null)
    {
       //alert("Null code");
       code = textEvent.keyCode;//IE 4 Method
      // alert(code);
    }

    //alert("Got It data=" + code +" value="+textBox.value + chr(code));
    if( (code >= 47 && code <= 57) )//|| (code == 8))
    {
    // textBox.value=textBox.value  + chr(code);
        return true;
    }
    else
        return false;
}
//RVS Sathish   --- 19-May-2011

//RVS Sathish   --- 25-Aug-2011
//function ProcessKeyAlfaNumericNew( textBox, textEvent )
//{
//    var code = textEvent.which; // Netscape Method
//    if (code == null)
//    {
//       //alert("Null code");
//       code = textEvent.keyCode;//IE 4 Method
//      // alert(code);
//    }

//    //alert("Got It data=" + code +" value="+textBox.value + chr(code));
//    if( (code >= 47 && code <= 57) || (code >= 97 && code <= 122) )// || (code == 8))
//    {
//    // textBox.value=textBox.value  + chr(code);
//        return true;
//    }
//    
//    
//    else
//        return false;
//}
//RVS Sathish   --- 25-Aug-2011


//RVS Sathish   --- 21-Jan-2011

function PrecessKeyNumericDecimal( textBox, textEvent )
{

    var code = textEvent.which; // Netscape Method
    if (code == null)
    {
        code = textEvent.keyCode;//IE 4 Method
    }
    if(code == 46)
    {
        var val = textBox.value
        if(trimAll(val)!="")
        {
            if(val.indexOf(".")!=-1)
                return false;
        }
        else
            return false;

    }

    if( (code >= 48 && code <= 57) || (code == 46) || (code==45))
    {
        return true;
    }
    else
        return false;
}

//Double Click Add Button 05-Nov-2014
function fnGridBtnCtrl(flag, pageCtrlStr) {
    if (flag == false) {
        GridBtnAdd = document.getElementById(pageCtrlStr + "GridView_btnAdd");
        if (GridBtnAdd != null)
            GridBtnAdd.style.display = "none";

        GridBtnUpdate = document.getElementById(pageCtrlStr + "GridView_btnUpdate");
        if (GridBtnUpdate != null)
            GridBtnUpdate.style.display = "none";
    }
    else if (flag == true) {
        GridBtnAdd = document.getElementById(pageCtrlStr + "GridView_btnAdd");
        if (GridBtnAdd != null)
            GridBtnAdd.style.display = "table-cell";

        GridBtnUpdate = document.getElementById(pageCtrlStr + "GridView_btnUpdate");
        if (GridBtnUpdate != null)
            GridBtnUpdate.style.display = "table-cell";
    }
}

function ProcessKeyAlfaNumericNew( textBox, textEvent )
{
    var code = textEvent.which; // Netscape Method
    if (code == null)
    {
       //alert("Null code");
       code = textEvent.keyCode;//IE 4 Method
      // alert(code);
    }

    //alert("Got It data=" + code +" value="+textBox.value + chr(code));
    if( (code >= 48 && code <= 57) || (code >= 97 && code <= 122) || (code >= 65 && code <= 90))// || (code == 8))
    {
    // textBox.value=textBox.value  + chr(code);
        return true;
    }
    
    
    else
        return false;
}

 function PrecessKeyAlfaNumerics(textBox, textEvent) {

           var code = textEvent.which; // Netscape Method
           if (code == null) {
               //alert("Null code");
               code = textEvent.keyCode; //IE 4 Method
               // alert(code);
           }

           //alert("Got It data=" + code +" value="+textBox.value + chr(code));
           if ((code >= 48 && code <= 122))//|| (code == 8))
           {
               // textBox.value=textBox.value  + chr(code);
               return true;
           }
           else
               return false;
       }