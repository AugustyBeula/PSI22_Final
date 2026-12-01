Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class MfgJobCompletion
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strResult As String
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strretval As String = ""
        Dim dtConsumable As System.Data.DataTable
        Try
            ardata.Add(strparam)
            arsql.Add("SP_03715_S_D_txmfg_ConsumableCosts")

            ardata.Add(strparam)
            arsql.Add("SP_03726_U_CancelJob")

            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCOMPLETION, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            End If
            Return strretval
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim arsql As New ArrayList
        Dim ardata As New ArrayList
        Dim dt As System.Data.DataTable
        Dim dtConsumable As System.Data.DataTable
        Dim inti As Integer
        Dim STRDATA As String
        Dim strretval As String = ""
        Dim strSplitItemID() As String
        Dim IntItemId As Integer
        Dim strJobID() As String = strparam.Split("~")
        Try

       
            'strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))

            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "JobID")

            'ardata.Add(strparam)
            'arsql.Add("SP_03714_S_U_tmmfgjobs")
            strSplitItemID = strJobID(3).Split("$")

            IntItemId = strSplitItemID(2)

            dt = CType(HttpContext.Current.Session("gvSummary"), System.Data.DataTable)
          
            dtConsumable = CType(HttpContext.Current.Session("SessJC_Consumable"), System.Data.DataTable)
            Dim arDrC() As Data.DataRow
            arDrC = dbac.fn_UpdateDetail_Dt_DX(dtConsumable)

            If (Not HttpContext.Current.Session("SessJC_Consumable") Is Nothing) Then
                For inti = 0 To dtConsumable.Rows.Count - 1
                    Dim strDescription As String = IIf(IsDBNull(dtConsumable.Rows(inti)("Description")), "0", dtConsumable.Rows(inti)("Description"))
                    Dim strValue As String = IIf(IsDBNull(dtConsumable.Rows(inti)("Value")), "", dtConsumable.Rows(inti)("Value"))
                    'IntItemId = IIf(IsDBNull(dtConsumable.Rows(inti)("BaseItemId")), 0, dtConsumable.Rows(inti)("BaseItemId"))
                    If strDescription = "0" Then
                    Else
                        STRDATA = dbac.fn_concat("@JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                        STRDATA &= dbac.fn_concat("@Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strDescription, 1)
                        STRDATA &= dbac.fn_concat("@Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strValue, 1)
                        STRDATA &= dbac.fn_concat("@ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntItemId, 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_03715_S_IU_txmfg_ConsumableCosts")
                    End If
                Next
            End If

            STRDATA = ""
            Dim strRMC As String
            Dim strPLP As String
            Dim strPLA As String
            Dim strDEA As String
            Dim strCC As String
            Dim strPE As String
            Dim strPC As String
            Dim strEDP As String
            Dim strEDA As String
            Dim strIEP As String
            Dim strIEA As String
            Dim strTot As String

            If (Not HttpContext.Current.Session("gvSummary") Is Nothing) Then
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Description") = "Raw Material Cost" Then
                        strRMC = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Process Loss %" Then
                        strPLP = IIf(IsDBNull(dt.Rows(inti)("%")), "0", dt.Rows(inti)("%"))
                        strPLA = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Direct Expenses" Then
                        strDEA = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Consumable Cost" Then
                        strCC = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Production Expenses" Then
                        strPE = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Packing Cost" Then
                        strPC = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                        'ElseIf dt.Rows(inti)("Description") = "Excise Duty %" Then
                        '    dblEDP = IIf(IsDBNull(dt.Rows(inti)("%")), 0, dt.Rows(inti)("%"))
                        '    dblEDA = IIf(IsDBNull(dt.Rows(inti)("Value")), 0, dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Indirect Expenses %" Then
                        strIEP = IIf(IsDBNull(dt.Rows(inti)("%")), "0", dt.Rows(inti)("%"))
                        strIEA = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    ElseIf dt.Rows(inti)("Description") = "Total" Then
                        strTot = IIf(IsDBNull(dt.Rows(inti)("Value")), "0", dt.Rows(inti)("Value"))
                    End If
                Next
            End If


            'STRDATA = strJobID(0)
            STRDATA = dbac.fn_concat("@JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
            STRDATA &= dbac.fn_concat("@RawMaterialCost", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strRMC, 1)
            STRDATA &= dbac.fn_concat("@ProcessLossPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strPLP, 1)
            STRDATA &= dbac.fn_concat("@ProcessLossAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strPLA, 1)
            STRDATA &= dbac.fn_concat("@DirectExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strDEA, 1)
            STRDATA &= dbac.fn_concat("@ConsumableCost", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strCC, 1)
            STRDATA &= dbac.fn_concat("@ProductionExpenses", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strPE, 1)
            STRDATA &= dbac.fn_concat("@PackingCost", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strPC, 1)
            'STRDATA &= dbac.fn_concat("@ExciseDutyPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIf(IsDBNull(dt.Rows(inti)("%")), "", dt.Rows(inti)("%")), 1)
            'STRDATA &= dbac.fn_concat("@ExciseDutyAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(IsDBNull(dt.Rows(inti)("Value")), "", dt.Rows(inti)("Value")), 1)
            STRDATA &= dbac.fn_concat("@IndirectExpensesPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strIEP, 1)
            STRDATA &= dbac.fn_concat("@IndirectExpensesAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strIEA, 1)
            STRDATA &= dbac.fn_concat("@Total", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strTot, 1)
            STRDATA &= dbac.fn_concat("@ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IntItemId, 0)
            ardata.Add(STRDATA)
            arsql.Add("SP_03715_S_U_txMfgjobs")

            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            
            ardata.Add(strparam)
            arsql.Add("SP_03714_S_U_tmmfgjobs")

            strretval = dbac.fn_sp_Execute(arsql, ardata)
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCOMPLETION, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            End If
            Return strretval
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView

    End Function
End Class
