// JScript File
    function fnUomConversion_OLD(UOMID,AUOMID,Qty,Rate,SPGravity,UOMName,AUOMName)
    {
        if(UOMID==AUOMID)
        {
            var strResult="";
            strResult=Qty + "^" + Rate;
            fnComConUOMDataresult(strResult)
            return true; 
        }
        else
        {
            if((trimAll(UOMID)==1 || trimAll(UOMID)==2) && (trimAll(AUOMID)==1 || trimAll(AUOMID)==2))
            {
                    if(trimAll(SPGravity)=="" || trimAll(SPGravity)=="0")
                    {
                        alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                        strResult="";
                        fnComConUOMDataresult(strResult)
                        return false;
                    }
                    else
                    {
                        var strParam="";
                        strParam =fnconcat("Type" , OleDbTypeTinyInt  ,UOMID,1);
                        strParam +=fnconcat("Qty" , OleDbTypeNumeric  ,Qty,1);
                        strParam +=fnconcat("Rate" , OleDbTypeNumeric  ,Rate,1);
                        strParam +=fnconcat("SPGravity" , OleDbTypeNumeric  ,SPGravity,0);
                        fnCallWS("SearchList",strParam,"GetConUOMData",fnComConUOMDataresult)
                        return true;
                    }
            }
            else
            {
                
                alert("Conversion Formula between  '"+ UOMName + "'  and  '" + AUOMName + "'  is not defined.Call IDEATEC for Assistance.");
                strResult="";
                fnComConUOMDataresult(strResult)
                return false;
            }
        }
    }

/*
BaseUOMID     = Base UOMID for ITEM.
TransUOMID    = Convert UOMID for Trancation.
Qty           = Trancation Quantity.
Rate          = Trancation Rate.
SPGravity     = Specify Gravity.
BaseUOMName   = Base UOM Name.
TransUOMName  = Convert UOM Name for Trancation.
ItemID        
StockPointID  = Tranction Stock Point.
VoucherID     = Trancation Voucher ID.
ConvMode      = Convertion Mode for Trancation.
                    1. Purchase Mode Value = 3
                    2. Sales Mode Value    = 2
                    3. Cost Price Value    = 1
fnName        = Return Funcation for Your JS File.
*/   
function fnUomConversion(BaseUOMID,TransUOMID,Qty,Rate,SPGravity,BaseUOMName,TransUOMName,ItemID,StockPointID,VoucherID,ConvMode,ConvertBoth,fnName)
{
    if(BaseUOMID==TransUOMID)
    {
        var strResult="";
        strResult=Qty + "^" + Rate;
        fnName(strResult)
        return true; 
    }
    else
    {
        if((trimAll(BaseUOMID)==1 || trimAll(BaseUOMID)==2) && (trimAll(TransUOMID)==1 || trimAll(TransUOMID)==2))
        {

            if(trimAll(SPGravity)=="" || trimAll(SPGravity)=="0")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                strResult="";
                //fnName(strResult)
                return false;
            }
            else
            {
                var strParam="";
                if(Rate=="")
                    Rate="0";
                strParam = ConvMode + "," + TransUOMID + "," + Qty + "," + Rate + "," + SPGravity + "," + ItemID + "," + StockPointID + "," + VoucherID + "," + ConvertBoth;
                fnCallWSParam("SearchList",strParam,"GetConvertUOMData",fnName);
                return true;
            }
        }
        else
        {
            
            alert("Conversion Formula between  '"+ BaseUOMName + "'  and  '" + TransUOMName + "'  is not defined.Call IDEATEC for Assistance.");
            strResult="";
            //fnName(strResult)
            return false;
        }
    }
}