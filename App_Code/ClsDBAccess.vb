'Author : Bharathi B
'Date   : 21.Oct.2007
'Purpose: Holds the General Functions which Helps to Communicate with the Database
'Project: Mehala
Imports System.Data.OleDb
Imports System.Configuration
Imports System.Text.RegularExpressions
Imports System
Imports System.IO
Imports System.Data
Imports System.Globalization
Imports System.Web.UI.WebControls
Imports System.Xml
Imports System.Security.Cryptography

Namespace ClsDBAccess
    Public Class ClsDBAccess
        Dim dbCon As OleDbConnection
        Dim dbCmd As OleDbCommand
        Dim dbDs As DataSet
        Dim dbAdap As OleDbDataAdapter
        'Panneer 21-Jan-2010
        Dim oDataBaseTrans As OleDbTransaction
        'Panneer 21-Jan-2010
#Region "Property"

        Private _ModuleId As Integer
        Private _ModuleName As String
        Private _ModuleURL As String
        Private _CompanyName As String
        Public Property CompanyName() As String
            Get
                Return Me._CompanyName
            End Get
            Set(ByVal value As String)
                Me._CompanyName = value
            End Set
        End Property
        Public Property ModuleId() As Integer
            Get
                Return Me._ModuleId
            End Get
            Set(ByVal Value As Integer)
                Me._ModuleId = Value
            End Set
        End Property
        Public Property ModuleName() As String
            Get
                Return Me._ModuleName
            End Get
            Set(ByVal Value As String)
                Me._ModuleName = Value
            End Set
        End Property
        Public Property ModuleURL() As String
            Get
                Return Me._ModuleURL
            End Get
            Set(ByVal Value As String)
                Me._ModuleURL = Value
            End Set
        End Property
#End Region

        Public Enum EnumDbtype
            DbTypeVarChar = 200
            DbTypeChar = 129
            DbTypeInteger = 3
            DbTypeDBDate = 133
            DbTypeDate = 7
            DbTypeBinary = 128
            DbTypeBoolean = 11
            DbTypeCurrency = 6
            DbTypeNumeric = 131
            DbTypeEmpty = 0
            DbTypeBigInt = 20
            DbTypeTinyInt = 16
            DbTypeSmallInt = 2
            DbTypeByte = 250
        End Enum
        Public Enum EnumIndex
            EnumIndex0 = 0
            EnumIndex1 = 1
            EnumIndex2 = 2
        End Enum
        Public Function fn_dt_mmdd_ddMMM(ByVal strdt As String)
            Try
                strdt.Replace("-", "/")
                Dim dt As Date = CDate(strdt)
                strdt = (dt.ToString("dd-MMM-yyyy", DateTimeFormatInfo.InvariantInfo))
                Return strdt
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            End Try
        End Function
        Public Function fn_reverseHTMLBreak(ByVal strData As String)
            strData = strData.Replace("<br/>", Chr(13))
            strData = strData.Replace("&quot;", Chr(34))
            '  strData = strData.Replace("&lsquo;", Chr(39))
            Return strData
        End Function
        Public Function fn_LocalDt(ByVal offset As Double)
            Try
                Dim dbac = New ClsDBAccess
                Dim dt As DateTime = DateTime.Now
                Dim utcDateTime As DateTime = dt.ToUniversalTime()
                Dim resultDateTime As DateTime = utcDateTime.AddHours(Double.Parse(offset))
                Return (fn_dt_mmdd_ddMMM(resultDateTime.ToShortDateString))
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message.ToString)
                'Else
                Return Nothing
                'End If
            End Try
        End Function
        Public Function fn_LocalDtTime(ByVal offset As Double)
            Try
                Dim dt As DateTime = DateTime.Now
                Dim utcDateTime As DateTime = dt.ToUniversalTime()
                Dim resultDateTime As DateTime = utcDateTime.AddHours(Double.Parse(offset))
                Return (fn_dt_mmdd_ddMMM(resultDateTime.ToShortDateString) & " " & Format(resultDateTime, "HH:mm"))
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message.ToString)
                'Else
                Return Nothing
                'End If
            End Try
        End Function
        ' Function to Connect to Database and the Connection String in Config
        Public Sub sb_dbConnection()

            dbCon = Nothing
            If _CompanyName Is Nothing Or _CompanyName = "" Then
                dbCon = New OleDbConnection(ConfigurationSettings.AppSettings("ConnectionInfo"))
            Else
                dbCon = New OleDbConnection(ConfigurationSettings.AppSettings("ConnectionInfo") & _CompanyName)
            End If

            Try
                dbCon.Open()
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                ' dbCon = Nothing
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
                dbCon.Dispose()
            End Try

        End Sub
        ' Function to DisConnect from Database
        Public Sub sb_dbConClose()
            Try
                dbCmd = Nothing
                dbDs = Nothing
                dbAdap = Nothing

                If (dbCon.State = ConnectionState.Open) Then
                    dbCon.Close()
                    dbCon.Dispose()
                    '    dbCmd.Dispose()
                End If
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
            End Try
        End Sub
        'Sub sb_DtDelete(ByRef dt As DataTable)
        '    Try
        '        Dim dt1 = dt
        '        Dim strCurrentMode As String = "ICURRENT_AMD='X'"
        '        Dim i As Int16
        '        If (dt1.Rows.Count > 1) Then
        '            Dim drDel() As DataRow
        '            drDel = dt1.Select(strCurrentMode)
        '            If (drDel.Length >= 1) Then
        '                For i = 0 To drDel.Length - 1
        '                    Dim delIndex As Int16 = dt1.Rows.IndexOf(drDel(i))
        '                    dt1.Rows(delIndex).Delete()
        '                Next
        '            End If
        '        End If
        '    Catch ex As Exception
        '        sb_ErrorDetails(ex.Message, False)
        '    End Try

        'End Sub
        Function fn_UpdateDetail_Dt(ByVal dt As DataTable) As DataRow()
            Try
                Dim dr() As DataRow
                dr = dt.Select("ICURRENT_AMD<>'N'")
                Return dr
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                ' End If
            End Try
        End Function
        Function fn_UpdateDetail_Dt_DX(ByVal dt As DataTable) As DataRow()
            Try
                Dim dr() As DataRow
                dr = dt.Select("ICURRENT_AMD<>'D' and ICURRENT_AMD<>'X'")
                Return dr
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                Return Nothing
            End Try
        End Function
        Function fn_UpdateDetail_Dt_X(ByVal dt As DataTable) As DataRow()
            Try
                Dim dr() As DataRow
                dr = dt.Select("ICURRENT_AMD<>'X'")
                Return dr
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            End Try
        End Function
        Function fn_UpdateDetail_Dt_NDX(ByVal dt As DataTable) As DataRow()
            Try
                Dim dr() As DataRow
                dr = dt.Select("ICURRENT_AMD<>'D' and ICURRENT_AMD<>'X' and ICURRENT_AMD<>'N'")
                Return dr
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            End Try
        End Function
        Function fn_UpdateDetail(ByVal dt As DataTable) As DataView
            Try
                Dim dv As DataView = dt.DefaultView
                dv.RowFilter = "ICURRENT_AMD<>'N'"

                Return dv
                '   Dim dtlocal As New DataTable
                'Dim intIndex As Int16
                'For intIndex = 0 To dt.Columns.Count - 1
                '    dtlocal.Columns.Add(dt.Columns(intIndex).ColumnName)
                'Next
                'Dim Dv As New DataView
                ' Dim dr() As DataRow

                'dtlocal.Rows.Clear()
                '  dr = dt.Select("IBASE_AMD='U' and ICURRENT_AMD='D'")

                'For intIndex = 0 To dr.Length - 1
                '    'dtlocal.Rows.Add(dr(intRowIndex))
                '    dtlocal.ImportRow(dr(intIndex))
                'Next
                'dtlocal.AcceptChanges()
                'dr = Nothing


                'dr = dt.Select("IBASE_AMD='U' and ICURRENT_AMD='U'")
                'For intIndex = 0 To dr.Length - 1
                '    'dtlocal.Rows.Add(dr(intRowIndex))
                '    dtlocal.ImportRow(dr(intIndex))
                'Next
                'dtlocal.AcceptChanges()
                'dr = Nothing

                'dr = dt.Select("IBASE_AMD='I' and ICURRENT_AMD='I'")
                'For intIndex = 0 To dr.Length - 1
                '    dtlocal.ImportRow(dr(intIndex))
                'Next
                'dtlocal.AcceptChanges()
                'dr = Nothing

                'dr = dt.Select("IBASE_AMD='I' and ICURRENT_AMD='U'")
                'For intIndex = 0 To dr.Length - 1
                '    'dtlocal.Rows.Add(dr(intRowIndex))
                '    dtlocal.ImportRow(dr(intIndex))
                'Next
                'dtlocal.AcceptChanges()
                'dr = Nothing

                'Return dtlocal

            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            End Try

        End Function
        Public Overloads Function fn_sp_Execute_Del(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String

            ' Executing multiple STORED QUERIES in Array List for Insertion with auto number retrieval with names appending with start and end index of parameters
            ' For Insertion of One to many Relationship with autonumber generation and insertion into the detail table
            Dim intindex, intcount As Int16
            Dim intsqindex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter

            Dim dbTrans As OleDbTransaction
            dbTrans = Nothing
            Dim lautonum
            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure

                Dim strarrdata As Array

                For intsqindex = 0 To strSQNM.Count - 1
                    dbCmd.CommandText = strSQNM(intsqindex).ToString
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (strsqldata(intsqindex) <> "") Then
                        strarrdata = strsqldata(intsqindex).Split("~")
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2) = "") Then
                                dbparam.Value = DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If

                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    intcount = dbCmd.ExecuteNonQuery()
                Next

                dbTrans.Commit()
                Return 1
            Catch ex As Exception
                '  sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return ex.Message
                Else
                    Return ex.Message.ToString
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Overloads Function fn_sp_Execute_Del(ByVal strSQNM As String, ByVal strsqldata As String) As String
            Try
                Dim spnm As New ArrayList
                spnm.Add(strSQNM)
                Dim spdatanm As New ArrayList
                spdatanm.Add(strsqldata)
                Return (fn_sp_Execute_Del(spnm, spdatanm))
            Catch ex As Exception
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return ex.Message
                Else
                    Return ex.Message.ToString
                End If
            End Try

        End Function
        Public Overloads Function fn_sp_Execute(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionaltimeout As Integer = 0) As String

            ' Executing multiple STORED QUERIES in Array List for Insertion with auto number retrieval with names appending with start and end index of parameters
            ' For Insertion of One to many Relationship with autonumber generation and insertion into the detail table
            Dim intindex, intcount As Int16
            Dim intsqindex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter

            Dim dbTrans As OleDbTransaction
            dbTrans = Nothing
            Dim lautonum
            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                If intOptionaltimeout <> 0 Then
                    dbCmd.CommandTimeout = intOptionaltimeout
                End If
                dbTrans = dbCon.BeginTransaction()

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure

                Dim strarrdata As Array

                For intsqindex = 0 To strSQNM.Count - 1
                    dbCmd.CommandText = strSQNM(intsqindex).ToString
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (strsqldata(intsqindex) <> "") Then
                        strarrdata = strsqldata(intsqindex).Split("~")
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            'If (strdata(EnumIndex.EnumIndex2) = "") Then
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    intcount = dbCmd.ExecuteNonQuery()
                Next

                dbTrans.Commit()
                Return 1
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return ex.Message
                Else
                    Dim strError() As String = ex.Message.ToString().Split(":")
                    If (ex.Message.StartsWith("Credit & Debit total should be equal.")) Then
                        Return "Credit & Debit total should be equal."

                    ElseIf (ex.Message.Contains("Already Exists")) Then
                        Return ex.Message
                    ElseIf (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        If strError.Length > 1 Then
                            If strError(0) = "-90" Then
                                Return strError(1)
                            End If
                        Else
                            Return -1
                        End If
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Overloads Function fn_sp_Execute(ByVal strSQNM As String, ByVal strsqldata As String, Optional ByVal intOptionaltimeout As Integer = 0) As String
            Dim spnm As New ArrayList
            spnm.Add(strSQNM)
            Dim spdatanm As New ArrayList
            spdatanm.Add(strsqldata)
            Return (fn_sp_Execute(spnm, spdatanm, intOptionaltimeout))
        End Function
        Public Overloads Function fn_sp_ExecuteV1(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionaltimeout As Integer = 0) As String

            ' Executing multiple STORED QUERIES in Array List for Insertion with auto number retrieval with names appending with start and end index of parameters
            ' For Insertion of One to many Relationship with autonumber generation and insertion into the detail table
            Dim intindex, intcount As Int16
            Dim intsqindex As Int16
            Dim rowDelimiter As String = "~"
            Dim colDelimiter As String = "#"
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter

            Dim dbTrans As OleDbTransaction
            dbTrans = Nothing
            Dim lautonum
            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionaltimeout <> 0 Then
                    dbCmd.CommandTimeout = intOptionaltimeout
                End If
                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure

                Dim strarrdata As Array

                For intsqindex = 0 To strSQNM.Count - 1
                    dbCmd.CommandText = strSQNM(intsqindex).ToString
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (strsqldata(intsqindex) <> "") Then
                        strarrdata = strsqldata(intsqindex).Split(rowDelimiter)
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split(colDelimiter)
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            'If (strdata(EnumIndex.EnumIndex2) = "") Then
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    intcount = dbCmd.ExecuteNonQuery()
                Next

                dbTrans.Commit()
                Return 1
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return ex.Message
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Overloads Function fn_sp_ExecuteV1(ByVal strSQNM As String, ByVal strsqldata As String) As String
            Dim spnm As New ArrayList
            spnm.Add(strSQNM)
            Dim spdatanm As New ArrayList
            spdatanm.Add(strsqldata)
            Return (fn_sp_ExecuteV1(spnm, spdatanm))
        End Function
        Public Overloads Function fn_sp_DataSet(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            ' Executing multiple STORED QUERIES in Array List with names appending with start and end index of parameters
            Dim intindex As Int16
            Dim intsqindex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim strarrdata As Array

            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If
                dbCmd.CommandType = CommandType.StoredProcedure

                For intsqindex = 0 To strSQNM.Count - 1
                    dbCmd.CommandText = strSQNM(intsqindex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (strsqldata(intsqindex) <> "") Then
                        strarrdata = strsqldata(intsqindex).Split("~")
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            '  dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    dbAdap = New OleDbDataAdapter(dbCmd)
                    dbAdap.Fill(ds, intsqindex)
                Next
                Return ds
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Overloads Function fn_sp_DataSet(ByVal strSQNM As String, ByVal strsqldata As String, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            Dim spnm As New ArrayList
            spnm.Add(strSQNM)
            Dim spdatanm As New ArrayList
            spdatanm.Add(strsqldata)
            Return (fn_sp_DataSet(spnm, spdatanm, intOptionalTimeOut))
        End Function
        Public Overloads Function fn_sp_DataSetTblNm(ByVal arSQNM As ArrayList, ByVal arsqldata As ArrayList, ByVal arTblNm As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            ' Executing multiple STORED QUERIES in Array List with names appending with start and end index of parameters
            Dim intindex As Int16
            Dim intsqindex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim strarrdata As Array
            Try
                'Threading.Thread.Sleep(1000)
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If
                dbCmd.CommandType = CommandType.StoredProcedure

                For intsqindex = 0 To arSQNM.Count - 1
                    dbCmd.CommandText = arSQNM(intsqindex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (arsqldata(intsqindex) <> "") Then
                        strarrdata = arsqldata(intsqindex).Split("~")
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            '  dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    dbAdap = New OleDbDataAdapter(dbCmd)
                    'dbAdap.Fill(ds, intsqindex)
                    dbAdap.Fill(ds, arTblNm(intsqindex))
                Next

                Return ds
            Catch ex As Exception

                sb_ErrorDetails(ex.Message, True)
                'Dim strParamDet = fn_concat("Moduleid", Me.EnumDbtype.DbTypeInteger, Me.ModuleId, 1)
                '    strParamDet &= fn_concat("Error ", Me.EnumDbtype.DbTypeVarChar, ex.Message.ToString & "\n" & ex.InnerException.Message & "\n" & dbCmd.CommandText.ToString, 0)
                '    fn_sp_Execute("SP_00311_I_ErrorLog", strParamDet)
                'Dim str As String = ex.Message
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            Finally
                sb_dbConClose()
            End Try
        End Function
        Sub sb_ErrorDetails(ByVal StrErrMsg As String, ByVal bolcmd As Boolean)
            Try
                Dim strParamDet As String = ""
                Dim intparam As Int16
                Dim strErrorparam As String = ""
                If (bolcmd = True) Then
                    For intparam = 0 To dbCmd.Parameters.Count - 1
                        Select Case dbCmd.Parameters(intparam).OleDbType
                            Case OleDbType.BSTR, OleDbType.Char, OleDbType.Date, OleDbType.DBDate, OleDbType.DBTime, OleDbType.DBTimeStamp, OleDbType.LongVarChar, OleDbType.LongVarWChar, OleDbType.VarChar, OleDbType.VarWChar, OleDbType.WChar
                                strErrorparam &= "" & dbCmd.Parameters(intparam).Value & ","
                            Case OleDbType.Boolean
                                If (dbCmd.Parameters(intparam).Value = True) Then
                                    strErrorparam &= "1,"
                                Else
                                    strErrorparam &= "0,"
                                End If

                            Case Else
                                strErrorparam &= dbCmd.Parameters(intparam).Value & ","
                        End Select
                    Next
                    If (dbCmd.Parameters.Count > 0) Then
                        strErrorparam = strErrorparam.Substring(0, strErrorparam.Length - 1)
                    End If
                End If
                strParamDet = fn_concat("Moduleid", Me.EnumDbtype.DbTypeInteger, Me.ModuleId, 1)
                If (Not dbCmd Is Nothing) Then
                    If (strErrorparam.Trim <> "") Then
                        strParamDet &= fn_concat("Error ", Me.EnumDbtype.DbTypeVarChar, StrErrMsg & ";URL:" & Me.ModuleURL & ";ProcNm:" & dbCmd.CommandText.ToString & " ;Param:" & strErrorparam, 1)
                    Else
                        strParamDet &= fn_concat("Error ", Me.EnumDbtype.DbTypeVarChar, StrErrMsg & ";URL:" & Me.ModuleURL & ";ProcNm:" & dbCmd.CommandText.ToString & ";", 1)
                    End If
                Else
                    strParamDet &= fn_concat("Error ", Me.EnumDbtype.DbTypeVarChar, StrErrMsg & ";URL:" & Me.ModuleURL, 1)
                End If
                strParamDet &= fn_concat("BranchID", Me.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strParamDet &= fn_concat("ExecutiveID", Me.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                strParamDet &= fn_concat("IPAddress", Me.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("IPAddress"), 0)

                dbCmd.Dispose()
                fn_sp_Execute("SP_00311_I_ErrorLog", strParamDet)
            Catch ex As Exception
                sb_dbConClose()
            End Try
        End Sub
        Public Overloads Function fn_sp_DataSetTblNm(ByVal strSQNM As String, ByVal strsqldata As String, ByVal strsqlTblNm As String, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            Dim arspnm As New ArrayList
            arspnm.Add(strSQNM)
            Dim arspdata As New ArrayList
            arspdata.Add(strsqldata)

            Dim arspTblNm As New ArrayList
            arspTblNm.Add(strsqlTblNm)

            Return (fn_sp_DataSetTblNm(arspnm, arspdata, arspTblNm, intOptionalTimeOut))
        End Function
        Public Sub sb_SelectInList(ByRef ddList As DropDownList, ByVal strValue As String)
            Try
                Dim itemToSelect As ListItem = ddList.Items.FindByValue(strValue)
                If Not itemToSelect Is Nothing Then
                    ddList.SelectedValue = strValue
                Else
                    ddList.SelectedValue = -1
                End If
            Catch ex As System.Exception
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
            End Try
        End Sub

        'Function fnFormatGrid(ByVal tgnm As String, ByVal xmlFileNm As String) As String

        '    Dim m_xmld As XmlDocument
        '    Dim m_nodelist As XmlNodeList
        '    Dim m_node, nnode As XmlNode
        '    Dim strFormat As String = ""
        '    Dim strColDisPlayDet As String = ""
        '    m_xmld = New XmlDocument
        '    m_xmld.Load(Server.MapPath(xmlFileNm))
        '    Dim intcolindex As Int16 = 0
        '    Dim strnodenm As String = tgnm '"GD_PurchaseOrder"
        '    Try
        '        m_nodelist = m_xmld.SelectNodes("/GridViewDefinition/" & strnodenm & "/ControlDefinition")
        '        Dim strctrl As String = ""
        '        For Each m_node In m_nodelist

        '            If (m_node.HasChildNodes) Then

        '                For Each nnode In m_node.ChildNodes
        '                    strColDisPlayDet = nnode.Attributes("ColDisPlayDet").Value
        '                    If (strColDisPlayDet.Substring(1, 1) = "R" Or strColDisPlayDet.Substring(1, 1) = "X") Then
        '                        strFormat &= intcolindex & "$" & strColDisPlayDet.Substring(1, 1) & "$"
        '                        Select Case strColDisPlayDet.Substring(2, 1)
        '                            Case "T"
        '                                strFormat &= "1" & "~"
        '                            Case Else
        '                                strFormat &= "0" & "~"
        '                        End Select
        '                    End If
        '                    intcolindex = intcolindex + 1
        '                Next
        '            End If
        '        Next
        '        If (strFormat.Trim <> "") Then
        '            strFormat = strFormat.Substring(0, strFormat.Length - 1)
        '        End If
        '        Return strFormat

        '    Catch ex As Exception
        '        Return ""
        '    End Try
        'End Function
        Function fnFormatGrid(ByVal tgnm As String, ByVal xmlFileNm As String) As String

            Dim m_xmld As XmlDocument
            Dim m_nodelist As XmlNodeList
            Dim m_node, nnode As XmlNode
            Dim strFormat As String = ""
            Dim strColDisPlayDet As String = ""
            m_xmld = New XmlDocument
            m_xmld.Load(xmlFileNm)
            Dim intcolindex As Int16 = 0
            Dim strnodenm As String = tgnm '"GD_PurchaseOrder"
            Try
                m_nodelist = m_xmld.SelectNodes("/GridViewDefinition/" & strnodenm & "/ControlDefinition")
                Dim strctrl As String = ""
                For Each m_node In m_nodelist

                    If (m_node.HasChildNodes) Then

                        For Each nnode In m_node.ChildNodes
                            strColDisPlayDet = nnode.Attributes("ColDisPlayDet").Value
                            If (strColDisPlayDet.Substring(1, 1) = "R" Or strColDisPlayDet.Substring(1, 1) = "X") Then
                                strFormat &= intcolindex & "$" & strColDisPlayDet.Substring(1, 1) & "$"
                                Select Case strColDisPlayDet.Substring(2, 1)
                                    Case "T"
                                        strFormat &= "1" & "~"
                                    Case Else
                                        strFormat &= "0" & "~"
                                End Select
                            End If
                            intcolindex = intcolindex + 1
                        Next
                    End If
                Next
                If (strFormat.Trim <> "") Then
                    strFormat = strFormat.Substring(0, strFormat.Length - 1)
                End If
                Return strFormat

            Catch ex As Exception
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    Return ""
                End If
            End Try
        End Function
        Function fnFormatGridVer1(ByVal tgnm As String, ByVal xmlFileNm As String) As String

            Dim m_xmld As XmlDocument
            Dim m_nodelist As XmlNodeList
            Dim m_node, nnode As XmlNode
            Dim strFormat As String = ""
            Dim strColDisPlayDet As String = ""
            m_xmld = New XmlDocument
            m_xmld.Load(xmlFileNm)
            Dim intcolindex As Int16 = 1
            Dim strnodenm As String = tgnm '"GD_PurchaseOrder"
            Try
                m_nodelist = m_xmld.SelectNodes("/GridViewDefinition/" & strnodenm & "/ControlDefinition")
                Dim strctrl As String = ""
                For Each m_node In m_nodelist

                    If (m_node.HasChildNodes) Then

                        For Each nnode In m_node.ChildNodes
                            strColDisPlayDet = nnode.Attributes("ColDisPlayDet").Value
                            If (strColDisPlayDet.Substring(1, 1) = "R" Or strColDisPlayDet.Substring(1, 1) = "X") Then
                                strFormat &= intcolindex & "$" & strColDisPlayDet.Substring(1, 1) & "$"
                                Select Case strColDisPlayDet.Substring(2, 1)
                                    Case "T"
                                        strFormat &= "1" & "~"
                                    Case Else
                                        strFormat &= "0" & "~"
                                End Select
                            End If
                            intcolindex = intcolindex + 1
                        Next
                    End If
                Next
                If (strFormat.Trim <> "") Then
                    strFormat = strFormat.Substring(0, strFormat.Length - 1)
                End If
                Return strFormat

            Catch ex As Exception
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    Return ""
                End If
            End Try
        End Function
        Public Sub sb_SelectIn_AddList(ByRef ddList As DropDownList, ByVal strText As String, ByVal strValue As String)
            Try
                Dim itemToSelect As ListItem = ddList.Items.FindByValue(strValue)
                If Not itemToSelect Is Nothing Then
                    ddList.SelectedValue = strValue
                Else
                    Dim lst As New ListItem(strText, strValue)
                    ddList.Items.Add(New ListItem(strText, strValue))
                    ddList.SelectedIndex = ddList.Items.IndexOf(ddList.Items.FindByValue(strValue))
                    '   ddList.DataBind()
                    '  ddList.SelectedValue = strValue
                End If
            Catch ex As System.Exception
                Dim str As String = ex.Message
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
            End Try
        End Sub

        Public Sub sb_SelectInAssign(ByRef ddList As DropDownList, ByVal strText As String, ByVal strValue As String, ByVal dt As DataTable)
            Try
                ddList.SelectedIndex = -1
                Dim lstitem As New ListItem("Select", -1)
                ddList.Items.Clear()
                If (Not dt Is Nothing) Then
                    ddList.DataSource = dt
                    ddList.DataTextField = strText
                    ddList.DataValueField = strValue
                    ddList.DataBind()
                End If
                ddList.Items.Insert(0, lstitem)
            Catch ex As System.Exception
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
            End Try

        End Sub
        Public Sub sb_SelectInAssign_SI(ByRef ddList As DropDownList, ByVal strText As String, ByVal strValue As String, ByVal dt As DataTable)
            Try
                ddList.SelectedIndex = -1
                Dim lstitem As New ListItem("Select", -1)
                ddList.Items.Clear()
                If (Not dt Is Nothing) Then
                    ddList.DataSource = dt
                    ddList.DataTextField = strText
                    ddList.DataValueField = strValue
                    ddList.DataBind()
                End If
                ddList.Items.Insert(0, lstitem)
                If (ddList.Items.Count = 2) Then
                    ddList.SelectedIndex = 1
                End If
            Catch ex As System.Exception
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'End If
            End Try

        End Sub
        Public Function fn_SQL_DataSet(ByVal strsql As String) As DataSet

            Try
                dbDs = New DataSet
                sb_dbConnection()
                dbCmd = New OleDbCommand(strsql, dbCon)
                dbAdap = New OleDbDataAdapter(dbCmd)
                dbAdap.Fill(dbDs)
                Return dbDs
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                'Dim str As String = ex.Message
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Function fn_concat(ByVal strparam As String, ByVal strdbtype As String, ByVal strval As String, ByVal strflag As String)
            Dim StrRowDelimiter As String = "~"
            Dim StrColDelimiter As String = "$"
            Dim Strat As String = "@"
            If (strflag = 1) Then
                Return (Strat + strparam + StrColDelimiter + strdbtype + StrColDelimiter + strval + StrRowDelimiter)
            Else
                Return (Strat + strparam + StrColDelimiter + strdbtype + StrColDelimiter + strval)
            End If
        End Function
        Public Function fn_ReportDataSet(ByVal strSQNM As String, ByVal strsqldata As String, ByVal ds As DataSet, ByVal dsname As String, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            Dim intIndex As Int16
            Dim intSqlNmIndex As Int16

            Dim dbParam As OleDbParameter
            Dim strArrData = strsqldata.Split("~")

            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand(strSQNM, dbCon)
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If
                dbCmd.CommandType = CommandType.StoredProcedure
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbParam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).Split("$")
                    dbParam.Direction = ParameterDirection.Input
                    dbParam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbParam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbParam.Value = System.DBNull.Value
                    Else
                        dbParam.Value = strdata(EnumIndex.EnumIndex2)
                    End If
                    dbCmd.Parameters.Add(dbParam)
                Next
                dbAdap = New OleDbDataAdapter(dbCmd)
                dbAdap.Fill(ds, dsname)
                '   Next
                Return ds
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                Dim str As String = ex.Message.ToString
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If
            Finally
                sb_dbConClose()
            End Try

        End Function

        Public Function fn_InsMasDet_RetAuto(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionaltimeOut As Integer = 0) As Integer
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Try

                sb_dbConnection()

                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionaltimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionaltimeOut
                End If
                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = -100) Then
                    Return -100
                End If
                For intSQLIndex = 1 To strSQNM.Count - 1
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                    strArrData = strsqldata(intSQLIndex).Split("~")
                    dbCmd.CommandText = strSQNM(intSQLIndex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    For intIndex = 0 To strArrData.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strArrData(intIndex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = System.DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                    intCount = dbCmd.ExecuteNonQuery()
                Next
                dbTrans.Commit()
                Return lautonum
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If

            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Function fn_InsMasDet_RetAutos(ByVal strSQNM As ArrayList, ByVal strsqldata As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Try

                sb_dbConnection()

                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                For intSQLIndex = 1 To strSQNM.Count - 1
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                    strArrData = strsqldata(intSQLIndex).Split("~")
                    dbCmd.CommandText = strSQNM(intSQLIndex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    For intIndex = 0 To strArrData.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strArrData(intIndex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = System.DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                    intCount = dbCmd.ExecuteNonQuery()
                Next
                dbTrans.Commit()
                Return lautonum
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str() As String = ex.Message.ToString().Split(":")
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    If str.Length > 1 Then
                        If str(0) = "-90" Then
                            Return str(1)
                        End If
                    Else
                        Return str(0)
                    End If
                Else
                    Dim strError() As String = ex.Message.ToString().Split(":")
                    If (ex.Message.StartsWith("Credit & Debit total should be equal.")) Then
                        Return "Credit & Debit total should be equal."
                    ElseIf (ex.Message.Contains("Already Exists")) Then
                        Return ex.Message
                    ElseIf (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        If strError.Length > 1 Then
                            If strError(0) = "-90" Then
                                Return strError(1)
                            End If
                        Else
                            Return -1
                        End If
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function
        Public Function fn_InsMasDet_RetAutos11M(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum
            Try

                sb_dbConnection()

                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                For intSQLIndex = 1 To strSQNM.Count - 1
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                    strArrData = strsqldata(intSQLIndex).Split("~")
                    dbCmd.CommandText = strSQNM(intSQLIndex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    For intIndex = 0 To strArrData.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strArrData(intIndex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = System.DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                    'intCount = dbCmd.ExecuteNonQuery()
                    lDetautonum = dbCmd.ExecuteScalar()
                    If (lDetautonum = "-100") Then
                        Return "-100"
                    End If

                    'Nathan 10-Jun-2009 Changes
                    'bharathi

                    Dim strDetData() As String
                    If strSQlDetData.Count > 0 Then
                        strSQlDetData(intSQLIndex - 1) = strSQlDetData(intSQLIndex - 1).Replace("Detautonumid", lDetautonum)

                        strDetData = strSQlDetData(intSQLIndex - 1).Split("#")
                        Dim intDetDataIndex As Int16

                        For intDetDataIndex = 0 To strDetData.Length - 1

                            strArrData = strDetData(intDetDataIndex).Split("~")
                            dbCmd.CommandText = strSQDetNM(intSQLIndex - 1)
                            dbCmd.CommandType = CommandType.StoredProcedure
                            dbCmd.Parameters.Clear()

                            For intIndex = 0 To strArrData.Length - 1
                                dbparam = New OleDbParameter
                                Dim strdata = strArrData(intIndex).split("$")
                                dbparam.Direction = ParameterDirection.Input
                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                    dbparam.Value = System.DBNull.Value
                                Else
                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                    Else
                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                    End If
                                End If
                                dbCmd.Parameters.Add(dbparam)
                            Next
                            intCount = dbCmd.ExecuteNonQuery()
                        Next
                    End If
                    '    'bharathi
                    'Nathan 10-Jun-2009 Changes
                Next
                dbTrans.Commit()
                Return lautonum + ":" & lDetautonum
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function

        Public Function fn_InsMasDet_RetAutos11MDD(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum
            Try

                sb_dbConnection()

                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                For intSQLIndex = 1 To strSQNM.Count - 1
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                    strArrData = strsqldata(intSQLIndex).Split("~")
                    dbCmd.CommandText = strSQNM(intSQLIndex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    For intIndex = 0 To strArrData.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strArrData(intIndex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = System.DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                    'intCount = dbCmd.ExecuteNonQuery()
                    lDetautonum = dbCmd.ExecuteScalar()
                    If (lDetautonum = "-100") Then
                        Return "-100"
                    End If

                    'Nathan 10-Jun-2009 Changes
                    'bharathi

                    Dim strDetData() As String
                    strSQlDetData(intSQLIndex - 1) = strSQlDetData(intSQLIndex - 1).Replace("Detautonumid", lDetautonum)

                    strDetData = strSQlDetData(intSQLIndex - 1).Split("#")
                    Dim intDetDataIndex As Int16

                    For intDetDataIndex = 0 To strDetData.Length - 1
                        strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum(0))
                        strArrData = strDetData(intDetDataIndex).Split("~")
                        dbCmd.CommandText = strSQDetNM(intSQLIndex - 1)
                        dbCmd.CommandType = CommandType.StoredProcedure
                        dbCmd.Parameters.Clear()

                        For intIndex = 0 To strArrData.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strArrData(intIndex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                        intCount = dbCmd.ExecuteNonQuery()
                    Next

                    '    'bharathi
                    'Nathan 10-Jun-2009 Changes
                Next
                dbTrans.Commit()
                Return lautonum + ":" & lDetautonum
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function

        Public Overloads Function fn_SessionRemoval(ByVal strToBeRemoved As String, ByVal strNotToBeRemoved As String) As Int16
            Try
                Dim Key As String
                Dim arToBeRemoved() As String = strToBeRemoved.Split("#")
                Dim arNotToBeRemoved() As String = strNotToBeRemoved.Split("#")
                For Each Key In HttpContext.Current.Session.Keys
                    If (Array.IndexOf(arToBeRemoved, Key) <> -1 And Array.IndexOf(arNotToBeRemoved, Key) = -1) Then
                        HttpContext.Current.Session.Remove(Key)
                    End If
                    If (Array.IndexOf(arToBeRemoved, Key) = -1 And Array.IndexOf(arNotToBeRemoved, Key) = -1) Then
                        HttpContext.Current.Session.Remove(Key)
                    End If
                Next
                Return 1
            Catch ex As Exception
                'Dim str As String = ex.Message.ToString
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Return str
                'Else
                Return -1
                ' End If
            End Try

        End Function
        Public Overloads Function fn_SessionRemoval(ByVal strToBeRemoved As String) As Int16
            'strToBeRemoved = "PurchaseIndex#SalesIndex#SessPO#SessPOID"
            Try
                Dim Key As String
                Dim arToBeRemoved() As String = strToBeRemoved.Split("#")
                For Each Key In HttpContext.Current.Session.Keys
                    If (Array.IndexOf(arToBeRemoved, Key) <> -1) Then
                        HttpContext.Current.Session(Key) = Nothing
                    End If
                Next
                Return 1
            Catch ex As Exception
                'Dim str As String = ex.Message.ToString
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Return str
                'Else
                Return -1
                'End If
            End Try
        End Function
        Function fn_Get2DTString(ByVal dtmodules As DataTable, ByVal dtUserGroup As DataTable, ByVal dtExecutive As DataTable, ByVal bolisSupervisor As Boolean)
            Try
                '        Dim HidRights = amdv.FindControl("hid_Rights") ', System.Web.UI.WebControls.HiddenField)
                Dim intColIndex As Int16 = 0
                Dim strRights As String = ""
                If (bolisSupervisor = True) Then
                    If (dtmodules.Rows.Count > 0) Then
                        For intColIndex = 2 To dtmodules.Columns.Count - 1
                            If (Not IsDBNull(dtmodules.Rows(0)(intColIndex).ToString())) Then
                                If (dtmodules.Rows(0)(intColIndex).ToString() = True) Then
                                    strRights &= "_Y"
                                Else
                                    strRights &= "_N"
                                End If
                            Else
                                strRights &= "_N"
                            End If
                        Next
                    End If
                    Return strRights.Substring(1)

                End If
                ' If (Not dtUserGroup Is Nothing) Then
                If (dtUserGroup.Rows.Count > 0) Then
                    strRights = ""
                    For intColIndex = 0 To dtUserGroup.Columns.Count - 1
                        If (Not IsDBNull(dtUserGroup.Rows(0)(intColIndex).ToString())) Then
                            If (dtUserGroup.Rows(0)(intColIndex).ToString() = True) Then
                                strRights &= "_Y"
                            Else
                                strRights &= "_N"
                            End If
                        Else
                            strRights &= "_N"
                        End If
                    Next
                    ' Return strRights.Substring(1)
                End If
                ' End If
                'If (Not dtExecutive Is Nothing) Then
                If (dtExecutive.Rows.Count > 0) Then
                    strRights = ""
                    For intColIndex = 0 To dtExecutive.Columns.Count - 1
                        If (Not IsDBNull(dtExecutive.Rows(0)(intColIndex).ToString())) Then
                            If (dtExecutive.Rows(0)(intColIndex).ToString() = True) Then
                                strRights &= "_Y"
                            Else
                                strRights &= "_N"
                            End If
                        Else
                            strRights &= "_N"
                        End If
                    Next
                End If
                '   End If
                Return strRights.Substring(1)
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, False)
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message.ToString)
                'End If
            End Try
        End Function
        Public Function dbRetAL(ByVal strSQL As String, ByVal strPrCol As String) As ArrayList
            Dim dbDataReader As OleDbDataReader
            Dim alPriKey As ArrayList = New ArrayList
            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand(strSQL, dbCon)

                dbDataReader = dbCmd.ExecuteReader()
                While dbDataReader.Read()
                    alPriKey.Add(dbDataReader(strPrCol))
                End While
                Return alPriKey
            Catch ex As Exception
                'Dim str As String = ex.Message
                'If HttpContext.Current.IsDebuggingEnabled = True Then
                '    Err.Raise(ex.Message)
                'Else
                Return Nothing
                'End If

            Finally
                'dbDataReader.Close()
                dbDataReader = Nothing
                sb_dbConClose()
            End Try
        End Function
        Function SetSorting(ByVal strDefaultSortColumn As String, ByVal strSortBy As String, ByVal strSortDir As String) As String

            ' If user has not selected a column by which to sort, use default column
            If strSortBy Is Nothing Then

                Return strDefaultSortColumn & " ASC"

                ' Otherwise, use column and sort direction selected by user
                ' Remove non-alphanumeric characters from column and direction strings to prevent SQL Injection
            Else

                Dim myRegExp As Regex
                Dim EditedSortBy As String
                Dim EditedSortDir As String

                myRegExp = New Regex("[^A-Za-z0-9_.]")

                EditedSortBy = myRegExp.Replace(strSortBy, "")
                EditedSortDir = myRegExp.Replace(strSortDir, "")

                Return EditedSortBy & " " & EditedSortDir

            End If

        End Function
        'Function GetGridViewColumnIndex(ByVal Columns As DataControlFieldCollection, ByVal DataColumnName As String) As Integer
        '    Dim columnIndex As Integer = -1
        '    For Each field As DataControlField In Columns
        '        If TypeOf field Is System.Web.UI.WebControls.BoundField Then
        '            If CType(field, BoundField).DataField = DataColumnName Then
        '                columnIndex = Columns.IndexOf(field)
        '            End If
        '        End If
        '    Next
        '    Return columnIndex
        'End Function
        Public Function gWords(ByVal dAmount As Double, Optional ByVal bIncludeOnly As Boolean = True, Optional ByVal strCurrency As String = "", Optional ByVal strFractionName As String = "")

            Dim sOnes(20) As String
            Dim sTens(10) As String
            Dim sWs(5) As String
            Dim sHundred As String

            Dim A1#, CRT#, T1%, S1%, sTemp$
            Dim sReturn As String
            Dim dPaise As Double
            Dim sAmount As String
            Dim lstr As String = dAmount.ToString
            Dim intPLen As Integer
            intPLen = lstr.Substring(lstr.IndexOf(".") + 1).Length
            Dim str As String = lstr.Substring(lstr.IndexOf(".") + 1, intPLen)
            dPaise = Math.Round(dAmount - Int(dAmount), 2)
            sOnes(1) = "One "
            sOnes(2) = "Two "
            sOnes(3) = "Three "
            sOnes(4) = "Four "
            sOnes(5) = "Five "
            sOnes(6) = "Six "
            sOnes(7) = "Seven "
            sOnes(8) = "Eight "
            sOnes(9) = "Nine "
            sOnes(10) = "Ten "
            sOnes(11) = "Eleven "
            sOnes(12) = "Twelve "
            sOnes(13) = "Thirteen "
            sOnes(14) = "Fourteen "
            sOnes(15) = "Fifteen "
            sOnes(16) = "Sixteen "
            sOnes(17) = "Seventeen "
            sOnes(18) = "Eighteen "
            sOnes(19) = "Nineteen "
            sTens(1) = "Ten "
            sTens(2) = "Twenty "
            sTens(3) = "Thirty "
            sTens(4) = "Fourty "
            sTens(5) = "Fifty "
            sTens(6) = "Sixty "
            sTens(7) = "Seventy "
            sTens(8) = "Eighty "
            sTens(9) = "Ninety "
            sHundred = "Hundred"
            sWs(1) = "Crore"
            sWs(2) = "Lakh"
            sWs(3) = "Thousand"

            A1 = Int(dAmount) : S1 = 1
            sTemp = A1
            If Len(sTemp) > 9 Then
                sReturn = gWords(Mid(sTemp, 1, Len(sTemp) - 7), False) & sWs(1) & " "
                A1 = Right(sTemp, 7)
            End If
            CRT = 9999999

            Do While A1 > 999
                If A1 > CRT Then
                    T1 = A1 \ (CRT + 1)
                    sReturn = sReturn & Words_Sx(T1, sOnes, sTens)
                    sReturn = sReturn & sWs(S1) & IIf(T1 = 1, " ", "s ")
                    A1 = A1 Mod (CRT + 1)
                End If
                CRT = (CRT Mod (CRT + 1)) \ 100
                S1 = S1 + 1
            Loop

            If A1 > 99 Then
                T1 = Int(A1 / 100)
                sReturn = sReturn & sOnes(T1) & sHundred & IIf(T1 = 1, " ", "s ")
                A1 = A1 Mod 100
            End If

            If A1 > 0 Then
                If A1 <> dAmount And dPaise = 0.0# Then sReturn = sReturn & "And "
                sReturn = sReturn & Words_Sx(CInt(A1), sOnes, sTens)
            End If

            If Int(dAmount) = 0 Then sReturn = sReturn & "Zero "

            If dPaise <> 0.0# Then
                If strFractionName > "" Then
                    sReturn = sReturn & "And " & strFractionName & " " ' T.Jayakumar, 12-05-2005
                Else
                    sReturn = sReturn & "And Paise "
                End If
                sReturn = sReturn & Words_Sx(dPaise * 100, sOnes, sTens)
            End If

            If strCurrency > "" Then sReturn = strCurrency & " " & sReturn ' T.Jayakumar, 12-05-2005
            If bIncludeOnly Then sReturn = sReturn & "Only"
            gWords = sReturn
        End Function
        Private Function Words_Sx(ByVal iAmount As Double, ByVal sOnes() As String, ByVal sTens() As String) As String

            Dim sReturn$
            If iAmount < 20 Then
                sReturn = sOnes(iAmount)
            Else
                sReturn = sTens(iAmount \ 10)
                If iAmount Mod 10 <> 0 Then sReturn = sReturn & sOnes(iAmount Mod 10)
            End If
            Words_Sx = sReturn

        End Function
        'Public Function GetDecryptedString(ByVal strData As String) As String
        '    Try
        '        Dim arrDecByteData() As Byte = Convert.FromBase64String(strData)
        '        Dim strDecString As String = ASCIIEncoding.ASCII.GetString(arrDecByteData)
        '        GetDecryptedString = strDecString
        '    Catch ex As Exception

        '    End Try
        'End Function
        'Public Function GetEncryptedString(ByVal strData As String) As String
        '    Try
        '        Dim s As New SHA1Managed
        '        Convert.ToBase64String(s.ComputeHash(Encoding.ASCII.GetBytes(strData)))
        '        Dim arrEncByteData() As Byte = ASCIIEncoding.ASCII.GetBytes(strData)
        '        Dim strEncString As String = Convert.ToBase64String(arrEncByteData)
        '        GetEncryptedString = strEncString
        '    Catch ex As Exception

        '    End Try
        'End Function
        Public Function fn_StrReplace(ByVal strParam As String, ByVal ParamName As String, ByVal Value As String) As String

            Dim strPar() As String, intcnt As Integer, strRetpar As String = ""
            ParamName = "@" & ParamName
            strPar = strParam.Split("~")

            For intcnt = 0 To strPar.Length - 1
                Dim strpn() As String = strPar(intcnt).Split("$")
                If strpn(0).ToLower = ParamName.ToLower Then
                    strpn(2) = Value
                    strPar(intcnt) = strpn(0) & "$" & strpn(1) & "$" & strpn(2)
                    Exit For
                End If
            Next
            strRetpar = strRetpar.Join("~", strPar)
            'For intcnt = 0 To strPar.Length - 1
            '    If intcnt = strPar.Length - 1 Then
            '        strRetpar += strPar(intcnt)
            '    Else
            '        strRetpar += strPar(intcnt) & "~"
            '    End If

            'Next
            Return strRetpar

        End Function
        Public Function fn_StrRetVal(ByVal strParam As String, ByVal ParamName As String) As String
            Try
                Dim strPar() As String, intcnt As Integer, strRetpar As String = ""
                ParamName = "@" & ParamName
                strPar = strParam.Split("~")

                For intcnt = 0 To strPar.Length - 1
                    Dim strpn() As String = strPar(intcnt).Split("$")
                    If strpn(0).ToLower = ParamName.ToLower Then
                        Return strpn(2)
                    End If
                Next
                Return "Error"
            Catch ex As Exception
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    Return "Error"
                End If
            End Try
        End Function
        Public Sub fn_Tranaction_Log(ByVal strModuleID As String, ByVal strTransactionID As String, ByVal strTransactionNO As String, ByVal strActivity As String, Optional ByVal intOptionalFinYear As Integer = 0)
            Try
                Dim strParam As String = ""
                Dim strretval As String = ""
                strParam &= fn_concat("ModuleID", EnumDbtype.DbTypeInteger, strModuleID, 1)
                strParam &= fn_concat("BranchID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strParam &= fn_concat("TransactionID", EnumDbtype.DbTypeBigInt, strTransactionID, 1)
                strParam &= fn_concat("NO", EnumDbtype.DbTypeInteger, strTransactionNO, 1)
                If intOptionalFinYear = 0 Then
                    strParam &= fn_concat("Year", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                Else
                    strParam &= fn_concat("Year", EnumDbtype.DbTypeInteger, intOptionalFinYear, 1)
                End If
                strParam &= fn_concat("DateTime", EnumDbtype.DbTypeDate, fn_LocalDtTime(HttpContext.Current.Session("offset")), 1)
                strParam &= fn_concat("Activity", EnumDbtype.DbTypeTinyInt, strActivity, 1)
                strParam &= fn_concat("ExecutiveID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
                strParam &= fn_concat("IPAddress", EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("IPAddress"), 0)
                strretval = fn_sp_Execute("SP_02101_I_TransactionLog", strParam)
            Catch ex As Exception
                sb_dbConClose()
            End Try
        End Sub

        'Panneer 21-Jan-2010
        Public Function OpenDatabase() As Boolean
            Try
                sb_dbConnection()
                Return True
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        Public Function BeginDBTransaction()
            Try
                oDataBaseTrans = dbCon.BeginTransaction()
                Return True
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        Public Function RollbackDBTransaction() As Boolean
            Try
                oDataBaseTrans.Rollback()
                Return True
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        Public Function CommitDBTransaction() As Boolean
            Try
                oDataBaseTrans.Commit()
                Return True
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        Public Function CloseDataBase() As String
            sb_dbConClose()
            Return ""
        End Function

        Public Overloads Function fn_sp_ExecuteScalar(ByVal strSQNM As String, ByVal strSqlData As String, Optional ByVal intOptionaltimeout As Integer = 0) As String
            Dim intindex As Int16
            Dim intsqindex As Int16
            Dim strResult As String = ""
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter

            Try
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                If intOptionaltimeout <> 0 Then
                    dbCmd.CommandTimeout = intOptionaltimeout
                End If
                dbCmd.Transaction = oDataBaseTrans
                dbCmd.CommandType = CommandType.StoredProcedure
                Dim strarrdata As Array

                dbCmd.CommandText = strSQNM
                dbCmd.CommandType = CommandType.StoredProcedure
                dbCmd.Parameters.Clear()
                If (strSqlData(intsqindex) <> "") Then
                    strarrdata = strSqlData.Split("~")
                    For intindex = 0 To strarrdata.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strarrdata(intindex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                End If
                strResult = dbCmd.ExecuteScalar()
                Return strResult
            Catch ex As Exception
                Return ex.Message
            Finally
            End Try
        End Function
        'Panneer 21-Jan-2010

        'Nathan 31-Jan-2011
        Public Overloads Function fn_sp_DataSetTblNm_ConnNotClosed(ByVal arSQNM As ArrayList, ByVal arsqldata As ArrayList, ByVal arTblNm As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As DataSet
            Dim intindex As Int16
            Dim intsqindex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim strarrdata As Array
            Try
                sb_dbConnection()
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If
                dbCmd.CommandType = CommandType.StoredProcedure

                For intsqindex = 0 To arSQNM.Count - 1
                    dbCmd.CommandText = arSQNM(intsqindex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    If (arsqldata(intsqindex) <> "") Then
                        strarrdata = arsqldata(intsqindex).Split("~")
                        For intindex = 0 To strarrdata.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strarrdata(intindex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                    End If
                    dbAdap = New OleDbDataAdapter(dbCmd)
                    dbAdap.Fill(ds, arTblNm(intsqindex))
                Next
                Return ds
            Catch ex As Exception
                Throw ex
            Finally
            End Try
        End Function
        'Nathan 31-Jan-2011
        'SESSION_VICKY- 13-Sep-2024 -- FOR DEADLOCK ISSUE
        Public Function fn_InsMasDet_RetAutos11MDD_Session_1(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, ByVal formname As String, ByVal dtSnoSummary As DataTable, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum

            Dim DETID As New ArrayList
            Dim cyclecount = 0
            Dim drSno() As DataRow
            Try

                sb_dbConnection()
                If Not dtSnoSummary Is Nothing Then
                    drSno = fn_UpdateDetail_Dt_DX(dtSnoSummary)
                End If
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()
                ' intOptionalTimeOut = 300
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                If strSQNM.Count > 1 Then
                    For intSQLIndex = 1 To strSQNM.Count - 1
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                        strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                        strArrData = strsqldata(intSQLIndex).Split("~")
                        dbCmd.CommandText = strSQNM(intSQLIndex)
                        dbCmd.CommandType = CommandType.StoredProcedure
                        dbCmd.Parameters.Clear()
                        For intIndex = 0 To strArrData.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strArrData(intIndex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                        'intCount = dbCmd.ExecuteNonQuery()
                        lDetautonum = dbCmd.ExecuteScalar()
                        If (lDetautonum = "-100") Then
                            Return "-100"
                        End If
                        '    'bharathi
                        'Nathan 10-Jun-2009 Changes

                        'SESSION_VICKY
                        If Not lDetautonum Is Nothing Then
                            'DETID.Add(lDetautonum & ":" & DirectCast(strArrData, String())(2).Split("$")(2))
                            If strSQDetNM.Count > 0 Then
                                For intSQLIndex1 = 0 To strSQDetNM.Count - 1
                                    Dim strDetData() As String
                                    strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace("Detautonumid", lDetautonum)
                                    strDetData = strSQlDetData(intSQLIndex1).Split("#")
                                    Dim intDetDataIndex As Int16
                                    Dim arautonum1 = Split(lautonum, ":")
                                    Dim detailId As Int16
                                    For intDetDataIndex = 0 To strDetData.Length - 1
                                        strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum1(0))
                                        Dim strArrData1 As Array
                                        strArrData1 = strDetData(intDetDataIndex).Split("~")
                                        If strArrData.Length > 3 AndAlso strArrData1.Length > 3 Then
                                            Select Case formname
                                                Case "Invoice"
                                                    '  If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 AndAlso strArrData.Length > 8 AndAlso strArrData1.Length > 3 Then
                                                        If drSno(intSQLIndex1)("VoucherDetailID") <> 0 Then
                                                            If DirectCast(strArrData, String())(3).Split("$")(2) <> "" Then
                                                                detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                                            ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "" Then
                                                                detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                                                            ElseIf DirectCast(strArrData, String())(7).Split("$")(2) <> "" Then
                                                                detailId = DirectCast(strArrData, String())(7).Split("$")(2)
                                                            End If

                                                            If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And detailId = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                                dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                                '  End If
                                                            Else
                                                                strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                            End If
                                                        Else
                                                            If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                                dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                                '  End If
                                                            Else
                                                                strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                            End If
                                                        End If

                                                    End If
                                                Case "ProductionIssue"
                                                    'If formname = "ProductionIssue" Then
                                                    '  If DirectCast(strArrData, String())(3).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(3).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")


                                                        End If
                                                    End If
                                                Case "ProductionExpenses"
                                                    '   If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If

                                                Case "DeliveryReturn"
                                                    '  For intj = 0 To drSno.Length - 1
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                            ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then

                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If


                                                Case "Receipts"
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            ' If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then

                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If


                                                Case "StockInStock"
                                                    'If formname = "ProductionIssue" Then
                                                    '  If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If


                                                Case "PurchaseReceipt"
                                                    'If formname = "ProductionIssue" Then
                                                    '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then

                                                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "" Then
                                                            If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                                dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                            Else
                                                                strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                            End If
                                                        Else
                                                            If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                                dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                            Else
                                                                strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                            End If

                                                        End If
                                                        'If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                        '    dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                        '    dbCmd.CommandType = CommandType.StoredProcedure
                                                        '    dbCmd.Parameters.Clear()

                                                        '    For intIndex = 0 To strArrData1.Length - 1
                                                        '        dbparam = New OleDbParameter
                                                        '        Dim strdata = strArrData1(intIndex).split("$")
                                                        '        dbparam.Direction = ParameterDirection.Input
                                                        '        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                        '        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                        '        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                        '            dbparam.Value = System.DBNull.Value
                                                        '        Else
                                                        '            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                        '                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                        '            Else
                                                        '                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                        '            End If
                                                        '        End If
                                                        '        dbCmd.Parameters.Add(dbparam)
                                                        '    Next
                                                        '    intCount = dbCmd.ExecuteNonQuery()
                                                        'Else
                                                        '    strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        'End If
                                                    End If

                                                Case "SalesDelivery"
                                                    ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherLineID") Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If

                                                Case "AdhocStockOut"
                                                    'If formname = "ProductionIssue" Then
                                                    '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")


                                                        End If

                                                    End If
                                                Case "AdhocStockIn"
                                                    'If formname = "ProductionIssue" Then
                                                    '    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If

                                                Case "DcPurchaseReturn"
                                                    '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If
                                                Case "PurchaseReturn"
                                                    '  If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                            detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                                        ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "0" Then
                                                            detailId = DirectCast(strArrData, String())(5).Split("$")(2)

                                                        End If

                                                        If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And detailId = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonumStr, "Detautonumid")


                                                            Dim data As String
                                                            data = strSQlDetData(intSQLIndex1)
                                                        End If

                                                    End If
                                                Case "FGR"
                                                    '  If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    End If
                                                Case "Salesorder"
                                                    ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                    If drSno.Length > 0 Then
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonum, "Detautonumid")
                                                        End If

                                                    End If
                                            End Select
                                        End If
                                    Next
                                Next
                            End If

                        End If
                        'SESSION_VICKY
                    Next
                End If
                dbTrans.Commit()
                If lDetautonum Is Nothing Then
                    Dim lDetauton As Long = 0
                    Return lautonum & ":" & lDetauton
                Else
                    Return lautonum & ":" & lDetautonum
                End If

            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function


        ''Nathan 31-Jan-2011
        ''SESSION_VICKY- 13-Sep-2024 -- FOR DEADLOCK ISSUE
        'Public Function fn_InsMasDet_RetAutos11MDD_SessionProISS(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String
        '    ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
        '    Dim intIndex, intCount As Int16
        '    Dim intSQLIndex As Int16
        '    Dim ds As DataSet = New DataSet
        '    Dim dbparam As OleDbParameter
        '    Dim dbTrans As OleDbTransaction
        '    Dim lautonum
        '    Dim lDetautonum

        '    Dim DETID As New ArrayList
        '    Dim cyclecount = 0
        '    Try

        '        'sb_dbConnection()

        '        'dbCmd = New OleDbCommand
        '        'dbCmd.Connection = dbCon
        '        'dbTrans = dbCon.BeginTransaction()
        '        ''    intOptionalTimeOut = 300
        '        'If intOptionalTimeOut <> 0 Then
        '        '    dbCmd.CommandTimeout = intOptionalTimeOut
        '        'End If

        '        'dbCmd.Transaction = dbTrans
        '        'dbCmd.CommandType = CommandType.StoredProcedure


        '        'Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

        '        'dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
        '        'dbCmd.Parameters.Clear()

        '        'For intIndex = 0 To strArrData.Length - 1
        '        '    dbparam = New OleDbParameter
        '        '    Dim strdata = strArrData(intIndex).split("$")
        '        '    dbparam.Direction = ParameterDirection.Input
        '        '    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
        '        '    '     dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
        '        '    dbparam.OleDbType = CType([Enum].Parse(GetType(OleDbType), strdata(EnumIndex.EnumIndex1), True), OleDbType)

        '        '    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
        '        '        dbparam.Value = System.DBNull.Value
        '        '    Else
        '        '        If (dbparam.OleDbType = OleDbType.VarChar) Then
        '        '            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
        '        '        Else
        '        '            dbparam.Value = strdata(EnumIndex.EnumIndex2)
        '        '        End If
        '        '    End If
        '        '    dbCmd.Parameters.Add(dbparam)
        '        ''Next
        '        'For intIndex = 0 To strArrData.Length - 1
        '        '    dbparam = New OleDbParameter
        '        '    Dim strdata = strArrData(intIndex).Split("$")

        '        '    dbparam.Direction = ParameterDirection.Input
        '        '    dbparam.ParameterName = strdata(0).Trim()

        '        '    ' Parse and set OleDbType
        '        '    dbparam.OleDbType = CType([Enum].Parse(GetType(OleDbType), strdata(1)), OleDbType)

        '        '    ' Handle DBNull or value assignment
        '        '    If String.IsNullOrWhiteSpace(strdata(2)) Then
        '        '        dbparam.Value = DBNull.Value
        '        '    Else
        '        '      Select Case dbparam.OleDbType
        '        '            Case OleDbType.Date
        '        '                dbparam.Value = If(strdata(2) = "", DBNull.Value, CDate(strdata(2)))
        '        '            Case OleDbType.Integer, OleDbType.BigInt
        '        '                dbparam.Value = If(strdata(2) = "", DBNull.Value, CInt(strdata(2)))
        '        '            Case OleDbType.Decimal
        '        '                dbparam.Value = If(strdata(2) = "", DBNull.Value, Decimal.Parse(strdata(2)))
        '        '            Case OleDbType.VarChar
        '        '                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(2))
        '        '            Case Else
        '        '                dbparam.Value = strdata(2)
        '        '        End Select

        '        '    End If

        '        '    dbCmd.Parameters.Add(dbparam)
        '        'Next


        '        sb_dbConnection()

        '        dbCmd = New OleDbCommand
        '        dbCmd.Connection = dbCon
        '        dbTrans = dbCon.BeginTransaction()
        '        ' intOptionalTimeOut = 300
        '        If intOptionalTimeOut <> 0 Then
        '            dbCmd.CommandTimeout = intOptionalTimeOut
        '        End If

        '        dbCmd.Transaction = dbTrans
        '        dbCmd.CommandType = CommandType.StoredProcedure


        '        Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

        '        dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
        '        dbCmd.Parameters.Clear()

        '        For intIndex = 0 To strArrData.Length - 1
        '            dbparam = New OleDbParameter
        '            Dim strdata = strArrData(intIndex).split("$")
        '            dbparam.Direction = ParameterDirection.Input
        '            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
        '            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
        '            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
        '                dbparam.Value = System.DBNull.Value
        '            Else
        '                If (dbparam.OleDbType = OleDbType.VarChar) Then
        '                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
        '                Else
        '                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
        '                End If
        '            End If
        '            dbCmd.Parameters.Add(dbparam)
        '        Next
        '        lautonum = dbCmd.ExecuteScalar()


        '        If (lautonum = "-100") Then
        '            Return "-100"
        '        End If
        '        Dim arautonum = Split(lautonum, ":")
        '        For intSQLIndex = 1 To strSQNM.Count - 1
        '            'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
        '            strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
        '            'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
        '            strArrData = strsqldata(intSQLIndex).Split("~")
        '            dbCmd.CommandText = strSQNM(intSQLIndex)
        '            dbCmd.CommandType = CommandType.StoredProcedure
        '            dbCmd.Parameters.Clear()
        '            For intIndex = 0 To strArrData.Length - 1
        '                dbparam = New OleDbParameter
        '                Dim strdata = strArrData(intIndex).split("$")
        '                dbparam.Direction = ParameterDirection.Input
        '                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
        '                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
        '                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
        '                    dbparam.Value = System.DBNull.Value
        '                Else
        '                    If (dbparam.OleDbType = OleDbType.VarChar) Then
        '                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
        '                    Else
        '                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
        '                    End If
        '                End If
        '                dbCmd.Parameters.Add(dbparam)
        '            Next
        '            'intCount = dbCmd.ExecuteNonQuery()
        '            lDetautonum = dbCmd.ExecuteScalar()
        '            If (lDetautonum = "-100") Then
        '                Return "-100"
        '            End If
        '            '    'bharathi
        '            'Nathan 10-Jun-2009 Changes

        '            'SESSION_VICKY
        '            If Not lDetautonum Is Nothing Then
        '                'DETID.Add(lDetautonum & ":" & DirectCast(strArrData, String())(2).Split("$")(2))

        '                For intSQLIndex1 = 0 To strSQDetNM.Count - 1
        '                    Dim strDetData() As String
        '                    strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace("Detautonumid", lDetautonum)
        '                    strDetData = strSQlDetData(intSQLIndex1).Split("#")
        '                    Dim intDetDataIndex As Int16
        '                    Dim arautonum1 = Split(lautonum, ":")
        '                    For intDetDataIndex = 0 To strDetData.Length - 1
        '                        strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum1(0))
        '                        Dim strArrData1 As Array
        '                        strArrData1 = strDetData(intDetDataIndex).Split("~")
        '                        If strArrData.Length > 8 AndAlso strArrData1.Length > 3 Then
        '                            If DirectCast(strArrData, String())(3).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then

        '                                dbCmd.CommandText = strSQDetNM(intSQLIndex1)
        '                                dbCmd.CommandType = CommandType.StoredProcedure
        '                                dbCmd.Parameters.Clear()

        '                                For intIndex = 0 To strArrData1.Length - 1
        '                                    dbparam = New OleDbParameter
        '                                    Dim strdata = strArrData1(intIndex).split("$")
        '                                    dbparam.Direction = ParameterDirection.Input
        '                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
        '                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
        '                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
        '                                        dbparam.Value = System.DBNull.Value
        '                                    Else
        '                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
        '                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
        '                                        Else
        '                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
        '                                        End If
        '                                    End If
        '                                    dbCmd.Parameters.Add(dbparam)
        '                                Next
        '                                intCount = dbCmd.ExecuteNonQuery()
        '                            End If
        '                        End If
        '                    Next
        '                Next

        '            End If
        '            'SESSION_VICKY
        '        Next

        '        dbTrans.Commit()
        '        Return lautonum + ":" & lDetautonum
        '    Catch ex As Exception
        '        sb_ErrorDetails(ex.Message, True)
        '        dbTrans.Rollback()
        '        Dim str As String = ex.Message.ToString
        '        If HttpContext.Current.IsDebuggingEnabled = True Then
        '            Return str
        '        Else
        '            If (ex.Message.StartsWith("-100")) Then
        '                Return ex.Message.ToString
        '            Else
        '                Return -1
        '            End If
        '        End If
        '    Finally
        '        sb_dbConClose()
        '    End Try

        'End Function



        Public Function fn_InsMasDet_RetAutos11MDD_Session_FA(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum

            Dim DETID As New ArrayList
            Dim cyclecount = 0
            Try

                sb_dbConnection()

                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()

                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                For intSQLIndex = 1 To strSQNM.Count - 1
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                    strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                    'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                    strArrData = strsqldata(intSQLIndex).Split("~")
                    dbCmd.CommandText = strSQNM(intSQLIndex)
                    dbCmd.CommandType = CommandType.StoredProcedure
                    dbCmd.Parameters.Clear()
                    For intIndex = 0 To strArrData.Length - 1
                        dbparam = New OleDbParameter
                        Dim strdata = strArrData(intIndex).split("$")
                        dbparam.Direction = ParameterDirection.Input
                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                            dbparam.Value = System.DBNull.Value
                        Else
                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                            Else
                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                            End If
                        End If
                        dbCmd.Parameters.Add(dbparam)
                    Next
                    'intCount = dbCmd.ExecuteNonQuery()
                    lDetautonum = dbCmd.ExecuteScalar()
                    If (lDetautonum = "-100") Then
                        Return "-100"
                    End If
                    '    'bharathi
                    'Nathan 10-Jun-2009 Changes

                    'SESSION_VICKY
                    If Not lDetautonum Is Nothing Then
                        'DETID.Add(lDetautonum & ":" & DirectCast(strArrData, String())(2).Split("$")(2))

                        For intSQLIndex1 = 0 To strSQDetNM.Count - 1
                            Dim strDetData() As String
                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace("Detautonumid", lDetautonum)
                            strDetData = strSQlDetData(intSQLIndex1).Split("#")
                            Dim intDetDataIndex As Int16
                            Dim arautonum1 = Split(lautonum, ":")
                            For intDetDataIndex = 0 To strDetData.Length - 1
                                strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum1(0))
                                Dim strArrData1 As Array
                                strArrData1 = strDetData(intDetDataIndex).Split("~")

                                If DirectCast(strArrData, String())(2).Split("$")(2) = DirectCast(strArrData1, String())(4).Split("$")(2) Then

                                    dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                    dbCmd.CommandType = CommandType.StoredProcedure
                                    dbCmd.Parameters.Clear()

                                    For intIndex = 0 To strArrData1.Length - 1
                                        dbparam = New OleDbParameter
                                        Dim strdata = strArrData1(intIndex).split("$")
                                        dbparam.Direction = ParameterDirection.Input
                                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                            dbparam.Value = System.DBNull.Value
                                        Else
                                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                            Else
                                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                            End If
                                        End If
                                        dbCmd.Parameters.Add(dbparam)
                                    Next
                                    intCount = dbCmd.ExecuteNonQuery()
                                End If
                            Next
                        Next

                    End If
                    'SESSION_VICKY
                Next

                ''SESSION_VICKY
                'If Not DETID Is Nothing Then
                '    'If strSQDetNM.Count - 1 >= cyclecount Then

                '    Dim arautoledger = Split(DETID.Item(intSQLIndex), ":")
                '    strSQlDetData(intSQLIndex) = strSQlDetData(intSQLIndex).Replace("Detautonumid", arautoledger(0))

                '    For intSQLIndex = 0 To strSQDetNM.Count - 1
                '        Dim strDetData() As String
                '        'strSQlDetData(intSQLIndex) = strSQlDetData(intSQLIndex).Replace("Detautonumid", DETID.Item(intSQLIndex))
                '        strDetData = strSQlDetData(intSQLIndex).Split("#")
                '        Dim intDetDataIndex As Int16
                '        Dim arautonum1 = Split(lautonum, ":")
                '        For intDetDataIndex = 0 To strDetData.Length - 1
                '            strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum1(0))
                '            strArrData = strDetData(intDetDataIndex).Split("~")

                '            dbCmd.CommandText = strSQDetNM(intSQLIndex)
                '            dbCmd.CommandType = CommandType.StoredProcedure
                '            dbCmd.Parameters.Clear()

                '            For intIndex = 0 To strArrData.Length - 1
                '                dbparam = New OleDbParameter
                '                Dim strdata = strArrData(intIndex).split("$")
                '                dbparam.Direction = ParameterDirection.Input
                '                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                '                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                '                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                '                    dbparam.Value = System.DBNull.Value
                '                Else
                '                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                '                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                '                    Else
                '                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                '                    End If
                '                End If
                '                dbCmd.Parameters.Add(dbparam)
                '            Next
                '            intCount = dbCmd.ExecuteNonQuery()
                '        Next
                '    Next
                '    'End If
                'End If
                ''SESSION_VICKY

                dbTrans.Commit()
                Return lautonum + ":" & lDetautonum
            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    ElseIf (ex.Message.Contains("Already Exists")) Then
                        Return ex.Message
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function



     

        Public Function fn_InsMasDet_RetAutos11MDD_Session_PR(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, ByVal formname As String, ByVal dtSnoSummary As DataTable, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum

            Dim DETID As New ArrayList
            Dim cyclecount = 0
            Dim drSno() As DataRow
            Try

                sb_dbConnection()
                If Not dtSnoSummary Is Nothing Then
                    drSno = fn_UpdateDetail_Dt_DX(dtSnoSummary)
                End If
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()
                ' intOptionalTimeOut = 300
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                If strSQNM.Count > 1 Then
                    For intSQLIndex = 1 To strSQNM.Count - 1
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                        strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                        strArrData = strsqldata(intSQLIndex).Split("~")
                        dbCmd.CommandText = strSQNM(intSQLIndex)
                        dbCmd.CommandType = CommandType.StoredProcedure
                        dbCmd.Parameters.Clear()
                        For intIndex = 0 To strArrData.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strArrData(intIndex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                        'intCount = dbCmd.ExecuteNonQuery()
                        lDetautonum = dbCmd.ExecuteScalar()
                        If (lDetautonum = "-100") Then
                            Return "-100"
                        End If

                        If Not lDetautonum Is Nothing Then
                            If strSQDetNM.Count > 0 Then
                                For j = 0 To strSQDetNM.Count - 1

                                    Dim strDetData() As String
                                    Dim detailId As Int16
                                    strDetData = strSQlDetData(j).Split("#")
                                    strDetData(0) = strDetData(0).Replace("Detautonumid", lDetautonum)
                                    Dim strArrData1 As Array
                                    strArrData1 = strDetData(0).Split("~")
                                    Dim SRNo As String
                                    SRNo = DirectCast(strArrData1, String())(4).Split("$")(2)
                                    If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                        detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                    ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "0" Then
                                        detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                                    End If

                                    If strArrData.Length > 3 AndAlso strArrData1.Length > 3 Then
                                        For i = 0 To drSno.Count - 1
                                            If DirectCast(strArrData, String())(6).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                '  If detailId = drSno(i)("VoucherDetailID") Then
                                                dbCmd.CommandText = strSQDetNM(j)
                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                dbCmd.Parameters.Clear()

                                                For intIndex = 0 To strArrData1.Length - 1
                                                    dbparam = New OleDbParameter
                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                    dbparam.Direction = ParameterDirection.Input
                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                        dbparam.Value = System.DBNull.Value
                                                    Else
                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                        Else
                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                        End If
                                                    End If
                                                    dbCmd.Parameters.Add(dbparam)
                                                Next
                                                intCount = dbCmd.ExecuteNonQuery()
                                            Else
                                                Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                Dim data As String
                                                data = strSQlDetData(j)
                                            End If
                                            ' End If
                                        Next
                                    End If
                                    
                                Next
                            End If
                        End If


                        '    'bharathi
                        'Nathan 10-Jun-2009 Changes

                        'SESSION_VICKY
                        'If Not lDetautonum Is Nothing Then
                        '    'DETID.Add(lDetautonum & ":" & DirectCast(strArrData, String())(2).Split("$")(2))
                        '    If strSQDetNM.Count > 0 Then
                        '        For intSQLIndex1 = 0 To strSQDetNM.Count - 1
                        '            '     strDetData(intDetDataIndex) = strDetData(intDetDataIndex).Replace("autonumid", arautonum1(0))
                        '            Dim strDetData() As String

                        '            '  
                        '            Dim arautonum1 = Split(lautonum, ":")
                        '            '   strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace("Detautonumid", lDetautonum)
                        '            strDetData = strSQlDetData(intSQLIndex1).Split("#")
                        '            Dim intDetDataIndex As Int16
                        '            '   Dim arautonum1 = Split(lautonum, ":")
                        '            Dim detailId As Int16
                        '            For intDetDataIndex = 0 To strSQlDetData.Count - 1
                        '                strDetData(intDetDataIndex) = strSQlDetData(intDetDataIndex).Replace("Detautonumid", lDetautonum)
                        '                Dim strArrData1 As Array
                        '                '   strArrData1 = strDetData(intDetDataIndex).Split("~")
                        '                strArrData1 = strDetData(intDetDataIndex).Split("~")
                        '                If strArrData.Length > 3 AndAlso strArrData1.Length > 3 Then
                        '                    If drSno.Length > 0 Then
                        '                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                        '                            detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                        '                        ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "0" Then
                        '                            detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                        '                        End If

                        '                        If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                        '                            For i = 0 To drSno.Count - 1
                        '                                If detailId = drSno(i)("VoucherDetailID") Then
                        '                                    dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                        '                                    dbCmd.CommandType = CommandType.StoredProcedure
                        '                                    dbCmd.Parameters.Clear()

                        '                                    For intIndex = 0 To strArrData1.Length - 1
                        '                                        dbparam = New OleDbParameter
                        '                                        Dim strdata = strArrData1(intIndex).split("$")
                        '                                        dbparam.Direction = ParameterDirection.Input
                        '                                        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                        '                                        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                        '                                        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        '                                            dbparam.Value = System.DBNull.Value
                        '                                        Else
                        '                                            If (dbparam.OleDbType = OleDbType.VarChar) Then
                        '                                                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        '                                            Else
                        '                                                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        '                                            End If
                        '                                        End If
                        '                                        dbCmd.Parameters.Add(dbparam)
                        '                                    Next
                        '                                    intCount = dbCmd.ExecuteNonQuery()
                        '                                End If '---SNO param
                        '                            Next '--SNO Row Count
                        '                        Else
                        '                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                        '                            strSQlDetData(intSQLIndex1) = strSQlDetData(intSQLIndex1).Replace(lDetautonumStr, "Detautonumid")
                        '                            Dim data As String
                        '                            data = strSQlDetData(intSQLIndex1)
                        '                        End If

                        '                    End If
                        '                End If
                        '            Next '---SNO param
                        '        Next '----drSno Query
                        '    End If

                        'End If
                        'SESSION_VICKY
                    Next ''--Detail Query
                End If
                dbTrans.Commit()
                If lDetautonum Is Nothing Then
                    Dim lDetauton As Long = 0
                    Return lautonum & ":" & lDetauton
                Else
                    Return lautonum & ":" & lDetautonum
                End If

            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try


                                            'SESSION_VICKY- 13-Sep-2024
        End Function
        Public Function fn_InsMasDet_RetAutos11MDD_Session(ByVal strSQNM As ArrayList, ByVal strSQDetNM As ArrayList, ByVal strsqldata As ArrayList, ByVal strSQlDetData As ArrayList, ByVal formname As String, ByVal dtSnoSummary As DataTable, Optional ByVal intOptionalTimeOut As Integer = 0) As String
            ' Function Returns More than one Number Concatenated as 1:1 Autonumber:MaxNumber
            Dim intIndex, intCount As Int16
            Dim intSQLIndex As Int16
            Dim ds As DataSet = New DataSet
            Dim dbparam As OleDbParameter
            Dim dbTrans As OleDbTransaction
            Dim lautonum
            Dim lDetautonum
            Threading.Thread.Sleep(5000)
            Dim DETID As New ArrayList
            Dim cyclecount = 0
            Dim drSno() As DataRow
            Try

                sb_dbConnection()
                If Not dtSnoSummary Is Nothing Then
                    drSno = fn_UpdateDetail_Dt_DX(dtSnoSummary)
                End If
                dbCmd = New OleDbCommand
                dbCmd.Connection = dbCon
                dbTrans = dbCon.BeginTransaction()
                '  intOptionalTimeOut = 3000
                If intOptionalTimeOut <> 0 Then
                    dbCmd.CommandTimeout = intOptionalTimeOut
                End If

                dbCmd.Transaction = dbTrans
                dbCmd.CommandType = CommandType.StoredProcedure


                Dim strArrData As Array = strsqldata(EnumIndex.EnumIndex0).Split("~")

                dbCmd.CommandText = strSQNM(EnumIndex.EnumIndex0)
                dbCmd.Parameters.Clear()

                For intIndex = 0 To strArrData.Length - 1
                    dbparam = New OleDbParameter
                    Dim strdata = strArrData(intIndex).split("$")
                    dbparam.Direction = ParameterDirection.Input
                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                        dbparam.Value = System.DBNull.Value
                    Else
                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                        Else
                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                        End If
                    End If
                    dbCmd.Parameters.Add(dbparam)
                Next
                lautonum = dbCmd.ExecuteScalar()
                If (lautonum = "-100") Then
                    Return "-100"
                End If
                Dim arautonum = Split(lautonum, ":")
                If strSQNM.Count > 1 Then
                    For intSQLIndex = 1 To strSQNM.Count - 1
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", lautonum)
                        strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumid", arautonum(0))
                        'strsqldata(intSQLIndex) = strsqldata(intSQLIndex).Replace("autonumno", arautonum(1))
                        strArrData = strsqldata(intSQLIndex).Split("~")
                        dbCmd.CommandText = strSQNM(intSQLIndex)
                        dbCmd.CommandType = CommandType.StoredProcedure
                        dbCmd.Parameters.Clear()
                        For intIndex = 0 To strArrData.Length - 1
                            dbparam = New OleDbParameter
                            Dim strdata = strArrData(intIndex).split("$")
                            dbparam.Direction = ParameterDirection.Input
                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                dbparam.Value = System.DBNull.Value
                            Else
                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                Else
                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                End If
                            End If
                            dbCmd.Parameters.Add(dbparam)
                        Next
                        'intCount = dbCmd.ExecuteNonQuery()
                        lDetautonum = dbCmd.ExecuteScalar()
                        If (lDetautonum = "-100") Then
                            Return "-100"
                        End If
                        '    'bharathi
                        'Nathan 10-Jun-2009 Changes

                        'SESSION_VICKY
                        If Not lDetautonum Is Nothing Then
                            'DETID.Add(lDetautonum & ":" & DirectCast(strArrData, String())(2).Split("$")(2))
                            If strSQDetNM.Count > 0 Then
                                For j = 0 To strSQDetNM.Count - 1
                                    Dim strDetData() As String
                                    Dim detailId As Int16
                                    Dim arautonum1 = Split(lautonum, ":")
                                    strDetData = strSQlDetData(j).Split("#")
                                    strDetData(0) = strDetData(0).Replace("Detautonumid", lDetautonum)
                                    strDetData(0) = strDetData(0).Replace("autonumid", arautonum1(0))

                                    Dim strArrData1 As Array
                                    strArrData1 = strDetData(0).Split("~")


                                    Dim SRNo As String
                                    SRNo = DirectCast(strArrData1, String())(4).Split("$")(2)
                                    If strArrData.Length > 3 AndAlso strArrData1.Length > 3 Then
                                        Select Case formname
                                            Case "Invoice"
                                                '  If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 AndAlso strArrData.Length > 8 AndAlso strArrData1.Length > 3 Then
                                                    If drSno(j)("VoucherDetailID") <> 0 Then
                                                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "" Then
                                                            detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                                        ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "" Then
                                                            detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                                                        ElseIf DirectCast(strArrData, String())(7).Split("$")(2) <> "" Then
                                                            detailId = DirectCast(strArrData, String())(7).Split("$")(2)
                                                        End If

                                                        If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And detailId = drSno(j)("VoucherDetailID") Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                            '  End If
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If
                                                    Else
                                                        If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                            '  End If
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If
                                                    End If

                                                End If
                                            Case "ProductionIssue"
                                                'If formname = "ProductionIssue" Then
                                                '  If DirectCast(strArrData, String())(3).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(3).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If
                                                End If
                                            Case "ProductionExpenses"
                                                '   If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(8).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If
                                                End If

                                            Case "DeliveryReturn"
                                                '  For intj = 0 To drSno.Length - 1
                                                If drSno.Length > 0 Then
                                                    For i = 0 To drSno.Count - 1
                                                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                            detailId = DirectCast(strArrData, String())(3).Split("$")(2)
                                                        End If

                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                            ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then

                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                           
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If
                                                    Next
                                                End If




                                            Case "StockInStock"
                                                'If formname = "ProductionIssue" Then
                                                '  If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If
                                                End If


                                            Case "PurchaseReceipt"
                                                'If formname = "ProductionIssue" Then
                                                '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then

                                                    If DirectCast(strArrData, String())(3).Split("$")(2) <> "" Then
                                                        For i = 0 To drSno.Count - 1
                                                            If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                                detailId = DirectCast(strArrData, String())(3).Split("$")(2)
                                                            End If
                                                            If DirectCast(strArrData, String())(4).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                                dbCmd.CommandText = strSQDetNM(j)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                            Else
                                                                Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                                strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                                Dim data As String
                                                                data = strSQlDetData(j)
                                                            End If
                                                        Next
                                                    Else
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If

                                                    End If
                                                    'If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) And DirectCast(strArrData, String())(3).Split("$")(2) = drSno(intSQLIndex1)("VoucherDetailID") Then
                                                    '    dbCmd.CommandText = strSQDetNM(intSQLIndex1)
                                                    '    dbCmd.CommandType = CommandType.StoredProcedure
                                                    '    dbCmd.Parameters.Clear()

                                                    '    For intIndex = 0 To strArrData1.Length - 1
                                                    '        dbparam = New OleDbParameter
                                                    '        Dim strdata = strArrData1(intIndex).split("$")
                                                    '        dbparam.Direction = ParameterDirection.Input
                                                    '        dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                    '        dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                    '        If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                    '            dbparam.Value = System.DBNull.Value
                                                    '        Else
                                                    '            If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                    '                dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                    '            Else
                                                    '                dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                    '            End If
                                                    '        End If
                                                    '        dbCmd.Parameters.Add(dbparam)
                                                    '    Next
                                                    '    intCount = dbCmd.ExecuteNonQuery()
                                                    'Else
                                                    '    strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonum, "Detautonumid")
                                                    'End If
                                                End If

                                            Case "SalesDelivery"
                                                ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    For i = 0 To drSno.Count - 1
                                                        If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                            detailId = DirectCast(strArrData, String())(3).Split("$")(2)
                                                        End If
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If
                                                    Next
                                                End If

                                            Case "AdhocStockOut"
                                                'If formname = "ProductionIssue" Then
                                                '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)


                                                    End If

                                                End If
                                            Case "AdhocStockIn"
                                                'If formname = "ProductionIssue" Then
                                                '    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()
                                                        dbCmd.CommandTimeout = 120
                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next

                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If
                                                End If

                                            Case "DcPurchaseReturn"
                                                '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                        detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                                    ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "0" Then
                                                        detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                                                    End If
                                                    For i = 0 To drSno.Count - 1
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonum, "Detautonumid")
                                                        End If
                                                    Next
                                                End If
                                            Case "PurchaseReturn"
                                                '  If DirectCast(strArrData, String())(6).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                        detailId = DirectCast(strArrData, String())(3).Split("$")(2)

                                                    ElseIf DirectCast(strArrData, String())(5).Split("$")(2) <> "0" Then
                                                        detailId = DirectCast(strArrData, String())(5).Split("$")(2)
                                                    End If


                                                    For i = 0 To drSno.Count - 1
                                                        If DirectCast(strArrData, String())(6).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                            '  If detailId = drSno(i)("VoucherDetailID") Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                         
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If
                                                        ' End If
                                                    Next

                                                End If
                                            Case "StockoSP"
                                                ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(2).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If

                                                End If

                                            Case "FGR"
                                                ' If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then
                                                    If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                        dbCmd.CommandText = strSQDetNM(j)
                                                        dbCmd.CommandType = CommandType.StoredProcedure
                                                        dbCmd.Parameters.Clear()

                                                        For intIndex = 0 To strArrData1.Length - 1
                                                            dbparam = New OleDbParameter
                                                            Dim strdata = strArrData1(intIndex).split("$")
                                                            dbparam.Direction = ParameterDirection.Input
                                                            dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                            dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                            If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                dbparam.Value = System.DBNull.Value
                                                            Else
                                                                If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                    dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                Else
                                                                    dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                End If
                                                            End If
                                                            dbCmd.Parameters.Add(dbparam)
                                                        Next
                                                        intCount = dbCmd.ExecuteNonQuery()
                                                    Else
                                                        Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                        strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                        Dim data As String
                                                        data = strSQlDetData(j)
                                                    End If

                                                End If

                                            Case "DCPurchase"
                                                'If formname = "ProductionIssue" Then
                                                '   If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                If drSno.Length > 0 Then

                                                    If DirectCast(strArrData, String())(3).Split("$")(2) <> "" Then
                                                        For i = 0 To drSno.Count - 1
                                                            If DirectCast(strArrData, String())(3).Split("$")(2) <> "0" Then
                                                                detailId = DirectCast(strArrData, String())(3).Split("$")(2)
                                                            End If
                                                            If DirectCast(strArrData, String())(4).Split("$")(2) = drSno(i)("ItemID") And detailId = drSno(i)("VoucherDetailID") And SRNo = drSno(i)("SerialNo") Then
                                                                dbCmd.CommandText = strSQDetNM(j)
                                                                dbCmd.CommandType = CommandType.StoredProcedure
                                                                dbCmd.Parameters.Clear()

                                                                For intIndex = 0 To strArrData1.Length - 1
                                                                    dbparam = New OleDbParameter
                                                                    Dim strdata = strArrData1(intIndex).split("$")
                                                                    dbparam.Direction = ParameterDirection.Input
                                                                    dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                    dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                    If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                        dbparam.Value = System.DBNull.Value
                                                                    Else
                                                                        If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                            dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                        Else
                                                                            dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                        End If
                                                                    End If
                                                                    dbCmd.Parameters.Add(dbparam)
                                                                Next
                                                                intCount = dbCmd.ExecuteNonQuery()
                                                            Else
                                                                Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                                strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                                Dim data As String
                                                                data = strSQlDetData(j)
                                                            End If
                                                        Next
                                                    Else
                                                        If DirectCast(strArrData, String())(4).Split("$")(2) = DirectCast(strArrData1, String())(3).Split("$")(2) Then
                                                            dbCmd.CommandText = strSQDetNM(j)
                                                            dbCmd.CommandType = CommandType.StoredProcedure
                                                            dbCmd.Parameters.Clear()

                                                            For intIndex = 0 To strArrData1.Length - 1
                                                                dbparam = New OleDbParameter
                                                                Dim strdata = strArrData1(intIndex).split("$")
                                                                dbparam.Direction = ParameterDirection.Input
                                                                dbparam.ParameterName = strdata(EnumIndex.EnumIndex0)
                                                                dbparam.OleDbType = strdata(EnumIndex.EnumIndex1)
                                                                If (strdata(EnumIndex.EnumIndex2).ToString.Trim = "") Then
                                                                    dbparam.Value = System.DBNull.Value
                                                                Else
                                                                    If (dbparam.OleDbType = OleDbType.VarChar) Then
                                                                        dbparam.Value = Me.fn_reverseHTMLBreak(strdata(EnumIndex.EnumIndex2))
                                                                    Else
                                                                        dbparam.Value = strdata(EnumIndex.EnumIndex2)
                                                                    End If
                                                                End If
                                                                dbCmd.Parameters.Add(dbparam)
                                                            Next
                                                            intCount = dbCmd.ExecuteNonQuery()
                                                        Else
                                                            Dim lDetautonumStr As String = lDetautonum.ToString().Trim()
                                                            strSQlDetData(j) = strSQlDetData(j).Replace(lDetautonumStr, "Detautonumid")
                                                            Dim data As String
                                                            data = strSQlDetData(j)
                                                        End If

                                                    End If
                                                End If
                                        End Select
                                    End If
                                Next

                            End If

                        End If
                        'SESSION_VICKY
                    Next
                End If
                dbTrans.Commit()
                If lDetautonum Is Nothing Then
                    Dim lDetauton As Long = 0
                    Return lautonum & ":" & lDetauton
                Else
                    Return lautonum & ":" & lDetautonum
                End If

            Catch ex As Exception
                sb_ErrorDetails(ex.Message, True)
                dbTrans.Rollback()
                Dim str As String = ex.Message.ToString
                If HttpContext.Current.IsDebuggingEnabled = True Then
                    Return str
                Else
                    If (ex.Message.StartsWith("-100")) Then
                        Return ex.Message.ToString
                    ElseIf (ex.Message.Contains("Already Exists")) Then
                        Return ex.Message
                    Else
                        Return -1
                    End If
                End If
            Finally
                sb_dbConClose()
            End Try

        End Function

    End Class
End Namespace