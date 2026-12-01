Imports System.Data
Imports ClsDBAccess.ClsDBAccess
Imports System.Net
Imports Newtonsoft.Json.Linq
Imports Newtonsoft.Json

Partial Class Purchase_GSTR2B
    Inherits System.Web.UI.Page
    Dim modRights As New ModuleRights
    Dim dbac As New DBAccess.DBAccess

    Dim dsUR As New DataSet
    Dim ds As New DataSet
    Dim strEmailID As String = ""
    Dim strIP As String = ""
    Dim strClientID As String = ""
    Dim strClientSecretID As String = ""
    Dim strGSTUsername As String = ""
    Dim strGSTIN As String = ""
    Dim strStateCode As String = ""
    Dim RtnPrd As String = ""
    Dim RatePer As Decimal
    Dim txn As String = ""

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ddlRtrnPrd.Focus()
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            loadDropDown()
        End If

    End Sub

    Protected Sub loadDropDown()
        Try
            Dim ds As New DataSet
            Dim dsmonth As New DataSet

            Dim strparam As String = ""
            strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            dsmonth = dbac.fn_sp_DataSet("USP_S_50087_GSTRtnPrdFiter", strparam)
            dbac.sb_SelectInAssign_SI(ddlRtrnPrd, "Month", "MonthNum", dsmonth.Tables(0))
            Dim currentMonth As String = DateTime.Now.ToString("MMyyyy")
            If ddlRtrnPrd.Items.FindByValue(currentMonth) IsNot Nothing Then
                ddlRtrnPrd.SelectedValue = currentMonth
            End If
            upnlddlrtrnprd.Update()
        Catch ex As Exception

        End Try
    End Sub
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GSTR2B
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Private Sub sb_Rights()
        Try
            If (dsUR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    'Else
                    '    hidrights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    '    Dim strRights As String = hidrights.Value
                    '    Dim arRights = strRights.Split("_")
                    '    If arRights(4) = "N" Then
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    '    End If
                End If
            End If


        Catch ex As Exception

        End Try
    End Sub
#End Region

    Protected Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        ddlRtrnPrd.Enabled = True
        upnlddlrtrnprd.Update()
        btnRequestOTP.Enabled = True
        upnlbtnReqOTP.Update()
        lblmsg.Text = ""
        Upnlmsg.Update()
        loadDropDown()
    End Sub

    Protected Sub btnRequestOTP_Click(sender As Object, e As EventArgs) Handles btnRequestOTP.Click
        Try

            Dim strsiteLink As String
            strsiteLink = ConfigurationManager.AppSettings("GSTR2BRequestOTP")

            Dim webClient As WebRequest
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Ssl3

            Dim hostName As String = Environment.MachineName
            Dim strparam As String = ""
            strparam = dbac.fn_concat("Branchid", EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

            ds = dbac.fn_sp_DataSetTblNm("USP_S_50086_GSTR2BAPISettings", strparam, "API")

            If Not ds Is Nothing Then
                If ds.Tables("API").Rows.Count > 0 Then
                    strEmailID = ds.Tables("API").Rows(0)("EMail")
                    strIP = ds.Tables("API").Rows(0)("IPAddress")
                    strClientID = ds.Tables("API").Rows(0)("ClientID")
                    strClientSecretID = ds.Tables("API").Rows(0)("ClientSecret")
                    strGSTUsername = ds.Tables("API").Rows(0)("GSTUsername")
                    strGSTIN = ds.Tables("API").Rows(0)("GSTIN")
                    strStateCode = ds.Tables("API").Rows(0)("StateCode")
                End If
            End If

            webClient = WebRequest.Create(strsiteLink & "EMail=" & strEmailID & "&IPAddress=" & strIP & "&ClientID=" & strClientID & "&ClientSecret=" & strClientSecretID & "&GSTUsername=" & strGSTUsername & "&GSTIN=" & strGSTIN & "&StateCode=" & strStateCode)

            webClient.Method = "GET"

            Dim myHttpWebResponse As WebResponse
            Dim streamResponse As System.IO.Stream

            Try
                myHttpWebResponse = webClient.GetResponse()
            Catch ex As Exception
                Dim strError As String
                strError = ex.Message
                lblmsg.Text = strError
                Upnlmsg.Update()
                Exit Sub
            End Try

            streamResponse = myHttpWebResponse.GetResponseStream()

            Dim strResponce As String
            strResponce = New System.IO.StreamReader(streamResponse).ReadToEnd

            If strResponce.Substring(0, 13) = "website error" Then
                lblmsg.Text = strResponce
                Upnlmsg.Update()
                Exit Sub
            End If

            Dim parsejson As JObject = JObject.Parse(strResponce)

            Dim statusCd As String = parsejson("status_cd").ToString()
            Dim txnValue As String = ""
            Dim message As String = ""
            If statusCd = "1" Then
                txnValue = parsejson("header")("txn").ToString()
                hidtxn.Value = txnValue
                Session("GSTR2B_TXN") = txnValue
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "fadeScript", " $('.fullscreenfadeReqOTP').fadeTo(100,1); pnlReqOTP.style.display = 'table-cell';", True)
            ElseIf statusCd = "0" Then
                message = parsejson("message").ToString()
                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "Step 1 : GSTR2B rtnprd - " & RtnPrd & message & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
                lblmsg.Text = message
                Upnlmsg.Update()
                hidtxn.Value = ""
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "fadeScript1", " $('.fullscreenfadeReqOTP').fadeOut(100,1); pnlReqOTP.style.display = 'none';", True)
            End If

        Catch ex As Exception
            lblmsg.Text = ex.Message
            Upnlmsg.Update()
        End Try
    End Sub

    Protected Sub btnReqOTPAdd_Click(sender As Object, e As EventArgs) Handles btnReqOTPAdd.Click
        Try

            Dim strsiteLink As String
            strsiteLink = ConfigurationManager.AppSettings("GSTR2BGetAuthToken")

            Dim webClient As WebRequest
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Ssl3

            Dim hostName As String = Environment.MachineName
            Dim strparam As String = ""
            strparam = dbac.fn_concat("Branchid", EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_S_50086_GSTR2BAPISettings", strparam, "API")

            If Not ds Is Nothing Then
                If ds.Tables("API").Rows.Count > 0 Then
                    strEmailID = ds.Tables("API").Rows(0)("EMail")
                    strIP = ds.Tables("API").Rows(0)("IPAddress")
                    strClientID = ds.Tables("API").Rows(0)("ClientID")
                    strClientSecretID = ds.Tables("API").Rows(0)("ClientSecret")
                    strGSTUsername = ds.Tables("API").Rows(0)("GSTUsername")
                    strGSTIN = ds.Tables("API").Rows(0)("GSTIN")
                    strStateCode = ds.Tables("API").Rows(0)("StateCode")
                End If
            End If

            If Session("GSTR2B_TXN") IsNot Nothing Then
                txn = Session("GSTR2B_TXN").ToString()
            Else
                lblmsg.Text = "Transaction expired. Please request OTP again."
                Upnlmsg.Update()
                Exit Sub
            End If

            webClient = WebRequest.Create(strsiteLink & "EMail=" & strEmailID & "&IPAddress=" & strIP & "&ClientID=" & strClientID & "&ClientSecret=" & strClientSecretID & "&GSTUsername=" & strGSTUsername & "&GSTIN=" & strGSTIN & "&StateCode=" & strStateCode & "&RtnPrd=" & ddlRtrnPrd.SelectedValue & "&OTP=" & txtReqOTP.Text & "&txn=" & txn)

            webClient.Method = "GET"

            Dim myHttpWebResponse As WebResponse
            Dim streamResponse As System.IO.Stream

            Try
                myHttpWebResponse = webClient.GetResponse()
            Catch ex As Exception
                Dim strError As String
                strError = ex.Message
                lblmsg.Text = strError
                Upnlmsg.Update()
                Exit Sub
            End Try

            streamResponse = myHttpWebResponse.GetResponseStream()

            Dim strResponce As String
            strResponce = New System.IO.StreamReader(streamResponse).ReadToEnd

            If strResponce.Substring(0, 13) = "website error" Then
                lblmsg.Text = strResponce
                Upnlmsg.Update()
                Exit Sub
            End If
            Dim parsejson As JObject = JObject.Parse(strResponce)
            ProcessGSTR2B(parsejson)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "fadeScript2", " $('.fullscreenfadeReqOTP').fadeOut(400); pnlReqOTP.style.display = 'none';", True)

        Catch ex As Exception

        End Try
    End Sub

    Private Function ProcessGSTR2B(GSTR2B As JObject) As Dictionary(Of String, DataTable)

        Dim result As New Dictionary(Of String, DataTable)(StringComparer.OrdinalIgnoreCase)

        Try

            Dim statusCd As String = GSTR2B.Value(Of String)("status_cd")

            If statusCd <> "1" Then
                Dim errMsg As String = ""

                If GSTR2B("error") IsNot Nothing Then
                    errMsg = GSTR2B("error").Value(Of String)("message")
                End If

                lblmsg.Text = errMsg
                Upnlmsg.Update()
                Exit Function
            End If

            Dim dataNode As JObject = CType(GSTR2B("data")("data"), JObject)

            For Each sectionProp As JProperty In dataNode.Properties()

                If sectionProp.Value.Type <> JTokenType.Object Then
                    Continue For
                End If

                Dim sectionName As String = sectionProp.Name.ToUpperInvariant()

                If sectionName.StartsWith("CPSUMM") Then Continue For

                Dim docData As JObject = CType(sectionProp.Value, JObject)

                For Each docType As JProperty In docData.Properties()

                    If docType.Value.Type <> JTokenType.Array Then
                        Continue For
                    End If

                    Dim docTypeName As String = docType.Name.ToUpperInvariant()

                    If sectionName.Contains("REJ") Then
                        docTypeName &= " - Rejected"
                    End If

                    Dim dictKey As String = docTypeName.ToUpper()

                    If Not result.ContainsKey(dictKey) Then
                        result(dictKey) = CreateSectionTable()
                    End If

                    Dim dt As DataTable = result(dictKey)

                    Dim nodeArray As JArray = CType(docType.Value, JArray)

                    'For Each node As JObject In nodeArray

                    '    Dim arrayProps = node.Properties().
                    '                     Where(Function(p) p.Value.Type = JTokenType.Array).
                    '                     ToList()

                    '    If arrayProps.Count = 0 Then
                    '        AddRow(dt, sectionName, docTypeName, node, Nothing, Nothing)
                    '    Else
                    '        For Each arrProp In arrayProps
                    '            Dim arrName As String = arrProp.Name
                    '            For Each arrObj As JObject In CType(arrProp.Value, JArray)
                    '                AddRow(dt, sectionName, docTypeName, node, arrObj, arrName)
                    '            Next
                    '        Next
                    '    End If

                    'Next

                    For Each node As JObject In nodeArray
                        Dim arrayProps = node.Properties().Where(Function(p) p.Value.Type = JTokenType.Array).ToList()

                        'If HasMaster(node) Then
                        '    AddRow(
                        '        dt,
                        '        sectionName,
                        '        docTypeName,
                        '        node,
                        '        Nothing,
                        '        Nothing,
                        '        "MASTER"
                        '    )
                        'End If

                        Dim masterAdded As Boolean = False

                        If arrayProps.Count > 0 Then
                            masterAdded = True
                            AddRow(dt, sectionName, docTypeName, node, Nothing, Nothing, "MASTER", True)
                        End If

                        'For IMPG
                        If Not masterAdded AndAlso Not node.Properties().Any(Function(p) p.Name.Equals("ctin", StringComparison.OrdinalIgnoreCase)) Then
                            AddRow(dt, sectionName, docTypeName, node, Nothing, Nothing, "MASTER", False)
                        End If

                        If arrayProps.Count = 0 Then
                            'For IMPG
                            AddRow(dt, sectionName, docTypeName, node, Nothing, Nothing, "DETAIL", True)
                        Else
                            For Each arrProp In arrayProps
                                Dim arrName As String = arrProp.Name

                                For Each arrObj As JObject In CType(arrProp.Value, JArray)
                                    AddRow(dt, sectionName, docTypeName, node, arrObj, arrName, "DETAIL", True)
                                Next
                            Next
                        End If
                    Next

                Next
            Next

            SaveDB(result)

        Catch ex As Exception

        End Try

    End Function

    Private Function CreateSectionTable() As DataTable

        Dim dt As New DataTable()

        dt.Columns.Add("DocType", GetType(String))
        dt.Columns.Add("DocDataType", GetType(String))
        dt.Columns.Add("RowType", GetType(String)) 'MASTER / DETAIL

        Return dt

    End Function

    Private Sub AddRow(dt As DataTable, sectionName As String, nodeName As String, parentNode As JObject, childNode As JObject, childPrefix As String, rowType As String, masterAdded As Boolean)

        Dim dr As DataRow = dt.NewRow()

        dr("DocType") = sectionName
        dr("DocDataType") = nodeName
        dr("RowType") = rowType

        If masterAdded = True Then
            If rowType = "MASTER" Then
                For Each prop As JProperty In parentNode.Properties()

                    If prop.Value.Type <> JTokenType.Array Then

                        If Not dt.Columns.Contains(prop.Name) Then
                            dt.Columns.Add(prop.Name, GetType(String))
                        End If

                        dr(prop.Name) = If(prop.Value IsNot Nothing, CType(prop.Value.ToString(), Object), DBNull.Value)
                    End If
                Next
            End If

            If rowType = "DETAIL" AndAlso childNode IsNot Nothing Then

                If parentNode("ctin") IsNot Nothing Then
                    If Not dt.Columns.Contains("ctin") Then
                        dt.Columns.Add("ctin", GetType(String))
                    End If
                    dr("ctin") = parentNode("ctin").ToString()
                End If

                For Each cProp As JProperty In childNode.Properties()

                    Dim colName As String = cProp.Name

                    If Not dt.Columns.Contains(colName) Then
                        dt.Columns.Add(colName, GetType(String))
                    End If

                    If cProp.Value.Type = JTokenType.Array Then

                    Else
                        dr(colName) = If(cProp.Value IsNot Nothing AndAlso cProp.Value.Type <> JTokenType.Null, CType(cProp.Value.ToString(), Object), DBNull.Value)
                    End If

                Next
            ElseIf rowType = "DETAIL" AndAlso childNode Is Nothing Then
                For Each prop As JProperty In parentNode.Properties()

                    If prop.Value.Type <> JTokenType.Array Then

                        If Not dt.Columns.Contains(prop.Name) Then
                            dt.Columns.Add(prop.Name, GetType(String))
                        End If

                        dr(prop.Name) = If(prop.Value IsNot Nothing, CType(prop.Value.ToString(), Object), DBNull.Value)
                    End If
                Next
            End If
        Else
            'For IMPG
            For Each prop As JProperty In parentNode.Properties()

                If prop.Value.Type <> JTokenType.Array Then

                    If parentNode("portcode") IsNot Nothing Then
                        If prop.Name = "portcode" Then
                            If Not dt.Columns.Contains(prop.Name) Then
                                dt.Columns.Add(prop.Name, GetType(String))
                            End If

                            dr(prop.Name) = If(prop.Value IsNot Nothing, CType(prop.Value.ToString(), Object), DBNull.Value)
                        End If
                    End If
                    

                End If
            Next
        End If

        dt.Rows.Add(dr)

    End Sub

    Private Function SaveDB(ByVal result As Dictionary(Of String, DataTable)) As Boolean
        Try

            Dim GSTR2BID As String = ""
            Dim GSTR() As String

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            For Each kv In result

                Dim dt As DataTable = kv.Value
                Dim masterRows() As DataRow = dt.Select("RowType = 'MASTER'")
                If masterRows Is Nothing OrElse masterRows.Length = 0 Then
                    Continue For
                End If

                For Each masterRow As DataRow In masterRows
                    GSTR2BID = Insert_tmGSTR2B(masterRow)
                    GSTR = GSTR2BID.Split("|")
                    If GSTR(0) <= 0 Then Continue For
                    If dt.Columns.Contains("ctin") Then
                        For Each detailRow As DataRow In dt.Select("RowType = 'DETAIL' AND DocDataType = '" & Convert.ToString(GSTR(1)) & "' AND ctin = '" & Convert.ToString(GSTR(2) & "'"))
                            Insert_txGSTR2B(GSTR(0), detailRow, Convert.ToString(GSTR(2)))
                        Next
                    ElseIf dt.Columns.Contains("portcode") Then
                        For Each detailRow As DataRow In dt.Select("RowType = 'DETAIL' AND DocDataType = '" & Convert.ToString(GSTR(1)) & "' AND portcode = '" & Convert.ToString(GSTR(2) & "'"))
                            Insert_txGSTR2B(GSTR(0), detailRow, Convert.ToString(GSTR(2)))
                        Next
                    End If
                Next
            Next

            If GSTR(0) > 0 Then
                dbac.CommitDBTransaction()
                lblmsg.Text = "GSTR2B Downloaded Sucessfully"
                Upnlmsg.Update()
                ddlRtrnPrd.Enabled = False
                upnlddlrtrnprd.Update()
                btnRequestOTP.Enabled = False
                upnlbtnReqOTP.Update()
            Else
                dbac.RollbackDBTransaction()
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblmsg.Text = ex.Message
            Upnlmsg.Update()
        End Try
    End Function

    Private Function Insert_tmGSTR2B(row As DataRow) As String
        Try

            Dim STRDATA As String = ""

            STRDATA &= dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            STRDATA &= dbac.fn_concat("DocDataType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row("DocDataType"), 1)
            If row.Table.Columns.Contains("ctin") AndAlso Not IsDBNull(row("ctin")) Then
                STRDATA &= dbac.fn_concat("GSTIN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row("ctin"), 1)
            Else
                STRDATA &= dbac.fn_concat("GSTIN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If row.Table.Columns.Contains("trdnm") AndAlso Not IsDBNull(row("trdnm")) Then
                STRDATA &= dbac.fn_concat("TradeLegalName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row("trdnm"), 1)
            Else
                STRDATA &= dbac.fn_concat("TradeLegalName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If row.Table.Columns.Contains("supprd") AndAlso Not IsDBNull(row("supprd")) Then
                STRDATA &= dbac.fn_concat("GSTRFilingRtnPrd", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row("supprd"), 1)
            Else
                STRDATA &= dbac.fn_concat("GSTRFilingRtnPrd", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If row.Table.Columns.Contains("supfildt") AndAlso Not IsDBNull(row("supfildt")) Then
                Dim filingDate As String = FormatDate(row("supfildt").ToString())
                STRDATA &= dbac.fn_concat("GSTRFilingDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, filingDate, 1)
            Else
                STRDATA &= dbac.fn_concat("GSTRFilingDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If row.Table.Columns.Contains("portcode") AndAlso Not IsDBNull(row("portcode")) Then
                STRDATA &= dbac.fn_concat("PortCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, row("portcode"), 0)
            Else
                STRDATA &= dbac.fn_concat("PortCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            End If

            'If row.Table.Columns.Contains("ctin") AndAlso Not IsDBNull(row("ctin")) Then
            '    Return CLng(1) & "|" & row("DocDataType") & "|" & row("ctin")
            'ElseIf row.Table.Columns.Contains("portcode") AndAlso Not IsDBNull(row("portcode")) Then
            '    Return CLng(1) & "|" & row("DocDataType") & "|" & row("portcode")
            'End If

            Return CStr(dbac.fn_sp_ExecuteScalar("USP_50010_I_tmGSTR2bDetails", STRDATA))

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblmsg.Text = ex.Message
            Upnlmsg.Update()
        End Try

    End Function

    Private Sub Insert_txGSTR2B(GSTR2BID As Long, row As DataRow, ByVal strGSTIN As String)
        Try

            Dim InvNum As String = GetRowValBySuffix(row, "num")
            Dim InvDate As String = FormatDate(GetRowValBySuffix(row, "dt"))

            Dim STRDATA As String = ""

            STRDATA = dbac.fn_concat("GSTR2BDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            STRDATA &= dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, GSTR2BID, 1)
            STRDATA &= dbac.fn_concat("InvoiceNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvNum, 1)

            If Not GetRowValue(row, "suptyp") Is Nothing Then
                STRDATA &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "suptyp"), 1)
            ElseIf Not GetRowValue(row, "typ") Is Nothing Then
                STRDATA &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "typ"), 1)
            Else
                STRDATA &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not GetRowValue(row, "typ") Is Nothing Then
                If GetRowValue(row, "typ") = "C" Or GetRowValue(row, "typ") = "D" Then
                    STRDATA &= dbac.fn_concat("NoteType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "typ"), 1)
                Else
                    STRDATA &= dbac.fn_concat("NoteType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                End If
            Else
                STRDATA &= dbac.fn_concat("NoteType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            STRDATA &= dbac.fn_concat("InvoiceDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvDate, 1)

            If Not GetRowValue(row, "val") Is Nothing Then
                STRDATA &= dbac.fn_concat("InvoiceValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "val")), 1)
            Else
                STRDATA &= dbac.fn_concat("InvoiceValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "pos") Is Nothing Then
                STRDATA &= dbac.fn_concat("PlaceOfSupply", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Convert.ToInt32(GetRowValue(row, "pos")), 1)
            Else
                STRDATA &= dbac.fn_concat("PlaceOfSupply", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            End If

            If Not GetRowValue(row, "rev") Is Nothing Then
                STRDATA &= dbac.fn_concat("SupplyAttRevCharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "rev"), 1)
            Else
                STRDATA &= dbac.fn_concat("SupplyAttRevCharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            STRDATA &= dbac.fn_concat("ItemNum", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)

            If Not GetRowValue(row, "igst") Is Nothing And Not GetRowValue(row, "cgst") Is Nothing And Not GetRowValue(row, "txval") Is Nothing Then
                If GetRowValue(row, "igst") > 0 Then
                    RatePer = Math.Round(((Convert.ToDecimal(GetRowValue(row, "igst")) / Convert.ToDecimal(GetRowValue(row, "txval"))) * 100), 0, MidpointRounding.AwayFromZero)
                ElseIf GetRowValue(row, "cgst") > 0 Then
                    RatePer = Math.Round(((Convert.ToDecimal(GetRowValue(row, "cgst")) * 2 / Convert.ToDecimal(GetRowValue(row, "txval"))) * 100), 0, MidpointRounding.AwayFromZero)
                End If
            Else
                RatePer = 0
            End If

            STRDATA &= dbac.fn_concat("RatePer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, RatePer, 1)

            If Not GetRowValue(row, "txval") Is Nothing Then
                STRDATA &= dbac.fn_concat("TaxableValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "txval")), 1)
            Else
                STRDATA &= dbac.fn_concat("TaxableValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "igst") Is Nothing Then
                STRDATA &= dbac.fn_concat("IGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "igst")), 1)
            Else
                STRDATA &= dbac.fn_concat("IGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "cgst") Is Nothing Then
                STRDATA &= dbac.fn_concat("CGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "cgst")), 1)
            Else
                STRDATA &= dbac.fn_concat("CGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "sgst") Is Nothing Then
                STRDATA &= dbac.fn_concat("SGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "sgst")), 1)
            Else
                STRDATA &= dbac.fn_concat("SGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "cess") Is Nothing Then
                STRDATA &= dbac.fn_concat("CESS", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Convert.ToDecimal(GetRowValue(row, "cess")), 1)
            Else
                STRDATA &= dbac.fn_concat("CESS", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
            End If

            If Not GetRowValue(row, "itcavl") Is Nothing Then
                STRDATA &= dbac.fn_concat("ITCAvailability", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "itcavl"), 1)
            Else
                STRDATA &= dbac.fn_concat("ITCAvailability", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not GetRowValue(row, "rsn") Is Nothing Then
                STRDATA &= dbac.fn_concat("Reason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "rsn"), 1)
            Else
                STRDATA &= dbac.fn_concat("Reason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not GetRowValue(row, "diffprcnt") Is Nothing Then
                STRDATA &= dbac.fn_concat("DiffPer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Convert.ToDecimal(GetRowValue(row, "diffprcnt")), 1)
            Else
                STRDATA &= dbac.fn_concat("DiffPer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
            End If

            If Not GetRowValue(row, "srctyp") Is Nothing Then
                STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "srctyp"), 1)
            Else
                STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not GetRowValue(row, "irn") Is Nothing Then
                STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GetRowValue(row, "irn"), 1)
            Else
                STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If
            Dim StrIRNdt As String

            If Not GetRowValue(row, "irngendate") Is Nothing Then
                StrIRNdt = FormatDate(GetRowValue(row, "irngendate"))
                STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrIRNdt, 0)
            Else
                STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            End If

            Dim strResult As Int64

            'strResult = 1
            strResult = dbac.fn_sp_ExecuteScalar("USP_50010_I_txGSTR2bDetails", STRDATA)

            Dim strInvNum As String
            Dim strInvDate As String
            Dim InvValue As Decimal
            Dim StrParam As String = ""

            If strResult > 0 Then
                strInvNum = dbac.fn_StrRetVal(STRDATA, "InvoiceNumber")
                strInvDate = dbac.fn_StrRetVal(STRDATA, "InvoiceDate")
                InvValue = dbac.fn_StrRetVal(STRDATA, "InvoiceValue")

                StrParam = dbac.fn_concat("InvoiceNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strInvNum, 1)
                StrParam &= dbac.fn_concat("InvoiceDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strInvDate, 1)
                StrParam &= dbac.fn_concat("GSTIN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strGSTIN, 1)
                StrParam &= dbac.fn_concat("InvoiceValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, InvValue, 0)

                strResult = dbac.fn_sp_ExecuteScalar("USP_50013_U_GSTR2BAutoReconcilation", StrParam)
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblmsg.Text = ex.Message
            Upnlmsg.Update()
        End Try
    End Sub

    Private Function GetRowValBySuffix(row As DataRow, ParamArray suffixes() As String) As String
        For Each col As DataColumn In row.Table.Columns
            For Each suf In suffixes
                If col.ColumnName.EndsWith(suf, StringComparison.OrdinalIgnoreCase) Then
                    If Not IsDBNull(row(col)) Then
                        Return row(col).ToString()
                    End If
                End If
            Next
        Next
        Return String.Empty
    End Function

    Private Function FormatDate(ByVal dt As String) As String

        If String.IsNullOrWhiteSpace(dt) Then Return ""

        Dim parts() As String = dt.Split("-"c)
        If parts.Length <> 3 Then Return dt

        ' dd-MM-yyyy  →  dd-MMM-yyyy
        Dim monthNo As Integer = CInt(parts(1))
        Return parts(0) & "-" & MonthName(monthNo).Substring(0, 3) & "-" & parts(2)

    End Function

    Private Function GetRowValue(row As DataRow, colName As String) As Object
        If row.Table.Columns.Contains(colName) AndAlso
           row(colName) IsNot DBNull.Value Then
            Return row(colName)
        End If
        Return Nothing
    End Function

    'Private Function ProcessGSTR2B(parsejson As String)
    '    Try

    '        Dim GSTNum As String
    '        Dim Tradenm As String
    '        Dim Supfildt As String
    '        Dim Supprd As String
    '        Dim InvNum As String
    '        Dim InvType As String
    '        Dim NoteType As String
    '        Dim InvDate As String
    '        Dim InvValue As String
    '        Dim PlaceOfSupply As String
    '        Dim SuppAttrev As String
    '        Dim Itcavl As String
    '        Dim Rsn As String
    '        Dim diffprcnt As Decimal
    '        Dim ItemNum As Integer
    '        Dim RatePer As Decimal
    '        Dim TaxableValue As Double
    '        Dim IGST As Double
    '        Dim CGST As Double
    '        Dim SGST As Double
    '        Dim Cess As Double
    '        Dim SourceType As String
    '        Dim IRN As String
    '        Dim IRNDate As String
    '        Dim STRDATA As String = ""
    '        Dim B2BID As Integer = 0
    '        Dim strResult As String
    '        Dim CDNRID As Integer = 0

    '        dbac.OpenDatabase()
    '        dbac.BeginDBTransaction()

    '        'Dim parsejson As JObject = JObject.Parse(strResponce)

    '        Dim status_cd = JsonConvert.DeserializeObject(Of GSTR2BStatusCode)(parsejson)
    '        'Dim rawJson1 = File.ReadAllText("D:\JSon\GSTR2B.txt")
    '        'Dim status_cd = JsonConvert.DeserializeObject(Of GSTR2BStatusCode)(rawJson1)

    '        Dim status_desc = JsonConvert.DeserializeObject(Of GSTR2BStatusDesc)(parsejson)
    '        'Dim status_desc = JsonConvert.DeserializeObject(Of GSTR2BStatusDesc)(rawJson1)

    '        If status_cd.status_cd = "1" Then
    '            Dim GSTR2B = JsonConvert.DeserializeObject(Of B2BDetails)(parsejson)
    '            'Dim GSTR2B = JsonConvert.DeserializeObject(Of B2BDetails)(rawJson1)
    '            Dim B2BDet = GSTR2B.data.data.docdata.b2b

    '            If Not B2BDet Is Nothing Then
    '                If B2BDet.Length > 0 Then
    '                    For inti As Integer = 0 To B2BDet.Length - 1
    '                        GSTNum = B2BDet(inti).ctin
    '                        Tradenm = B2BDet(inti).trdnm
    '                        Supfildt = B2BDet(inti).supfildt
    '                        Supprd = B2BDet(inti).supprd

    '                        STRDATA = dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                        STRDATA &= dbac.fn_concat("DocDataType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "B2B", 1)
    '                        STRDATA &= dbac.fn_concat("GSTIN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GSTNum, 1)
    '                        STRDATA &= dbac.fn_concat("TradeLegalName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Tradenm, 1)
    '                        STRDATA &= dbac.fn_concat("GSTRFilingRtnPrd", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Supprd, 1)
    '                        Dim SupfilDat() As String
    '                        Dim StrSupfildt As String
    '                        SupfilDat = Supfildt.Split("-")
    '                        StrSupfildt = SupfilDat(0) + "-" + MonthName(SupfilDat(1)) + "-" + SupfilDat(2)
    '                        STRDATA &= dbac.fn_concat("GSTRFilingDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrSupfildt, 0)
    '                        'B2BID = dbac.fn_sp_ExecuteScalar("USP_50010_I_tmGSTR2bDetails", STRDATA)
    '                        B2BID = 1
    '                        If B2BID > 0 Then
    '                            If Not B2BDet(inti).inv Is Nothing Then
    '                                For intj As Integer = 0 To B2BDet(inti).inv.Length - 1
    '                                    If Not B2BDet(inti).inv(intj).inum Is Nothing And Not B2BDet(inti).inv(intj).typ Is Nothing And Not B2BDet(inti).inv(intj).dt Is Nothing And Not B2BDet(inti).inv(intj).val Is Nothing And Not B2BDet(inti).inv(intj).pos Is Nothing And Not B2BDet(inti).inv(intj).rev Is Nothing And Not B2BDet(inti).inv(intj).itcavl Is Nothing And Not B2BDet(inti).inv(intj).rsn Is Nothing And Not B2BDet(inti).inv(intj).txval Is Nothing And Not B2BDet(inti).inv(intj).igst Is Nothing And Not B2BDet(inti).inv(intj).cgst Is Nothing And Not B2BDet(inti).inv(intj).sgst Is Nothing And Not B2BDet(inti).inv(intj).cess Is Nothing Then
    '                                        InvNum = B2BDet(inti).inv(intj).inum
    '                                        InvType = B2BDet(inti).inv(intj).typ
    '                                        InvDate = B2BDet(inti).inv(intj).dt
    '                                        InvValue = B2BDet(inti).inv(intj).val
    '                                        PlaceOfSupply = B2BDet(inti).inv(intj).pos
    '                                        SuppAttrev = B2BDet(inti).inv(intj).rev
    '                                        Itcavl = B2BDet(inti).inv(intj).itcavl
    '                                        Rsn = B2BDet(inti).inv(intj).rsn
    '                                        diffprcnt = B2BDet(inti).inv(intj).diffprcnt
    '                                        SourceType = B2BDet(inti).inv(intj).srctyp
    '                                        IRN = B2BDet(inti).inv(intj).irn
    '                                        IRNDate = B2BDet(inti).inv(intj).irngendate

    '                                        'ItemNum = B2BDet(inti).inv(intj).items(intk).num
    '                                        'RatePer = B2BDet(inti).inv(intj).items(intk).rt
    '                                        TaxableValue = B2BDet(inti).inv(intj).txval
    '                                        IGST = B2BDet(inti).inv(intj).igst
    '                                        CGST = B2BDet(inti).inv(intj).cgst
    '                                        SGST = B2BDet(inti).inv(intj).sgst
    '                                        Cess = B2BDet(inti).inv(intj).cess

    '                                        If IGST > 0 Then
    '                                            RatePer = Math.Round(((IGST / TaxableValue) * 100), 0, MidpointRounding.AwayFromZero)
    '                                        ElseIf CGST > 0 Then
    '                                            RatePer = Math.Round(((CGST * 2 / TaxableValue) * 100), 0, MidpointRounding.AwayFromZero)
    '                                        End If

    '                                        STRDATA = dbac.fn_concat("GSTR2BDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                                        STRDATA &= dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, B2BID, 1)
    '                                        STRDATA &= dbac.fn_concat("InvoiceNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvNum, 1)
    '                                        STRDATA &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvType, 1)
    '                                        STRDATA &= dbac.fn_concat("NoteType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                                        Dim InvDat() As String
    '                                        Dim StrInvDate As String
    '                                        InvDat = InvDate.Split("-")
    '                                        StrInvDate = InvDat(0) + "-" + MonthName(InvDat(1)) + "-" + InvDat(2)
    '                                        STRDATA &= dbac.fn_concat("InvoiceDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrInvDate, 1)
    '                                        STRDATA &= dbac.fn_concat("InvoiceValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, InvValue, 1)
    '                                        STRDATA &= dbac.fn_concat("PlaceOfSupply", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, PlaceOfSupply, 1)
    '                                        STRDATA &= dbac.fn_concat("SupplyAttRevCharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SuppAttrev, 1)
    '                                        STRDATA &= dbac.fn_concat("ItemNum", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
    '                                        STRDATA &= dbac.fn_concat("RatePer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, RatePer, 1)
    '                                        STRDATA &= dbac.fn_concat("TaxableValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, TaxableValue, 1)
    '                                        STRDATA &= dbac.fn_concat("IGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IGST, 1)
    '                                        STRDATA &= dbac.fn_concat("CGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, CGST, 1)
    '                                        STRDATA &= dbac.fn_concat("SGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, SGST, 1)
    '                                        STRDATA &= dbac.fn_concat("CESS", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Cess, 1)

    '                                        STRDATA &= dbac.fn_concat("ITCAvailability", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Itcavl, 1)
    '                                        STRDATA &= dbac.fn_concat("Reason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Rsn, 1)
    '                                        STRDATA &= dbac.fn_concat("DiffPer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, diffprcnt, 1)
    '                                        If SourceType Is Nothing Then
    '                                            STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                                        Else
    '                                            STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SourceType, 1)
    '                                        End If
    '                                        If IRN Is Nothing Then
    '                                            STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                                        Else
    '                                            STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IRN, 1)
    '                                        End If
    '                                        If IRNDate Is Nothing Then
    '                                            STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 0)
    '                                        Else
    '                                            Dim IRNDat() As String
    '                                            Dim StrIRNdt As String
    '                                            IRNDat = IRNDate.Split("-")
    '                                            StrIRNdt = IRNDat(0) + "-" + MonthName(IRNDat(1)) + "-" + IRNDat(2)
    '                                            STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrIRNdt, 0)
    '                                        End If

    '                                        'strResult = dbac.fn_sp_ExecuteScalar("USP_50010_I_txGSTR2bDetails", STRDATA)
    '                                    Else
    '                                        dbac.RollbackDBTransaction()
    '                                        System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd." & " at " & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                                        lblmsg.Text = "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
    '                                        Upnlmsg.Update()
    '                                    End If
    '                                Next
    '                            Else
    '                                dbac.RollbackDBTransaction()
    '                                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd." & " at " & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                                lblmsg.Text = "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
    '                                Upnlmsg.Update()
    '                            End If
    '                        End If
    '                    Next
    '                End If
    '            End If

    '            Dim CDNRDet = GSTR2B.data.data.docdata.cdnr

    '            If CDNRDet Is Nothing Then
    '                CDNRDet = GSTR2B.data.data.docrejdata.cdnr
    '            End If

    '            If Not CDNRDet Is Nothing Then
    '                If CDNRDet.Length > 0 Then
    '                    For inti As Integer = 0 To CDNRDet.Length - 1
    '                        GSTNum = CDNRDet(inti).ctin
    '                        Tradenm = CDNRDet(inti).trdnm
    '                        Supfildt = CDNRDet(inti).supfildt
    '                        Supprd = CDNRDet(inti).supprd

    '                        STRDATA = dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                        STRDATA &= dbac.fn_concat("DocDataType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "B2B-CDNR", 1)
    '                        STRDATA &= dbac.fn_concat("GSTIN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GSTNum, 1)
    '                        STRDATA &= dbac.fn_concat("TradeLegalName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Tradenm, 1)
    '                        STRDATA &= dbac.fn_concat("GSTRFilingRtnPrd", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Supprd, 1)
    '                        Dim SupfilDat() As String
    '                        Dim StrSupfildt As String
    '                        SupfilDat = Supfildt.Split("-")
    '                        StrSupfildt = SupfilDat(0) + "-" + MonthName(SupfilDat(1)) + "-" + SupfilDat(2)
    '                        STRDATA &= dbac.fn_concat("GSTRFilingDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrSupfildt, 0)
    '                        'CDNRID = dbac.fn_sp_ExecuteScalar("USP_50010_I_tmGSTR2bDetails", STRDATA)
    '                        CDNRID = 1
    '                        If CDNRID > 0 Then
    '                            If Not CDNRDet(inti).nt Is Nothing Then
    '                                For intj As Integer = 0 To CDNRDet(inti).nt.Length - 1

    '                                    InvNum = CDNRDet(inti).nt(intj).ntnum
    '                                    InvType = CDNRDet(inti).nt(intj).suptyp
    '                                    NoteType = CDNRDet(inti).nt(intj).typ
    '                                    InvDate = CDNRDet(inti).nt(intj).dt
    '                                    InvValue = CDNRDet(inti).nt(intj).val
    '                                    PlaceOfSupply = CDNRDet(inti).nt(intj).pos
    '                                    SourceType = CDNRDet(inti).nt(intj).srctyp
    '                                    IRN = CDNRDet(inti).nt(intj).irn
    '                                    IRNDate = CDNRDet(inti).nt(intj).irngendate

    '                                    'RatePer = CDNRDet(inti).nt(intj).items(intk).rt
    '                                    TaxableValue = CDNRDet(inti).nt(intj).txval
    '                                    IGST = CDNRDet(inti).nt(intj).igst
    '                                    CGST = CDNRDet(inti).nt(intj).cgst
    '                                    SGST = CDNRDet(inti).nt(intj).sgst
    '                                    Cess = CDNRDet(inti).nt(intj).cess

    '                                    If IGST > 0 Then
    '                                        RatePer = Math.Round(((IGST / TaxableValue) * 100), 0, MidpointRounding.AwayFromZero)
    '                                    ElseIf CGST > 0 Then
    '                                        RatePer = Math.Round(((CGST * 2 / TaxableValue) * 100), 0, MidpointRounding.AwayFromZero)
    '                                    End If

    '                                    STRDATA = dbac.fn_concat("GSTR2BDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
    '                                    STRDATA &= dbac.fn_concat("GSTR2BID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CDNRID, 1)
    '                                    STRDATA &= dbac.fn_concat("InvoiceNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvNum, 1)
    '                                    STRDATA &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, InvType, 1)
    '                                    STRDATA &= dbac.fn_concat("NoteType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, NoteType, 1)
    '                                    Dim InvDat() As String
    '                                    Dim StrInvDate As String
    '                                    InvDat = InvDate.Split("-")
    '                                    StrInvDate = InvDat(0) + "-" + MonthName(InvDat(1)) + "-" + InvDat(2)
    '                                    STRDATA &= dbac.fn_concat("InvoiceDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrInvDate, 1)
    '                                    STRDATA &= dbac.fn_concat("InvoiceValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, InvValue, 1)
    '                                    STRDATA &= dbac.fn_concat("PlaceOfSupply", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, PlaceOfSupply, 1)
    '                                    STRDATA &= dbac.fn_concat("SupplyAttRevCharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SuppAttrev, 1)
    '                                    STRDATA &= dbac.fn_concat("ItemNum", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ItemNum, 1)
    '                                    STRDATA &= dbac.fn_concat("RatePer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, RatePer, 1)
    '                                    STRDATA &= dbac.fn_concat("TaxableValue", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, TaxableValue, 1)
    '                                    STRDATA &= dbac.fn_concat("IGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IGST, 1)
    '                                    STRDATA &= dbac.fn_concat("CGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, CGST, 1)
    '                                    STRDATA &= dbac.fn_concat("SGST", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, SGST, 1)
    '                                    STRDATA &= dbac.fn_concat("CESS", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Cess, 1)

    '                                    STRDATA &= dbac.fn_concat("ITCAvailability", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Itcavl, 1)
    '                                    STRDATA &= dbac.fn_concat("Reason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Rsn, 1)
    '                                    STRDATA &= dbac.fn_concat("DiffPer", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, diffprcnt, 1)
    '                                    If SourceType Is Nothing Then
    '                                        STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                                    Else
    '                                        STRDATA &= dbac.fn_concat("Source", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SourceType, 1)
    '                                    End If
    '                                    If IRN Is Nothing Then
    '                                        STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
    '                                    Else
    '                                        STRDATA &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IRN, 1)
    '                                    End If
    '                                    If IRNDate Is Nothing Then
    '                                        STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 0)
    '                                    Else
    '                                        Dim IRNDat() As String
    '                                        Dim StrIRNdt As String
    '                                        IRNDat = IRNDate.Split("-")
    '                                        StrIRNdt = IRNDat(0) + "-" + MonthName(IRNDat(1)) + "-" + IRNDat(2)
    '                                        STRDATA &= dbac.fn_concat("IRNDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StrIRNdt, 0)
    '                                    End If

    '                                    strResult = dbac.fn_sp_ExecuteScalar("USP_50010_I_txGSTR2bDetails", STRDATA)
    '                                Next
    '                            Else
    '                                dbac.RollbackDBTransaction()
    '                                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd." & " at " & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                                lblmsg.Text = "JSON Format Changed!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
    '                                Upnlmsg.Update()
    '                            End If
    '                        End If
    '                    Next
    '                End If
    '            End If

    '            If B2BID > 0 Or CDNRID > 0 Then
    '                dbac.CommitDBTransaction()
    '                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "Step 3 : " & status_desc.status_desc & " at " & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                lblmsg.Text = "GSTR2B Downloaded Successfully"
    '                Upnlmsg.Update()
    '                ddlRtrnPrd.Enabled = False
    '                upnlddlrtrnprd.Update()
    '                btnRequestOTP.Enabled = False
    '                upnlbtnReqOTP.Update()
    '            Else
    '                dbac.RollbackDBTransaction()
    '                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "Step 3 : " & status_desc.status_desc & " at " & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                lblmsg.Text = status_desc.status_desc
    '                Upnlmsg.Update()
    '            End If
    '        ElseIf status_cd.status_cd = "0" Then
    '            dbac.RollbackDBTransaction()
    '            Dim message = JsonConvert.DeserializeObject(Of GSTR2BError)(parsejson)
    '            'Dim message = JsonConvert.DeserializeObject(Of GSTR2BError)(rawJson1)
    '            If Not message Is Nothing Then
    '                Dim strmessage = message.error.message
    '                System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), "Step 3 : " & strmessage & DateAdd(DateInterval.Minute, 30, DateAdd(DateInterval.Hour, 5, Now.ToUniversalTime())) & vbCrLf)
    '                lblmsg.Text = strmessage
    '                Upnlmsg.Update()
    '            End If
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Function

End Class
Public Class ReqOTPStatusCode
    Public Property status_cd As String
End Class

Public Class ReqOTPHeader
    Public Property Header As ReqOTPHeader1
End Class

Public Class ReqOTPHeader1
    Public Property txn As String
End Class

Public Class ReqOTPError
    Public Property [error] As ReqOTPError1
End Class

Public Class ReqOTPError1
    Public Property message As String
End Class

Public Class AuthTokenStatusCode
    Public Property status_cd As String
End Class

Public Class GSTR2BStatusCode
    Public Property status_cd As String
End Class

Public Class GSTR2BStatusDesc
    Public Property status_desc As String
End Class

Public Class GSTR2BError
    Public Property [error] As GSTR2BError1
End Class

Public Class GSTR2BError1
    Public Property message As String
End Class
Public Class AuthTokenError
    Public Property [error] As AuthTokenError1
End Class

Public Class AuthTokenError1
    Public Property message As String
End Class

Public Class B2BDetails
    Public Property data As Data1
End Class
Public Class Data1
    Public Property data As Data2
End Class
Public Class Data2
    Public Property docdata As DocData
    Public Property docrejdata As DocRejData
End Class
Public Class DocRejData
    Public Property cdnr As CDNR()
End Class
Public Class DocData
    Public Property b2b As B2B()
    Public Property cdnr As CDNR()
End Class
Public Class B2B
    Public Property ctin As String
    Public Property trdnm As String
    Public Property supfildt As String
    Public Property supprd As String
    Public Property inv As B2BInv()
End Class
Public Class B2BInv
    Public Property inum As String
    Public Property typ As String
    Public Property dt As String
    Public Property val As String
    Public Property rev As String
    Public Property itcavl As String
    Public Property rsn As String
    Public Property pos As String
    Public Property diffprcnt As String
    Public Property srctyp As String
    Public Property irn As String
    Public Property irngendate As String

    ' Return Period After 092024
    Public Property txval As String
    Public Property igst As String
    Public Property cgst As String
    Public Property sgst As String
    Public Property cess As String
    ' Return Period After 092024

    Public Property items As B2BItems()
End Class
Public Class B2BItems
    Public Property num As Integer
    Public Property rt As String
    Public Property txval As String
    Public Property igst As String
    Public Property cgst As String
    Public Property sgst As String
    Public Property cess As String
End Class
Public Class CDNR
    Public Property ctin As String
    Public Property trdnm As String
    Public Property supfildt As String
    Public Property supprd As String
    Public Property nt As CDNRnt()
End Class
Public Class CDNRnt
    Public Property dt As String
    Public Property ntnum As String
    Public Property val As String
    Public Property suptyp As String
    Public Property typ As String
    Public Property pos As String
    Public Property srctyp As String
    Public Property irn As String
    Public Property irngendate As String

    ' Return Period After 092024
    Public Property txval As String
    Public Property igst As String
    Public Property cgst As String
    Public Property sgst As String
    Public Property cess As String
    ' Return Period After 092024

    Public Property items As CDNRItems()
End Class
Public Class CDNRItems
    Public Property rt As String
    Public Property txval As String
    Public Property igst As String
    Public Property cgst As String
    Public Property sgst As String
    Public Property cess As String
End Class