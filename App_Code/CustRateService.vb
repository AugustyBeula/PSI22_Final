Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    <System.Web.Script.Services.ScriptService()> _
Public Class CustRateService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim strResult As String = ""
    Dim strDetID As Int16
    Dim dt As New DataTable
    Dim modRights As New ModuleRights
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim strData As String = ""
        Dim Ardata As New ArrayList
        Dim Arsql As New ArrayList
        Dim strParamsplit() As String
        Dim strparamdel As String
        Dim inti As Int16
        Dim strCustDel() As String
        Dim qtysplit() As String = strparam.Split("^")
        strparam = qtysplit(0)
        Guidid = qtysplit(1)
        strParamsplit = strparam.Split("~")
        Try
            If (Not HttpContext.Current.Session("SessCustRateID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessCustRateID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strCustDel = strparamdel.Split(",")
                    For inti = 0 To UBound(strCustDel)
                        strparamdel = dbac.fn_concat("CustomerItemRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustDel(inti), 0)
                        Ardata.Add(strparamdel)
                        Arsql.Add("SP_01194_D_CustItemRates")
                    Next
                End If
            End If

            dt = CType(HttpContext.Current.Session("SessCustRate" & "_" & Guidid), System.Data.DataTable)

            Dim Dv() As Data.DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)


            For inti = 0 To Dv.Length - 1
                If Dv(inti)("CustomerItemRateID") = 0 Then
                    strData = strParamsplit(0) & "~"
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemID"), 1)
                    strData &= strParamsplit(1) & "~"
                Else
                    strData = dbac.fn_concat("CustomerItemRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("CustomerItemRateID"), 1)
                End If

                If Dv(inti)("NCustRate") = "" Then
                    strData &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                Else
                    strData &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("NCustRate"), 1)
                End If

                If Dv(inti)("CustomerItemRateID") = 0 Then
                    strData &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                    strData &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                Else
                    strData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                    strData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                End If

                Ardata.Add(strData)
                If Dv(inti)("CustomerItemRateID") = 0 Then
                    Arsql.Add("SP_01195_I_CustItemRates")
                Else
                    Arsql.Add("SP_01196_U_CustItemRates")
                End If
            Next


            strResult = dbac.fn_sp_Execute(Arsql, Ardata)
            If strResult.Contains("Violation of UNIQUE KEY constraint") Then
                Return "Cannot insert duplicate Items"
            End If
            If strResult <> "-1" Then sb_SessClear()

            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            If ex.Message.Contains("Violation of UNIQUE KEY constraint") Then
                Return "Cannot insert duplicate Items"
            Else
                Return "-1"
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    <WebMethod(EnableSession:=True)> _
 Public Function GetPartNumberList(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_ItemSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetCustData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strparam &= dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strparam)
        astrSql.Add("SP_01192_S_CustSearch")
        astrtblnm.Add("CustRate")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("CustRate"), "Name", "CustomerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function GetItemData(ByVal itemcode As String, ByVal CustId As Int16, ByVal currentdate As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim strparam As String = ""
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim strCustDate As String = ""
            Dim intItemID As Int16 = 0
            Dim intCustomerItemRateID As Int16 = 0
            Dim intAllowDeletion As Int16 = 0
            Dim dblItemRate As Double = 0
            Dim dblLCustRate As Double = 0
            Dim dblNCustRate As Double = 0


            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, itemcode, 1)
            strparam &= dbac.fn_concat("currentdt", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, currentdate, 1)
            strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustId, 0)

            ds = dbac.fn_sp_DataSet("SP_01193_S_ItemDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("Name")
                    intItemID = ds.Tables(0).Rows(0)("ItemID")

                    Dim stritemsplit() As String = ds.Tables(0).Rows(0)("SaleRate").ToString.Split("$")
                    If stritemsplit.Length > 1 Then
                        dblItemRate = stritemsplit(0)
                    Else
                        dblItemRate = ds.Tables(0).Rows(0)("SaleRate")
                    End If

                    Dim strLCustsplit() As String = ds.Tables(0).Rows(0)("LCustRate").ToString.Split("$")
                    If strLCustsplit.Length > 1 Then
                        dblLCustRate = strLCustsplit(0)
                        strCustDate = strLCustsplit(1)
                    Else
                        dblLCustRate = ds.Tables(0).Rows(0)("LCustRate")
                        strCustDate = 0
                    End If
                 
                    If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                        If ds.Tables(0).Rows(0)("Date") = currentdate Then
                            intCustomerItemRateID = ds.Tables(0).Rows(0)("CustomerItemRateID")
                        Else
                            intCustomerItemRateID = 0
                        End If
                    Else
                        intCustomerItemRateID = 0
                    End If
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & dblLCustRate & "^" & strCustDate & "^" & intCustomerItemRateID
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessItemID" & "_" & Guidid) = Nothing
        If Not (Session("SessItem" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessItem" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessItem" & "_" & Guidid) = dt
        End If
    End Sub
End Class
