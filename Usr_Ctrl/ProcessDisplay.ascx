<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ProcessDisplay.ascx.vb" Inherits="Usr_Ctrl_ProcessDisplay" %>

<script language ="javascript" type ="text/jscript" >

var start;
var end;
var diff;
function fninit(s,e,d)
{
    

    Sys.Net.WebRequestManager.add_invokingRequest(OnInvokingRequest);
    Sys.Net.WebRequestManager.add_completedRequest(OnWebRequestComplete);
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandle);
    Sys.WebForms.PageRequestManager.getInstance().add_initializeRequest(initRequestHandle);
    
    start=s;
    end=e;
    diff=d;     
}

function OnInvokingRequest(sender, networkRequestEventArgs)
{

    var dt = new Date();
    var s = document.getElementById(start);
    s.innerText = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() 
} 

function OnWebRequestComplete(sender, eventArgs) 
{
    var dt = new Date()
    var e = document.getElementById(end);
    e.innerText = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() 
    var d = document.getElementById(diff);
    var st = document.getElementById(start).innerText;
    var starr=st.split(":");
    
    var ed = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() ;
    var edarr=ed.split(":");
    
    d.innerText = (parseInt(edarr[0]) - parseInt(starr[0])) + ':' + (parseInt(edarr[1]) - parseInt(starr[1])) + ':' + (parseInt(edarr[2]) - parseInt(starr[2])) + ':' + (parseInt(edarr[3]) - parseInt(starr[3]) )
    
    
}

function endRequestHandle(sender, eventArgs)
{
     var dt = new Date()
    var e = document.getElementById(end);
    e.innerText = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() 
    var d = document.getElementById(diff);
    var st = document.getElementById(start).innerText;
    var starr=st.split(":");
    
    var ed = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() 
    var edarr=ed.split(":");
    
    d.innerText = (parseInt(edarr[0]) - parseInt(starr[0])) + ':' + (parseInt(edarr[1]) - parseInt(starr[1])) + ':' + (parseInt(edarr[2]) - parseInt(starr[2])) + ':' + (parseInt(edarr[3]) - parseInt(starr[3]) )
}
function initRequestHandle(sender, eventArgs)
{
   
    var dt = new Date()
    var s = document.getElementById(start);
    s.innerText = dt.getHours() + ':' + dt.getMinutes() + ':' + dt.getSeconds() + ':' + dt.getMilliseconds() 
}



</script>

<table cellspacing ="0" cellpadding ="0" border ="0" >
<tr>
<td>
    Begin : <asp:Label ID="lblstart" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label></td></tr>
<tr>
<td>
    Complete : <asp:Label ID="lblend" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label></td></tr>
<tr>
<td>
    Difference : <asp:Label ID="lbldiff" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label></td></tr>    
    


</table>

