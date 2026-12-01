Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class FARepSearchList
    Inherits System.Web.Services.WebService
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
    Public Function GetLedgerList(ByVal SearchString As String, ByVal intLedgerTypeID As Integer) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 1)

            If intLedgerTypeID = 0 Then
                strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intLedgerTypeID, 0)
            End If

            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00016_Ledgers")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
 Public Function GetAgainstLedgerList(ByVal SearchString As String, ByVal intLedgerGroupID As Integer, ByVal intIgnoreLedgerID As Integer) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 1)

            If intLedgerGroupID = 0 Then
                strParam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intLedgerGroupID, 1)
            End If

            If intIgnoreLedgerID = 0 Then
                strParam &= dbac.fn_concat("IgnoreLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                strParam &= dbac.fn_concat("IgnoreLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intIgnoreLedgerID, 0)
            End If

            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00017_Ledgers")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function GetBRSLedgerList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 0)
            ArData.Add(strParam)
            ArSQL.Add("RP_FA_BRS_Ledgers")
            ArTblNM.Add("Ledgers")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetDailyLedgerList(ByVal SearchString As String, ByVal FA_LedgerID_Parent As Integer) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 1)

            If FA_LedgerID_Parent = 0 Then
                strParam &= dbac.fn_concat("FA_LedgerID_Parent", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                strParam &= dbac.fn_concat("FA_LedgerID_Parent", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, FA_LedgerID_Parent, 0)
            End If

            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00026_Ledgers")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetGroupBasedLedgerList(ByVal SearchString As String) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 0)
            ArData.Add(strParam)
            ArSQL.Add("USB_1020_S_CustomerPropertyGroup")
            ArTblNM.Add("CustomerLedgers")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("CustomerLedgers"), "PropertyGroup", "PropertyGroup")
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function GetLedgerCustomerList(ByVal SearchString As String, ByVal intLedgerTypeID As Integer) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 1)

            If intLedgerTypeID = 0 Then
                strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                strParam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intLedgerTypeID, 0)
            End If

            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00016_Ledgers_cusomer")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetLedgerListGrp(ByVal SearchString As String, ByVal intLedgerGroupID As Integer) As String
        Try
            Dim ArSQL As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTblNM As New ArrayList
            Dim strParam As String = ""
            Dim strReturn As String = ""
            Dim ds As New DataSet

            strParam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchString, 1)

            If intLedgerGroupID = 0 Then
                strParam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intLedgerGroupID, 1)
            End If


            strParam &= dbac.fn_concat("IgnoreLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)


            ArData.Add(strParam)
            ArSQL.Add("RP_FA_00017_Ledgers")
            ArTblNM.Add("Ledgers")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArData, ArTblNM)
            Dim cv As New ConvertDtToStr
            strReturn = cv.ConvertDtToStr(ds.Tables("Ledgers"), "Name", "FA_LedgerID")

            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class