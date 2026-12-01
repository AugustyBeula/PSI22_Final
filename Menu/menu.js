
//Contents for menu 1
var menu1=new Array()
//menu1[0]='<a href="../Masters/Item_Property.aspx">Item Property</a>'
//menu1[1]='<a href="../Masters/Item_Attribute.aspx">Item Attribute</a>'
//menu1[2]='<a href="../Masters/Company.aspx">Company</a>'
//menu1[3]='<a href="../Masters/Branch.aspx">Branch</a>'
//menu1[4]='<a href="../Masters/Customer.aspx">Customer</a>'
//menu1[5]='<a href="../Masters/Tax.aspx">Tax</a>'
//menu1[6]='<a href="../Masters/Machine_Group.aspx">Machine Group</a>'
//menu1[7]='<a href="../Masters/Machine_Modal.aspx">Machine Model</a>'
//menu1[8]='<a href="../Masters/Complaint.aspx">Complaint</a>'
//menu1[9]='<a href="../Masters/Service_Status.aspx">Service Status</a>'
//menu1[10]='<a href="../Masters/Executive.aspx">Executive</a>'
//menu1[11]='<a href="../Masters/Other_Charge.aspx">Other Charges</a>'
//menu1[12]='<a href="../Masters/UOM.aspx">UOM</a>'
//menu1[13]='<a href="../Masters/Item.aspx">Item</a>'
//menu1[14]='<a href="../Masters/Bank.aspx">Bank</a>'
//menu1[15]='<a href="../Masters/Country.aspx">Country</a>'
//menu1[16]='<a href="../Masters/Currency.aspx">Currency</a>'
//menu1[17]='<a href="../Masters/Ports.aspx">Ports</a>'
//menu1[18]='<a href="../Masters/Stock_Point.aspx">Stock Point</a>'
//menu1[19]='<a href="../Masters/Supplier.aspx">Supplier</a>'
//menu1[20]='<a href="../Masters/department.aspx">Department</a>'




//Contents for menu 2, and so on
var menu2=new Array()
//menu2[0]='<a href="../Maintenance/Physical_Stock.aspx">Physical Stock</a>'
menu2[1]='<a href="../Maintenance/TN_OpeningStock.aspx">Opening Stock</a>'
//menu2[2]='<a href="../Maintenance/Itempricing.aspx">Item Pricing</a>'

var menu3=new Array()
//menu3[0]='<a href="../General/GN_SupplierSearch.aspx?pathflag=1">Purchase Order</a>'
//menu3[1]='<a href="../Purchase/TN_DC_Purchase.aspx">DC Purchase</a>'
//menu3[2]='<a href="../Purchase/TN_Purchase_bill.aspx">Purchase Bill</a>'
menu3[3]='<a href="../Purchase/TN_Purchase_Receipt.aspx">Purchase Receipt</a>'
//menu3[4]='<a href="../General/GN_SupplierSearch.aspx?pathflag=2">DC Purchase Return</a>'
//menu3[5]='<a href="../Purchase/TN_Purchase_Return.aspx">Purchase Return</a>'



var menu4=new Array()
//menu4[0]='<a href="../sales/TN_Sales_WRT_Delivery.aspx">Sales Order WRT Delivery</a>'
//menu4[1]='<a href="../sales/TN_Sales_Delivery.aspx">Sales Delivery</a>'
//menu4[2]='<a href="../sales/TN_Bill_Delivery.aspx">Bill On Delivery</a>'
//menu4[3]='<a href="../sales/TN_Invoice.aspx">Invoice</a>'
 menu4[4]='<a href="../sales/TN_Proforma_Invoice.aspx">Proforma Invoice</a>'
//menu4[5]='<a href="../sales/TN_Sales_Return.aspx">Sales Return</a>'


var menu5=new Array()
//menu5[0]='<a href="#">Temp</a>'
//menu5[1]='<a href="#">Temp</a>'
//menu5[2]='<a href="#">Temp</a>'
//menu5[3]='<a href="#">Temp</a>'
//menu5[4]='<a href="#">Temp</a>'
//menu5[5]='<a href="#">Temp</a>'

var menu6=new Array()
//menu6[0]='<a href="../Reports/RP_Branch.aspx">Branch</a>'
//menu6[1]='<a href="../Reports/RP_Complaint.aspx">Complaint</a>'
//menu6[2]='<a href="../Reports/RP_Customer.aspx">Customer</a>'
//menu6[3]='<a href="../Reports/RP_Executive.aspx">Executive</a>'
//menu6[4]='<a href="../Reports/RP_MachineGroup.aspx">Machine Group</a>'
//menu6[5]='<a href="../Reports/RP_MachineModal.aspx">Machine Model</a>'
//menu6[6]='<a href="../Reports/RP_OtherCharge.aspx">Other Charges</a>'
//menu6[7]='<a href="../Reports/RP_ServiceStatus.aspx">ServiceStatus</a>'
//menu6[8]='<a href="../Reports/RP_StockPoint.aspx">StockPoint</a>'
//menu6[9]='<a href="../Reports/RP_Tax.aspx">Tax</a>'
//menu6[10]='<a href="../Reports/RP_UOM.aspx">UOM</a>'
//menu6[11]='<a href="../General/pageunderconstruction.aspx">Item Property</a>'
//menu6[12]='<a href="../General/pageunderconstruction.aspx">Item Attribute</a>'
//menu6[13]='<a href="../General/pageunderconstruction.aspx">Item</a>'
//menu6[14]='<a href="../Reports/RP_Country.aspx">Country</a>'
//menu6[15]='<a href="../Reports/RP_Bank.aspx">Bank</a>'
//menu6[16]='<a href="../Reports/RP_Ports.aspx">Ports</a>'
//menu6[17]='<a href="../Reports/RP_Currency.aspx">Currency</a>'


var menu7=new Array()
menu7[0]='<a href="../admin/User_Group.aspx">User Group</a>'
menu7[1]='<a href="../admin/AM_Group_ExeAssign.aspx">Group-Executive Assign</a>'
menu7[2]='<a href="../admin/AM_Module_Rights.aspx">Group Rights</a>'
menu7[3]='<a href="../admin/AM_User_rights.aspx">Executive Rights</a>'
menu7[4]='<a href="../admin/AM_Change_Pwd.aspx">User Group</a>'

var menu7=new Array()
menu7[0]='<a href="../admin/AM_Change_Pwd.aspx">Change Password</a>'
menu7[1]='<a href="../admin/AM_Group_ExeAssign.aspx">Executive - Group Assign</a>'
menu7[2]='<a href="../admin/UserGroupRights.aspx">Group Rights</a>'
menu7[3]='<a href="../admin/AM_User_rights.aspx">User Rights</a>'
menu7[4]='<a href="../admin/User_Group.aspx">User Group</a>'
		
var menuwidth='165px' //default menu width
var menubgcolor='lightyellow'  //menu bgcolor
var disappeardelay=250  //menu disappear speed onMouseout (in miliseconds)
var hidemenu_onclick="yes" //hide menu when user clicks within menu?

/////No further editting needed

var ie4=document.all
var ns6=document.getElementById&&!document.all

if (ie4||ns6)
document.write('<div id="dropmenudiv"  style="z-Index:1;visibility:hidden;width:'+menuwidth+';background-color:'+menubgcolor+'" onMouseover="clearhidemenu()" onMouseout="donehide(event)"></div>')

function getposOffset(what, offsettype){
var totaloffset=(offsettype=="left")? what.offsetLeft : what.offsetTop;
var parentEl=what.offsetParent;
while (parentEl!=null){
totaloffset=(offsettype=="left")? totaloffset+parentEl.offsetLeft : totaloffset+parentEl.offsetTop;
parentEl=parentEl.offsetParent;
}
return totaloffset;
}


function showhide(obj, e, visible, hidden, menuwidth){
if (ie4||ns6)
dropmenuobj.style.left=dropmenuobj.style.top="-500px"
if (menuwidth!=""){
dropmenuobj.widthobj=dropmenuobj.style
dropmenuobj.widthobj.width=menuwidth
}
if (e.type=="click" && obj.visibility==hidden || e.type=="mouseover")
obj.visibility=visible
else if (e.type=="click")
obj.visibility=hidden
}

function iecompattest(){
return (document.compatMode && document.compatMode!="BackCompat")? document.documentElement : document.body
}

function clearbrowseredge(obj, whichedge){
var edgeoffset=0
if (whichedge=="rightedge"){
var windowedge=ie4 && !window.opera? iecompattest().scrollLeft+iecompattest().clientWidth-15 : window.pageXOffset+window.innerWidth-15
dropmenuobj.contentmeasure=dropmenuobj.offsetWidth
if (windowedge-dropmenuobj.x < dropmenuobj.contentmeasure)
edgeoffset=dropmenuobj.contentmeasure-obj.offsetWidth
}
else{
var topedge=ie4 && !window.opera? iecompattest().scrollTop : window.pageYOffset
var windowedge=ie4 && !window.opera? iecompattest().scrollTop+iecompattest().clientHeight-15 : window.pageYOffset+window.innerHeight-18
dropmenuobj.contentmeasure=dropmenuobj.offsetHeight
if (windowedge-dropmenuobj.y < dropmenuobj.contentmeasure){ //move up?
edgeoffset=dropmenuobj.contentmeasure+obj.offsetHeight
if ((dropmenuobj.y-topedge)<dropmenuobj.contentmeasure) //up no good either?
edgeoffset=dropmenuobj.y+obj.offsetHeight-topedge
}
}
return edgeoffset
}

function populatemenu(what){
if (ie4||ns6)
dropmenuobj.innerHTML=what.join("")
}


function dropdownmenu(obj, e, menucontents, menuwidth){
if (window.event) event.cancelBubble=true
else if (e.stopPropagation) e.stopPropagation()
clearhidemenu()
dropmenuobj=document.getElementById? document.getElementById("dropmenudiv") : dropmenudiv
populatemenu(menucontents)

if (ie4||ns6){
showhide(dropmenuobj.style, e, "visible", "hidden", menuwidth)

dropmenuobj.x=getposOffset(obj, "left")
dropmenuobj.y=getposOffset(obj, "top")
dropmenuobj.style.left=dropmenuobj.x-clearbrowseredge(obj, "rightedge")+"px"
dropmenuobj.style.top=dropmenuobj.y-clearbrowseredge(obj, "bottomedge")+obj.offsetHeight+"px"
}

return clickreturnvalue()
}

function clickreturnvalue(){
if (ie4||ns6) return false
else return true
}

function contains_ns6(a, b) {
while (b.parentNode)
if ((b = b.parentNode) == a)
return true;
return false;
}

function donehide(e){
if (ie4&&!dropmenuobj.contains(e.toElement))
delayhidemenu()
else if (ns6&&e.currentTarget!= e.relatedTarget&& !contains_ns6(e.currentTarget, e.relatedTarget))
delayhidemenu()
}

function hidemenu(e){
if (typeof dropmenuobj!="undefined"){
if (ie4||ns6)
dropmenuobj.style.visibility="hidden"
}
}

function delayhidemenu(){
if (ie4||ns6)
delayhide=setTimeout("hidemenu()",disappeardelay)
}

function clearhidemenu(){
if (typeof delayhide!="undefined")
clearTimeout(delayhide)
}

if (hidemenu_onclick == "yes")
    {}
//document.onclick=hidemenu
