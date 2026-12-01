Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class CostCentre
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            Dim arSQl As New ArrayList
            Dim arParam As New ArrayList

            strparam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            arSQl.Add("Usp_11002_IU_FA_CostCentre")
            arParam.Add(strparam)

            Dim strret As String = dbac.fn_InsMasDet_RetAuto(arSQl, arParam)
            Return strret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try

            Dim arSQl As New ArrayList
            Dim arParam As New ArrayList
            Dim strret As String
            Dim intFA_CostCentreID As Integer
            Dim intFA_ParentCostCentreID As Integer
            Dim intFA_BranchID As Integer

            intFA_CostCentreID = dbac.fn_StrRetVal(strparam, "Fa_CostCentreID")
            intFA_ParentCostCentreID = dbac.fn_StrRetVal(strparam, "FA_CostCentreParentID")

            If intFA_CostCentreID = intFA_ParentCostCentreID Then
                strret = "Both CostCentre Name and Group Name should not be the same"
                Return strret
            End If

            intFA_BranchID = HttpContext.Current.Session("BranchID")

            strparam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            arSQl.Add("Usp_11002_IU_FA_CostCentre")
            arParam.Add(strparam)

            strret = dbac.fn_InsMasDet_RetAuto(arSQl, arParam)

            arSQl.Clear()
            arParam.Clear()

            strret = fnUpdateChildNodes(intFA_CostCentreID, intFA_BranchID, HttpContext.Current.Session("companyid"))

            Return strret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    Private Function fnUpdateChildNodes(ByVal intFA_CostCentreID As Integer, ByVal intFA_BranchID As Integer, ByVal intCompanyID As Integer) As String
        Dim dsChildNodes As New System.Data.DataSet
        Dim intIndex As Integer
        Dim arSQl As New ArrayList
        Dim arParam As New ArrayList
        Dim strNodeParam As String
        Dim strRetStr As String = "1"

        strNodeParam = dbac.fn_concat("FA_CostCentreParentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFA_CostCentreID, 0)
        dsChildNodes = dbac.fn_sp_DataSetTblNm("USP_FA_11003_S_CostCentreChildNodes", strNodeParam, "ChildNodes")

        If Not dsChildNodes Is Nothing Then
            If dsChildNodes.Tables.Count > 0 Then
                strNodeParam = ""
                For intIndex = 0 To dsChildNodes.Tables("ChildNodes").Rows.Count - 1
                    strNodeParam = dbac.fn_concat("FA_CostCentreID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("FA_CostCentreID"), 1)
                    strNodeParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intFA_BranchID, 1)
                    strNodeParam &= dbac.fn_concat("ParentLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFA_CostCentreID, 1)
                    strNodeParam &= dbac.fn_concat("IsGroup", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("IsGroup"), 1)
                    strNodeParam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("CompanyID"), 1)
                    strNodeParam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strNodeParam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)
                    arSQl.Add("USP_FA_11004_S_CostCentreChildUpdates")
                    arParam.Add(strNodeParam)
                    strRetStr = dbac.fn_sp_Execute(arSQl, arParam)
                    arSQl.Clear()
                    arParam.Clear()

                    If IsNumeric(strRetStr) Then
                        If CInt(strRetStr) < 0 Then Return strRetStr
                    End If

                    If dsChildNodes.Tables("ChildNodes").Rows(intIndex)("IsGroup") = 1 Then
                        strRetStr = fnUpdateChildNodes(dsChildNodes.Tables("ChildNodes").Rows(intIndex)("FA_CostCentreID"), intFA_BranchID, intCompanyID)
                        If IsNumeric(strRetStr) Then
                            If CInt(strRetStr) < 0 Then Return strRetStr
                        End If
                    End If
                Next
            End If
        End If

        Return strRetStr
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetCostCentre(ByVal strSearchTxt As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("CostCentre", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSearchTxt, 0))
            astrSql.Add("Usp_11001_S_CostCentreGroup")
            astrtblnm.Add("CostCentre")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("CostCentre"), "FA_CCName", "FA_CostCentreID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
