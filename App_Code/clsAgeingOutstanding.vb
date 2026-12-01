Imports Microsoft.VisualBasic
Imports DBAccess.DBAccess
Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Security.Principal

Public Class clsAgeingOutstanding
    Dim cMail As clsMail
    Dim dbac As New DBAccess.DBAccess
    Dim conn As New OleDbConnection
    Public Sub sbAgeingOutStandings(ByVal dteDate As Date, ByVal strpath As String)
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
        Const aOptionsKey As Integer = 148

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
            strparam = dbac.fn_concat("Key", EnumDbtype.DbTypeInteger, aOptionsKey, 1)
            strparam &= dbac.fn_concat("Value", EnumDbtype.DbTypeVarChar, Format(dteDate, "dd-MMM-yyyy"), 0)
            dbac.fn_sp_Execute("SP_01305_U_AOptions", strparam)
        End If
    End Sub
    Private Function PrePareExcel(ByVal dteToDate As Date, ByVal strPath As String) As Boolean
        Dim CMD As OleDbCommand
        Dim strSQL As String = ""
        Dim strConnString As String = ""
        Dim ds As DataSet
        Dim dteFromDate As Date
        Dim dr As DataRow
        Dim strFileName As String = ""

        Dim dsGroupLedgerEmail As DataSet
        ' Dim dsFAOutStandings As New DS_FA_AgeingOutStanding
        Dim dsFAOutStandings As DataSet
        Dim strParam As String = ""
        Dim arSQLNM As New ArrayList
        Dim arTblNM As New ArrayList
        Dim arData As New ArrayList
        Dim alAttachment As New ArrayList
        Try
            arSQLNM.Add("SP_10603_S_GroupLedgerEmail")
            arTblNM.Add("GEL")
            arData.Add("")
            dsGroupLedgerEmail = dbac.fn_sp_DataSetTblNm(arSQLNM, arData, arTblNM)

            If Not dsGroupLedgerEmail Is Nothing Then
                If dsGroupLedgerEmail.Tables("GEL").Rows.Count > 0 Then
                    For intLoop As Integer = 0 To dsGroupLedgerEmail.Tables("GEL").Rows.Count - 1
                        strFileName = strPath & "FA_AgeingOutStandings_" & dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("Ledger") & "_" & Replace(Replace(Replace(Format(DateAdd(DateInterval.Day, -1, dteToDate), "dd-MMM-yyyy"), "-", ""), " ", ""), ":", "") & "_" & Now.Millisecond.ToString & ".xls"
                        'strFileName = strPath & "FA_AgeingOutStandings_" & dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("Ledger") & "_" & dbac.fn_LocalDtTime(dteToDate.ToOADate()) & ".xls"
                        'DeleteFiles(strFileName, False)
                        alAttachment.Add(strFileName)
                        strConnString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 8.0"
                        conn = New OleDbConnection(strConnString)
                        conn.Open()
                        strParam = ""
                        Dim bolFlag As Boolean = False
                        ds = dbac.fn_sp_DataSetTblNm("SP_00050_S_Branches", strParam, "Branch")
                        If Not ds Is Nothing Then
                            If ds.Tables.Count > 0 Then
                                For intBrCnt As Integer = 0 To ds.Tables("Branch").Rows.Count - 1
                                    strParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                    strParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ds.Tables("Branch").Rows(intBrCnt)("BranchID"), 1)
                                    strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dteToDate, 1) ' dteToDate - "24-Nov-2010"
                                    strParam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
                                    strParam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("FA_LedgerID"), 1) 'dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("FA_LedgerID")
                                    strParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                    strParam &= dbac.fn_concat("FA_LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                                    strParam &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                                    dsFAOutStandings = dbac.fn_sp_DataSetTblNm("RP_00033_S_FA_AgingOutstandingsMail", strParam, "dtOutstandings")
                                    Dim strCol As String = ""
                                    If Not dsFAOutStandings Is Nothing Then
                                        If dsFAOutStandings.Tables("dtOutstandings").Columns.Count > 0 And dsFAOutStandings.Tables("dtOutstandings").Rows.Count > 0 Then
                                            For intColumns As Integer = 0 To dsFAOutStandings.Tables("dtOutstandings").Columns.Count - 1
                                                If strCol = "" Then
                                                    'If dsFAOutStandings.Tables("dtOutstandings").Columns(intColumns).ColumnName <> "CompanyID" Then
                                                    strCol = dsFAOutStandings.Tables("dtOutstandings").Columns(intColumns).ToString & "  VARCHAR(100)"
                                                    'End If
                                                Else
                                                    If dsFAOutStandings.Tables("dtOutstandings").Columns(intColumns).ColumnName <> "FA_LedgerID" Then
                                                        strCol = strCol & ", [" & Mid(dsFAOutStandings.Tables("dtOutstandings").Columns(intColumns).ToString, 5) & "]  DECIMAL(15,2)"
                                                    End If
                                                End If
                                            Next
                                            'strSQL = "CREATE TABLE AgeingOutstandings" & intBrCnt & "(" & strCol & ")"
                                            strSQL = "CREATE TABLE [" & ds.Tables("Branch").Rows(intBrCnt)("Name") & "](" & strCol & ")"

                                            CMD = New OleDbCommand(strSQL, conn)
                                            CMD.ExecuteNonQuery()
                                            bolFlag = True

                                            For intI As Integer = 0 To dsFAOutStandings.Tables("dtOutstandings").Rows.Count - 1
                                                dr = dsFAOutStandings.Tables("dtOutstandings").Rows(intI)
                                                'strSQL = "INSERT INTO AgeingOutstandings" & intBrCnt & " VALUES("
                                                strSQL = "INSERT INTO [" & ds.Tables("Branch").Rows(intBrCnt)("Name") & "] VALUES("
                                                strSQL &= "'" & dr("LedgerName") & "'"
                                                For intJ As Integer = 2 To dsFAOutStandings.Tables("dtOutstandings").Columns.Count - 1
                                                    strSQL &= "," & ZeroToNull(dr(intJ))
                                                Next
                                                strSQL &= ")"
                                                CMD = New OleDbCommand(strSQL, conn)
                                                CMD.ExecuteNonQuery()
                                            Next
                                        End If

                                        'If dsFAOutStandings.Tables("dtOutstandings").Rows.Count > 0 Then
                                        '    For intI As Integer = 0 To dsFAOutStandings.Tables("dtOutstandings").Rows.Count - 1
                                        '        dr = dsFAOutStandings.Tables("dtOutstandings").Rows(intI)
                                        '        'strSQL = "INSERT INTO AgeingOutstandings" & intBrCnt & " VALUES("
                                        '        strSQL = "INSERT INTO [" & ds.Tables("Branch").Rows(intBrCnt)("Name") & "] VALUES("
                                        '        strSQL &= "'" & dr("LedgerName") & "'"
                                        '        For intJ As Integer = 2 To dsFAOutStandings.Tables("dtOutstandings").Columns.Count - 1
                                        '            strSQL &= "," & ZeroToNull(dr(intJ))
                                        '        Next
                                        '        strSQL &= ")"
                                        '        CMD = New OleDbCommand(strSQL, conn)
                                        '        CMD.ExecuteNonQuery()
                                        '    Next
                                        'End If
                                    End If
                                Next
                            End If
                        End If
                        conn.Close()
                        'If Not dsFAOutStandings Is Nothing Then
                        '    If dsFAOutStandings.Tables("dtOutstandings").Rows.Count > 0 And bolFlag Then
                        '        cMail.sentmail(ConfigurationManager.AppSettings("FromMailId"), dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("Email"), "Ageing OutStandings Report As On " & Format(dteToDate, "dd-MMM-yyyy"), "", alAttachment)
                        '    End If
                        'End If
                        If bolFlag Then
                            cMail.sentmail(ConfigurationManager.AppSettings("FromMailId"), dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("Email"), "Ageing OutStandings Report As On " & Format(dteToDate, "dd-MMM-yyyy"), "", alAttachment)
                        ElseIf bolFlag = False Then
                            cMail.SendMail_NoAttachment(ConfigurationManager.AppSettings("FromMailId"), dsGroupLedgerEmail.Tables("GEL").Rows(intLoop)("Email"), "Ageing OutStandings Report As On " & Format(dteToDate, "dd-MMM-yyyy"), "There is no record to display")
                        End If
                        alAttachment.Clear()
                    Next
                    PrePareExcel = True
                End If
            End If
        Catch ex As Exception
            PrePareExcel = False
            Throw ex
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn.Dispose()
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
                    If conn.State = ConnectionState.Open Then
                        conn.Close()
                    End If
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
