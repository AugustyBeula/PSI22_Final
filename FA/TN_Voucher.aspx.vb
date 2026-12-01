Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports DevExpress.Pdf
Imports System.Drawing
Imports System

Imports System.Xml '''''-------FOR SESSION HANDLING -@ VIGNESHKANNAN -  05-Jul-2024---------''''''
Imports System.Web.Script.Serialization '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

Partial Class FA_TN_Voucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16
    Public Shared intind As Int16

    '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
    Dim SessionIDManager As SessionIDManager
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Private Property manager As SessionState.SessionIDManager
    '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'ScriptManager1.RegisterPostBackControl(BtnPdfItem)
            'ScriptManager1.RegisterPostBackControl(Btnpdfview)
            'ScriptManager1.RegisterPostBackControl(DivPDF)

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If


            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            
            If Not Page.IsPostBack Then
                hidGSTNoFlag.Value = 0
                ' Generate a new GUID
                btnSaveAsNew.Style.Add("display", "none")
                'pnlSaveAsNew.Style.Add("display", "none")
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()

                hidGUID.Value = guidString

                If (Request.QueryString("id") <> Nothing And Request.QueryString("id") <> "0") Then
                    hidid.Value = Request.QueryString("id")
                Else
                    hidid.Value = "0"
                    ImgBtnItem.ImageUrl = Nothing
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    UplImage.Update()
                    'BtnPdfItem.Visible = False
                    'Btnpdfview.Visible = False
                    DivPDF.Visible = False
                    UpnlPdf.Update()
                End If

                'ID = Request.QueryString("id")
                'If hidid.Value = "0" Then
                '    RID = "0"
                'Else
                '    RGID = ID.Split("~")
                '    If RGID.Length > 1 Then
                '        RID = RGID(1)
                '    End If
                'End If
                'If String.IsNullOrEmpty(RID) OrElse Not IsGuid(RID) Then
                '    Dim newUrl As String = String.Format("{0}?id={1}~{2}", Request.Path, hidid.Value, hidGUID.Value)
                '    Response.Redirect(newUrl, True)
                'Else
                '    hidid.Value = RGID(0)
                '    hidGUID.Value = RID
                'End If
            End If
            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''


            sb_ModuleDet()


            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

            ID = Request.QueryString("id")
            'If hidid.Value = "0" Then
            '    RID = "0"
            'Else
            '    RGID = ID.Split("~")
            '    If RGID.Length > 1 Then
            '        RID = RGID(1)
            '        hidGUID.Value = RID
            '    End If
            'End If

            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)


            specificRootId = "GD_Voucher"
            specificRootName = "GD_Voucher"

            ' Construct the XPath query to select the specific root node
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")


            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGUID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGUID.Value
            End If


            ' Save the modified XML file

            'ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
            'xmlDoc.Save(ReportFileNameMainMaster)

            ' Replace with your method to get the XML file path

            Dim maxRetries As Integer = 3
            Dim retryDelay As Integer = 2000 ' milliseconds
            Dim retryCount As Integer = 0

            While retryCount < maxRetries
                Try
                    Dim xmlFilePath As String = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
                    xmlDoc.Save(xmlFilePath)
                    Exit While ' Exit loop if save is successful
                Catch ex As IOException
                    retryCount += 1
                    System.Threading.Thread.Sleep(retryDelay)
                    If retryCount >= maxRetries Then
                        ' Handle failure after multiple retries
                        'MsgBox("Failed to save XML file after multiple retries.")
                        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = "Failed to save XML file after multiple retries, Please Try again..."
                        Exit Sub
                    End If
                End Try
            End While

            

            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''

            lblReconsileDate.Style.Add("display", "none")

            hid_ModID.Value = dbac.ModuleId


            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("SubGridIndex") = 1
            Session("FAIndex") = 2
            txtVoucherNo.Enabled = False

            If Not Page.IsPostBack Then
                txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
                txtSaveAsNewDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidAccType.Value = 1
            End If
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hidYear.Value = Session("Finyear")

            Session("sessionquery") = " tfv.FA_BranchID=" & Session("branchid") & " AND tfv.Year = " & Session("FinYear")
            'Financial Year Check
            'Dim strFindateSplit() As String = fn_FinancialYear().Split("~")
            'hidStartFin.Value = strFindateSplit(0)
            'hidEndFin.Value = strFindateSplit(1)
            Session("BillReferenceGridIndex") = 1
            txtPaidTo.Enabled = True

            'If Not hidVTypeID Is Nothing Then
            '    If hidVTypeID.Value <> "" Then
            '        If hidVTypeID.Value = 1 Or hidVTypeID.Value = 2 Or hidVTypeID.Value = 5 Or hidVTypeID.Value = 6 Or hidVTypeID.Value = 1012 Or hidVTypeID.Value = 1013 Then
            '        Else
            '            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            '            btnPrint.Style.Add("display", "none")
            '        End If
            '    End If
            'End If



            cboVoucherType.Attributes.Add("onchange", "return fnvoucher();")
            btnOtherInfo.Attributes.Add("onclick", "return fnOtherInfo();")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            txtDated.Text = dbac.fn_LocalDt(Session("timeoffset"))
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "closedate1", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDated',ifFormat:'dd-M-y',button:'btnDated',singleClick:false});</SCRIPT>")

            divPayInfo.Style.Add("display", "none")
            divPaid.Style.Add("display", "none")
            btnOtherInfo.Style.Add("display", "none")
            'lblhead.Style.Add("display", "none")


            If Not Page.IsPostBack Then
                If (hidid.Value <> "0") Then
                    hidImage_ValueChanged(sender, e)
                End If
            End If


            If Not IsPostBack Then
                hidVTypeID.Value = 0
                'Session("SessVOCTypeID") = Nothing
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_Voucher", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                'If (hidid.Value <> "0") Then
                If (Session("Voucherflag") <> Nothing And hidid.Value <> "0") Then
                    hidmode.Value = Session("Voucherflag")
                    If Page.IsPostBack Then
                        Session("Voucherflag") = Nothing
                    End If
                Else
                    hidmode.Value = "0"
                End If

                If (Request.QueryString("FA_VFlag") = 1) Then
                    hidmode.Value = 1
                    Session("Voucherflag") = 1
                    hidFromAuditFacility.Value = 1
                End If

                Me.ClientScript.RegisterStartupScript(Me.GetType(), "close3", "<script language='javascript'>fnload(1);</script>")
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                ArSQL.Add("sp_FA_01071_S_Branch")
                ArParam.Add(strparam)
                ArTblNm.Add("Branch")
                ArSQL.Add("sp_FA_01072_S_VoucherTypes")
                ArParam.Add(strparam)
                ArTblNm.Add("VoucherTypes")

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                ArSQL.Add("SP_FA_01076_S_ChequeType")
                ArParam.Add(strparam)
                ArTblNm.Add("ChequeType")
                If (hidid.Value <> "0" And Not Session("Voucherflag") Is Nothing) Then
                    strparam = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                    ArSQL.Add("SP_FA_01077_S_Voucher")
                    ArTblNm.Add("Vouchers")
                    ArParam.Add(strparam)
                End If

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                'SESSION_VICKY - 19-Sep-2024 - FOR GRID FILLING WHEN USING MULTI SYSTEMS
                If Not Page.IsPostBack Then
                    If (hidid.Value <> "0") Then
                        If Not ds Is Nothing Then
                            If Not ds.Tables("Vouchers").Rows.Count > 0 Then
                                While retryCount < maxRetries
                                    Try
                                        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                                        If ds.Tables("Vouchers").Rows.Count > 0 Then
                                            Exit While ' Exit loop if save is successful
                                        End If
                                    Catch ex As IOException
                                        retryCount += 1
                                        System.Threading.Thread.Sleep(retryDelay)
                                    End Try
                                End While
                            End If
                        End If
                    End If
                End If
                'SESSION_VICKY - 19-Sep-2024 - FOR GRID FILLING WHEN USING MULTI SYSTEMS

                If Not ds Is Nothing Then
                    pnlCostCentre.Style.Add("display", "none")
                    UpnlCostCentre.Update()
                    pnlBillReference.Style.Add("display", "none")
                    UpnlBillReference.Update()

                    sb_Rights()
                    If (Not Page.IsPostBack) Then
                        'dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branch"))
                        dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
                        dbac.sb_SelectInAssign_SI(cboChequeType, "Name", "ID", ds.Tables("ChequeType"))
                        Dim lst As New ListItem
                        lst = New ListItem("{General}", 0)
                        'cboBranch.Items.Add(lst)
                    End If
                End If

                ScriptManager1.SetFocus(cboVoucherType)
                If (hidid.Value <> "0" And Not Session("Voucherflag") Is Nothing) Then
                    If Not ds Is Nothing Then
                        If ds.Tables("Vouchers").Rows.Count > 0 Then
                            Dim intBaLedID As Int16 'Base_LedgerTypeID

                            If ds.Tables("Vouchers3").Rows.Count > 0 Then
                                btnSaveAsNew.Style.Add("display", "none")
                            Else
                                btnSaveAsNew.Style.Add("display", "table-cell")
                            End If

                            'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("FA_BranchID")) Then
                            '    cboBranch.SelectedValue = ds.Tables("Vouchers").Rows(0)("FA_BranchID")
                            '    cboBranch.Enabled = False
                            'End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("FA_VoucherTypeID")) Then
                                cboVoucherType.SelectedValue = ds.Tables("Vouchers").Rows(0)("FA_VoucherTypeID")
                                cboVoucherType.Enabled = False
                                Dim strsplit() As String

                                strsplit = ds.Tables("Vouchers").Rows(0)("FA_VoucherTypeID").ToString.Split(":")
                                intBaLedID = CInt(strsplit(0))
                                hidVTypeID.Value = CInt(strsplit(0))
                                If intBaLedID = 1 Or intBaLedID = 2 Then
                                    btnOtherInfo.Style.Add("display", "table-cell")
                                    'If ds.Tables("Vouchers1").Rows.Count = 2 Then
                                    '    divPayInfo.Style.Add("display", "table-cell")
                                    'End If
                                End If
                                'If CInt(strsplit(0)) = 1 Or CInt(strsplit(0)) = 2 Or CInt(strsplit(0)) = 5 Or CInt(strsplit(0)) = 6 Or CInt(strsplit(0)) = 1012 Or CInt(strsplit(0)) = 1013 Then
                                '    Me.ClientScript.RegisterStartupScript(Me.GetType(), "Print", "<script language='javascript'>fnPrint();</script>")
                                'End If
                                Me.ClientScript.RegisterStartupScript(Me.GetType(), "Print", "<script language='javascript'>fnPrint();</script>")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherNo")) Then
                                txtVoucherNo.Text = ds.Tables("Vouchers").Rows(0)("VoucherNo")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Reference")) Then
                                txtRef.Text = ds.Tables("Vouchers").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherDate")) Then
                                txtDate.Text = Format(ds.Tables("Vouchers").Rows(0)("VoucherDate"), "dd-MMM-yyyy")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Reconsiled")) Then
                                If ds.Tables("Vouchers").Rows(0)("Reconsiled") = 1 Then
                                    lblReconsileDate.Style.Add("display", "table-cell")
                                    lblReconsileDate.Text = "ReconsileDate : " & Format(ds.Tables("Vouchers").Rows(0)("Date"), "dd-MMM-yyyy")
                                    divdt.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Narration")) Then
                                txtNarration.Text = ds.Tables("Vouchers").Rows(0)("Narration")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("AffectsBalance")) Then
                                Dim bolAffB As Boolean
                                bolAffB = ds.Tables("Vouchers").Rows(0)("AffectsBalance")
                                If bolAffB = True Then
                                    'chkAffectsBalance.Checked = True
                                Else
                                    'chkAffectsBalance.Checked = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("FromTo")) Then
                                txtPaidTo.Text = ds.Tables("Vouchers").Rows(0)("FromTo")
                                'Paid to disable during update mode
                                txtPaidTo.Enabled = False
                            End If
                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("FromTo")) Then
                                txtPaidToCash.Text = ds.Tables("Vouchers").Rows(0)("FromTo")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("External")) Then
                                Dim intExternal As Integer = 0
                                intExternal = ds.Tables("Vouchers").Rows(0)("External")
                                If intExternal = 1 Then

                                    Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btndelete.Disabled = True
                                    btnupdate.Disabled = True

                                End If
                            End If
                            'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ALLDelFlg")) Then
                            '    Dim intALLDelFlg As Integer = 0
                            '    intALLDelFlg = ds.Tables("Vouchers").Rows(0)("ALLDelFlg")
                            '    If intALLDelFlg = 1 Then
                            '        Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                            '        btndelete.Disabled = True
                            '        'divdt.Style.Add("display", "none")
                            '    End If
                            'End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ChequeType")) Then
                                Dim strCheqType As Int16 = ds.Tables("Vouchers").Rows(0)("ChequeType")
                                If strCheqType > 1 Then

                                    If intBaLedID = 1 Or intBaLedID = 2 Then
                                        If ds.Tables("Vouchers1").Rows.Count = 2 Then
                                            divPayInfo.Style.Add("display", "table-cell")
                                        End If
                                    End If
                                End If

                                If ds.Tables("Vouchers").Rows(0)("ChequeType") <> 0 Then
                                    cboChequeType.SelectedValue = ds.Tables("Vouchers").Rows(0)("ChequeType")
                                End If

                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ChequeNo")) Then
                                txtCheqNo.Text = ds.Tables("Vouchers").Rows(0)("ChequeNo")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ChequeDate")) Then
                                txtDated.Text = Format(ds.Tables("Vouchers").Rows(0)("ChequeDate"), "dd-MMM-yyyy")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("External")) Then
                                Dim intExternal As Integer
                                intExternal = ds.Tables("Vouchers").Rows(0)("External")
                                If intExternal = 1 Then
                                    Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnUpdate.Disabled = True
                                    btnDelete.Disabled = True
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ImageNotRequired")) Then
                                If (ds.Tables("Vouchers").Rows(0)("ImageNotRequired") = 1) Then
                                    chkImageNotRequired.Checked = True
                                Else
                                    chkImageNotRequired.Checked = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Image")) Then
                                If (ds.Tables("Vouchers").Rows(0)("Image") >= 1) Then
                                    chkImageNotRequired.Enabled = False
                                Else
                                    chkImageNotRequired.Enabled = True
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("ChequeBounce")) Then
                                Dim intChequeBounce As Integer
                                intChequeBounce = ds.Tables("Vouchers").Rows(0)("ChequeBounce")
                                If intChequeBounce >= 1 Then
                                    lblReconsileDate.Style.Add("display", "table-cell")
                                    lblReconsileDate.Text = "ChequeBounceDate : " & Format(ds.Tables("Vouchers").Rows(0)("Date"), "dd-MMM-yyyy")
                                    divdt.Style.Add("display", "none")
                                    Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    ' Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnUpdate.Disabled = True
                                    ' btnDelete.Disabled = True
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Audited")) Then
                                If ds.Tables("Vouchers").Rows(0)("Audited") = 1 Then
                                    If (Session("isSupervisor") = False) Then
                                        Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                        Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                        btndel.Disabled = True
                                        btnMod.Disabled = True
                                    End If
                                    lblStatus.Text = "Audited"
                                Else
                                    lblStatus.Text = ""
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Ref_FA_VoucherID")) Then
                                Dim intRef_FA_VoucherID As Integer
                                intRef_FA_VoucherID = ds.Tables("Vouchers").Rows(0)("Ref_FA_VoucherID")
                                hid_Ref_FA_VoucherID.Value = intRef_FA_VoucherID
                                If intRef_FA_VoucherID >= 1 Then
                                    Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btnUpdate.Disabled = True
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("FA_BranchID")) Then
                                If CInt(Session("BranchID")) <> CInt(ds.Tables("Vouchers").Rows(0)("FA_BranchID")) Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Year")) Then
                                If (CInt(ds.Tables("Vouchers").Rows(0)("Year")) <> CInt(Session("FinYear"))) Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("GSTNo")) Then
                                txtGSTNo.Text = ds.Tables("Vouchers").Rows(0)("GSTNo")
                            End If

                            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("BillVouchingno")) Then
                                If ds.Tables("Vouchers").Rows(0)("BillVouchingno") <> "0" Then
                                    txtBillVouching.Text = ds.Tables("Vouchers").Rows(0)("BillVouchingno")
                                End If
                            End If

                        End If
                    End If
                End If

            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            If (HidRights.Value.Trim = "") Then
                If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            If (arRights(0).ToLower = "y") Then
                If hidid.Value <> "0" Then
                    btnSaveAsNew.Style.Add("display", "table-cell")
                End If
            Else
                btnSaveAsNew.Style.Add("display", "none")
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VOUCHER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub btnOtherInfo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherInfo.Click

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Dim dt As New DataTable
        Try
            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            If Not (HttpContext.Current.Session("SessVOCType" + "_" + hidGUID.Value) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + hidGUID.Value), DataTable)
            End If
            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            If Not (HttpContext.Current.Session("FillGridret") Is Nothing) Then

                Dim strret As String = HttpContext.Current.Session("FillGridret")
                Dim strLedSplit() As String = strret.Split(":")
                Dim i As Int16

                If strLedSplit(3) = 1 Then
                    hiddiv.Value = 1
                    UpdatePanelHidden.Update()
                End If
                If strLedSplit(3) = 2 Then
                    hiddiv.Value = 2
                    UpdatePanelHidden.Update()
                End If
                Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm") & "='X'"
                dt.AcceptChanges()

                Dim dr As DataRow = dt.NewRow()
                dr("ACType") = strLedSplit(5)
                dr("ACType_id") = strLedSplit(6)
                dr("LedgerName") = strLedSplit(7)
                dr("LedgerID") = strLedSplit(2)
                dr("BaseLedgerID") = strLedSplit(3)
                dr("FA_VoucherDetailsID") = 0
                dr("Debit") = 0
                dr("Credit") = 0
                dr("Closing") = 0
                dr("ICURRENT_AMD") = "I"
                dt.Rows.Add(dr)
                dt.AcceptChanges()
                If (dt.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dt.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                            dt.Rows(delIndex).Delete()
                        Next
                    End If
                    dt.AcceptChanges()
                End If
                HttpContext.Current.Session("SessVOCType" + "_" + hidGUID.Value) = dt '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            End If
            Me.THIRDLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            sessionclear()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_GridClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessGridClr.ValueChanged
        'Session("SessVOCTypeID") = Nothing
        'If Not (Session("SessVOCType") Is Nothing) Then
        '    Dim dt As DataTable
        '    dt = CType(Session("SessVOCType"), DataTable)
        '    dt.Rows.Clear()
        '    dt.AcceptChanges()
        '    Session("SessVOCType") = dt
        'End If
        'Me.THIRDLEVEL.gridFill()
        'Me.THIRDLEVEL.sb_ctrlEnable()
        sessionclear()
    End Sub

    Sub sb_CostCentre(ByVal sender As Object, ByVal e As EventArgs) Handles HIdCostCentre.ValueChanged
        Try
            IdeaCostCentre.sb_LoadGrid()
            DisabledDbCr()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged

        Try
            IdeaCostCentre.sb_GridSessionAdd()

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdCostCentre_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdCostCentre.RowCommand
        Try
            If e.CommandName = "ADD" Then
                IdeaCostCentre.grdSubGrid_RowCommand()
                '''''for focus
                Dim inti As Integer = grdCostCentre.Rows.Count
                Dim txtCostCentre As TextBox = CType(grdCostCentre.Rows(inti - 1).FindControl("txtCostCentre"), TextBox)
                If txtCostCentre.Enabled = True Then
                    ScriptManager1.SetFocus(txtCostCentre)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub grdCostCentre_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdCostCentre.RowDeleting
        Try
            intind = e.RowIndex
            IdeaCostCentre.grdSubGrid_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_CostCentreSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles Hidclearboxes.ValueChanged
        Dim dtCostCentre As New DataTable
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        If Not (Session("DT_VoucherCostCentre" + "_" + hidGUID.Value) Is Nothing) Then
            dtCostCentre = CType(Session("DT_VoucherCostCentre" + "_" + hidGUID.Value), DataTable)
            dtCostCentre.Rows.Clear()
            dtCostCentre.AcceptChanges()
            Session("DT_VoucherCostCentre" + "_" + hidGUID.Value) = dtCostCentre
        End If
        grdCostCentre.DataSource = dtCostCentre
        grdCostCentre.DataBind()
        pnlCostCentre.Style.Add("display", "None")
        UpnlCostCentre.Update()


        Dim dtBillReference As New DataTable
        If Not (Session("DT_BillReference" + "_" + hidGUID.Value) Is Nothing) Then
            dtBillReference = CType(Session("DT_BillReference" + "_" + hidGUID.Value), DataTable)
            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            Session("DT_BillReference" + "_" + hidGUID.Value) = dtBillReference
        End If
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        grdBillReference.DataSource = dtBillReference
        grdBillReference.DataBind()
        pnlBillReference.Style.Add("display", "None")
        UpnlBillReference.Update()

        FocusDbCr()
    End Sub
    Sub sb_HidParticular(ByVal sender As Object, ByVal e As EventArgs) Handles HidParticular.ValueChanged
        Try
            BillReferenceGrid.sb_LoadGrid()
            DisabledDbCr()
            DisabledHeaderRow()
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub sb_BillReferenceSessAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidParticularSessAdd.ValueChanged
        Try

            BillReferenceGrid.sb_GridSessionAdd()
            If HidFillRefPopUp.Value = "0" Then
                DisabledDbCr()
            End If

        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdBillReference_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdBillReference.RowCommand
        Try

            If e.CommandName = "ADD" Then
                BillReferenceGrid.grdSubGrid_RowCommand()
                '''''for focus
                Dim inti As Integer = grdBillReference.Rows.Count
                Dim ddlRefAgainst As DropDownList = CType(grdBillReference.Rows(inti - 1).FindControl("ddlRefAgainst"), DropDownList)
                ScriptManager1.SetFocus(ddlRefAgainst)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub grdBillReference_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdBillReference.RowDeleting
        Try
            intind = e.RowIndex
            BillReferenceGrid.grdSubGrid_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_BillRefSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidclearBillRef.ValueChanged
        ''Dim dtBillReference As New DataTable
        ''If Not (Session("DT_BillReference") Is Nothing) Then
        ''    dtBillReference = CType(Session("DT_BillReference"), DataTable)
        ''    dtBillReference.Rows.Clear()
        ''    dtBillReference.AcceptChanges()
        ''    Session("DT_BillReference") = dtBillReference
        ''End If

        ''grdBillReference.DataSource = dtBillReference
        ''grdBillReference.DataBind()
        ''pnlBillReference.Style.Add("display", "None")
        ''UpnlBillReference.Update()
        DisabledDbCr()

        Dim dt As New DataTable
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim dtBillReference As New DataTable
        If Not (Session("DT_BillReference" + "_" + hidGUID.Value) Is Nothing) Then
            dtBillReference = CType(Session("DT_BillReference" + "_" + hidGUID.Value), DataTable)
            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            Session("DT_BillReference" + "_" + hidGUID.Value) = dtBillReference
        End If

        grdBillReference.DataSource = dtBillReference
        grdBillReference.DataBind()
        pnlBillReference.Style.Add("display", "none")
        lblRefErrMsg.Text = ""
        UpnlBillReference.Update()


        If Not (Session("DT_BillRefSummary" + "_" + hidGUID.Value) Is Nothing) Then
            dt = CType(Session("DT_BillRefSummary" + "_" + hidGUID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_BillRefSummary" + "_" + hidGUID.Value) = dt
            grdBillRefSummary.DataSource = dt
            grdBillRefSummary.DataBind()
        End If
        pnlBillReference.Style.Add("display", "None")
        UpnlBillRefSummary.Update()
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        ' sb_HidParticular()
        'FocusDbCr()
    End Sub

    Protected Sub Hiddisabletxt_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hiddisabletxt.ValueChanged
        FocusDbCr()
    End Sub
    Sub sb_Focustxt(ByVal StrctrlNm As String)
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
            ScriptManager1.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Sub FocusDbCr()
        Try

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
            Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
            Dim hidACTypeID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
            Dim btn_Debit As Button = CType(headerRow.FindControl("btn_Debit"), Button)
            Dim btn_Credit As Button = CType(headerRow.FindControl("btn_Credit"), Button)

            If hidACTypeID.Value = "1" Then
                txtDebit.Enabled = False
                txtCredit.Enabled = True

                btn_Debit.Enabled = False
                btn_Credit.Enabled = True
                sb_Focustxt("txt_Credit")
            ElseIf hidACTypeID.Value = "2" Then
                txtDebit.Enabled = True
                txtCredit.Enabled = False

                btn_Debit.Enabled = True
                btn_Credit.Enabled = False
                sb_Focustxt("txt_Debit")
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Sub DisabledDbCr()
        Try

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
            Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
            Dim hidACTypeID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
            Dim btn_Debit As Button = CType(headerRow.FindControl("btn_Debit"), Button)
            Dim btn_Credit As Button = CType(headerRow.FindControl("btn_Credit"), Button)

            If hidACTypeID.Value = "1" Then
                txtDebit.Enabled = False
                txtCredit.Enabled = True

                btn_Debit.Enabled = False
                btn_Credit.Enabled = True
            ElseIf hidACTypeID.Value = "2" Then
                txtDebit.Enabled = True
                txtCredit.Enabled = False

                btn_Debit.Enabled = True
                btn_Credit.Enabled = False
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Sub DisabledHeaderRow()
        Try

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
            Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
            Dim hidACTypeID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
            Dim btn_Debit As Button = CType(headerRow.FindControl("btn_Debit"), Button)
            Dim btn_Credit As Button = CType(headerRow.FindControl("btn_Credit"), Button)

            'txtDebit.Enabled = False
            'txtCredit.Enabled = False
            'btn_Debit.Enabled = False
            'btn_Credit.Enabled = False

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdBillReference_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdBillReference.SelectedIndexChanged
        Dim ddlRefAgainst As DropDownList = DirectCast(sender, DropDownList)
        Dim row As GridViewRow = DirectCast(ddlRefAgainst.Parent.Parent, GridViewRow)
        Dim idx As Integer = row.RowIndex

        If grdBillReference.Rows.Count > 0 Then
            For intindex = 0 To grdBillReference.Rows.Count - 1
                Dim txtParticularName As TextBox = CType(grdBillReference.Rows(intindex).FindControl("txtParticularsName"), TextBox)
                Dim txtParticularID As TextBox = CType(grdBillReference.Rows(intindex).FindControl("txtParticularsID"), TextBox)
                Dim ddlBRefAgainst As DropDownList = CType(grdBillReference.Rows(intindex).FindControl("ddlRefAgainst"), DropDownList)
                Dim UsrCtrlBillReference1 As Usr_Ctrl_SearchListVer2 = CType(grdBillReference.Rows(intindex).FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)

                ddlBRefAgainst.SelectedValue = ddlBRefAgainst.SelectedValue
                UsrCtrlBillReference1.UsrCtrlText = txtParticularName.Text
                UsrCtrlBillReference1.UsrCtrlValue = txtParticularID.Text

                If ddlBRefAgainst.SelectedValue = 2 Then
                    UsrCtrlBillReference1.ListHeight = 170
                ElseIf ddlBRefAgainst.SelectedValue = 3 Then
                    UsrCtrlBillReference1.ListHeight = 170
                Else
                    UsrCtrlBillReference1.ListHeight = 0
                    Dim txt As TextBox = UsrCtrlBillReference1.FindControl("txtsearch")
                    txt.ToolTip = ""
                End If


                If grdBillReference.Rows(intindex).Cells(12).Text <> "I" Then
                    ddlBRefAgainst.Enabled = False
                    UsrCtrlBillReference1.UsrCtrlEnabled = False
                End If

                UsrCtrlBillReference1.UsrCtrl_AcceptChanges()
            Next
        End If

        Dim txtParticularsName As TextBox = CType(row.FindControl("txtParticularsName"), TextBox)
        Dim txtParticularsID As TextBox = CType(row.FindControl("txtParticularsID"), TextBox)
        Dim txtExtVoucherTypeID As TextBox = CType(row.FindControl("txtExtVoucherTypeID"), TextBox)
        Dim txtExtVoucherID As TextBox = CType(row.FindControl("txtExtVoucherID"), TextBox)
        Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
        Dim ddlBRefAgainst1 As DropDownList = CType(row.FindControl("ddlRefAgainst"), DropDownList)
        Dim UsrCtrlBillReference As Usr_Ctrl_SearchListVer2 = CType(row.FindControl("UsrCtrlBillReference"), Usr_Ctrl_SearchListVer2)

        txtExtVoucherTypeID.Text = ""
        txtExtVoucherID.Text = ""
        txtParticularsName.Text = ""
        txtParticularsID.Text = ""
        txtAmount.Text = ""
        UsrCtrlBillReference.UsrCtrlText = txtParticularsName.Text
        UsrCtrlBillReference.UsrCtrlValue = txtParticularsID.Text

        UsrCtrlBillReference.UsrCtrl_AcceptChanges()
        ScriptManager1.SetFocus(ddlBRefAgainst1)
        'UpnlBillReference.Update()

    End Sub
    Sub sessionclear()
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Session("SessVOCTypeID" + "_" + hidGUID.Value) = Nothing
        Session("SessDelVoucherCostCentreID" + "_" + hidGUID.Value) = Nothing
        Session("SessDelVoucherBillRefID" + "_" + hidGUID.Value) = Nothing
        Session("BillRefSummDelFlag" + "_" + hidGUID.Value) = Nothing
        hidid.Value = 0
        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        'hidmode.Value = Session("Voucherflag")
        Session("SessVOCTypeID" + "_" + hidGUID.Value) = Nothing
        Dim dt As New DataTable
        If Not (Session("SessVOCType" + "_" + hidGUID.Value) Is Nothing) Then
            dt = CType(Session("SessVOCType" + "_" + hidGUID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessVOCType" + "_" + hidGUID.Value) = dt
        End If
        Me.THIRDLEVEL.gridFill()
        Me.THIRDLEVEL.sb_ctrlEnable()
        lblReconsileDate.Text = ""
        lblReconsileDate.Style.Add("display", "none")

        ImgBtnItem.ImageUrl = Nothing
        Hvrimg.Src = Nothing
        ImgBtnItem.Visible = False
        DivIMG.Visible = False
        UplImage.Update()
        'BtnPdfItem.Visible = False
        'Btnpdfview.Visible = False
        DivPDF.Visible = False
        UpnlPdf.Update()

        Dim dtCostCentre As New DataTable
        If Not (Session("DT_VoucherCostCentre" + "_" + hidGUID.Value) Is Nothing) Then
            dtCostCentre = CType(Session("DT_VoucherCostCentre" + "_" + hidGUID.Value), DataTable)
            dtCostCentre.Rows.Clear()
            dtCostCentre.AcceptChanges()
            Session("DT_VoucherCostCentre" + "_" + hidGUID.Value) = dtCostCentre
        End If
        grdCostCentre.DataSource = dtCostCentre
        grdCostCentre.DataBind()
        pnlCostCentre.Style.Add("display", "none")
        lblQtyErrMsg.Text = ""
        UpnlCostCentre.Update()


        Dim dtBillReference As New DataTable
        If Not (Session("DT_BillReference" + "_" + hidGUID.Value) Is Nothing) Then
            dtBillReference = CType(Session("DT_BillReference" + "_" + hidGUID.Value), DataTable)
            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            Session("DT_BillReference" + "_" + hidGUID.Value) = dtBillReference
        End If

        grdBillReference.DataSource = dtBillReference
        grdBillReference.DataBind()
        pnlBillReference.Style.Add("display", "none")
        lblRefErrMsg.Text = ""
        UpnlBillReference.Update()

        If Not (Session("DT_VoucherCostSummary" + "_" + hidGUID.Value) Is Nothing) Then
            dt = CType(Session("DT_VoucherCostSummary" + "_" + hidGUID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_VoucherCostSummary" + "_" + hidGUID.Value) = dt
            grdCostSummary.DataSource = dt
            grdCostSummary.DataBind()
        End If
        UpnlCstCentSummary.Update()
        ' ''grdCostSummary.Style.Add("display", "None")

        If Not (Session("DT_BillRefSummary" + "_" + hidGUID.Value) Is Nothing) Then
            dt = CType(Session("DT_BillRefSummary" + "_" + hidGUID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_BillRefSummary" + "_" + hidGUID.Value) = dt
            grdBillRefSummary.DataSource = dt
            grdBillRefSummary.DataBind()
        End If
        pnlBillReference.Style.Add("display", "None")
        UpnlBillRefSummary.Update()
        '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        'lblhead.Text = ""
        'divPayInfo.Attributes.Add("display", "none")
        'divPaid.Attributes.Add("display", "none")
        'divPayInfo.Style.Add("display", "none")
        'divPaid.Style.Add("display", "none")
        ' divPayInfo.Visible = False
        ScriptManager1.SetFocus(cboVoucherType)
    End Sub

    Protected Sub hidImage_ValueChanged(sender As Object, e As EventArgs) Handles hidImage.ValueChanged
        Try
            Dim strSQL As String
            Dim ds As New DataSet
            Dim strparam As String
            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            If Not Session("TBLPRIMARY" + "_" + hidGUID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPRIMARY" + "_" + hidGUID.Value) = ds.Tables
            End If

            If Not Session("TBLPDF" + "_" + hidGUID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPDF" + "_" + hidGUID.Value) = ds.Tables
            End If

            strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 1)
            strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
            strSQL = "USP_S_ImagePDFViewer"
            ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
            Session("TBLPRIMARY" + "_" + hidGUID.Value) = ds.Tables(0)
            Dim DT As New DataTable
            DT = Session("TBLPRIMARY" + "_" + hidGUID.Value)
            '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            If ds.Tables(0).Rows.Count > 0 Then
                'chkImageNotRequired.Enabled = False
                'UpdatePanelSecond.Update()

                If chkImageNotRequired.Enabled = True Then
                    chkImageNotRequired.Enabled = False
                    UpdatePanelSecond.Update()
                End If

                If DT.Rows(0)("FileType") = "application/pdf" Then
                    'If Not Page.IsPostBack Then
                    PDFViewer()
                    'End If
                    ImgBtnItem.ImageUrl = ""
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    'BtnPdfItem.Visible = True
                    'Btnpdfview.Visible = True
                    DivPDF.Visible = True
                Else
                    'If Not Page.IsPostBack Then
                    ImageViewer()
                    'End If

                    'ImgBtnItem.Visible = True
                    DivIMG.Visible = True
                    'BtnPdfItem.Visible = False
                    'Btnpdfview.Visible = False
                    DivPDF.Visible = False
                End If
            Else
                'chkImageNotRequired.Enabled = True
                'UpdatePanelSecond.Update()
                DivPDF.Visible = False
                DivIMG.Visible = False
            End If
            UplImage.Update()
            UpnlPdf.Update()
            If Not Page.IsPostBack Then
                ImageViewer()
            End If
            'PDFViewer()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub ImageViewer()
        Dim MainFolderName As String
        Dim SubFolderImage As String
        Dim SubFolderThmb As String

        MainFolderName = ConfigurationManager.AppSettings("MainFolder")
        SubFolderImage = ConfigurationManager.AppSettings("SubFolderImage")
        SubFolderThmb = ConfigurationManager.AppSettings("SubFolderThumb")

        Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
        Dim dS As New DataSet
        Dim dt As New DataTable
        Dim Path, Thmpath, FPath, imgName As String
        Path = Server.MapPath("~/")
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Dim cmd As New SqlCommand("USP_S_PrimaryImageViewer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(hidid.Value))
        cmd.Parameters.AddWithValue("@TransModID", CInt(hid_ModID.Value))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        If dS IsNot Nothing Then
            dt = dS.Tables(0)
            If dt.Rows.Count > 0 Then
                imgName = dt.Rows(0)("ImgName")
                For intI As Integer = 0 To dt.Rows.Count - 1
                    FPath = Path + MainFolderName + "\" + SubFolderImage + "\"
                    Dim fileStream As New FileStream(FPath + dt.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intI)("OrgImgData"), 0, dt.Rows(intI)("OrgBytLength"))
                    fileStream.Close()
                Next
                For intJ As Integer = 0 To dt.Rows.Count - 1
                    Path = Server.MapPath("~/")
                    Thmpath = Path + MainFolderName + "\" + SubFolderThmb + "\thumb_"
                    Dim fileStream As New FileStream(Thmpath + dt.Rows(intJ)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intJ)("ThmbImgData"), 0, dt.Rows(intJ)("ThmbBytLength"))
                    fileStream.Close()
                Next
                hid_Imght.Value = dt.Rows(0)("OrgImageht")
                hid_ImgWidth.Value = dt.Rows(0)("OrgImageWidth")
                hid_PImgURL.Value = "~/" + MainFolderName + "/" + SubFolderImage + "/" + imgName
                'ImageEnlargerView.ImageUrl = hid_PImgURL.Value
                ' ImgBtnItem.Visible = True
                DivIMG.Visible = True
                'ImgBtnItem.ImageUrl = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                Hvrimg.Src = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName

                        con.Close()
            Else
                ImgBtnItem.ImageUrl = Nothing
                Hvrimg.Src = Nothing
                ImgBtnItem.Visible = False
                DivIMG.Visible = False
            End If
        Else
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False

        End If
        UplImage.Update()
    End Sub

    Private Sub PDFViewer()
        Dim strSQL As String
        Dim ds As New DataSet
        Dim strparam As String
        strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 1)
        strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
        strSQL = "USP_S_ImagePDFViewerSET"
        ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
        Session("TBLPDF" + "_" + hidGUID.Value) = ds.Tables(0) '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim dt As New DataTable
        dt = Session("TBLPDF" + "_" + hidGUID.Value) '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        If ds.Tables(0).Rows.Count > 0 Then
            'BtnPdfItem.Visible = True
            'Btnpdfview.Visible = True
            DivPDF.Visible = True
        Else
            'BtnPdfItem.Visible = False
            'Btnpdfview.Visible = False
            DivPDF.Visible = False
        End If
        UpnlPdf.Update()
    End Sub


    'Protected Sub BtnPdfItem_Click(sender As Object, e As ImageClickEventArgs) Handles BtnPdfItem.Click
    '    Try
    '        Dim dt As New DataTable
    '        dt = Session("TBLPDFV")
    '        Dim bytes As Byte()

    '        bytes = CType(dt.Rows(0)("PDFData"), Byte())
    '        Response.Clear()
    '        Response.Buffer = True
    '        Response.Charset = ""
    '        Response.Cache.SetCacheability(HttpCacheability.NoCache)
    '        Response.ContentType = "application/pdf"
    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
    '        Response.BinaryWrite(bytes)
    '        Response.Flush()
    '        Response.End()

    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

  
    'Protected Sub Btnpdfview_Click(sender As Object, e As ImageClickEventArgs) Handles Btnpdfview.Click
    '    Me.ClientScript.RegisterStartupScript(Me.GetType(), "openpdf", "<script language='javascript'>fnpdfview();</script>")
    'End Sub




    '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
    Private Function IsGuid(value As String) As Boolean
        Dim guidOutput As Guid
        Return Guid.TryParse(value, guidOutput)
    End Function
    '''''-------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
    
End Class
