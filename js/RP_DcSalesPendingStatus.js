var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

 function OnBtnToggleCustomWindowClick(s, e) {
            if (grdv_DCSalePending.IsCustomizationWindowVisible())
                grdv_DCSalePending.HideCustomizationWindow();
            else
                grdv_DCSalePending.ShowCustomizationWindow();
            UpdateBtnToggleCustomWindowText();
        }
        function UpdateBtnToggleCustomWindowText() {
            var text = grdv_DCSalePending.IsCustomizationWindowVisible() ? "Hide" : "Show";
            text += "Customization Window";
            btnToggleCustomWindow.SetText(text);
        }
          function OnCustomizationWindowCloseUp(s, e) 
     {
            UpdateBtnToggleCustomWindowText();
        }
        function fnCustomizationWindowClear(){
                grdv_DCSalePending.HideCustomizationWindow();
                UpdateBtnToggleCustomWindowText();
                }
                
 
          function fnelement()
{
    txtDate = document.getElementById(pageCtrlStr+"txtDate");
       hidFinStartDate = document.getElementById(pageCtrlStr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr+"hidFinEndDate");
    hidCurDate = document.getElementById(pageCtrlStr+"hidCurDate");
    }
                         
function fnValidate()
{
    fnCustomizationWindowClear();
    fnelement();
    var strerrmsg ="";
    if(fnCompareDt(txtDate.value,hidCurDate.value)==1)
       {
         strerrmsg+="As On Date should be Less than or Equal to Current Date\n";
       }
     if(strerrmsg!="")
         {
         alert("Enter Valid Data for\n" +strerrmsg);
         return false;
         }
        else
              return true;
}
 
          