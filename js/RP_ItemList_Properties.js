// JScript File


var PageContent="IdeatecTransaction_ContentPlaceHolder1_";
function RequestHandlerload()
{

}

function fnGeneral()
{
}
function fnload()
{
 
var hidLoad=document.getElementById(PageContent+"hidLoad");

    postBackHiddenField(PageContent+"hidLoad");
//document.getElementById('btnTriggersUpdate').click();
}
//function fnPropertyGroup()
//{
//    var ddlPropertyGroup = document.getElementById(PageContent+"ddlPropertyGrp");
//    var hidPropGroup=document.getElementById(PageContent+"hidPropertyGroup");
//    
//    hidPropGroup.value = ddlPropertyGroup.value;
//    postBackHiddenField(PageContent+"hidFillGrid");
//    
//}
function OnClick(s, e, index){  
 var hidRow=document.getElementById(PageContent+"hidRow");
    hidRow.value=index;
   var gridSelectRowIndex = index; 
    
   var row = gvwItems.GetRow(gridSelectRowIndex);  
   var cellValue = row.cells[9].innerHTML;  
}
