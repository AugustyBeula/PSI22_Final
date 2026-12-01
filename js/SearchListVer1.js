//var secs;
//var timerID = null;
//var timerRunning = false;
//var delay;
//var txt;
//var lst;
//var id;
//var isel;
//var service;
//var webfn;
//var deval;
//var itmsel;
//function setobj(tobj)
//{
//  var strid = tobj.id;
//  var strcid = strid.substring(0,strid.lastIndexOf('_'));
//  txt = strcid + "_txtsearch";
//  lst = strcid + "_lstitems";
// lstzindex = document.getElementById(lst) ;
//  lstzindex.style.zIndex="250";
//  id  = strcid + "_id";
//  isel = strcid + "_isel";
//  service = strcid + "_service";
//  webfn = strcid + "_webfn";
//  deval = strcid + "_deval";
//}

//function fntxtkeydown(e,tobj)
//{
//    setobj(tobj);
//    var code = e.which;
//    if (code == null)
//    {
//        code = e.keyCode;
//    }
//    if(  code != 9 && code != 40 && code != 38 && code != 13 )
//    {
//        delay = document.getElementById(deval).value;
//        InitializeTimer();    
//        return true;
//    }
//    if( code == 40 || code == 38)
//    {
//        try{
//                 document.getElementById(lst).style.display='table-cell';
//                 document.getElementById(lst).focus();
//           }
//       catch(err){}
//    }
//    if(code==9)
//    {
//        try{
//             document.getElementById(lst).style.display='none';
//            }
//       catch(err){}
//    }
//    if(code==8)
//    {
//            document.getElementById(id).value="";              
//    }
//}

// 

//function fnlstblur(tobj)
//{
//    setobj(tobj);
//    var clst=document.getElementById(lst);
//    clst.style.zIndex="-1";
//    
//    if(itmsel == false)
//    {
//        try
//        {
//            eval(document.getElementById(isel).value);
//            itmsel = true;
//            self.setTimeout('itmsel = false;',20);
//        }
//        catch(err){}
//        
//    }
//    clst.selectedIndex=-1;
//    clst.style.display="none";   
//}

//function ItemScroll(tobj)
//{
//    setobj(tobj);
//    var ctxt =document.getElementById(txt);
//    var clst=document.getElementById(lst);  
//    var cid=document.getElementById(id);
//    
//    ctxt.value=clst.options[clst.selectedIndex].text;
//    cid.value=clst.options[clst.selectedIndex].value; 
//}

// function ItemSelectedMouse(tobj)
// {
//    setobj(tobj);
//    var ctxt =document.getElementById(txt);
//    var clst=document.getElementById(lst);
//    var cid=document.getElementById(id);  
//    
//    try
//    {
//        ctxt.value=clst.options[clst.selectedIndex].text;
//        cid.value=clst.value;  
//    }
//    catch(err){}
//        
//    clst.style.display='none';
//    ctxt.focus();
//    try
//    {
//        itmsel = true;
//        eval(document.getElementById(isel).value);
//        self.setTimeout('itmsel = false;',20);
//    }
//    catch(err){}
//    
// }
// 
// 
// function ItemSelected(e,tobj)
//{
//    setobj(tobj);
//    var code = e.which;
//    if (code == null)
//    {
//        code = e.keyCode;
//    }
//    if( code == 9 )
//    {
//        document.getElementById(lst).style.display='none';
//    }
//    if( code == 13 ) 
//    { 
//        var ctxt =document.getElementById(txt);
//        var clst=document.getElementById(lst);
//        var cid=document.getElementById(id);  
//        
//        try
//        {
//            ctxt.value=clst.options[clst.selectedIndex].text;
//            cid.value=clst.value;  
//        }
//        catch(err){}
//        
//        clst.style.display='none';
//        ctxt.focus();
//        try
//        {   
//            itmsel = true;
//            eval(document.getElementById(isel).value);
//            self.setTimeout('itmsel = false;',20);
//        }
//        catch(err){}
//     }
//             return true;
//}

//function InitializeTimer()
//{
//    secs = 1;
//    StopTheClock();
//    StartTheTimer();
//}

//function StopTheClock() 
//{
//    if(timerRunning)
//    clearTimeout(timerID);
//    timerRunning = false;
//}
//function StartTheTimer()
//{
//    if (secs==0)
//    {
//        StopTheClock();
//        try
//        {
//            eval(document.getElementById(service).value + "." + document.getElementById(webfn).value + "('" + document.getElementById(txt).value + "',sresult)" );
//        }
//        catch(err)
//        {
//            alert('Web service name, Web function name or web function parameter specified is wrong');
//        }
//     }
//     else
//     {
//        secs = secs - 1;
//        timerRunning = true;
//        timerID = self.setTimeout('StartTheTimer()', delay);
//     }
//}


//function sresult(result)
//{


// 
//    var clst = document.getElementById(lst);
//    
//    RemoveAllFromlist(clst);
//    
//     var itm = result.split("~");
//     for (var i=0;i<=itm.length -1; i++) 
//     {    
//         var itm1 = itm[i];
//       var li = itm1.split("$"); 
//         AddItem(clst, li[0],li[1]);
//     }
//    var ctxt =document.getElementById(txt);
//    clst.style.display='table-cell';
//    ctxt.focus();

//}

//function RemoveAllFromlist(objListBox)
//{
//  for (var i = objListBox.length - 1; i>=0; i--) 
//  {    
//    objListBox.remove(i);
//  }
//}

//function AddItem(objListBox, strText,strId)
//{
//    var newOpt;
//    newOpt = document.createElement("OPTION");
//    newOpt = new Option(strText,strId);
//    newOpt.id = strId;
//    objListBox.add(newOpt);
//}
var secs;
var timerID = null;
var timerRunning = false;
var delay;
var txt;
var lst;
var id;
var isel;
var service;
var webfn;
var deval;
var itmsel;
var ele=new Array()

function setobj(tobj)
{
  var strid = tobj.id;
  var strcid = strid.substring(0,strid.lastIndexOf('_'));
  txt = strcid + "_txtsearch";
  lst = strcid + "_lstitems";
  id  = strcid + "_id";
  isel = strcid + "_isel";
  service = strcid + "_service";
  webfn = strcid + "_webfn";
  deval = strcid + "_deval";
  document.onmousedown = resetCounter;   
}


function fntxtkeydown(e,tobj)
{
    setobj(tobj);
    var code = e.which;
    if (code == null)
    {
        code = e.keyCode;
    }
    if(  code != 9 && code != 40 && code != 38 && code != 13 )
    {
        delay = document.getElementById(deval).value;
        InitializeTimer();    
        return true;
    }
    if( code == 40 || code == 38)
    {
        try{
                 document.getElementById(lst).style.display='table-cell';
                 document.getElementById(lst).focus();
   
           }
       catch(err){}
    }
    if(code==9)
    {
        try{
             document.getElementById(lst).style.display='none';
            }
       catch(err){}
    }
    if(code==8)
    {
            document.getElementById(id).value="";              
    }
}

 

function fnlstblur(tobj)
{
    setobj(tobj);
    var clst=document.getElementById(lst);  
    if(itmsel == false)
    {
        try
        {
            eval(document.getElementById(isel).value);
            itmsel = true;
            self.setTimeout('itmsel = false;',20);
        }
        catch(err){}
        
    }
    clst.selectedIndex=-1;
    clst.style.display="none";   
}

function ItemScroll(tobj)
{
    setobj(tobj);
    var ctxt =document.getElementById(txt);
    var clst=document.getElementById(lst);  
    var cid=document.getElementById(id);
    
    ctxt.value=clst.options[clst.selectedIndex].text;
    cid.value=clst.options[clst.selectedIndex].value; 
}

 function ItemSelectedMouse(tobj)
 {
    setobj(tobj);
    var ctxt =document.getElementById(txt);
    var clst=document.getElementById(lst);
    var cid=document.getElementById(id);  
    
    try
    {
        ctxt.value=clst.options[clst.selectedIndex].text;
        cid.value=clst.value;  
    }
    catch(err){}
        
    clst.style.display='none';
    ctxt.focus();
    try
    {
        itmsel = true;
        eval(document.getElementById(isel).value);
        self.setTimeout('itmsel = false;',20);
    }
    catch(err){}
    
 }
 
 
 function ItemSelected(e,tobj)
{
    setobj(tobj);
    var code = e.which;
    if (code == null)
    {
        code = e.keyCode;
    }
    if( code == 9 )
    {
        document.getElementById(lst).style.display='none';
    }
    if( code == 13 ) 
    { 
        var ctxt =document.getElementById(txt);
        var clst=document.getElementById(lst);
        var cid=document.getElementById(id);  
        
        try
        {
            ctxt.value=clst.options[clst.selectedIndex].text;
            cid.value=clst.value;  
        }
        catch(err){}
        
        clst.style.display='none';
        ctxt.focus();
        try
        {   
            itmsel = true;
            eval(document.getElementById(isel).value);
            self.setTimeout('itmsel = false;',20);
        }
        catch(err){}
     }
             return true;
}

function InitializeTimer()
{
    secs = 1;
    StopTheClock();
    StartTheTimer();
}

function StopTheClock() 
{
    if(timerRunning)
    clearTimeout(timerID);
    timerRunning = false;
}
function StartTheTimer()
{
    if (secs==0)
    {
        StopTheClock();
        try
        {
            eval(document.getElementById(service).value + "." + document.getElementById(webfn).value + "('" + document.getElementById(txt).value + "',sresult)" );
        }
        catch(err)
        {
            alert('Web service name, Web function name or web function parameter specified is wrong');
        }
     }
     else
     {
        secs = secs - 1;
        timerRunning = true;
        timerID = self.setTimeout('StartTheTimer()', delay);
     }
}


function sresult(result)
{


 
    var clst = document.getElementById(lst);
    
    RemoveAllFromlist(clst);
    
     var itm = result.split("~");
     for (var i=0;i<=itm.length -1; i++) 
     {    
         var itm1 = itm[i];
       var li = itm1.split("$"); 
         AddItem(clst, li[0],li[1]);
     }
    var ctxt =document.getElementById(txt);
    clst.style.display='table-cell'; 
    clst.style.zIndex=Math.floor(Math.random()*1001);   
    ctxt.focus();

}

function RemoveAllFromlist(objListBox)
{
  for (var i = objListBox.length - 1; i>=0; i--) 
  {    
    objListBox.remove(i);
  }
}

function AddItem(objListBox, strText,strId)
{
    var newOpt;
    newOpt = document.createElement("OPTION");
    newOpt = new Option(strText,strId);
    newOpt.id = strId;
    objListBox.add(newOpt);
}

if (typeof window.event != 'undefined') 
document.onkeydown = function() 
{
    var t=event.srcElement.type;
    var kc=event.keyCode;
    
    if(kc==0 || kc==13)
    {
        try
        {
            document.getElementById(lst).style.display="none";
        }
        catch(err){}
    }  
            return ((kc != 8 && kc != 13) || ( t == 'text' &&  kc != 13 ) ||
             (t == 'textarea') || ( t == 'submit' &&  kc == 13))
    }
else
document.onkeypress = function(e)  
    {
    var t=e.target.type;
    var kc=e.keyCode;
    if ((kc != 8 && kc != 13) || ( t == 'text' &&  kc != 13 ) ||
        (t == 'textarea') || ( t == 'submit' &&  kc == 13))
        return true
    else {
        
        return false
    }
   }
   
function resetCounter()
{ 
   
   
     var code = event.which;
    if (code == null){code = event.keyCode;}
    if(code==0 || code==13)
    {        
         try
        {
            document.getElementById(lst).style.display="none";
        }
        catch(err){}
    }

    return true;
}

