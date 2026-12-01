Imports Microsoft.VisualBasic
Imports DBAccess.DBAccess
Imports System.Data
Imports System.Data.OleDb
Imports System.IO

Public Class clsDaySummaryMail
    Dim cMail As clsMail
    Dim dbac As New DBAccess.DBAccess

    Public Sub DaySummaryMail(ByVal dteDate As Date, ByVal strpath As String)
        Try
            dbac = New DBAccess.DBAccess
            cMail = New clsMail
            SendMail(dteDate, strpath)

        Catch ex As Exception
            Throw ex
        Finally
            dbac = Nothing
            cMail = Nothing
        End Try
    End Sub

    Private Sub SendMail(ByVal dteDate As Date, ByVal strPath As String)
        Dim dsDB As DataSet
        Dim strparam As String = ""

        Dim aOptionsKey As Integer = CInt(ConfigurationManager.AppSettings("AutoMailDelyDate"))

        dteDate = DateAdd(DateInterval.Day, -1, dteDate)

        strparam = dbac.fn_concat("Key", EnumDbtype.DbTypeInteger, aOptionsKey, 0)
        dsDB = dbac.fn_sp_DataSetTblNm("SP_01304_S_AOptions", strparam, "DT")

        If IsDBNull(dsDB.Tables("DT").Rows(0)("Value")) Then
            ''
        Else
            If CDate(dsDB.Tables("DT").Rows(0)("Value")) = dteDate Then
                Exit Sub
            End If
        End If

        If PrePareExcel(dteDate, strPath) Then
            'strparam = dbac.fn_concat("Key", EnumDbtype.DbTypeInteger, aOptionsKey, 1)
            'strparam &= dbac.fn_concat("Value", EnumDbtype.DbTypeVarChar, Format(dteDate, "dd-MMM-yyyy"), 0)
            'dbac.fn_sp_Execute("SP_01305_U_AOptions", strparam)
        End If
    End Sub

    Private Function PrePareExcel(ByVal dteToDate As Date, ByVal strPath As String) As Boolean
        Dim dsExcel As New DataSet
        Dim daExcel As New OleDbDataAdapter
        Dim CMD As OleDbCommand
        Dim conn As New OleDbConnection
        Dim strSQL As String = ""
        Dim strConnString As String = ""
        Dim ds As DataSet
        Dim strparam As String = ""
        Dim intLoop1 As Integer = 0
        Dim intLoop2 As Integer = 0
        Dim dteFromDate As Date
        Dim dsData As DataSet
        Dim strBranch As String
        Dim strConSale As String
        Dim strValue As String = ""
        Dim strFinYear As String = ""
        Dim dr As DataRow
        Dim strFileName As String = ""

        Dim dblPurchase_Cash As Double = 0
        Dim dblPurchase_Credit As Double = 0
        Dim dblTotalPurchase As Double = 0
        Dim dblPayment_Cash As Double = 0
        Dim dblPayment_Cheque As Double = 0
        Dim dblDailyExpenses As Double = 0
        Dim dblSales_Cash As Double = 0
        Dim dblSales_Credit As Double = 0
        Dim dblSales_Card As Double = 0
        Dim dblTotalSales As Double = 0
        Dim dblCollection_Cash As Double = 0
        Dim dblCollection_Cheque As Double = 0
        Dim dblTotalCollection As Double = 0
        Dim dblPaidToHO As Double = 0
        Dim dblBankDeposit_Cash As Double = 0
        Dim dblBankDeposit_Cheque As Double = 0
        Dim dblSTC_In_Value As Double = 0
        Dim dblSTC_Out_Value As Double = 0
        Dim dblCash_Bal As Double = 0
        Dim alAttachment As New ArrayList
        Dim strNULL As String = ""

        Try
            strFileName = strPath & "DaySummary.xls" '"DaySummary_" & Format(dteToDate, "dd-MMM-yyyy") & Session.SessionID & ".xls"

            DeleteFiles(strFileName, False)
            alAttachment.Add(strFileName)

            strConnString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 8.0"
            conn = New OleDbConnection(strConnString)

            dteFromDate = "1-" & MonthName(Month(dteToDate), True) & "-" & Year(dteToDate)

            conn.Open()
            ds = dbac.fn_sp_DataSetTblNm("SP_00050_S_Branches", strparam, "Branch")
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then

                    For intLoop1 = 0 To ds.Tables("Branch").Rows.Count - 1

                        strNULL = strNULL & "," & "NULL"

                        strBranch = ds.Tables("Branch").Rows(intLoop1)("ShortName")

                        strSQL = "CREATE TABLE [" & strBranch & "]" & _
                                 "([Date] SMALLDATETIME, [Pur_Cash] DECIMAL(15, 4), " & _
                                 "[Pur_Credit] DECIMAL(15, 4),[T.Purchase] DECIMAL(15, 4), [Payable] DECIMAL(15, 4), " & _
                                 "[Pymt_Cash] DECIMAL(15, 4), [Pymt_Chq] DECIMAL(15, 4), " & _
                                 "[D.Exp] DECIMAL(15, 4), [Sale_Cash] DECIMAL(15, 4), [Sale_Credit] DECIMAL(15, 4), " & _
                                 "[Sale_Card] DECIMAL(15, 4), [T.Sales] DECIMAL(15, 4), [Coll_Cash] DECIMAL(15, 4), " & _
                                 "[Coll_Chq] DECIMAL(15, 4), [T.Coll] DECIMAL(15, 4), " & _
                                 "[Receivable] DECIMAL(15, 4), [StkVal_Pur] DECIMAL(15, 4), [StkVal_Sal] DECIMAL(15, 4), " & _
                                 "[Paid_HO]	DECIMAL(15, 4), [BnkDep_Cash] DECIMAL(15, 4), [BnkDep_Chq]	DECIMAL(15, 4), " & _
                                 "[BankBal] DECIMAL(15, 4), [Cash_Bal] DECIMAL(15, 4), [STC_In] DECIMAL(15, 4), [STC_Out] DECIMAL(15, 4))"

                        CMD = New OleDbCommand(strSQL, conn)
                        CMD.ExecuteNonQuery()

                        strparam = dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", dteFromDate), 1)
                        strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", dteToDate), 1)
                        strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, ds.Tables("Branch").Rows(intLoop1)("BranchID"), 0)
                        dsData = dbac.fn_sp_DataSetTblNm("RP_00156_S_DaySummary", strparam, "DTReport")

                        If Not dsData Is Nothing Then
                            If dsData.Tables.Count > 0 Then
                                dblPurchase_Cash = 0
                                dblPurchase_Credit = 0
                                dblTotalPurchase = 0
                                dblPayment_Cash = 0
                                dblPayment_Cheque = 0
                                dblDailyExpenses = 0
                                dblSales_Cash = 0
                                dblSales_Credit = 0
                                dblSales_Card = 0
                                dblTotalSales = 0
                                dblCollection_Cash = 0
                                dblCollection_Cheque = 0
                                dblTotalCollection = 0
                                dblPaidToHO = 0
                                dblBankDeposit_Cash = 0
                                dblBankDeposit_Cheque = 0
                                dblSTC_In_Value = 0
                                dblSTC_Out_Value = 0
                                dblCash_Bal = 0

                                For intLoop2 = 0 To dsData.Tables("DTReport").Rows.Count - 1
                                    dr = dsData.Tables("DTReport").Rows(intLoop2)

                                    dblPurchase_Cash += dr("Purchase_Cash")
                                    dblPurchase_Credit += dr("Purchase_Credit")
                                    dblPayment_Cash += dr("Payment_Cash")
                                    dblTotalPurchase += dr("TotalPurchase")
                                    dblPayment_Cheque += dr("Payment_Cheque")
                                    dblDailyExpenses += dr("DailyExpenses")
                                    dblSales_Cash += dr("Sales_Cash")
                                    dblSales_Credit += dr("Sales_Credit")
                                    dblSales_Card += dr("Sales_Card")
                                    dblTotalSales += dr("TotalSales")
                                    dblCollection_Cash += dr("Collection_Cash")
                                    dblCollection_Cheque += dr("Collection_Cheque")
                                    dblTotalCollection += dr("TotalCollection")
                                    dblPaidToHO += dr("PaidToHO")
                                    dblBankDeposit_Cash += dr("BankDeposit_Cash")
                                    dblBankDeposit_Cheque += dr("BankDeposit_Cheque")
                                    dblSTC_In_Value += dr("STC_In_Value")
                                    dblSTC_Out_Value += dr("STC_Out_Value")
                                    dblCash_Bal += dr("CashBalance")

                                    strSQL = "INSERT INTO [" & strBranch & "] VALUES("
                                    strSQL &= "'" & Format(dr("Date"), "dd-MMM-yyyy") & "'" & ", "
                                    strSQL &= ZeroToNull(dr("Purchase_Cash")) & ", "
                                    strSQL &= ZeroToNull(dr("Purchase_Credit")) & ", "
                                    strSQL &= ZeroToNull(dr("TotalPurchase")) & ", "
                                    strSQL &= ZeroToNull(dr("Payable")) & ", "
                                    strSQL &= ZeroToNull(dr("Payment_Cash")) & ", "
                                    strSQL &= ZeroToNull(dr("Payment_Cheque")) & ", "
                                    strSQL &= ZeroToNull(dr("DailyExpenses")) & ", "
                                    strSQL &= ZeroToNull(dr("Sales_Cash")) & ", "
                                    strSQL &= ZeroToNull(dr("Sales_Credit")) & ", "
                                    strSQL &= ZeroToNull(dr("Sales_Card")) & ", "
                                    strSQL &= ZeroToNull(dr("TotalSales")) & ", "
                                    strSQL &= ZeroToNull(dr("Collection_Cash")) & ", "
                                    strSQL &= ZeroToNull(dr("Collection_Cheque")) & ", "
                                    strSQL &= ZeroToNull(dr("TotalCollection")) & ", "
                                    strSQL &= ZeroToNull(dr("Receivable")) & ", "
                                    strSQL &= ZeroToNull(dr("StockValue_Purchase")) & ", "
                                    strSQL &= ZeroToNull(dr("StockValue_Sales")) & ", "
                                    strSQL &= ZeroToNull(dr("PaidToHO")) & ", "
                                    strSQL &= ZeroToNull(dr("BankDeposit_Cash")) & ", "
                                    strSQL &= ZeroToNull(dr("BankDeposit_Cheque")) & ", "
                                    strSQL &= ZeroToNull(dr("BankBalance")) & ", "
                                    strSQL &= ZeroToNull(dr("CashBalance")) & ", "
                                    strSQL &= ZeroToNull(dr("STC_In_Value")) & ", "
                                    strSQL &= ZeroToNull(dr("STC_Out_Value"))

                                    strSQL &= ")"

                                    CMD = New OleDbCommand(strSQL, conn)
                                    CMD.ExecuteNonQuery()
                                Next intLoop2
                                If intLoop2 > 0 Then
                                    strSQL = "INSERT INTO [" & strBranch & "]([Date]) VALUES(NULL)"
                                    CMD = New OleDbCommand(strSQL, conn)
                                    CMD.ExecuteNonQuery()

                                    strSQL = "INSERT INTO [" & strBranch & "] VALUES("
                                    strSQL &= "NULL " & ", "
                                    strSQL &= ZeroToNull(dblPurchase_Cash) & ", "
                                    strSQL &= ZeroToNull(dblPurchase_Credit) & ", "
                                    strSQL &= ZeroToNull(dblTotalPurchase) & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= ZeroToNull(dblPayment_Cash) & ", "
                                    strSQL &= ZeroToNull(dblPayment_Cheque) & ", "
                                    strSQL &= ZeroToNull(dblDailyExpenses) & ", "
                                    strSQL &= ZeroToNull(dblSales_Cash) & ", "
                                    strSQL &= ZeroToNull(dblSales_Credit) & ", "
                                    strSQL &= ZeroToNull(dblSales_Card) & ", "
                                    strSQL &= ZeroToNull(dblTotalSales) & ", "
                                    strSQL &= ZeroToNull(dblCollection_Cash) & ", "
                                    strSQL &= ZeroToNull(dblCollection_Cheque) & ", "
                                    strSQL &= ZeroToNull(dblTotalCollection) & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= ZeroToNull(dblPaidToHO) & ", "
                                    strSQL &= ZeroToNull(dblBankDeposit_Cash) & ", "
                                    strSQL &= ZeroToNull(dblBankDeposit_Cheque) & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= "NULL" & ", "
                                    strSQL &= ZeroToNull(dblSTC_In_Value) & ", "
                                    strSQL &= ZeroToNull(dblSTC_Out_Value)

                                    strSQL &= ")"
                                    CMD = New OleDbCommand(strSQL, conn)
                                    CMD.ExecuteNonQuery()
                                End If
                            End If
                        End If
                    Next intLoop1
                End If
            End If

            'Cons.
            ds = dbac.fn_sp_DataSetTblNm("SP_10502_S_Company", Nothing, "Company")
            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    strFinYear = ds.Tables("Company").Rows(0)("CurFinYear")
                End If
            End If

            If strFinYear <> "" Then
                'Prev FinYear
                strparam = dbac.fn_concat("CurFinYear", EnumDbtype.DbTypeInteger, strFinYear, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_10501_S_DaySumConsSales", strparam, "Sales")

                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        strConSale = "Cons_Sales ([Month] VARCHAR(10)"
                        strBranch = ""
                        intLoop1 = 0
                        intLoop2 = 0
                        For intLoop1 = 1 To ds.Tables(0).Columns.Count - 1
                            strBranch = strBranch & ", [" & ds.Tables(0).Columns(intLoop1).Caption.Trim & "] " & " DECIMAL(15, 4)"
                        Next
                        strSQL = "CREATE TABLE " & strConSale & strBranch & ")"
                        CMD = New OleDbCommand(strSQL, conn)
                        CMD.ExecuteNonQuery()

                        intLoop1 = 0
                        intLoop2 = 0
                        For intLoop1 = 0 To ds.Tables(0).Rows.Count - 1
                            strValue = "'" & ds.Tables(0).Rows(intLoop1)(0).ToString & "',"
                            For intLoop2 = 1 To ds.Tables(0).Columns.Count - 1
                                strValue = strValue & IIf(IsDBNull(ds.Tables(0).Rows(intLoop1)(intLoop2)), "NULL", ds.Tables(0).Rows(intLoop1)(intLoop2)) & ","
                            Next
                            strValue = strValue.Substring(0, Len(strValue) - 1)
                            strSQL = "INSERT INTO [Cons_Sales] VALUES (" & strValue & " )"
                            CMD = New OleDbCommand(strSQL, conn)
                            CMD.ExecuteNonQuery()
                        Next
                    End If
                End If

                'Current FinYear
                strparam = dbac.fn_concat("CurFinYear", EnumDbtype.DbTypeInteger, Val(strFinYear) - 1, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_10501_S_DaySumConsSales", strparam, "Sales")

                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        strNULL = "(NULL" & strNULL & ",NULL)"
                        strSQL = "INSERT INTO [Cons_Sales] VALUES " & strNULL & ""
                        CMD = New OleDbCommand(strSQL, conn)
                        CMD.ExecuteNonQuery()
                        intLoop1 = 0
                        intLoop2 = 0
                        For intLoop1 = 0 To ds.Tables(0).Rows.Count - 1
                            strValue = "'" & ds.Tables(0).Rows(intLoop1)(0).ToString & "',"
                            For intLoop2 = 1 To ds.Tables(0).Columns.Count - 1
                                strValue = strValue & IIf(IsDBNull(ds.Tables(0).Rows(intLoop1)(intLoop2)), "NULL", ds.Tables(0).Rows(intLoop1)(intLoop2)) & ","
                            Next
                            strValue = strValue.Substring(0, Len(strValue) - 1)
                            strSQL = "INSERT INTO [Cons_Sales] VALUES (" & strValue & " )"
                            CMD = New OleDbCommand(strSQL, conn)
                            CMD.ExecuteNonQuery()
                        Next
                    End If
                End If
            End If

            conn.Close()
            cMail.sentmail(ConfigurationManager.AppSettings("FromMailId"), ConfigurationManager.AppSettings("ToMailId"), "Day Summary for " & Format(dteFromDate, "MMM-yyyy"), "", alAttachment)
            PrePareExcel = True
        Catch ex As Exception
            PrePareExcel = False
            Throw ex
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn = Nothing
        End Try
    End Function

    Private Function ZeroToNull(ByVal dblValue As Object) As String
        If (dblValue & "") = 0 Then
            Return "NULL"
        Else
            Return dblValue
        End If
    End Function

    Private Function DeleteFiles(ByVal strPath As String, Optional ByVal bolMultiple As Boolean = True, Optional ByVal strWildCards As String = "") As Boolean
        Dim strFiles() As String
        Dim intLoop As Integer
        Dim strFileName As String

        Try
            If Not bolMultiple Then
                If File.Exists(strPath) Then
                    File.Delete(strPath)
                End If
            Else
                If strWildCards > "" Then
                    strFiles = Directory.GetFiles(strPath, strWildCards)
                Else
                    strFiles = Directory.GetFiles(strPath)
                End If

                For intLoop = 0 To strFiles.Length - 1
                    strFileName = Mid(strFiles(intLoop), InStrRev(strFiles(intLoop), "\") + 1)

                    If File.Exists(strFiles(intLoop)) Then
                        File.Delete(strFiles(intLoop))
                    End If
                Next intLoop
            End If

            Return True

        Catch ex As Exception
            Throw ex
        End Try
    End Function
End Class
