Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.Data.OleDb

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class LedgerService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim lngSearchList As New SearchList

    <WebMethod(EnableSession:=True)> _
      Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            Dim strparamdet() As String
            strparamdet = strparam.Split("^")

            strparam = strparamdet(0)
            Dim strLedgerCheckDet() As String
            strLedgerCheckDet = strparam.Split("~")
            Dim strLedgerCheckPL() As String = strLedgerCheckDet(6).Split("$")
            Dim strLedgerCheckLT() As String = strLedgerCheckDet(8).Split("$")
            Dim strLedgerparam As String = ""

            strLedgerparam = dbac.fn_concat("ParentLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerCheckPL(2), 1)
            strLedgerparam &= dbac.fn_concat("LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerCheckLT(2), 0)
            Dim strretmsg As String = dbac.fn_sp_Execute_Del("sp_FA_01056_S_LedgerTypeCheck", strLedgerparam)
            If (strretmsg.Trim <> "1") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.LEDGER, "", "", 1, strretmsg)
                Return strretmsg
            End If

            Dim arSQl As New ArrayList
            Dim arParam As New ArrayList

            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("CreatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("TerminatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, 9999, 1)
            strparam &= dbac.fn_concat("BalancingType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

            arSQl.Add("sp_FA_01052_I_LEDGER")
            arParam.Add(strparam)

            arSQl.Add("SP_FA_01057_I_LedgerAddress")
            arParam.Add(strparamdet(1))

            'Add LedgerAttribute1&2 RamaKrishnan 12-Feb-2011
            arSQl.Add("USP_10437_IU_mxFA_Ledger_Attributes_1")
            arParam.Add(strparamdet(2))

            If strparamdet.Length > 3 = True Then
                For inti As Integer = 3 To strparamdet.Length - 1
                    arSQl.Add("USP_10436_IU_mxFA_Ledger_Attributes_2")
                    arParam.Add(strparamdet(inti))
                Next
                'Add LedgerAttribute1&2 RamaKrishnan 12-Feb-2011
            End If

            ' Dim strret As String = dbac.fn_sp_Execute("sp_FA_01052_I_LEDGER", strparam)
            Dim strret As String = dbac.fn_InsMasDet_RetAuto(arSQl, arParam)
            Return strret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim arSQl As New ArrayList
            Dim arParam As New ArrayList


            Dim strparamdet() As String
            strparamdet = strparam.Split("^")

            strparam = strparamdet(0)

            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("CreatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("TerminatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, 9999, 1)
            strparam &= dbac.fn_concat("BalancingType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)


            arSQl.Add("sp_FA_01052_I_LEDGER")
            arParam.Add(strparam)

            arSQl.Add("SP_FA_01058_U_LedgerAddress")
            arParam.Add(strparamdet(1))

            'Dim strret As String = dbac.fn_sp_Execute("sp_FA_01052_I_LEDGER", strparam)
            Dim strret As String = dbac.fn_sp_Execute(arSQl, arParam)
            Return strret
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim arSQl As New ArrayList
            Dim arParam As New ArrayList

            Dim strparamdet() As String
            strparamdet = strparam.Split("^")

            strparam = strparamdet(0)

            Dim strLedgerCheckDet() As String
            strLedgerCheckDet = strparam.Split("~")
            Dim strLedgerCheckPL() As String = strLedgerCheckDet(6).Split("$")
            Dim strLedgerCheckLT() As String = strLedgerCheckDet(8).Split("$")
            Dim strLedgerparam As String = ""
            Dim intfa_ledgerid As Integer
            intfa_ledgerid = dbac.fn_StrRetVal(strparam, "fa_ledgerid")

            strLedgerparam = dbac.fn_concat("ParentLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerCheckPL(2), 1)
            strLedgerparam &= dbac.fn_concat("LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strLedgerCheckLT(2), 0)
            Dim strretmsg As String = dbac.fn_sp_Execute_Del("sp_FA_01056_S_LedgerTypeCheck", strLedgerparam)
            If (strretmsg.Trim <> "1") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.LEDGER, intfa_ledgerid, "", 2, strretmsg)
                Return strretmsg
            End If

            Dim Tintgrouplevel As Int16
            Dim TintLAIE As Int16
            Dim intfa_branchid As Integer

            Tintgrouplevel = dbac.fn_StrRetVal(strparam, "GroupLevel")
            TintLAIE = dbac.fn_StrRetVal(strparam, "laie")
            intfa_branchid = dbac.fn_StrRetVal(strparam, "fa_branchid")


            'Dim dsChildNodes As New System.Data.DataSet
            'Dim strNodeParam As String
            'strNodeParam = dbac.fn_concat("fa_ledgerid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intfa_ledgerid, 1)
            'strNodeParam &= dbac.fn_concat("GroupLevel", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, Tintgrouplevel, 0)
            'dsChildNodes = dbac.fn_sp_DataSetTblNm("sp_FA_01059_S_ledgerChildNodes", strNodeParam, "ChildNodes")

            strparam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("CreatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("TerminatedYear", DBAccess.DBAccess.EnumDbtype.DbTypeSmallInt, 9999, 1)
            strparam &= dbac.fn_concat("BalancingType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            '     Dim strret As String = dbac.fn_sp_Execute("sp_FA_01052_I_LEDGER", strparam)

            arSQl.Add("sp_FA_01052_I_LEDGER")
            arParam.Add(strparam)

            arSQl.Add("SP_FA_01058_U_LedgerAddress")
            arParam.Add(strparamdet(1))

            'Add LedgerAttribute1&2 RamaKrishnan 12-Feb-2011
            arSQl.Add("USP_10437_IU_mxFA_Ledger_Attributes_1")
            arParam.Add(strparamdet(2))

            If strparamdet.Length > 3 = True Then
                For inti As Integer = 3 To strparamdet.Length - 1
                    arSQl.Add("USP_10436_IU_mxFA_Ledger_Attributes_2")
                    arParam.Add(strparamdet(inti))
                Next
                'Add LedgerAttribute1&2 RamaKrishnan 12-Feb-2011
            End If

           

            Dim intIndex As Int16
           
            Dim strret As String = dbac.fn_sp_Execute(arSQl, arParam)

            arSQl.Clear()
            arParam.Clear()
            strret = fnUpdateChildNodes(intfa_ledgerid, intfa_branchid, Session("companyid"))
          
            'strNodeParam = ""
            'For intIndex = 0 To dsChildNodes.Tables("ChildNodes").Rows.Count - 1
            '    Dim ParentGroupId() As String = dsChildNodes.Tables("ChildNodes").Rows(intIndex)("PARENTIDGROUPID").ToString.Split(":")
            '    'ltrim(mfal.fa_ledgerid) + ':'+ ltrim(mfal.groupid) +':'+ ltrim(mfal.grouplevel) 
            '    strNodeParam = dbac.fn_concat("Fa_LedgerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("fa_ledgerid"), 1)
            '    strNodeParam &= dbac.fn_concat("fa_branchid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intfa_branchid, 1)
            '    strNodeParam &= dbac.fn_concat("ParentLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ParentGroupId(0), 1)
            '    strNodeParam &= dbac.fn_concat("ParentGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, ParentGroupId(1), 1)
            '    strNodeParam &= dbac.fn_concat("laie", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, TintLAIE, 1)
            '    strNodeParam &= dbac.fn_concat("grouplevel", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, ParentGroupId(2), 1)
            '    strNodeParam &= dbac.fn_concat("isgroup", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("isgroup"), 1)
            '    strNodeParam &= dbac.fn_concat("companyid", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("companyid"), 1)
            '    strNodeParam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            '    strNodeParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)
            '    arSQl.Add("sp_FA_01059_S_ledgerChildUpdates")
            '    arParam.Add(strNodeParam)
            '    strret = dbac.fn_sp_Execute(arSQl, arParam)
            '    arSQl.Clear()
            '    arParam.Clear()

            'Next
            Return strret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Function fnUpdateChildNodes(ByVal intFA_LedgerID_Parent As Integer, ByVal intFA_BranchID As Integer, ByVal intCompanyID As Integer) As String
        Dim dsChildNodes As New System.Data.DataSet
        Dim intIndex As Integer
        Dim arSQl As New ArrayList
        Dim arParam As New ArrayList
        Dim strNodeParam As String
        Dim strRetStr As String = "1"

        strNodeParam = dbac.fn_concat("FA_LedgerID_Parent", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFA_LedgerID_Parent, 0)
        dsChildNodes = dbac.fn_sp_DataSetTblNm("sp_FA_01059_S_ledgerChildNodes", strNodeParam, "ChildNodes")

        If Not dsChildNodes Is Nothing Then
            If dsChildNodes.Tables.Count > 0 Then
                strNodeParam = ""
                For intIndex = 0 To dsChildNodes.Tables("ChildNodes").Rows.Count - 1
                    strNodeParam = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("FA_LedgerID"), 1)
                    strNodeParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intFA_BranchID, 1)
                    strNodeParam &= dbac.fn_concat("ParentLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFA_LedgerID_Parent, 1)
                    strNodeParam &= dbac.fn_concat("IsGroup", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("IsGroup"), 1)
                    strNodeParam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dsChildNodes.Tables("ChildNodes").Rows(intIndex)("CompanyID"), 1)
                    strNodeParam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strNodeParam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, HttpContext.Current.Session("empid"), 0)
                    arSQl.Add("sp_FA_01059_S_ledgerChildUpdates")
                    arParam.Add(strNodeParam)
                    strRetStr = dbac.fn_sp_Execute(arSQl, arParam)
                    arSQl.Clear()
                    arParam.Clear()

                    If IsNumeric(strRetStr) Then
                        If CInt(strRetStr) < 0 Then Return strRetStr
                    End If

                    If dsChildNodes.Tables("ChildNodes").Rows(intIndex)("IsGroup") = 1 Then
                        strRetStr = fnUpdateChildNodes(dsChildNodes.Tables("ChildNodes").Rows(intIndex)("FA_LedgerID"), intFA_BranchID, intCompanyID)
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
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("LEDFLAG") Is Nothing) Then
                Session("LEDFLAG") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Overridable Overloads Function fnGetAttributes(ByVal strGroup As String) As String

        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim ds As New DataSet
        Dim dr As DataRow
        Dim strData As String = ""

        arSql.Add("USP_10421_S_aLedgerAttributes_Data")
        arData.Add("@PropertyGroup" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & strGroup)

        ds = dbac.fn_sp_DataSet(arSql, arData)

        If Not ds Is Nothing Then
            If ds.Tables(0).Rows.Count > 0 Then

                For Each dr In ds.Tables(0).Rows
                    strData &= "#" & dr(0) & "^" & dr(1) & "^" & dr(2)
                Next
                strData = Right(strData, Len(strData) - 1)
            End If
        End If
        Return strData
    End Function
End Class
