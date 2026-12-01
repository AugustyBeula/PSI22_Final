Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.Data.OleDb


<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ExecutivesTarget_Service
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dtExeTarget As New DataTable
        Dim arData As New ArrayList
        Dim arSql As New ArrayList
        Dim STRDATAPARAM As String()
        Dim strSql As String
        Dim strData As String
        Dim astrData As String()
        Dim astrSql As String()
        Dim inti As Integer
        Try
            If strparam = "" Then
                Return ""
            End If
            STRDATAPARAM = strparam.Split("^")
            strSql = STRDATAPARAM(0)
            strData = STRDATAPARAM(1)

            astrData = strData.Split("#")

            arSql.Add("USP_20103_IU_mExecutive_Targets_1")
            arData.Add(strSql)

            For inti = 0 To astrData.Length - 2
                arSql.Add("USP_20104_IU_mExecutive_Targets_2")
                arData.Add(astrData(inti))
            Next
            Dim strResult As String
            strResult = dbac.fn_sp_Execute(arSql, arData)
            If strResult <> "-1" And strResult <> "-100" Then
                Return strResult
            Else
                Return strResult
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Session("ExeTargetFlag") = Nothing
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            strReturn = (dbac.fn_sp_Execute("USP_20107_D_mExecutive_Targets", strparam))
            'If strReturn <> "-1" And strReturn = "1" Then
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseOrderID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, strTraID, strTraNo(1), 3)
            'End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dtExeTarget As New DataTable
        Dim arData As New ArrayList
        Dim arSql As New ArrayList
        Dim STRDATAPARAM As String()
        Dim strSql As String
        Dim strData As String
        Dim astrData As String()
        Dim astrSql As String()
        Dim inti As Integer
        Try
            If strparam = "" Then
                Return ""
            End If
            STRDATAPARAM = strparam.Split("^")
            strSql = STRDATAPARAM(0)
            strData = STRDATAPARAM(1)

            astrData = strData.Split("#")

            arSql.Add("USP_20103_IU_mExecutive_Targets_1")
            arData.Add(strSql)

            For inti = 0 To astrData.Length - 2
                arSql.Add("USP_20104_IU_mExecutive_Targets_2")
                arData.Add(astrData(inti))
            Next
            Dim strResult As String
            strResult = dbac.fn_sp_Execute(arSql, arData)
            If strResult <> "-1" And strResult <> "-100" Then
                Return strResult
            Else
                Return strResult
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function sb_ExeTarget(ByVal strParam As String) As String
        Dim dsExeDetails As New DataSet
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim intTargetID As Int16

        strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)

        ArSQL.Add("USP_20105_S_ExeTargets1")
        ArParam.Add(strParam)
        ArTblNm.Add("ExeTargets1")

        ArSQL.Add("USP_20106_S_ExeTargets2")
        ArParam.Add(strParam)
        ArTblNm.Add("ExeTargets2")


        dsExeDetails = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        If Not dsExeDetails Is Nothing Then
            If dsExeDetails.Tables("ExeTargets1").Rows.Count > 0 Then
                intTargetID = dsExeDetails.Tables("ExeTargets1").Rows(0)("TargetID")
                Return intTargetID
            Else
                Return "0"
            End If
        Else
            Return "0"
        End If
    End Function
End Class
