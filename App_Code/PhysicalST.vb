Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PhysicalST
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim DBAC As New DBAccess.DBAccess=
    Dim DBAC As New ClsDBAccess.ClsDBAccess
    Dim Guidid As String = ""

    <WebMethod(Enablesession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "1"
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            sb_SessClear()
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (DBAC.fn_sp_Execute("sp_d_00197_Stock", strparam))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim dbac As New DBAccess.DBAccess
        Dim STRDATA As String, ardata As New ArrayList
        Dim strparamdel As String
        Dim arsql As New ArrayList
        Dim i As Int16
        Dim strparamdata
        Dim str
        Dim strresult As String
        If strparam = "" Then
            Return ""
        End If
        Dim qtysplit() As String = strparam.Split("^")
        strparam = qtysplit(0)
        Guidid = qtysplit(1)
        strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
        strparamdata = strparam.Split("~")

        Try
            If (Not HttpContext.Current.Session("SessPSID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessPSID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("ItemPhysicalStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("sp_d_00196_Stock")
                    Next
                End If
            End If
            dt = CType(HttpContext.Current.Session("SessPS" & "_" & Guidid), System.Data.DataTable)
            Dim Dv As New DataView
            Dv = dbac.fn_UpdateDetail(dt)
            For i = 0 To Dv.Count - 1
                STRDATA = strparamdata(1) & "~"
                STRDATA &= dbac.fn_concat("ItemPhysicalStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemPhysicalStockID"), 1)
                STRDATA &= strparamdata(2) & "~"
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("ItemID"), 1)
                STRDATA &= strparamdata(0) & "~"
                STRDATA &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("PhysicalStock"), 1)
                STRDATA &= strparamdata(3) & "~"
                STRDATA &= strparamdata(4)
                ardata.Add(STRDATA)
                arsql.Add("sp_iu_00195_Stock")
            Next
            sb_SessClear()
            If (arsql.Count >= 1) Then

                strresult = dbac.fn_sp_Execute(arsql, ardata)

                If strresult.Contains("Already Exists") Then
                    Return strresult
                Else
                    Return "1"
                End If
            Else
                Return "1"
            End If
        Catch ex As Exception
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(Enablesession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
    Sub sb_SessClear()
        'HttpContext.Current.Session("Physicalstockflag") = Nothing
        HttpContext.Current.Session("SessPSID" & "_" & Guidid) = Nothing
        If Not (Session("SessPS" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessPS" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPS" & "_" & Guidid) = dt
        End If
    End Sub
    <WebMethod(EnableSession:=True)> _
  Public Function GetPartNumberList(ByVal searchtest As String) As String
        Try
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
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
       Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim hidBranchID As String = ""
            Dim strItemName As String = ""
            Dim strItemID As String = ""
            Dim itemdate As String = dbac.fn_StrRetVal(strParam, "CurDate")
            Dim strUOM As String = ""
            Dim strUOMID As String = ""
            Dim strscale As String = ""
            Dim strPhysicalStock As String = ""
            Dim stritemPhystockID As String = ""

            strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("sp_s_00195_Stock", strParam)

            Dim strdt As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            If Not ds Is Nothing Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    hidBranchID = HttpContext.Current.Session("BranchID")

                    If Not IsDBNull(ds.Tables(0).Rows(0)("itemname")) Then
                        strItemName = ds.Tables(0).Rows(0)("itemname")
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("ItemId")) Then
                        strItemID = ds.Tables(0).Rows(0)("ItemId")
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("uomnm")) Then
                        strUOM = ds.Tables(0).Rows(0)("uomnm")
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("Quantity")) Then
                        strPhysicalStock = ds.Tables(0).Rows(0)("Quantity").ToString()

                    Else
                        strPhysicalStock = ""
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("itemphysicalstockid")) Then
                        stritemPhystockID = ds.Tables(0).Rows(0)("itemphysicalstockid").ToString()

                    Else
                        stritemPhystockID = 0
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("scale")) Then
                        strscale = ds.Tables(0).Rows(0)("scale")
                    End If
                End If
            End If
            retstring = hidBranchID & "^" & strItemName & "^" & strItemID & "^" & strUOM & "^" & strPhysicalStock & "^" & stritemPhystockID & "^" & strscale
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class