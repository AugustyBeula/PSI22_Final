Imports System.Data
Imports System.Data.SqlClient
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser
Imports System.Data.OleDb

Partial Class FA_PDFViewer
    Inherits System.Web.UI.Page
    Dim guidString As String
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim pdfContent As String = ""
    Dim strResult As String = ""
    Dim dtimage As New DataTable()
    Dim dbTrans As OleDbTransaction

    Dim modRights As New ModuleRights
    Dim dsUR As New Data.DataSet
    Dim dsUR_PendingFiles As New Data.DataSet
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            hidStartDt.Value = Session("FinYearStDt")
            hidEndDt.Value = Session("FinYearEndDt")
            hidcurdate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            lblmsg.Text = ""

            Session("sessionquery") = " tfv.branchid =" & Session("branchid") & " and tfv.year=" & Session("Finyear")
            If (Not Page.IsPostBack) Then
                If Request.QueryString("Req") >= 1 Then
                   
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal", "Calendar.setup({" &"inputField:'txtDate'," &"ifFormat:'dd-M-y'," &"button:'btndt'" &"});", True)

                    Dim guid As Guid = guid.NewGuid()
                    guidString = guid.ToString()
                    hidid.Value = 0
                    hidGID.Value = guidString
                    pnlpdfprev1.Visible = False
                    chkapproved.Visible = False
                    HidFileId.Value = Request.QueryString("fileID")
                    Dim GID As String = ""

                    sb_ModuleDet()
                    sb_ModuleDet_PendingFiles()
                    sb_Rights()

                    ' Fetch file from database
                    Using con As New SqlConnection(strcon)
                        Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                            cmd.CommandType = CommandType.StoredProcedure
                            cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                            Using da As New SqlDataAdapter(cmd)
                                da.Fill(dtimage)
                                Session("image" + hidGID.Value) = dtimage
                            End Using
                        End Using
                    End Using

                    Dim similarityresult = sb_checksimilarity()

                    If dtimage.Rows.Count > 0 Then
                        If Request.QueryString("PDF") = 1 Then
                            Dim bytes As Byte()
                            bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                            Dim base64String As String = Convert.ToBase64String(bytes)
                            pdfContent = "data:application/pdf;base64," + base64String + "#toolbar=0"
                            hidFiledata.Value = pdfContent
                            ViewState("LastPdf") = hidFiledata.Value                          
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                            'Else

                        Else
                            Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                            Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                            pdfContent = "data:image/png;base64," & base64String
                            hidFiledata.Value = pdfContent
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                        End If
                    End If
                   
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal","Calendar.setup({" &"inputField:'txtDate'," &"ifFormat:'dd-M-y'," &"button:'btndt'" &"});", True)
                    txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
                    hidcurdate.Value = dbac.fn_LocalDt(Session("timeoffset"))

                    Session("DT_Creditledger" + hidGID.Value) = Nothing
                    Session("DT_Debitledger" + hidGID.Value) = Nothing

                    Dim ArSQL As ArrayList = New ArrayList()
                    Dim ArParam As ArrayList = New ArrayList()
                    Dim ArTblNm As ArrayList = New ArrayList()
                    Dim strparam As String = ""


                    ArSQL.Add("sp_FA_01072_S_VoucherTypes")
                    ArParam.Add(strparam)
                    ArTblNm.Add("VoucherTypes")

                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PaymentVouchertypeid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("PaymentVouchertypeid")


                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.TDSPayableVouchertypeid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("TDSPayableVouchertypeid")

                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.TDSPayableLedgerid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("TDSPayableLedgerid")

                    If Not similarityresult Is Nothing Then
                        ArSQL.Add("USP_S_SimilarVoucher")
                        ArParam.Add(dbac.fn_concat("Fileid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(similarityresult), 0))
                        ArTblNm.Add("Voucherupload")
                    End If

                    ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                    Session("Voucherupload" + hidGID.Value) = ds



                    If Not ds Is Nothing Then
                        If (Not Page.IsPostBack) Then
                            dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
                           
                            If Not IsDBNull(ds.Tables("PaymentVouchertypeid").Rows(0)("Value")) Then
                                hidPaymentvouchertypeid.Value = ds.Tables("PaymentVouchertypeid").Rows(0)("Value")
                            End If

                            If Not IsDBNull(ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")) Then
                                hidtdspayabletypeid.Value = ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")
                            End If

                            If Not IsDBNull(ds.Tables("TDSPayableLedgerid").Rows(0)("Value")) Then
                                HidTDSPayableLedgerid.Value = ds.Tables("TDSPayableLedgerid").Rows(0)("Value")
                            End If

                        End If
                    End If
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal",
                                    "Calendar.setup({" &
                                    "inputField:'txtDate'," &
                                    "ifFormat:'dd-M-y'," &
                                    "button:'btndt'" &
                                    "});", True)

                    ' -------------- IF Similar File Found----------------

                    If Not similarityresult Is Nothing Then


                        If HidclientConfirm.Value = "" Then
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SwalConfirm", "Swal.fire({title: 'Similar Voucher Found',text:'A similar File was found from a previous Voucher. Do you want to autofill the same details?',icon:  'question',showCancelButton: true }).then((result) => {document.getElementById('" & HidclientConfirm.ClientID & "').value = result.isConfirmed ? '1' : '0';__doPostBack('VoucherDecision',''); });", True)
                            HidPostBack.Value = 1
                            Exit Sub   ' STOP HERE
                        End If

                        ' -------------- IF Similar File Found----------------
                    Else
                        sb_FillGrid()
                    End If


                    ' -------------- IF Update Mode ----------------


                ElseIf Request.QueryString("VoucherUploadid") >= 1 Then
                  
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal",
                    "Calendar.setup({" &
                    "inputField:'txtDate'," &
                    "ifFormat:'dd-M-y'," &
                    "button:'btndt'" &
                    "});", True)

                    sb_ModuleDet()
                    sb_ModuleDet_PendingFiles()
                    sb_Rights()
                    Dim guid As Guid = guid.NewGuid()
                    guidString = guid.ToString()
                   
                    hidGID.Value = guidString
                    pnlpdfprev1.Visible = False

                    hidid.Value = Request.QueryString("VoucherUploadid")
                
                    btnAdd.Visible = False
                    Btnupdate.Visible = True
                    btnDelete.Visible = True

                    chkapproved.Visible = True
                    Dim ArSQL As ArrayList = New ArrayList()
                    Dim ArParam As ArrayList = New ArrayList()
                    Dim ArTblNm As ArrayList = New ArrayList()
                    Dim strparam As String = ""

                    ArSQL.Add("sp_FA_01072_S_VoucherTypes")
                    ArParam.Add(strparam)
                    ArTblNm.Add("VoucherTypes")

                    ArSQL.Add("USP_S_VoucherUploads")
                    ArParam.Add(dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(hidid.Value), 0))
                    ArTblNm.Add("Voucherupload")

                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PaymentVouchertypeid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("PaymentVouchertypeid")


                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.TDSPayableVouchertypeid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("TDSPayableVouchertypeid")

                    ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.TDSPayableLedgerid, 0))
                    ArSQL.Add("SP_00425_Options")
                    ArTblNm.Add("TDSPayableLedgerid")

                    ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                    If (Session("isSupervisor") = False) Then
                        If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                        Else 'Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
                            HidRights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                            Dim strRights As String = HidRights.Value
                            Dim arRights = strRights.Split("_")

                            If (arRights(0).ToLower = "n") Then
                                btnAdd.Visible = False
                                Btnupdate.Visible = False
                                btnreset.Visible = True
                            Else
                                If Request.QueryString("PDF") >= 1 Then
                                    btnAdd.Visible = True
                                End If

                                Btnupdate.Visible = False
                                btnreset.Visible = True
                            End If
                            If (arRights(1).ToLower = "n") Then
                                Btnupdate.Visible = False
                                If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                    btnreset.Visible = False
                                End If
                            Else
                                If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                    Btnupdate.Visible = True
                                    btnreset.Visible = True


                                End If
                            End If
                            If (arRights(2).ToLower = "n") Then
                                btnDelete.Visible = False
                            Else
                                If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                    btnDelete.Visible = True

                                End If
                            End If
                            If (arRights(3).ToLower = "n") Then
                                btnList.Visible = False
                            End If
                            If (arRights(4).ToLower = "n") Then
                                btnReport.Visible = False
                            Else

                            End If

                            If (arRights(8).ToLower = "n") Then
                                chkapproved.Visible = False
                            Else
                                If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                    chkapproved.Visible = True
                                End If
                            End If

                        End If
                    End If

                    If Not ds Is Nothing Then
                        If (Not Page.IsPostBack) Then
                            dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
                        End If
                    End If
                    If Not IsDBNull(ds.Tables("PaymentVouchertypeid").Rows(0)("Value")) Then
                        hidPaymentvouchertypeid.Value = ds.Tables("PaymentVouchertypeid").Rows(0)("Value")
                    End If

                    If Not IsDBNull(ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")) Then
                        hidtdspayabletypeid.Value = ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")
                    End If

                    If Not IsDBNull(ds.Tables("TDSPayableLedgerid").Rows(0)("Value")) Then
                        HidTDSPayableLedgerid.Value = ds.Tables("TDSPayableLedgerid").Rows(0)("Value")
                    End If

                    If (ds.Tables("Voucherupload").Rows.Count > 0) Then
                        Dim intVtypeID As Int16 '

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Reference")) Then
                            txtRef.Text = ds.Tables("Voucherupload").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("Voucherupload").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID")) Then
                            cboVoucherType.SelectedValue = ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID")
                            '    cboVoucherType.Enabled = False
                            Dim strsplit() As String
                            strsplit = ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID").ToString.Split(":")
                            intVtypeID = CInt(strsplit(0))
                        End If


                        Dim ArSQL1 As ArrayList = New ArrayList()
                        Dim ArParam1 As ArrayList = New ArrayList()
                        Dim ArTblNm1 As ArrayList = New ArrayList()
                        Dim ds1 As New DataSet
                        ArSQL1.Add("USP_S_TemplateList")
                        ArParam1.Add(dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intVtypeID), 0))
                        ArTblNm1.Add("TemplateList")


                        ds1 = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam1, ArTblNm1)

                        If Not ds1 Is Nothing Then
                            If (Not Page.IsPostBack) Then
                                dbac.sb_SelectInAssign_SI(cboTemplate, "TemplateName", "Id", ds1.Tables("TemplateList"))
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TemplateId")) Then
                            cboTemplate.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TemplateId")
                            '  cboTemplate.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TemplateId")
                            '    cboTemplate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("GST No")) Then
                            txtGSTNO.Text = Trim(ds.Tables("Voucherupload").Rows(0)("GST No"))
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Narration")) Then
                            txtnar.Text = ds.Tables("Voucherupload").Rows(0)("Narration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("PaymentNarration")) Then
                            txtPaynarr.Text = ds.Tables("Voucherupload").Rows(0)("PaymentNarration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TDSNarration")) Then
                            txtTDSnarr.Text = ds.Tables("Voucherupload").Rows(0)("TDSNarration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("VoucherClassificationId")) Then
                            ddlVochClass.SelectedValue = ds.Tables("Voucherupload").Rows(0)("VoucherClassificationId")
                            ddlVochClass.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("GSTId")) Then
                            DDlGST.SelectedValue = ds.Tables("Voucherupload").Rows(0)("GSTId")
                            '  DDlGST.Enabled = False
                        End If

                        If DDlGST.SelectedValue = 2 Then
                            lblGSTno.CssClass = "hiddencol"
                            txtGSTNO.CssClass = "hiddencol"
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TDSId")) Then
                            DDlTds.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TDSId")
                            ' DDlTds.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TypeId")) Then
                            DDlType.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TypeId")
                            '  DDlType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("IsApproved")) Then
                            chkapproved.Checked = ds.Tables("Voucherupload").Rows(0)("IsApproved")
                            If chkapproved.Checked = True Then
                                Btnupdate.Visible = False
                                btnDelete.Visible = False
                                btnreset.Visible = False
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("SupplierID")) Then
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrlText = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            btnnew.Value = "View"
                            hidSupplierID.Value = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            hidSupplierName.Value = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            hidSupplieridPre.Value = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            hidSuppliernamePre.Value = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            HidSupplierBR.Value = ds.Tables("Voucherupload").Rows(0)("RequiresBR")
                            pnlsupplier.CssClass = "viscol"
                        End If


                        If (ds.Tables("Voucherupload1").Rows.Count > 0) Then
                            Session("DT_Creditledger" + hidGID.Value) = ds.Tables("Voucherupload1")
                            hidCreditAmt.Value = ds.Tables("Voucherupload1").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload2").Rows.Count > 0) Then
                            Session("DT_Debitledger" + hidGID.Value) = ds.Tables("Voucherupload2")
                            hiddebitAmt.Value = ds.Tables("Voucherupload2").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload3").Rows.Count > 0) Then
                            PnlPVLinklbl.CssClass = "viscol"
                            Session("DT_PVCreditledger" + hidGID.Value) = ds.Tables("Voucherupload3")
                            hidPVCreditAmt.Value = ds.Tables("Voucherupload3").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload4").Rows.Count > 0) Then
                            Session("DT_PVDebitledger" + hidGID.Value) = ds.Tables("Voucherupload4")
                            hidPVdebitAmt.Value = ds.Tables("Voucherupload4").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload5").Rows.Count > 0) Then
                            pnltds.CssClass = "viscol"
                            Session("DT_TDSCreditledger" + hidGID.Value) = ds.Tables("Voucherupload5")
                            hidTDSCreditAmt.Value = ds.Tables("Voucherupload5").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload6").Rows.Count > 0) Then
                            Session("DT_TDSDebitledger" + hidGID.Value) = ds.Tables("Voucherupload6")
                            hidTDSdebitAmt.Value = ds.Tables("Voucherupload6").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If
                        DataBinder()
                        If (ds.Tables("Voucherupload3").Rows.Count > 0) Then
                            If Not IsDBNull(ds.Tables("Voucherupload3").Rows(0)("BaseLedgerID")) Then
                                hidFA_LedgerType.Value = ds.Tables("Voucherupload3").Rows(0)("BaseLedgerID")

                            End If
                        End If

                        If ddlVochClass.SelectedValue <> "1" Then
                            pnlfields.CssClass = "viscol"
                        Else
                            chkapproved.Visible = False
                        End If
                        'End If

                        Dim GID As String = ""

                        Dim filename As String = ""
                        HidFileId.Value = ds.Tables("Voucherupload").Rows(0)("Fileid")
                        ' Fetch file from database
                        Using con As New SqlConnection(strcon)
                            Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                                cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                                cmd.CommandType = CommandType.StoredProcedure
                                Using da As New SqlDataAdapter(cmd)
                                    da.Fill(dtimage)
                                    Session("image" + hidGID.Value) = dtimage
                                    filename = dtimage.Rows(0)("FileName")
                                    filename = filename.ToLower()
                                End Using
                            End Using
                        End Using
                        If dtimage.Rows.Count > 0 Then
                            If filename.Contains("pdf") Then
                                Dim bytes As Byte()
                                bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                                Dim base64String As String = Convert.ToBase64String(bytes)
                                pdfContent = "data:application/pdf;base64," + base64String + "#toolbar=0"
                                hidFiledata.Value = pdfContent

                                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                                'Else



                            Else
                                Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                                Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                                pdfContent = "data:image/png;base64," & base64String
                                hidFiledata.Value = pdfContent
                                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                            End If
                        End If

                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal", "Calendar.setup({" & "inputField:'txtDate'," & "ifFormat:'dd-M-y'," & "button:'btndt'" & "});", True)

                    End If

                    UpdatePanel1.Update()

                    ElseIf Request.QueryString("VoucherUploadReport") >= 1 Then

                        btndt.Visible = False

                        UpdatePanel1.Visible = False
                        pnlpdfprev.Visible = False

                        Dim GID As String = ""
                       
                        Dim filename As String = ""
                        HidFileId.Value = Request.QueryString("FileId")
                        ' Fetch file from database
                        Using con As New SqlConnection(strcon)
                            Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                                cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                                cmd.CommandType = CommandType.StoredProcedure
                                Using da As New SqlDataAdapter(cmd)
                                    da.Fill(dtimage)
                                    Session("image" + hidGID.Value) = dtimage
                                    filename = dtimage.Rows(0)("FileName")
                                    filename = filename.ToLower()
                                End Using
                            End Using
                        End Using
                        If dtimage.Rows.Count > 0 Then
                            If filename.Contains("pdf") Then
                                Dim bytes As Byte()
                                bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                                Dim base64String As String = Convert.ToBase64String(bytes)
                                pdfContent = "data:application/pdf;base64," + base64String + "#toolbar=0"
                                hidFiledata.Value = pdfContent
                              
                                Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview1').src = '" & pdfContent & "';", True)
                               
                            Else
                                Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                                Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                                pdfContent = "data:image/png;base64," & base64String
                                hidFiledata.Value = pdfContent
                                Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview1').src = '" & pdfContent & "';", True)
                            End If
                        End If


                    Else
                        UpdatePanel1.Visible = False
                        pnlpdfprev.Visible = False
                        Dim GID As String = ""
                        GID = Request.QueryString("hidGUID")

                        Dim dt As New DataTable
                        dt = Session("TBLPDFV" + "_" + GID)
                        Dim bytes As Byte()
                        bytes = CType(dt.Rows(0)("PDFData"), Byte())
                        Dim base64String As String = Convert.ToBase64String(bytes)
                        Dim pdfContent As String = "data:application/pdf;base64," + base64String + "#toolbar=0"
                       
                        Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview1').src = '" & pdfContent & "';", True)
                    End If
            Else
                If Request.QueryString("Req") >= 1 Then
                    sb_ModuleDet()
                    sb_Rights()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal", "Calendar.setup({" & "inputField:'txtDate'," & "ifFormat:'dd-M-y'," & "button:'btndt'" & "});", True)
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value

                    Dim currentPdf As String = hidFiledata.Value
                    Dim lastPdf As String = If(ViewState("LastPdf"), "").ToString()

                    If currentPdf <> "" AndAlso currentPdf <> lastPdf Then
                        pdfPreview.Src = currentPdf
                        ViewState("LastPdf") = currentPdf
                    End If
                    If hiddate.Value <> "" Then
                        txtDate.Text = hiddate.Value
                    End If
                End If
                If HidclientConfirm.Value = "1" And HidPostBack.Value = "1" Then
                    ds = Session("Voucherupload" + hidGID.Value)
                    HidPostBack.Value = 0
                    If (Session("isSupervisor") = False) Then
                        If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                        ElseIf dsUR.Tables("ModulesUserRights1").Rows.Count > 0 Then
                            If dsUR.Tables("ModulesUserRights1").Rows(0)("Update") = 0 Then
                                Btnupdate.Visible = False
                            Else
                                Btnupdate.Visible = True
                                btnreset.Visible = True
                            End If

                            If dsUR.Tables("ModulesUserRights1").Rows(0)("Approval") = 0 Then
                                chkapproved.Visible = False
                            Else
                                chkapproved.Visible = True
                                'btnreset.Visible = True
                            End If
                        ElseIf dsUR.Tables("ModulesUserRights2").Rows.Count > 0 Then
                            If dsUR.Tables("ModulesUserRights2").Rows(0)("Update") = 0 Then
                                Btnupdate.Visible = False
                            Else
                                Btnupdate.Visible = True
                                btnreset.Visible = True
                            End If

                            If dsUR.Tables("ModulesUserRights2").Rows(0)("Approval") = 0 Then
                                chkapproved.Visible = False
                            Else
                                chkapproved.Visible = True
                                'btnreset.Visible = True
                            End If
                        End If
                    End If

                    If Not ds Is Nothing Then
                        If (Not Page.IsPostBack) Then
                            dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
                        End If
                    End If
                    If Not IsDBNull(ds.Tables("PaymentVouchertypeid").Rows(0)("Value")) Then
                        hidPaymentvouchertypeid.Value = ds.Tables("PaymentVouchertypeid").Rows(0)("Value")
                    End If

                    If Not IsDBNull(ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")) Then
                        hidtdspayabletypeid.Value = ds.Tables("TDSPayableVouchertypeid").Rows(0)("Value")
                    End If

                    If Not IsDBNull(ds.Tables("TDSPayableLedgerid").Rows(0)("Value")) Then
                        HidTDSPayableLedgerid.Value = ds.Tables("TDSPayableLedgerid").Rows(0)("Value")
                    End If

                    If (ds.Tables("Voucherupload").Rows.Count > 0) Then
                        Dim intVtypeID As Int16 '

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Reference")) Then
                            txtRef.Text = ds.Tables("Voucherupload").Rows(0)("Reference")
                        End If

                        'If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Date")) Then
                        '    txtDate.Text = Format(ds.Tables("Voucherupload").Rows(0)("Date"), "dd-MMM-yyyy")
                        'End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID")) Then
                            cboVoucherType.SelectedValue = ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID")
                            cboVoucherType.Enabled = False
                            Dim strsplit() As String
                            strsplit = ds.Tables("Voucherupload").Rows(0)("FA_VoucherTypeID").ToString.Split(":")
                            intVtypeID = CInt(strsplit(0))
                        End If


                        Dim ArSQL1 As ArrayList = New ArrayList()
                        Dim ArParam1 As ArrayList = New ArrayList()
                        Dim ArTblNm1 As ArrayList = New ArrayList()
                        Dim ds1 As New DataSet
                        ArSQL1.Add("USP_S_TemplateList")
                        ArParam1.Add(dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intVtypeID), 0))
                        ArTblNm1.Add("TemplateList")


                        ds1 = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam1, ArTblNm1)

                        If Not ds1 Is Nothing Then
                            'If (Not Page.IsPostBack) Then
                            dbac.sb_SelectInAssign_SI(cboTemplate, "TemplateName", "Id", ds1.Tables("TemplateList"))
                            ' End If
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TemplateId")) Then
                            cboTemplate.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TemplateId")
                            cboTemplate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("GST No")) Then
                            txtGSTNO.Text = Trim(ds.Tables("Voucherupload").Rows(0)("GST No"))
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("Narration")) Then
                            txtnar.Text = ds.Tables("Voucherupload").Rows(0)("Narration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("PaymentNarration")) Then
                            txtPaynarr.Text = ds.Tables("Voucherupload").Rows(0)("PaymentNarration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TDSNarration")) Then
                            txtTDSnarr.Text = ds.Tables("Voucherupload").Rows(0)("TDSNarration")
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("VoucherClassificationId")) Then
                            ddlVochClass.SelectedValue = ds.Tables("Voucherupload").Rows(0)("VoucherClassificationId")
                            ddlVochClass.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("GSTId")) Then
                            DDlGST.SelectedValue = ds.Tables("Voucherupload").Rows(0)("GSTId")
                            DDlGST.Enabled = False
                        End If

                        If DDlGST.SelectedValue = 2 Then
                            lblGSTno.CssClass = "hiddencol"
                            txtGSTNO.CssClass = "hiddencol"
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TDSId")) Then
                            DDlTds.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TDSId")
                            DDlTds.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("TypeId")) Then
                            DDlType.SelectedValue = ds.Tables("Voucherupload").Rows(0)("TypeId")
                            DDlType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("IsApproved")) Then
                            chkapproved.Checked = ds.Tables("Voucherupload").Rows(0)("IsApproved")
                            If chkapproved.Checked = True Then
                                Btnupdate.Visible = False
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("Voucherupload").Rows(0)("SupplierID")) Then
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrlText = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            btnnew.Value = "View"
                            hidSupplierID.Value = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            hidSupplierName.Value = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            hidSupplieridPre.Value = ds.Tables("Voucherupload").Rows(0)("SupplierID")
                            hidSuppliernamePre.Value = ds.Tables("Voucherupload").Rows(0)("SupplierName")
                            pnlsupplier.CssClass = "viscol"
                        End If


                        If (ds.Tables("Voucherupload1").Rows.Count > 0) Then
                            Session("DT_Creditledger" + hidGID.Value) = ds.Tables("Voucherupload1")
                            hidCreditAmt.Value = ds.Tables("Voucherupload1").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload2").Rows.Count > 0) Then
                            Session("DT_Debitledger" + hidGID.Value) = ds.Tables("Voucherupload2")
                            hiddebitAmt.Value = ds.Tables("Voucherupload2").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload3").Rows.Count > 0) Then
                            PnlPVLinklbl.CssClass = "viscol"
                            Session("DT_PVCreditledger" + hidGID.Value) = ds.Tables("Voucherupload3")
                            hidPVCreditAmt.Value = ds.Tables("Voucherupload3").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload4").Rows.Count > 0) Then
                            Session("DT_PVDebitledger" + hidGID.Value) = ds.Tables("Voucherupload4")
                            hidPVdebitAmt.Value = ds.Tables("Voucherupload4").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload5").Rows.Count > 0) Then
                            pnltds.CssClass = "viscol"
                            Session("DT_TDSCreditledger" + hidGID.Value) = ds.Tables("Voucherupload5")
                            hidTDSCreditAmt.Value = ds.Tables("Voucherupload5").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If

                        If (ds.Tables("Voucherupload6").Rows.Count > 0) Then
                            Session("DT_TDSDebitledger" + hidGID.Value) = ds.Tables("Voucherupload6")
                            hidTDSdebitAmt.Value = ds.Tables("Voucherupload6").AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
                        End If
                        DataBinder()
                        If (ds.Tables("Voucherupload3").Rows.Count > 0) Then
                            If Not IsDBNull(ds.Tables("Voucherupload3").Rows(0)("BaseLedgerID")) Then
                                hidFA_LedgerType.Value = ds.Tables("Voucherupload3").Rows(0)("BaseLedgerID")

                            End If
                        End If
                        '    If Not Request.QueryString("VoucherUploadid") Is Nothing Then
                        If ddlVochClass.SelectedValue <> "1" Then
                            pnlfields.CssClass = "viscol"
                        Else
                            chkapproved.Visible = False
                        End If


                    End If
                Else
                    '   sb_FillGrid()
                End If


            End If
            If Request.QueryString("VoucherUploadid") >= 1 Then

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "cal","Calendar.setup({" &"inputField:'txtDate'," &"ifFormat:'dd-M-y'," &"button:'btndt'" &"});", True)
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & hidFiledata.Value & "');", True)
                    If hiddate.Value <> "" Then
                        txtDate.Text = hiddate.Value
                    End If
                    '  sb_FillGrid()
                End If

            '  End If
            If hidSupplierID.Value <> "" Then
                usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                usrctrlSupplier.UsrCtrl_AcceptChanges()
            End If
            UpdatePaneldate.Update()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VoucherFiledata
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub
    Private Sub sb_ModuleDet_PendingFiles()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PedingFileDetails
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR_PendingFiles = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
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
                Else
                    'Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
                    HidRights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights.Value
                    Dim arRights = strRights.Split("_")

                    If (arRights(0).ToLower = "n" And arRights(1).ToLower = "n" And arRights(2).ToLower = "n" And arRights(3).ToLower = "n" And arRights(4).ToLower = "n" And arRights(8).ToLower = "n") Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    Else
                        If (arRights(0).ToLower = "n") Then
                            btnAdd.Visible = False
                            Btnupdate.Visible = False
                            btnreset.Visible = True
                        Else
                            If Request.QueryString("PDF") >= 1 Then
                                btnAdd.Visible = True
                            End If
                            Btnupdate.Visible = False
                            btnreset.Visible = True
                        End If
                        If (arRights(1).ToLower = "n") Then
                            Btnupdate.Visible = False
                            If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                btnreset.Visible = False
                            End If
                        Else
                            If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                Btnupdate.Visible = True
                                btnreset.Visible = True
                            End If
                        End If
                        If (arRights(2).ToLower = "n") Then
                            btnDelete.Visible = False
                        Else
                            If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                btnDelete.Visible = True

                            End If
                        End If
                        If (arRights(3).ToLower = "n") Then
                            btnList.Visible = False
                        End If
                        If (arRights(4).ToLower = "n") Then
                            btnReport.Visible = False
                        Else

                        End If

                        If (arRights(8).ToLower = "n") Then
                            chkapproved.Visible = False
                        Else
                            If Request.QueryString("VoucherUploadReport") >= 1 Or Request.QueryString("VoucherUploadid") >= 1 Then
                                chkapproved.Visible = True
                            End If
                        End If
                    End If
                End If
               
            End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillGrid()
        Try
            Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
            gvwCredit.DataSource = Session("DT_Creditledger" + hidGID.Value)
            gvwCredit.DataBind()

            gvwDebit.DataSource = Session("DT_Debitledger" + hidGID.Value)
            gvwDebit.DataBind()

            gvPVCredit.DataSource = Session("DT_PVCreditledger" + hidGID.Value)
            gvPVCredit.DataBind()

            gvPVdebit.DataSource = Session("DT_PVDebitledger" + hidGID.Value)
            gvPVdebit.DataBind()

            gvwTDSCredit.DataSource = Session("DT_TDSCreditledger" + hidGID.Value)
            gvwTDSCredit.DataBind()

            gvwTDSdebit.DataSource = Session("DT_TDSDebitledger" + hidGID.Value)
            gvwTDSdebit.DataBind()



        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function CreateLedgerTable() As DataTable
        Try
            Dim dt As New DataTable
            dt.Columns.Add("LedgerId", GetType(Integer))
            dt.Columns.Add("Ledgers", GetType(String))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("ACType_id", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(String))
            dt.Columns.Add("RequiresBR", GetType(String))


            Dim dr As DataRow
            dr = dt.NewRow
            dr("LedgerId") = 0
            dr("ICURRENT_AMD") = "I"
            dr("RequiresBR") = 0
            dt.Rows.Add(dr)
            dt.AcceptChanges()
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function


    Protected Sub Hidvoucher_ValueChanged(sender As Object, e As EventArgs) Handles Hidvoucher.ValueChanged

        '    ScriptManager.RegisterStartupScript( Me, Me.GetType(),  "BindPdfOnce",  "bindPdfOnce('" & hidFiledata.Value & "');", True)
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
        usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()

        Dim dtCredit As DataTable
        Dim dtDebit As DataTable

        dtCredit = Session("DT_Creditledger" + hidGID.Value)
        dtDebit = Session("DT_Debitledger" + hidGID.Value)

        If cboTemplate.SelectedValue <> -1 Then
            Dim strparam As String = ""
            strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTemplate.SelectedItem.Value, 0)
            ds = dbac.fn_sp_DataSet("USP_S_CreateTemplate", strparam)

            Dim vtype = ds.Tables(0).AsEnumerable().
             Where(Function(r) Not IsDBNull(r("FA_VoucherTypeID"))).
             Select(Function(a) New With {
                 .id = Convert.ToString(a("FA_VoucherTypeID")),
                 .VoucherType = Convert.ToString(a("VoucherTypeName"))
             }).Distinct().ToList()

            Dim VoucherType = vtype.FirstOrDefault()
            If Not VoucherType Is Nothing Then

                '  cboVoucherType.SelectedValue = VoucherType.id

                '   ---Credit---------
                Dim dssup As DataSet = Session("Supplier")
                If hidSupplierName.Value <> "" Then
                    Dim dtcr As New DataTable
                    dtcr = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
                    'dtcr.Rows.Clear()
                    If dtcr.Rows.Count > 0 Then
                        For i As Integer = 0 To dtcr.Rows.Count - 1
                            dtcr.Rows(i)("ICURRENT_AMD") = "d"
                        Next
                    End If
                    Dim dr As DataRow = dtcr.NewRow()
                    If Not dssup Is Nothing Then

                        dr("LedgerId") = dssup.Tables("GST").Rows(0)("FA_LedgerID")
                        dr("RequiresBR") = dssup.Tables("GST").Rows(0)("RequiresBR")
                    Else
                        dr("LedgerId") = hidSupplierID.Value
                        dr("RequiresBR") = HidSupplierBR.Value
                    End If
                    dr("Ledgers") = hidSupplierName.Value
                    dr("Amount") = 0
                    dr("ACType_id") = 1
                    dr("ICURRENT_AMD") = "I"
                    dtcr.Rows.Add(dr)
                    dtcr.AcceptChanges()
                    Session("DT_Creditledger" + hidGID.Value) = dtcr
                    BindGrid()

                End If


                If Not IsDBNull(ds.Tables(0).Rows(0)("AcTypeID")) And ds.Tables(0).Rows(0)("AcTypeID") <> "" Then
                    Dim Credit = ds.Tables(0).AsEnumerable().Where(Function(r) r("AcTypeID") = 1).Select(Function(a) New With {
                                                                                                             .id = a("CreditLedgerId"),
                                                                                                        .Ledgers = a("CreditLedger"),
                                                                                                             .RequiresBR = a("RequiresBR")}).ToList()



                    For i As Integer = dtCredit.Rows.Count - 1 To 0 Step -1
                        If dtCredit.Rows(i)("LedgerId").ToString() = "0" Then
                            dtCredit.Rows.RemoveAt(i)
                        End If
                    Next
                    dtCredit.AcceptChanges()
                    For Each i In Credit
                        Dim dr As DataRow = dtCredit.NewRow()

                        dr("LedgerId") = i.id
                        dr("Ledgers") = i.Ledgers
                        dr("Amount") = 0
                        dr("ACType_id") = 1
                        dr("ICURRENT_AMD") = "I"
                        dr("RequiresBR") = i.RequiresBR
                        dtCredit.Rows.Add(dr)
                        dtCredit.AcceptChanges()
                    Next
                End If
                If dtCredit.Rows.Count > 0 Then
                    pnlCredit.Visible = True
                    gvwCredit.DataSource = dtCredit
                    gvwCredit.DataBind()
                    Session("DT_Creditledger" + hidGID.Value) = dtCredit
                End If

                '   ---Debit---------

                '     Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()

                gvwDebit.DataSource = Session("DT_Debitledger" + hidGID.Value)
                gvwDebit.DataBind()


                If Not IsDBNull(ds.Tables(0).Rows(0)("AcTypeID")) And ds.Tables(0).Rows(0)("AcTypeID") <> "" Then
                    Dim Debit = ds.Tables(0).AsEnumerable().Where(Function(r) r("AcTypeID") = 2).Select(Function(a) New With {
                                                                                                             .id = a("CreditLedgerId"),
                                                                                                        .Ledgers = a("CreditLedger"),
                                                                                                             .RequiresBR = a("RequiresBR")}).ToList()
                    '
                    '   Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
                    If dtDebit.Rows.Count > 0 Then
                        For j As Integer = 0 To dtDebit.Rows.Count - 1
                            dtDebit.Rows(j)("ICURRENT_AMD") = "d"
                        Next

                    End If
                    Session("DT_Debitledger" + hidGID.Value) = dtDebit
                    gvwDebit.DataSource = Session("DT_Debitledger" + hidGID.Value)
                    gvwDebit.DataBind()


                    For i As Integer = dtDebit.Rows.Count - 1 To 0 Step -1
                        If dtDebit.Rows(i)("LedgerId").ToString() = "0" Then
                            dtDebit.Rows.RemoveAt(i)
                        End If
                    Next
                    dtDebit.AcceptChanges()
                    If Debit.Count <> 0 Then
                        For Each i In Debit
                            Dim dr As DataRow = dtDebit.NewRow()

                            dr("LedgerId") = i.id
                            dr("Ledgers") = i.Ledgers
                            dr("Amount") = 0
                            dr("ACType_id") = 2
                            dr("ICURRENT_AMD") = "I"
                            dr("RequiresBR") = i.RequiresBR
                            dtDebit.Rows.Add(dr)
                            dtDebit.AcceptChanges()
                        Next
                    Else
                        Dim dr As DataRow = dtDebit.NewRow()

                        dr("LedgerId") = 0
                        dr("Ledgers") = ""
                        dr("Amount") = 0
                        dr("ACType_id") = 2
                        dr("ICURRENT_AMD") = "I"
                        dr("RequiresBR") = 0
                        dtDebit.Rows.Add(dr)
                        dtDebit.AcceptChanges()
                    End If
                End If
                    If dtDebit.Rows.Count > 0 Then
                    pnlDebit.Visible = True
                    gvwDebit.DataSource = dtDebit
                    gvwDebit.DataBind()
                    Session("DT_Debitledger" + hidGID.Value) = dtDebit

                End If
            Else


            End If
            hiddebitAmt.Value = ""
            hidCreditAmt.Value = ""
        Else
            hiddebitAmt.Value = ""
            hidCreditAmt.Value = ""

            If dtDebit.Rows.Count > 0 Then
                For j As Integer = 0 To dtDebit.Rows.Count - 1
                    dtDebit.Rows(j)("ICURRENT_AMD") = "d"
                Next

            End If

            If dtCredit.Rows.Count > 0 Then
                For j As Integer = 0 To dtCredit.Rows.Count - 1
                    dtCredit.Rows(j)("ICURRENT_AMD") = "d"
                Next
            End If
            Dim Creditrows() As DataRow = dtCredit.Select("ICURRENT_AMD = 'I'")
            Dim Debitrows() As DataRow = dtDebit.Select("ICURRENT_AMD = 'I'")
            If Creditrows.Count <= 0 Then
                Dim dr As DataRow = dtCredit.NewRow()

                'dr("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                'dr("Ledgers") = hidSupplierName.Value
                'dr("Amount") = 0
                'dr("ACType_id") = 1
                'dr("ICURRENT_AMD") = "I"
                'dr("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")
                'dtCredit.Rows.Add(dr)
                'dtCredit.AcceptChanges()


                Dim dssup As DataSet = Session("Supplier")

                If hidSupplierName.Value <> "" Then

                    If Not dssup Is Nothing Then

                        dr("LedgerId") = dssup.Tables("GST").Rows(0)("FA_LedgerID")
                        dr("RequiresBR") = dssup.Tables("GST").Rows(0)("RequiresBR")
                    Else

                        dr("LedgerId") = hidSupplierID.Value
                        dr("RequiresBR") = HidSupplierBR.Value
                    End If
                    dr("Ledgers") = hidSupplierName.Value
                    dr("Amount") = 0
                    dr("ACType_id") = 1
                    dr("ICURRENT_AMD") = "I"
                    dtCredit.Rows.Add(dr)
                    dtCredit.AcceptChanges()
                    '   Session("DT_Creditledger" + hidGID.Value) = dtcr

                End If
                If Debitrows.Count <= 0 Then
                    Dim drD As DataRow = dtDebit.NewRow()

                    drD("LedgerId") = 0
                    drD("Ledgers") = ""
                    drD("Amount") = 0
                    drD("ACType_id") = 2
                    drD("ICURRENT_AMD") = "I"
                    drD("RequiresBR") = 0
                    dtDebit.Rows.Add(drD)
                    dtDebit.AcceptChanges()
                End If
            End If


            Session("DT_Creditledger" + hidGID.Value) = dtCredit
                Session("DT_Debitledger" + hidGID.Value) = dtDebit
            End If
            DataBinder()


        ' Fetch file from database
        Using con As New SqlConnection(strcon)
            Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dtimage)
                    Session("image" + hidGID.Value) = dtimage
                End Using
            End Using
        End Using
        If dtimage.Rows.Count > 0 Then

            Dim filename As String = ""
            filename = dtimage.Rows(0)("FileName")
            If filename.Contains("pdf") Then
                Dim bytes As Byte()
                bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                Dim base64String As String = Convert.ToBase64String(bytes)
                pdfContent = "data:application/pdf;base64," + base64String + "#toolbar=0"
                hidFiledata.Value = pdfContent

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                'Else
            Else
                Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                pdfContent = "data:image/png;base64," & base64String
                hidFiledata.Value = pdfContent
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
            End If
            'Else
            '    If Request.QueryString("PDF") = 1 Then
            '        Dim bytes As Byte()
            '        bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
            '        Dim base64String As String = Convert.ToBase64String(bytes)
            '        Dim pdfContent As String = "data:application/pdf;base64," + base64String + "#toolbar=0"

            '    Else
            '        Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
            '        Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
            '        pdfContent = "data:image/png;base64," & base64String
            '        hidFiledata.Value = pdfContent

            '    End If
        End If


        cboTemplate.Focus()
    End Sub

    Protected Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        Try
            Dim ErrorCount As Integer

            cboVoucherType.SelectedValue = "-1"
            cboVoucherType.Enabled = True
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtnar.Text = ""
            hiddate.Value = ""
            txtRef.Text = ""
            DDlGST.SelectedValue = -1
            DDlGST.Enabled = True
            DDlTds.SelectedValue = -1
            DDlTds.Enabled = True
            DDlType.SelectedValue = -1
            DDlType.Enabled = True
            cboTemplate.SelectedValue = -1
            hidPVCreditAmt.Value = ""
            hidPVdebitAmt.Value = ""
            hidTDSCreditAmt.Value = ""
            hidTDSdebitAmt.Value = ""
            hidCreditAmt.Value = ""
            hiddebitAmt.Value = ""
            txtPaynarr.Text = ""
            txtTDSnarr.Text = ""
            lblmsg.Text = ""
            btnnew.Value = "New"
            chkapproved.Checked = False
            chkapproved.Visible = False
            gvwCredit.DataSource = CreateLedgerTable()
            gvwCredit.DataBind()

            gvwDebit.DataSource = CreateLedgerTable()
            gvwDebit.DataBind()
            cboTemplate.SelectedValue = -1
            cboTemplate.Enabled = True
            ddlVochClass.SelectedValue = -1
            ddlVochClass.Enabled = True

            txtGSTNO.Text = ""
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()

            hidSupplierID.Value = ""
            hidSupplierName.Value = ""
            Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
            Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()


            gvwCredit.DataSource = CreateLedgerTable()
            gvwCredit.DataBind()
            gvwDebit.DataSource = CreateLedgerTable()
            gvwDebit.DataBind()

            gvPVCredit.DataSource = CreateLedgerTable()
            gvPVCredit.DataBind()
            gvPVdebit.DataSource = CreateLedgerTable()
            gvPVdebit.DataBind()

            gvwTDSCredit.DataSource = CreateLedgerTable()
            gvwTDSCredit.DataBind()
            gvwTDSdebit.DataSource = CreateLedgerTable()
            gvwTDSdebit.DataBind()

            HttpContext.Current.Session("SesshidFA_LedgerType" & hidGID.Value) = Nothing


            pnlfields.CssClass = "hiddencol"
            pnlsupplier.CssClass = "hiddencol"
            PnlPVLinklbl.CssClass = "hiddencol"
            pnltds.CssClass = "hiddencol"

            sb_Rights()

            '   pdfPreview.Src = Nothing
            '   Dim dt As New DataTable()
            ' Fetch file from database
            Using con As New SqlConnection(strcon)
                Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dtimage)
                        Session("image" + hidGID.Value) = dtimage
                    End Using
                End Using
            End Using
            If dtimage.Rows.Count > 0 Then
                If Request.QueryString("PDF") = 1 Then
                    Dim bytes As Byte()
                    bytes = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                    Dim base64String As String = Convert.ToBase64String(bytes)
                    Dim pdfContent As String = "data:application/pdf;base64," + base64String + "#toolbar=0"
                    '    Page.ClientScript.RegisterStartupScript(Me.GetType(), "OpenPDF", "document.getElementById('pdfPreview').src = '" & pdfContent & "';", True)
                Else
                    Dim bytes As Byte() = DirectCast(dtimage.Rows(0)("FileContent"), Byte())
                    Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                    pdfContent = "data:image/png;base64," & base64String
                    hidFiledata.Value = pdfContent
                    '  ScriptManager.RegisterStartupScript(Me, Me.GetType(), "BindPdfOnce", "bindPdfOnce('" & pdfContent & "');", True)
                End If
            End If

            If Request.QueryString("VoucherUploadid") >= 1 Then
                '  Session("sessionquery") = " tfv.branchid =" & Session("branchid") & " and tfv.year=" & Session("Finyear") & " and tfv.Iscompleted=0"
                Dim StrParam As String = "'"

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                HidErrorOccur.value = "1"
                StrParam = ""
                StrParam = dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                strResult = dbac.fn_sp_ExecuteScalar("USP_D_VoucherUploads", StrParam)

                If dtimage.Rows.Count > 0 Then
                    StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtimage.Rows(0)("FileID")), 1)
                    StrParam &= dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    strResult = dbac.fn_sp_ExecuteScalar("USP_U_UploadedFiles", StrParam)
                End If

                If strResult = "" Or strResult = Nothing Then
                    dbac.CommitDBTransaction()

                    Dim filename As String = ""
                    '    HidFileId.Value = ds.Tables("Voucherupload").Rows(0)("Fileid")
                    ' Fetch file from database
                    Using con As New SqlConnection(strcon)
                        Using cmd As New SqlCommand("USP_S_SelectFiles", con)
                            cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                            cmd.CommandType = CommandType.StoredProcedure
                            Using da As New SqlDataAdapter(cmd)
                                da.Fill(dtimage)
                                Session("image" + hidGID.Value) = dtimage
                                filename = dtimage.Rows(0)("FileName")
                                filename = filename.ToLower()
                            End Using
                        End Using
                    End Using
                    HidErrorOccur.Value = "0"
                    If dtimage.Rows.Count > 0 Then
                        If filename.Contains("pdf") Then
                            Response.Redirect("../FA/PDFViewer.aspx?fileID=" & HidFileId.Value & "&Req=" & HidFileId.Value & "&PDF=1")
                        Else
                            Response.Redirect("../FA/PDFViewer.aspx?fileID=" & HidFileId.Value & "&Req=" & HidFileId.Value & "&PDF=0")
                        End If
                    End If

                Else
                    dbac.RollbackDBTransaction()
                End If

            End If
        Catch ex As Exception
            lblmsg.Text = ex.Message

            If HidErrorOccur.Value = "1" Then
                dbac.RollbackDBTransaction()
            End If
            'If ErrorCount = 1 Then
            '    dbac.RollbackDBTransaction()
            'End If

        End Try
        ' UpdatePanel1.Update()
    End Sub

    Protected Sub hidSupplierSelect_ValueChanged(sender As Object, e As EventArgs) Handles hidSupplierSelect.ValueChanged
        Try
            Dim validsupplier = ledgercheck(1)
            If validsupplier <> "" Then
                If Request.QueryString("VoucherUploadid") > 0 Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMsg", "showToast('" & validsupplier.Replace("'", "\'") & "');", True)
                    DataBinder()
                    usrctrlSupplier.UsrCtrlValue = hidSupplieridPre.Value
                    usrctrlSupplier.UsrCtrlText = hidSuppliernamePre.Value
                    hidSupplierName.Value = hidSuppliernamePre.Value
                    hidSupplierID.Value = hidSupplieridPre.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()

                    Exit Sub
                Else
                    usrctrlSupplier.UsrCtrlValue = ""
                    usrctrlSupplier.UsrCtrlText = ""
                    hidSupplierName.Value = ""
                    hidSupplierID.Value = ""
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMsg", "showToast('" & validsupplier.Replace("'", "\'") & "');", True)


                    Exit Sub
                End If


            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMsg", "hideToast();", True)
            SupplierClear()
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim StateID As Integer
            Dim GSTApplicable As Integer
            Dim intGSTScheme As Integer
            Dim strAdd1 As String = ""
            Dim strAdd2 As String = ""
            Dim strCity As String = ""
            Dim strPincode As String = ""
            Dim StrGST As String = ""
            Dim StrState As String = ""
            Dim retstring As String = ""
            Dim strparam As String = ""
            Dim gst() As String
            strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_02212_S_SupplierFAandGST", strparam, "GST")
            Session("Supplier") = ds
            btnnew.Value = "View"
            If Not ds Is Nothing Then
                If (ds.Tables("GST").Rows.Count > 0) Then
                    StrGST = RepNull(ds.Tables("GST").Rows(0)("GST"))
                    'hidFA_LedgerType.Value = RepNull(ds.Tables("GST").Rows(0)("FA_LedgerTypeID"))
                    gst = StrGST.Split(":")
                    If gst.Length > 1 Then
                        txtGSTNO.Text = Trim(gst(1))
                    Else
                        txtGSTNO.Text = StrGST
                    End If
                End If
            End If
            If hidSupplierID.Value <> "" Then
                usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                usrctrlSupplier.UsrCtrl_AcceptChanges()
            Else
                usrctrlSupplier.UsrCtrlValue = ""
                usrctrlSupplier.UsrCtrlText = ""
                hidSupplierName.Value = ""
                usrctrlSupplier.UsrCtrl_AcceptChanges()
            End If

            If ddlVochClass.SelectedValue <> 1 Then
                If DDlGST.SelectedValue = 1 Or DDlType.SelectedValue = 1 Then
                    pnlsupplier.CssClass = "viscol"
                    pnlfields.CssClass = "viscol"
                    pnlCredit.Visible = True
                    pnlDebit.Visible = True

                End If
            End If
           
            If validsupplier = "" Then
                If hidPrevSupplierID.Value <> hidSupplierID.Value Then
                    Dim dtcr As New DataTable
                    dtcr = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
                    If dtcr.Columns.Contains("VoucherUploadDetailsID") Then
                        
                        For i As Integer = 0 To dtcr.Rows.Count - 1
                            If dtcr.Rows(i)("LedgerId") > 0 Then
                                dtcr.Rows(i)("ICURRENT_AMD") = "d"

                            End If
                        Next
                    Else
                        dtcr.Rows.Clear()
                    End If
                    For i As Integer = 0 To dtcr.Rows.Count - 1
                        If dtcr.Rows(i)("LedgerId") = 0 And dtcr.Rows(i)("Ledgers") <> "" And dtcr.Rows(i)("ICURRENT_AMD") = "I" Then
                            Dim drtds As DataRow = dtcr.NewRow()

                            drtds("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                            drtds("Ledgers") = hidSupplierName.Value
                            drtds("Amount") = 0
                            drtds("ACType_id") = 1
                            drtds("ICURRENT_AMD") = "I"
                            drtds("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")
                            HidSupplierBR.Value = ds.Tables("GST").Rows(0)("RequiresBR")
                            dtcr.Rows.Add(drtds)
                            dtcr.AcceptChanges()

                        End If
                    Next
                    If dtcr.Rows.Count = 0 Then
                        Dim drtds As DataRow = dtcr.NewRow()

                        drtds("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                        drtds("Ledgers") = hidSupplierName.Value
                        drtds("Amount") = 0
                        drtds("ACType_id") = 1
                        drtds("ICURRENT_AMD") = "I"
                        drtds("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")
                        dtcr.Rows.Add(drtds)
                        dtcr.AcceptChanges()
                    ElseIf dtcr.Rows(0)("ICURRENT_AMD") = "d" Then
                        Dim drtds As DataRow = dtcr.NewRow()

                        drtds("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                        drtds("Ledgers") = hidSupplierName.Value
                        drtds("Amount") = 0
                        drtds("ACType_id") = 1
                        drtds("ICURRENT_AMD") = "I"
                        drtds("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")
                        dtcr.Rows.Add(drtds)
                        dtcr.AcceptChanges()
                    End If

                    Session("DT_Creditledger" + hidGID.Value) = dtcr
                    BindGrid()
                End If
            Else
                BindGrid()

            End If

            If ddlVochClass.SelectedValue <> 1 Then

                If DDlTds.SelectedValue = 1 Then

                    Dim dttdscr As New DataTable
                    dttdscr = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                    If dttdscr.Rows.Count > 0 Then
                        If dttdscr.Rows(0)("LedgerId") = 0 Then
                            dttdscr.Rows.Clear()
                        End If
                    End If
                    Dim drtds As DataRow = dttdscr.NewRow()
                    drtds("LedgerId") = HidTDSPayableLedgerid.Value
                    drtds("Ledgers") = "TDS Payable"
                    If dttdscr.Rows.Count > 0 Then
                        If dttdscr.Rows(0)("Amount") <> 0 Then
                            drtds("Amount") = dttdscr.Rows(0)("Amount")
                        End If
                    Else
                        drtds("Amount") = 0
                    End If
                    drtds("ACType_id") = 1
                    drtds("ICURRENT_AMD") = "I"

                    drtds("RequiresBR") = 0
                    dttdscr.Rows.Add(drtds)
                    dttdscr.AcceptChanges()
                    Session("DT_TDSCreditledger" + hidGID.Value) = dttdscr
                    TDSCreditBind()

                    'End If

                    Dim dttdsDb As New DataTable
                    If Not Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                        dttdsDb = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)

                        If dttdsDb.Rows(0)("LedgerId") = 0 Then
                            dttdsDb.Rows.Clear()
                        End If
                        ' 
                        Dim drtdsdb As DataRow = dttdsDb.NewRow()
                        drtdsdb("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                        drtdsdb("Ledgers") = hidSupplierName.Value
                        drtdsdb("Amount") = 0
                        drtdsdb("ACType_id") = 2
                        drtdsdb("ICURRENT_AMD") = "I"
                        drtdsdb("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")

                        dttdsDb.Rows.Add(drtdsdb)
                        dttdsDb.AcceptChanges()
                        Session("DT_TDSDebitledger" + hidGID.Value) = dttdsDb

                        pnltds.CssClass = "viscol"
                    Else
                        Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                    End If
                    BindTDSDebitGrid()
                End If

                If DDlType.SelectedValue = 2 And DDlGST.SelectedValue = 1 Then
                    Dim dtPVDb As New DataTable
                    If Not Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                        dtPVDb = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)

                        If dtPVDb.Rows(0)("LedgerId") = 0 Then
                            dtPVDb.Rows.Clear()
                        End If
                        ' dtPVDb.Rows.Clear()
                        Dim drPVdb As DataRow = dtPVDb.NewRow()
                        drPVdb("LedgerId") = ds.Tables("GST").Rows(0)("FA_LedgerID")
                        drPVdb("Ledgers") = hidSupplierName.Value
                        drPVdb("Amount") = 0
                        drPVdb("ACType_id") = 2
                        drPVdb("ICURRENT_AMD") = "I"
                        drPVdb("RequiresBR") = ds.Tables("GST").Rows(0)("RequiresBR")

                        dtPVDb.Rows.Add(drPVdb)
                        dtPVDb.AcceptChanges()
                        Session("DT_PVDebitledger" + hidGID.Value) = dtPVDb

                        PnlPVLinklbl.CssClass = "viscol"

                    Else
                        Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                    End If
                    BindPVDebitGrid()
                End If
                DataBinder()
                btnnew.Value = "View"

            Else
                pnlfields.CssClass = "hiddencol"
            End If
            usrctrlSupplier.CtrlFocus()
            UpdatePanel1.Update()
        Catch ex As Exception
            '     Return ex.Message
        End Try
    End Sub

    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function

    Protected Sub cboVoucherType_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub cboVoucherType_TextChanged(sender As Object, e As EventArgs)
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        Dim Searchtest As String = ""
        Dim validsupplier = ledgercheck(cboVoucherType.SelectedItem.Value)
        If validsupplier <> "" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMsg", "showToast('" & validsupplier.Replace("'", "\'") & "');", True)
            Exit Sub
        Else
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMsg", "hideToast();", True)

        End If
        Dim DsCredit As New DataSet
        ArSQL.Add("USP_S_TemplateList")
        Dim vtype() As String = cboVoucherType.SelectedValue.Split(":")

        strparam = dbac.fn_concat("VouchertypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(vtype(0)), 0)
        ArParam.Add(strparam)
        ArTblNm.Add("TemplateList")
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not ds Is Nothing Then

            dbac.sb_SelectInAssign_SI(cboTemplate, "TemplateName", "Id", ds.Tables("TemplateList"))
            cboTemplate.SelectedValue = -1
            pnlCredit.Visible = False
            pnlDebit.Visible = False
            usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
            usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            UpdatePanel1.Update()
            DsCredit = GetVoucherlist(1, vtype(0), Searchtest)

        End If
        If DDlGST.SelectedValue = 1 Or DDlType.SelectedValue = 1 Then
            pnlsupplier.CssClass = "viscol"
        End If
        pnlfields.CssClass = "viscol"
        pnlCredit.Visible = True
        pnlDebit.Visible = True


        '      Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()

        hidPVCreditAmt.Value = ""
        hiddebitAmt.Value = ""

        hidCreditAmt.Value = ""
        Dim dssup As DataSet = Session("Supplier")

        If hidSupplierName.Value <> "" Then
            Dim dtcr As New DataTable
            dtcr = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
            'dtcr.Rows.Clear()
            If dtcr.Rows.Count > 0 Then
                For i As Integer = 0 To dtcr.Rows.Count - 1
                    dtcr.Rows(i)("ICURRENT_AMD") = "d"
                Next
            End If
            Dim dr As DataRow = dtcr.NewRow()
            If Not dssup Is Nothing Then

                dr("LedgerId") = dssup.Tables("GST").Rows(0)("FA_LedgerID")
                dr("RequiresBR") = dssup.Tables("GST").Rows(0)("RequiresBR")
            Else

                dr("LedgerId") = hidSupplierID.Value
                dr("RequiresBR") = HidSupplierBR.Value
            End If
            dr("Ledgers") = hidSupplierName.Value
            dr("Amount") = 0
            dr("ACType_id") = 1
            dr("ICURRENT_AMD") = "I"
            dtcr.Rows.Add(dr)
            dtcr.AcceptChanges()
            Session("DT_Creditledger" + hidGID.Value) = dtcr
            BindGrid()

        End If
        'Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
        Dim dtdb As New DataTable
        dtdb = Session("DT_Debitledger" + hidGID.Value)
        If dtdb.Rows.Count > 0 Then
            If dtdb.Rows.Count > 0 Then
                For i As Integer = 0 To dtdb.Rows.Count - 1
                    dtdb.Rows(i)("ICURRENT_AMD") = "d"
                Next
            End If
        End If
        Dim drdb As DataRow = dtdb.NewRow()
        drdb("LedgerId") = 0
        drdb("Ledgers") = ""
        drdb("Amount") = 0
        drdb("ACType_id") = 2
        drdb("ICURRENT_AMD") = "I"
        drdb("RequiresBR") = 0
        dtdb.Rows.Add(drdb)
        dtdb.AcceptChanges()
        Session("DT_Debitledger" + hidGID.Value) = dtdb
        gvwDebit.DataSource = Session("DT_Debitledger" + hidGID.Value)
        gvwDebit.DataBind()
        'Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()

        'gvPVCredit.DataSource = Session("DT_PVCreditledger" + hidGID.Value)
        'gvPVCredit.DataBind()


        DataBinder()
        cboVoucherType.Focus()

    End Sub

    Protected Sub ddlLedger_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
    Private Function GetVoucherlist(ACtype As Integer, FA_VoucherTypeID As Integer, Searchtest As String) As DataSet
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ACtype, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID, 1)
        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Searchtest, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("USP_VoucherLedgerSearch_Template")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Return ds
    End Function

    Protected Sub ddlcreditLedger_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
#Region "CreditLedger"
    Protected Sub txtAmount_TextChanged(sender As Object, e As EventArgs)
        Dim dt As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim Drows() As DataRow
        dt = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim filteredTable As DataTable
            Drows = dt.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dt = filteredTable

            End If
        End If
        If Not dt Is Nothing Then
            If dt.Rows.Count > 0 Then

                For i = 0 To dt.Rows.Count - 1

                    If dt.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0

                        Dim txtLedgerId As TextBox = CType(gvwCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
                                CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvwCredit.Rows(i).FindControl("txtAmount"), TextBox)

                        Dim dr As DataRow = dt.Rows(i)

                        If cboTemplate.SelectedValue <> "" AndAlso cboTemplate.SelectedValue <> "-1" AndAlso dt.Rows(i)("LedgerId") <> 0 Then
                            dr("LedgerId") = dt.Rows(i)("LedgerId")
                            dr("Ledgers") = dt.Rows(i)("Ledgers")
                            dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                            If Amount.Text = "-" Then
                                dr("Amount") = 0
                            Else
                                dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                            End If

                            dr("ACType_id") = 1
                        Else
                            If dt.Rows(i)("LedgerId") <> 0 And hidSupplierID.Value = "" Then
                                dr("LedgerId") = dt.Rows(i)("LedgerId")
                                dr("Ledgers") = dt.Rows(i)("Ledgers")
                                dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If
                                dr("ACType_id") = 1
                                If Amount.Text = "-" Then
                                    Amt = 0
                                Else
                                    Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                End If

                            Else
                                If hidCreditLadgerId.Value = "" And hidSupplierID.Value <> "" Then
                                    dr("LedgerId") = dt.Rows(i)("LedgerId")
                                    dr("Ledgers") = dt.Rows(i)("Ledgers")
                                    dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If
                                    dr("ACType_id") = 1
                                End If
                                If hidCreditLadgerId.Value <> "" Or hidSupplierID.Value = "" Then
                                    Dim ledgerId As Integer = 0

                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If
                                    dr("ACType_id") = 1
                                    If Amount.Text = "-" Then
                                        Amt = 0
                                    Else
                                        Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                    End If

                                End If
                            End If
                        End If
                    End If
                    totalAmt += Amt

                Next
                dt.AcceptChanges()
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
                Session("DT_Creditledger" + hidGID.Value) = dt
                'gvwCredit.DataSource = dt
                'gvwCredit.DataBind()

                'BindGrid()
                If DDlType.SelectedValue = 2 Then
                    If Session("DT_PVCreditledger" + hidGID.Value) Is Nothing Then
                        Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()

                    End If
                    Dim dtcr As New DataTable
                    dtcr = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
                    If dtcr.Rows(0)("LedgerId") = 0 Then
                        dtcr.Rows.Clear()
                        Dim drcr As DataRow = dtcr.NewRow()
                        drcr("LedgerId") = 0
                        drcr("Ledgers") = ""
                        drcr("Amount") = CDec(hidCreditAmt.Value)
                        drcr("ACType_id") = 1
                        drcr("ICURRENT_AMD") = "I"
                        drcr("RequiresBR") = 0
                        dtcr.Rows.Add(drcr)
                    Else
                        dtcr.Rows(0)("Amount") = CDec(hidCreditAmt.Value)
                    End If

                    dtcr.AcceptChanges()
                    Session("DT_PVCreditledger" + hidGID.Value) = dtcr

                    BindPVcreditGrid()




                    Dim dtdb As New DataTable
                    dtdb = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                    If Not dtdb Is Nothing Then
                        dtdb.Rows(0)("Amount") = CDec(hidCreditAmt.Value)
                        dtdb.AcceptChanges()
                        Session("DT_PVDebitledger" + hidGID.Value) = dtdb
                    End If



                    BindDebitGrid()

                End If
                Dim txt As TextBox = CType(sender, TextBox)
                Dim row As GridViewRow = CType(txt.NamingContainer, GridViewRow)

                '    If you rebind grid here, do it before focus code
                DataBinder()

                '    Get same row again after rebind
                Dim newRow As GridViewRow = gvwCredit.Rows(row.RowIndex)

                Dim txtAmount As TextBox =
                    CType(newRow.FindControl("txtAmount"), TextBox)
                Dim btnNew As Button = CType(newRow.FindControl("btnNew"), Button)

                If txtAmount IsNot Nothing Then

                    Dim script As String =
                        "setTimeout(function(){" &
                        "document.getElementById('" & btnNew.ClientID & "').focus();" &
                        "},150);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                        "focusAmount", script, True)

                End If
            End If
        End If
        UpdatePanel1.Update()
    End Sub
    Protected Sub gvwCredit_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "ADD" Then

            Dim dt As New DataTable
            dt = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dt.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 1
            row("ICURRENT_AMD") = "I"
            row("RequiresBR") = 0
            dt.Rows.Add(row)

            Session("DT_Creditledger" + hidGID.Value) = dt
            DataBinder()
            Dim lastRow As Integer = gvwCredit.Rows.Count - 1

            If lastRow >= 0 Then

                Dim ctrl As Control =
                    gvwCredit.Rows(lastRow).FindControl("usrctrlcreditledgers")
                Dim txt As TextBox =
CType(ctrl.FindControl("txtSearch"), TextBox)
                If txt IsNot Nothing Then

                    ' Focus using javascript after UpdatePanel refresh
                    Dim script As String =
                        "setTimeout(function(){document.getElementById('" &
                        txt.ClientID &
                        "').focus();},100);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                                                        "focusnewrow",
                                                        script, True)
                End If

            End If





        End If

    End Sub

    Protected Sub gvwCredit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim dt As New DataTable
        Dim Drows() As DataRow
        Dim filteredTable As DataTable
        dt = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
        '   dt.Rows.RemoveAt(e.RowIndex)


        If Not dt Is Nothing Then

            Drows = dt.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            ' Update column before deleting
            If rows.Length > 1 Then
                filteredTable = rows.CopyToDataTable()
                dt = filteredTable

                If dt.Rows(e.RowIndex)("LedgerId").ToString() = "0" AndAlso
                   dt.Rows(e.RowIndex)("ICURRENT_AMD").ToString() = "I" Then

                    dt.Rows.RemoveAt(e.RowIndex)
                Else

                    dt.Rows(e.RowIndex)("ICURRENT_AMD") = "d"
                    hidCreditAmt.Value = 0
                    If dt.Rows.Count > 0 Then

                        For i As Integer = 0 To dt.Rows.Count - 1
                            If dt.Rows(i)("ICURRENT_AMD") = "I" Then
                                hidCreditAmt.Value += dt.Rows(i)("Amount")
                            End If
                        Next
                    End If

                End If
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
            End If
        End If
        Session("DT_Creditledger" + hidGID.Value) = dt
        DataBinder()
    End Sub
    Private Sub BindGrid()
        Dim dt As New DataTable
        Dim filteredTable As DataTable
        dt = CType(Session("DT_Creditledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")

            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                dt = filteredTable
                hidCreditAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If

        End If
        gvwCredit.DataSource = dt
        gvwCredit.DataBind()
        For i = 0 To gvwCredit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvwCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
            Dim txtRequiresBR As TextBox = CType(gvwCredit.Rows(i).FindControl("txtRequiresBR"), TextBox)

            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvwCredit.Rows(i).FindControl("txtAmount"), TextBox)
            Dim btnnew As Button = CType(gvwCredit.Rows(i).FindControl("btnNew"), Button)
            'Dim btnDelete As LinkButton = CType(gvwCredit.Rows(i).Cells(0).Controls(0), LinkButton)
            Dim dr As DataRow = dt.Rows(i)
            If Not IsDBNull(dt.Rows(i)("LedgerId")) And dt.Rows(0)("LedgerId") <> 0 Then
                txtLedgerId.Text = dt.Rows(i)("LedgerId")
                txtRequiresBR.Text = dt.Rows(i)("RequiresBR")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dt.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dt.Rows(i)("LedgerId").ToString()
                    If hidSupplierID.Value > "" And cboTemplate.SelectedValue = "-1" Then
                        '  usrCtrl.UsrCtrlEnabled = False
                        '   btnnew.Enabled = False

                    End If
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                txtAmount.Text = dt.Rows(i)("Amount")

            End If

        Next


        '   Session("DT_Creditledger" + hidGID.Value) = dt
    End Sub
#End Region


#Region "Debitledger"
    Protected Sub gvwDebit_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ADD" Then

            Dim dtdebit As New DataTable
            dtdebit = CType(Session("DT_Debitledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dtdebit.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 2
            row("ICURRENT_AMD") = "I"
            row("RequiresBR") = 0
            dtdebit.Rows.Add(row)

            Session("DT_Debitledger" + hidGID.Value) = dtdebit
            DataBinder()
            Dim lastRow As Integer = gvwDebit.Rows.Count - 1

            If lastRow >= 0 Then

                Dim ctrl As Control =
                    gvwDebit.Rows(lastRow).FindControl("usrctrldebitledgers")
                Dim txt As TextBox =
CType(ctrl.FindControl("txtSearch"), TextBox)
                If txt IsNot Nothing Then

                    ' Focus using javascript after UpdatePanel refresh
                    Dim script As String =
                        "setTimeout(function(){document.getElementById('" &
                        txt.ClientID &
                        "').focus();},100);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                                                        "focusnewrow",
                                                        script, True)
                End If

            End If

        End If
    End Sub

    Protected Sub gvwDebit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dtdebit As New DataTable

        Dim Drows() As DataRow
        Dim filteredTable As DataTable
        dtdebit = CType(Session("DT_Debitledger" + hidGID.Value), DataTable)

        If Not dtdebit Is Nothing Then

            Drows = dtdebit.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 1 Then
                filteredTable = rows.CopyToDataTable()
                dtdebit = filteredTable

                If dtdebit.Rows(e.RowIndex)("LedgerId").ToString() = "0" AndAlso
                   dtdebit.Rows(e.RowIndex)("ICURRENT_AMD").ToString() = "I" Then

                    dtdebit.Rows.RemoveAt(e.RowIndex)
                Else

                    dtdebit.Rows(e.RowIndex)("ICURRENT_AMD") = "d"
                    hiddebitAmt.Value = 0
                    If dtdebit.Rows.Count > 0 Then
                        For i As Integer = 0 To dtdebit.Rows.Count - 1
                            hiddebitAmt.Value += dtdebit.Rows(i)("Amount")
                        Next

                    End If


                End If
                For Each dr As DataRow In Drows
                    dtdebit.ImportRow(dr)
                Next
            End If
        End If
        Session("DT_Debitledger" + hidGID.Value) = dtdebit
        DataBinder()

    End Sub
    Private Sub BindDebitGrid()
        Dim dtdebit As New DataTable
        dtdebit = CType(Session("DT_Debitledger" + hidGID.Value), DataTable)
        If Not dtdebit Is Nothing Then
            Dim filteredTable As DataTable

            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")

            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '  Session("DT_Debitledger" + hidGID.Value) = filteredTable
                dtdebit = filteredTable
                hiddebitAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If
        End If
        gvwDebit.DataSource = dtdebit
        gvwDebit.DataBind()
        For i = 0 To gvwDebit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvwDebit.Rows(i).FindControl("txtLedgerId"), TextBox)
            Dim txtdebitRequiresBR As TextBox = CType(gvwDebit.Rows(i).FindControl("txtdebitRequiresBR"), TextBox)

            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
     CType(gvwDebit.Rows(i).FindControl("usrctrldebitledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvwDebit.Rows(i).FindControl("txtdebitAmount"), TextBox)

            Dim dr As DataRow = dtdebit.Rows(i)
            If Not IsDBNull(dtdebit.Rows(i)("LedgerId")) And dtdebit.Rows(i)("LedgerId") <> 0 Then
                txtLedgerId.Text = dtdebit.Rows(i)("LedgerId")
                txtdebitRequiresBR.Text = dtdebit.Rows(i)("RequiresBR")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dtdebit.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dtdebit.Rows(i)("LedgerId").ToString()
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                If Not IsDBNull(dtdebit.Rows(i)("Amount")) Then
                    txtAmount.Text = dtdebit.Rows(i)("Amount")
                Else
                    txtAmount.Text = 0

                End If

            End If

        Next

    End Sub

    Protected Sub txtAmount_TextChangeddebit(sender As Object, e As EventArgs)
        Dim dtdebit As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim Drows() As DataRow
        dtdebit = CType(Session("DT_Debitledger" + hidGID.Value), DataTable)
        If Not dtdebit Is Nothing Then
            Dim filteredTable As DataTable
            Drows = dtdebit.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dtdebit = filteredTable

            End If
        End If
        If Not dtdebit Is Nothing Then
            If dtdebit.Rows.Count > 0 Then

                For i = 0 To dtdebit.Rows.Count - 1
                    If dtdebit.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0
                        Dim txtLedgerId As TextBox = CType(gvwDebit.Rows(i).FindControl("txtLedgerId"), TextBox)
                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 = CType(gvwDebit.Rows(i).FindControl("usrctrldebitledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvwDebit.Rows(i).FindControl("txtdebitAmount"), TextBox)

                        Dim dr As DataRow = dtdebit.Rows(i)
                        If dtdebit.Rows(i)("ICURRENT_AMD") = "I" Then
                            If cboTemplate.SelectedValue <> "-1" AndAlso cboTemplate.SelectedValue > "" AndAlso dtdebit.Rows(i)("LedgerId") <> 0 Then
                                dr("LedgerId") = dtdebit.Rows(i)("LedgerId")
                                dr("Ledgers") = dtdebit.Rows(i)("Ledgers")
                                dr("RequiresBR") = dtdebit.Rows(i)("RequiresBR")
                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If
                                dr("ACType_id") = 2
                            Else


                                If dtdebit.Rows(i)("LedgerId") <> 0 Then
                                    dr("LedgerId") = dtdebit.Rows(i)("LedgerId")
                                    dr("Ledgers") = dtdebit.Rows(i)("Ledgers")
                                    dr("RequiresBR") = dtdebit.Rows(i)("RequiresBR")
                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If
                                    If Amount.Text = "-" Then
                                        Amt = 0
                                    Else
                                        Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                    End If
                                    dr("ACType_id") = 2
                                Else
                                    If hidDebitLadgerId.Value <> "" AndAlso dtdebit.Rows(i)("LedgerId") = 0 Then
                                        'dr("LedgerId") = hidDebitLadgerId.Value
                                        'dr("Ledgers") = hidDebitLadgerName.Value
                                        'dr("RequiresBR") = hiddebitBR.Value

                                        'Dim ledgerId As Integer = 0

                                        'If Not IsDBNull(dtdebit.Rows(i)("LedgerId")) And dtdebit.Rows(i)("LedgerId") <> 0 Then
                                        '    ledgerId = Convert.ToInt32(dtdebit.Rows(i)("LedgerId"))
                                        'ElseIf Not String.IsNullOrEmpty(hidCreditLadgerId.Value) Then
                                        '    ledgerId = Convert.ToInt32(hidCreditLadgerId.Value)
                                        'End If

                                        'dr("LedgerId") = ledgerId


                                        'Dim ledger As String = ""

                                        'If Not IsDBNull(dtdebit.Rows(i)("Ledgers")) And dtdebit.Rows(i)("Ledgers") <> "" Then
                                        '    ledger = Convert.ToString(dtdebit.Rows(i)("Ledgers"))
                                        'ElseIf Not String.IsNullOrEmpty(hidCreditLadgerName.Value) Then
                                        '    ledger = Convert.ToString(hidCreditLadgerName.Value)
                                        'End If

                                        'dr("Ledgers") = ledger


                                        If Amount.Text = "-" Then
                                            dr("Amount") = 0
                                        Else
                                            dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                        End If

                                        dr("ACType_id") = 2
                                        If Amount.Text = "-" Then
                                            Amt = 0
                                        Else
                                            Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                        End If
                                    End If
                                End If
                            End If
                        End If
                        totalAmt += Amt
                    End If
                Next
                dtdebit.AcceptChanges()
                For Each dr As DataRow In Drows
                    dtdebit.ImportRow(dr)
                Next
                Session("DT_Debitledger" + hidGID.Value) = dtdebit
                ' gvwDebit.DataSource = dtdebit
                ' gvwDebit.DataBind()
                Dim txt As TextBox = CType(sender, TextBox)
                Dim row As GridViewRow = CType(txt.NamingContainer, GridViewRow)
                BindDebitGrid()

                Dim newRow As GridViewRow = gvwDebit.Rows(row.RowIndex)

                Dim txtAmount As TextBox =
                    CType(newRow.FindControl("txtAmount"), TextBox)

                If txtAmount IsNot Nothing Then

                    Dim script As String =
                        "setTimeout(function(){" &
                        "document.getElementById('" & txtAmount.ClientID & "').focus();" &
                        "},150);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                        "focusAmount", script, True)

                End If

            End If
        End If
    End Sub
#End Region

    Private Sub DataBinder()
        BindGrid()
        BindDebitGrid()
        TDSCreditBind()
        BindPVDebitGrid()
        BindPVcreditGrid()

        BindTDSDebitGrid()

        UpdatePanel1.Update()
    End Sub

#Region "TDS"

    Protected Sub gvwTDSCredit_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ADD" Then

            Dim dtdebit As New DataTable
            dtdebit = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dtdebit.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 1
            row("ICURRENT_AMD") = "I"
            row("RequiresBR") = 0
            dtdebit.Rows.Add(row)

            Session("DT_TDSCreditledger" + hidGID.Value) = dtdebit
            DataBinder()


        End If
    End Sub
    Protected Sub txtAmount_TextChangedTDSDebit(sender As Object, e As EventArgs)
        Dim dtdebit As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim Drows() As DataRow
        dtdebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
        If Not dtdebit Is Nothing Then
            Dim filteredTable As DataTable
            Drows = dtdebit.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dtdebit = filteredTable

            End If
        End If
        If Not dtdebit Is Nothing Then
            If dtdebit.Rows.Count > 0 Then

                For i = 0 To dtdebit.Rows.Count - 1
                    If dtdebit.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0
                        Dim txtLedgerId As TextBox = CType(gvwTDSdebit.Rows(i).FindControl("txtLedgerId"), TextBox)
                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 = CType(gvwTDSdebit.Rows(i).FindControl("usrctrlTDSdebitledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvwTDSdebit.Rows(i).FindControl("txtdebitAmount"), TextBox)

                        Dim dr As DataRow = dtdebit.Rows(i)

                        If dtdebit.Rows(i)("LedgerId") <> 0 Then
                            dr("LedgerId") = dtdebit.Rows(i)("LedgerId")
                            dr("Ledgers") = dtdebit.Rows(i)("Ledgers")
                            dr("RequiresBR") = dtdebit.Rows(i)("RequiresBR")
                            If Amount.Text = "-" Then
                                dr("Amount") = 0
                            Else
                                dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                            End If

                            dr("ACType_id") = 2
                            If Amount.Text = "-" Then
                                Amt = 0
                            Else
                                Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                            End If
                        Else
                            If hidTDSDebitLadgerId.Value <> "" Then
                                dr("LedgerId") = hidTDSDebitLadgerId.Value
                                dr("Ledgers") = hidTDSDebitLadgerName.Value

                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If

                                dr("ACType_id") = 2
                                If Amount.Text = "-" Then
                                    Amt = 0
                                Else
                                    Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                End If
                            End If
                        End If
                        totalAmt += Amt
                    End If
                Next
                dtdebit.AcceptChanges()
                For Each dr As DataRow In Drows
                    dtdebit.ImportRow(dr)
                Next
                Session("DT_TDSDebitledger" + hidGID.Value) = dtdebit
                gvwTDSdebit.DataSource = dtdebit
                gvwTDSdebit.DataBind()
                BindTDSDebitGrid()



            End If
        End If
    End Sub

    Protected Sub gvwTDSCredit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dtdebit As New DataTable
        dtdebit = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
        dtdebit.Rows.RemoveAt(e.RowIndex)

        Session("DT_TDSCreditledger" + hidGID.Value) = dtdebit
        DataBinder()
    End Sub

    Protected Sub gvwTDSdebit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dtdebit As New DataTable
        dtdebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
        dtdebit.Rows.RemoveAt(e.RowIndex)

        Session("DT_TDSDebitledger" + hidGID.Value) = dtdebit
        DataBinder()
    End Sub

    Protected Sub gvwTDSdebit_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ADD" Then

            Dim dtdebit As New DataTable
            dtdebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dtdebit.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 2
            row("RequiresBR") = 0
            dtdebit.Rows.Add(row)

            Session("DT_TDSDebitledger" + hidGID.Value) = dtdebit
            DataBinder()


        End If
    End Sub
    Private Sub BindTDSDebitGrid()
        Dim dt As New DataTable
        dt = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim filteredTable As DataTable

            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")

            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSDebitledger" + hidGID.Value) = filteredTable
                dt = filteredTable
                hidTDSdebitAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If
        End If
        gvwTDSdebit.DataSource = dt
        gvwTDSdebit.DataBind()
        For i = 0 To gvwTDSdebit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvwTDSdebit.Rows(i).FindControl("txtLedgerId"), TextBox)
            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
     CType(gvwTDSdebit.Rows(i).FindControl("usrctrlTDSdebitledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvwTDSdebit.Rows(i).FindControl("txtdebitAmount"), TextBox)
            Dim btnnew As Button = CType(gvwTDSdebit.Rows(i).FindControl("btnNew"), Button)
            Dim dr As DataRow = dt.Rows(i)
            If Not IsDBNull(dt.Rows(i)("LedgerId")) And dt.Rows(0)("LedgerId") <> 0 Then
                txtLedgerId.Text = dt.Rows(i)("LedgerId")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dt.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dt.Rows(i)("LedgerId").ToString()
                    If hidSupplierID.Value > "" And cboTemplate.SelectedValue = "-1" Then
                        usrCtrl.UsrCtrlEnabled = False
                        btnnew.Enabled = False
                    End If
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                txtAmount.Text = dt.Rows(i)("Amount")

            End If

        Next
        '  Session("DT_TDSDebitledger" + hidGID.Value) = dt
    End Sub

    Protected Sub txtAmount_TextChangedTDSCredit(sender As Object, e As EventArgs)
        Dim dt As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim Drows() As DataRow
        dt = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)

        If Not dt Is Nothing Then
            Dim filteredTable As DataTable
            Drows = dt.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dt = filteredTable

            End If
        End If
        If Not dt Is Nothing Then
            If dt.Rows.Count > 0 Then

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0
                        Dim txtLedgerId As TextBox = CType(gvwTDSCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
        CType(gvwTDSCredit.Rows(i).FindControl("usrctrlTDScreditledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvwTDSCredit.Rows(i).FindControl("txtAmount"), TextBox)

                        Dim dr As DataRow = dt.Rows(i)
                        If dt.Rows(i)("LedgerId") <> 0 And hidSupplierID.Value = "" Then
                            dr("LedgerId") = dt.Rows(i)("LedgerId")
                            dr("Ledgers") = dt.Rows(i)("Ledgers")
                            dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                            If Amount.Text = "-" Then
                                dr("Amount") = 0
                            Else
                                dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                            End If

                            dr("ACType_id") = 1
                            If Amount.Text = "-" Then
                                Amt = 0
                            Else
                                Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                            End If
                        Else
                            If hidTDSCreditLadgerId.Value = "" And hidSupplierID.Value <> "" Then
                                dr("LedgerId") = dt.Rows(i)("LedgerId")
                                dr("Ledgers") = dt.Rows(i)("Ledgers")
                                dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If

                                dr("ACType_id") = 1
                            End If
                            If hidTDSCreditLadgerId.Value <> "" Or hidSupplierID.Value = "" Then
                                dr("LedgerId") = hidTDSCreditLadgerId.Value
                                dr("Ledgers") = hidTDSCreditLadgerName.Value
                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If

                                dr("ACType_id") = 1
                                If Amount.Text = "-" Then
                                    Amt = 0
                                Else
                                    Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                End If
                            End If
                        End If
                        totalAmt += Amt
                    End If
                Next
                dt.AcceptChanges()
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
                Session("DT_TDSCreditledger" + hidGID.Value) = dt
                gvwTDSCredit.DataSource = dt
                gvwTDSCredit.DataBind()

                TDSCreditBind()



            End If
        End If
    End Sub
    Private Sub TDSCreditBind()
        Dim dt As New DataTable
        dt = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim filteredTable As DataTable
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dt = filteredTable
                hidTDSCreditAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If
        End If
        gvwTDSCredit.DataSource = dt
        gvwTDSCredit.DataBind()
        For i = 0 To gvwTDSCredit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvwTDSCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
     CType(gvwTDSCredit.Rows(i).FindControl("usrctrlTDScreditledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvwTDSCredit.Rows(i).FindControl("txtAmount"), TextBox)
            Dim btnnew As Button = CType(gvwTDSCredit.Rows(i).FindControl("btnNew"), Button)
            Dim dr As DataRow = dt.Rows(i)
            If Not IsDBNull(dt.Rows(i)("LedgerId")) And dt.Rows(0)("LedgerId") <> 0 Then
                txtLedgerId.Text = dt.Rows(i)("LedgerId")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dt.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dt.Rows(i)("LedgerId").ToString()
                    If hidSupplierID.Value > "" And cboTemplate.SelectedValue = "-1" Then
                        usrCtrl.UsrCtrlEnabled = False
                        btnnew.Enabled = False
                    End If
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                If Not IsDBNull(dt.Rows(i)("Amount")) Then
                    txtAmount.Text = dt.Rows(i)("Amount")
                Else
                    txtAmount.Text = 0
                End If

            End If

        Next
        ' Session("DT_TDSCreditledger" + hidGID.Value) = dt
    End Sub
#End Region


#Region "PV"
    Protected Sub gvPVCredit_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ADD" Then

            Dim dtdebit As New DataTable
            dtdebit = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dtdebit.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 1
            row("ICURRENT_AMD") = "I"
            row("RequiresBR") = 0
            dtdebit.Rows.Add(row)

            Session("DT_PVCreditledger" + hidGID.Value) = dtdebit
            DataBinder()
            Dim lastRow As Integer = gvPVCredit.Rows.Count - 1

            If lastRow >= 0 Then

                Dim ctrl As Control =
                    gvPVCredit.Rows(lastRow).FindControl("usrctrlPVcreditledgers")
                Dim txt As TextBox =
CType(ctrl.FindControl("txtSearch"), TextBox)
                If txt IsNot Nothing Then

                    ' Focus using javascript after UpdatePanel refresh
                    Dim script As String =
                        "setTimeout(function(){document.getElementById('" &
                        txt.ClientID &
                        "').focus();},100);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                                                        "focusnewrow",
                                                        script, True)
                End If

            End If

        End If
    End Sub

    Protected Sub gvPVCredit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dtdebit As New DataTable
        Dim Drows() As DataRow
        Dim filteredTable As DataTable
        dtdebit = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)


        If Not dtdebit Is Nothing Then

            Drows = dtdebit.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")

            If rows.Length > 1 Then
                filteredTable = rows.CopyToDataTable()
                dtdebit = filteredTable



                If dtdebit.Rows(e.RowIndex)("LedgerId").ToString() = "0" AndAlso
                   dtdebit.Rows(e.RowIndex)("ICURRENT_AMD").ToString() = "I" Then

                    dtdebit.Rows.RemoveAt(e.RowIndex)
                Else

                    dtdebit.Rows(e.RowIndex)("ICURRENT_AMD") = "d"
                    hidPVCreditAmt.Value = 0

                    If dtdebit.Rows.Count > 0 Then
                        For i As Integer = 0 To dtdebit.Rows.Count - 1
                            hidPVCreditAmt.Value += dtdebit.Rows(i)("Amount")
                        Next

                    End If
                End If
                For Each dr As DataRow In Drows
                    dtdebit.ImportRow(dr)
                Next
            End If
        End If
        Session("DT_PVCreditledger" + hidGID.Value) = dtdebit
        DataBinder()
    End Sub

    Protected Sub gvPVdebit_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ADD" Then

            Dim dtdebit As New DataTable
            dtdebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)

            Dim row As DataRow = dtdebit.NewRow()

            row("LedgerId") = 0          ' or "" or DBNull.Value
            row("Ledgers") = ""
            row("Amount") = "0"
            row("ACType_id") = 2
            row("RequiresBR") = 0
            dtdebit.Rows.Add(row)

            Session("DT_PVDebitledger" + hidGID.Value) = dtdebit
            DataBinder()


        End If
    End Sub

    Protected Sub gvPVdebit_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dtdebit As New DataTable
        dtdebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
        dtdebit.Rows.RemoveAt(e.RowIndex)

        Session("DT_PVDebitledger" + hidGID.Value) = dtdebit
        DataBinder()
    End Sub
    Protected Sub txtPVdebitAmount_TextChanged(sender As Object, e As EventArgs)
        Dim dtdebit As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim drows() As DataRow
        dtdebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
        If Not dtdebit Is Nothing Then
            Dim filteredTable As DataTable
            drows = dtdebit.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dtdebit = filteredTable

            End If
        End If
        If Not dtdebit Is Nothing Then
            If dtdebit.Rows.Count > 0 Then

                For i = 0 To dtdebit.Rows.Count - 1
                    If dtdebit.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0
                        Dim txtLedgerId As TextBox = CType(gvPVdebit.Rows(i).FindControl("txtLedgerId"), TextBox)


                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 = CType(gvPVdebit.Rows(i).FindControl("usrctrlPVdebitledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvPVdebit.Rows(i).FindControl("txtdebitAmount"), TextBox)

                        Dim dr As DataRow = dtdebit.Rows(i)
                        If dtdebit.Rows(i)("LedgerId") <> 0 Then
                            dr("LedgerId") = dtdebit.Rows(i)("LedgerId")
                            dr("Ledgers") = dtdebit.Rows(i)("Ledgers")
                            dr("RequiresBR") = dtdebit.Rows(i)("RequiresBR")
                            If Amount.Text = "-" Then
                                dr("Amount") = 0
                            Else
                                dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                            End If

                            dr("ACType_id") = 2

                            If Amount.Text = "-" Then
                                Amt = 0
                            Else
                                Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                            End If
                        Else
                            If hidPVDebitLadgerId.Value <> "" Then
                                dr("LedgerId") = hidPVDebitLadgerId.Value
                                dr("Ledgers") = hidPVDebitLadgerName.Value

                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If

                                dr("ACType_id") = 2

                                If Amount.Text = "-" Then
                                    Amt = 0
                                Else
                                    Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                End If
                            End If
                        End If
                        totalAmt += Amt
                    End If
                Next
                dtdebit.AcceptChanges()
                For Each dr As DataRow In drows
                    dtdebit.ImportRow(dr)
                Next
                Session("DT_PVDebitledger" + hidGID.Value) = dtdebit
                gvPVdebit.DataSource = dtdebit
                gvPVdebit.DataBind()
                BindPVDebitGrid()



            End If
        End If
    End Sub


    Protected Sub txtPVAmount_TextChanged(sender As Object, e As EventArgs)
        Dim dt As New DataTable
        Dim totalAmt As Double = 0
        Dim Amt As Double = 0
        Dim Drows() As DataRow
        dt = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim filteredTable As DataTable
            Drows = dt.Select("ICURRENT_AMD = 'd'")
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                dt = filteredTable

            End If
        End If
        If Not dt Is Nothing Then
            If dt.Rows.Count > 0 Then

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("ICURRENT_AMD") = "I" Then
                        Amt = 0
                        Dim txtLedgerId As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
                        Dim txtPVcreditRequiresBR As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtPVcreditRequiresBR"), TextBox)
                        Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
        CType(gvPVCredit.Rows(i).FindControl("usrctrlPVcreditledgers"), Usr_Ctrl_SearchListVer2)
                        Dim Amount As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtAmount"), TextBox)

                        Dim dr As DataRow = dt.Rows(i)
                        If dt.Rows(i)("ICURRENT_AMD") = "I" Then
                            If dt.Rows(i)("LedgerId") <> 0 And hidSupplierID.Value = "" Then
                                dr("LedgerId") = dt.Rows(i)("LedgerId")
                                dr("Ledgers") = dt.Rows(i)("Ledgers")
                                dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                If Amount.Text = "-" Then
                                    dr("Amount") = 0
                                Else
                                    dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                End If

                                dr("ACType_id") = 1

                                If Amount.Text = "-" Then
                                    Amt = 0
                                Else
                                    Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                End If
                            Else
                                If hidPVCreditLadgerId.Value = "" And hidSupplierID.Value <> "" Then
                                    dr("LedgerId") = dt.Rows(i)("LedgerId")
                                    dr("Ledgers") = dt.Rows(i)("Ledgers")
                                    dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If

                                    dr("ACType_id") = 1
                                End If
                                If hidPVCreditLadgerId.Value <> "" AndAlso hidSupplierID.Value <> "" AndAlso dt.Rows(i)("LedgerId") = 0 Then
                                    dr("LedgerId") = hidPVCreditLadgerId.Value
                                    dr("Ledgers") = hidPVCreditLadgerName.Value
                                    dr("RequiresBR") = HidPVCreditBR.Value
                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If

                                    dr("ACType_id") = 1

                                    If Amount.Text = "-" Then
                                        Amt = 0
                                    Else
                                        Amt = Convert.ToDouble(If(Amount.Text = "", 0, Amount.Text))
                                    End If
                                End If
                                If dt.Rows(i)("LedgerId") <> 0 Then
                                    dr("LedgerId") = dt.Rows(i)("LedgerId")
                                    dr("Ledgers") = dt.Rows(i)("Ledgers")
                                    dr("RequiresBR") = dt.Rows(i)("RequiresBR")
                                    If Amount.Text = "-" Then
                                        dr("Amount") = 0
                                    Else
                                        dr("Amount") = If(Amount.Text = "", 0, Amount.Text)
                                    End If

                                    dr("ACType_id") = 1
                                End If
                            End If
                        End If
                        totalAmt += Amt
                    End If

                Next
                dt.AcceptChanges()
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
                Session("DT_PVCreditledger" + hidGID.Value) = dt
                '  gvPVCredit.DataSource = dt
                '  gvPVCredit.DataBind()


                Dim txt As TextBox = CType(sender, TextBox)
                Dim row As GridViewRow = CType(txt.NamingContainer, GridViewRow)
                BindPVcreditGrid()
                Dim newRow As GridViewRow = gvPVCredit.Rows(row.RowIndex)

                Dim txtAmount As TextBox =
                    CType(newRow.FindControl("txtAmount"), TextBox)

                If txtAmount IsNot Nothing Then

                    Dim script As String =
                        "setTimeout(function(){" &
                        "document.getElementById('" & txtAmount.ClientID & "').focus();" &
                        "},150);"

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                        "focusAmount", script, True)

                End If


                '    Session("DT_PVCreditledger" + hidGID.Value) = dt
            End If
        End If
    End Sub
    Private Sub BindPVDebitGrid()
        Dim dtdebit As New DataTable
        dtdebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
        If Not dtdebit Is Nothing Then
            Dim filteredTable As DataTable
            Dim rows() As DataRow = dtdebit.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()
                '   Session("DT_PVDebitledger" + hidGID.Value) = filteredTable
                dtdebit = filteredTable
                hidPVdebitAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If

        End If
        gvPVdebit.DataSource = dtdebit
        gvPVdebit.DataBind()
        For i = 0 To gvPVdebit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvPVdebit.Rows(i).FindControl("txtLedgerId"), TextBox)
            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
     CType(gvPVdebit.Rows(i).FindControl("usrctrlPVdebitledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvPVdebit.Rows(i).FindControl("txtdebitAmount"), TextBox)

            Dim dr As DataRow = dtdebit.Rows(i)
            If Not IsDBNull(dtdebit.Rows(i)("LedgerId")) And dtdebit.Rows(0)("LedgerId") <> 0 Then
                txtLedgerId.Text = dtdebit.Rows(i)("LedgerId")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dtdebit.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dtdebit.Rows(i)("LedgerId").ToString()
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                txtAmount.Text = dtdebit.Rows(i)("Amount")
            Else
                txtAmount.Text = hidPVdebitAmt.Value

            End If

        Next
    End Sub
    Private Sub BindPVcreditGrid()
        Dim dt As New DataTable
        dt = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
        If Not dt Is Nothing Then
            Dim filteredTable As DataTable
            Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
            If rows.Length > 0 Then
                filteredTable = rows.CopyToDataTable()

                '  Session("DT_PVCreditledger" + hidGID.Value) = filteredTable
                dt = filteredTable
                hidPVCreditAmt.Value = filteredTable.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If
        End If
        gvPVCredit.DataSource = dt
        gvPVCredit.DataBind()
        For i = 0 To gvPVCredit.Rows.Count - 1
            Dim txtLedgerId As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtLedgerId"), TextBox)
            Dim txtPVcreditRequiresBR As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtPVcreditRequiresBR"), TextBox)
            '  Dim usrctrlcreditledgers As UserControl = CType(gvwCredit.Rows(i).FindControl("usrctrlcreditledgers"), UserControl)
            Dim usrCtrl As Usr_Ctrl_SearchListVer2 =
     CType(gvPVCredit.Rows(i).FindControl("usrctrlPVcreditledgers"), Usr_Ctrl_SearchListVer2)
            Dim txtAmount As TextBox = CType(gvPVCredit.Rows(i).FindControl("txtAmount"), TextBox)
            Dim btnnew As Button = CType(gvPVCredit.Rows(i).FindControl("btnNew"), Button)
            Dim dr As DataRow = dt.Rows(i)
            If Not IsDBNull(dt.Rows(i)("LedgerId")) And dt.Rows(0)("LedgerId") <> 0 Then
                txtLedgerId.Text = dt.Rows(i)("LedgerId")
                txtPVcreditRequiresBR.Text = dt.Rows(i)("RequiresBR")
                If usrCtrl IsNot Nothing Then
                    Dim ctrl = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrl.UsrCtrlText = dt.Rows(i)("Ledgers").ToString()
                    Dim ctrlid = CType(usrCtrl, Usr_Ctrl_SearchListVer2)
                    ctrlid.UsrCtrlValue = dt.Rows(i)("LedgerId").ToString()
                    'If hidSupplierID.Value > "" And cboTemplate.SelectedValue = "-1" Then
                    '    usrCtrl.UsrCtrlEnabled = False
                    '    btnnew.Enabled = False
                    'End If
                    usrCtrl.UsrCtrl_AcceptChanges()
                End If
                txtAmount.Text = dt.Rows(i)("Amount")

            Else
                txtAmount.Text = hidPVCreditAmt.Value
            End If

        Next
        '     Session("DT_PVCreditledger" + hidGID.Value) = dt
    End Sub



#End Region

#Region "Footer Total"
    Protected Sub gvwCredit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwCredit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hidCreditAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hidCreditAmt.Value).ToString("N2")
                hidTotalamt.Value = lblFootertotal.Text
            End If

        End If
    End Sub

    Protected Sub gvwDebit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwDebit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hiddebitAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hiddebitAmt.Value).ToString("N2")
            End If

        End If
    End Sub

    Protected Sub gvwTDSCredit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwTDSCredit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hidTDSCreditAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hidTDSCreditAmt.Value).ToString("N2")
                hidTdsTotalamt.Value = lblFootertotal.Text
            End If

        End If
    End Sub

    Protected Sub gvwTDSdebit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwTDSdebit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hidTDSdebitAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hidTDSdebitAmt.Value).ToString("N2")
            End If

        End If
    End Sub

    Protected Sub gvPVCredit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvPVCredit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hidPVCreditAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hidPVCreditAmt.Value).ToString("N2")
                hidPvTotalamt.Value = lblFootertotal.Text
            End If

        End If
    End Sub

    Protected Sub gvPVdebit_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvPVdebit.RowDataBound
        If e.Row.RowType = DataControlRowType.Footer Then

            Dim lblFootertotal As Label =
                CType(e.Row.FindControl("lblTotvalue"), Label)

            If lblFootertotal IsNot Nothing AndAlso hidPVdebitAmt.Value <> "" Then
                lblFootertotal.Text = Convert.ToDecimal(hidPVdebitAmt.Value).ToString("N2")
            End If

        End If
    End Sub
#End Region


    Protected Sub DDlGST_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim dssupplier As New DataSet
        dssupplier = Session("Supplier")
        If DDlGST.SelectedValue = 1 Then
            pnlsupplier.CssClass = "viscol"
            '   Pnlgstno.CssClass = "viscol"
            lblGSTno.CssClass = "viscol"
            txtGSTNO.CssClass = "viscol"
            pnlsupplier.Visible = True
            If DDlType.SelectedValue <> 1 Then
                usrctrlSupplier.UsrCtrlText = ""
                usrctrlSupplier.UsrCtrlValue = ""
                hidSupplierID.Value = ""
                hidSupplierName.Value = ""
                usrctrlSupplier.UsrCtrl_AcceptChanges()
            End If
            ' Session("Supplier") = Nothing
            If DDlTds.SelectedValue = "1" Then
                If Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                    Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()

                    Dim dtDebit As New DataTable
                    Dim dtCrTDS As New DataTable

                    '-----Credit----
                    dtCrTDS = Session("DT_TDSCreditledger" + hidGID.Value)
                    dtCrTDS.Rows.Clear()
                    Dim drtds As DataRow = dtCrTDS.NewRow()
                    drtds("LedgerId") = HidTDSPayableLedgerid.Value
                    drtds("Ledgers") = "TDS Payable"
                    If dtCrTDS.Rows.Count > 0 Then
                        If Not IsDBNull(dtCrTDS.Rows(0)("Amount")) Then
                            If dtCrTDS.Rows(0)("Amount") <> 0 Then
                                drtds("Amount") = dtCrTDS.Rows(0)("Amount")
                            End If
                        End If
                    Else
                        drtds("Amount") = 0
                    End If
                    drtds("ACType_id") = 1
                    drtds("ICURRENT_AMD") = "I"

                    drtds("RequiresBR") = 0
                    dtCrTDS.Rows.Add(drtds)
                    dtCrTDS.AcceptChanges()
                    Session("DT_TDSCreditledger" + hidGID.Value) = dtCrTDS
                    '-----Credit----


                    '-----Debit----

                    dtDebit = Session("DT_TDSDebitledger" + hidGID.Value)
                    If hidSupplierID.Value <> "" Then
                        If dtDebit.Rows(0)("LedgerId") = 0 Then
                            dtDebit.Rows.Clear()
                        End If                           ' 
                        Dim drtdsdb As DataRow = dtDebit.NewRow()
                        If Not dssupplier Is Nothing Then

                            drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                        Else
                            drtdsdb("LedgerId") = hidSupplierID.Value
                            drtdsdb("RequiresBR") = HidSupplierBR.Value
                        End If
                        ' drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                        drtdsdb("Ledgers") = hidSupplierName.Value
                        drtdsdb("Amount") = 0
                        drtdsdb("ACType_id") = 2
                        drtdsdb("ICURRENT_AMD") = "I"
                        ' drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                        dtDebit.Rows.Add(drtdsdb)
                        dtDebit.AcceptChanges()
                    End If
                    Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                    pnltds.CssClass = "viscol"
                End If
            End If
            If DDlType.SelectedValue = "2" Then
                If Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                    Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                    Dim dtpvdb As DataTable
                    dtpvdb = Session("DT_PVDebitledger" + hidGID.Value)
                    If hidSupplierID.Value <> "" Then
                        If dtpvdb.Rows(0)("LedgerId") = 0 Then
                            dtpvdb.Rows.Clear()
                        End If                           ' 
                        Dim drtdsdb As DataRow = dtpvdb.NewRow()
                        If Not dssupplier Is Nothing Then

                            drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                        Else
                            drtdsdb("LedgerId") = hidSupplierID.Value
                            drtdsdb("RequiresBR") = HidSupplierBR.Value
                        End If
                        ' drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                        drtdsdb("Ledgers") = hidSupplierName.Value
                        drtdsdb("Amount") = 0
                        drtdsdb("ACType_id") = 2
                        drtdsdb("ICURRENT_AMD") = "I"
                        ' drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                        dtpvdb.Rows.Add(drtdsdb)
                        dtpvdb.AcceptChanges()
                    End If
                    Session("DT_PVDebitledger" + hidGID.Value) = dtpvdb

                    Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
                    PnlPVLinklbl.CssClass = "viscol"
                End If
            End If

        Else
            If DDlType.SelectedValue <> 1 Then
                pnlsupplier.CssClass = "hiddencol"
                '  Pnlgstno.CssClass = "hiddencol"
                lblGSTno.CssClass = "hiddencol"
                txtGSTNO.CssClass = "hiddencol"
                txtGSTNO.Text = ""
                usrctrlSupplier.UsrCtrlText = ""
                usrctrlSupplier.UsrCtrlValue = ""
                hidSupplierID.Value = ""
                hidSupplierName.Value = ""
                usrctrlSupplier.UsrCtrl_AcceptChanges()
                txtPaynarr.Text = ""
                txtTDSnarr.Text = ""
                '  Session("Supplier") = Nothing
                PnlPVLinklbl.CssClass = "hiddencol"

            End If
            If DDlGST.SelectedValue = 2 Then
                lblGSTno.CssClass = "hiddencol"
                txtGSTNO.CssClass = "hiddencol"
                txtGSTNO.Text = ""
            End If
            If DDlTds.SelectedValue <> 1 Then
                pnltds.CssClass = "hiddencol"
            End If

            If hidid.Value > 0 Then
                If Not Session("DT_Creditledger" + hidGID.Value) Is Nothing Then
                    If DDlType.SelectedValue <> 1 Then
                        Dim DtBillCredit As DataTable
                        DtBillCredit = Session("DT_Creditledger" + hidGID.Value)
                        For i As Integer = 0 To DtBillCredit.Rows.Count - 1
                            If DtBillCredit.Rows(i)("LedgerId") > 0 Then
                                DtBillCredit.Rows(i)("ICURRENT_AMD") = "d"
                                '  Session("DT_Creditledger" + hidGID.Value) = DtBillCredit
                            End If
                        Next
                        Dim row As DataRow = DtBillCredit.NewRow()

                        row("LedgerId") = 0          ' or "" or DBNull.Value
                        row("Ledgers") = ""
                        row("Amount") = "0"
                        row("ACType_id") = 1
                        row("ICURRENT_AMD") = "I"
                        row("RequiresBR") = 0
                        DtBillCredit.Rows.Add(row)
                        DtBillCredit.AcceptChanges()
                        Session("DT_Creditledger" + hidGID.Value) = DtBillCredit
                    End If
                End If

                If Not Session("DT_PVCreditledger" + hidGID.Value) Is Nothing Then
                    Dim dtpvd As DataTable
                    dtpvd = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtpvd.Rows.Count - 1
                        If dtpvd.Rows(i)("LedgerId") > 0 Then
                            dtpvd.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_PVCreditledger" + hidGID.Value) = dtpvd

                        End If
                    Next
                End If
                If Not Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                    Dim dtpvd As DataTable
                    dtpvd = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtpvd.Rows.Count - 1
                        If dtpvd.Rows(i)("LedgerId") > 0 Then
                            dtpvd.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_PVDebitledger" + hidGID.Value) = dtpvd

                        End If
                    Next
                End If


                If Not Session("DT_TDSCreditledger" + hidGID.Value) Is Nothing Then
                    Dim dtTDSC As DataTable
                    dtTDSC = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtTDSC.Rows.Count - 1
                        If dtTDSC.Rows(i)("LedgerId") > 0 Then
                            dtTDSC.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_TDSCreditledger" + hidGID.Value) = dtTDSC

                        End If
                    Next
                End If
                If Not Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                    Dim dtTDSD As DataTable
                    dtTDSD = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtTDSD.Rows.Count - 1
                        If dtTDSD.Rows(i)("LedgerId") > 0 Then
                            dtTDSD.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_TDSDebitledger" + hidGID.Value) = dtTDSD
                        End If
                    Next
                End If
            Else
                If DDlType.SelectedValue <> 1 Then
                    Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
                End If

            End If


            'If DDlType.SelectedValue = 2 Or DDlType.SelectedValue = "-1" Then
            '    '   Pnlgstno.CssClass = "hiddencol"
            '    lblGSTno.CssClass = "hiddencol"
            '    txtGSTNO.CssClass = "hiddencol"
            'End If
        End If
        DDlGST.Focus()
        upnlhid.Update()
        DataBinder()
        UpdatePanel1.Update()
    End Sub

    Protected Sub ddlVochClass_SelectedIndexChanged(sender As Object, e As EventArgs)
        '  If hidSupplierID.Value = "" Then
        cboVoucherType.SelectedValue = -1
        '  txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        txtnar.Text = ""
        txtRef.Text = ""
        hidPVCreditAmt.Value = ""
        hidPVdebitAmt.Value = ""
        hidTDSCreditAmt.Value = ""
        hidTDSdebitAmt.Value = ""
        hidCreditAmt.Value = ""
        hiddebitAmt.Value = ""
        DDlGST.SelectedValue = -1
        DDlGST.Enabled = True
        DDlTds.SelectedValue = -1
        DDlTds.Enabled = True
        DDlType.SelectedValue = -1
        DDlType.Enabled = True
        cboTemplate.SelectedValue = -1
        gvwCredit.DataSource = CreateLedgerTable()
        gvwCredit.DataBind()

        gvwDebit.DataSource = CreateLedgerTable()
        gvwDebit.DataBind()
        cboTemplate.SelectedValue = -1
        '  ddlVochClass.SelectedValue = -1
        txtGSTNO.Text = ""
        usrctrlSupplier.UsrCtrlText = ""
        usrctrlSupplier.UsrCtrlValue = ""
        usrctrlSupplier.UsrCtrl_AcceptChanges()

        hidSupplierID.Value = ""
        hidSupplierName.Value = ""
        Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
        Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
        Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
        Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
        Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
        Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()


        gvwCredit.DataSource = CreateLedgerTable()
        gvwCredit.DataBind()
        gvwDebit.DataSource = CreateLedgerTable()
        gvwDebit.DataBind()

        gvPVCredit.DataSource = CreateLedgerTable()
        gvPVCredit.DataBind()
        gvPVdebit.DataSource = CreateLedgerTable()
        gvPVdebit.DataBind()

        gvwTDSCredit.DataSource = CreateLedgerTable()
        gvwTDSCredit.DataBind()
        gvwTDSdebit.DataSource = CreateLedgerTable()
        gvwTDSdebit.DataBind()



        '  pnlfields.CssClass = "hiddencol"
        ' pnlsupplier.CssClass = "hiddencol"
        PnlPVLinklbl.CssClass = "hiddencol"
        pnltds.CssClass = "hiddencol"
        If ddlVochClass.SelectedValue = 1 Or ddlVochClass.SelectedValue = -1 Then
            pnlfields.CssClass = "hiddencol"
            pnlsupplier.CssClass = "hiddencol"
            PnlPVLinklbl.CssClass = "hiddencol"
            pnltds.CssClass = "hiddencol"
        Else
            pnlfields.CssClass = "viscol"
        End If
        DataBinder()
        UpdatePaneldate.Update()

        UpdatePanel1.Update()
        ddlVochClass.Focus()
        '   End If
    End Sub

    Protected Sub ddlVochClass_TextChanged(sender As Object, e As EventArgs)

    End Sub

    '   Protected Sub hidSupplierclear_ValueChanged(sender As Object, e As EventArgs) Handles hidSupplierclear.ValueChanged
    Private Sub SupplierClear()
        '    ScriptManager.RegisterStartupScript( Me,Me.GetType(), "BindPdfOnce","bindPdfOnce('" & hidFiledata.Value & "');",True)
        hidPVCreditAmt.Value = ""
        hidPVdebitAmt.Value = ""
        hidTDSCreditAmt.Value = ""
        hidTDSdebitAmt.Value = ""


        If cboTemplate.SelectedValue = "-1" Or cboTemplate.SelectedValue = "" Then
            hidCreditAmt.Value = ""
            hiddebitAmt.Value = ""
            If Session("DT_Creditledger" + hidGID.Value) Is Nothing Then
                Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
            Else
                Dim dtcr As DataTable = Session("DT_Creditledger" + hidGID.Value)
                hidCreditAmt.Value = dtcr.AsEnumerable().Sum(Function(r) If(r.IsNull("Amount"), 0D, Convert.ToDecimal(r("Amount"))))
            End If
            If Session("DT_Debitledger" + hidGID.Value) Is Nothing Then
                Session("DT_Debitledger" + hidGID.Value) = CreateLedgerTable()
            End If

            If Session("DT_PVCreditledger" + hidGID.Value) Is Nothing Then
                Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
            End If
            '    BindGrid()
        End If
        BindGrid()
        BindDebitGrid()
        BindPVcreditGrid()
        If ddlVochClass.SelectedValue <> 1 Then
            '   Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()

            If Not Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                Dim dtpvd As DataTable
                dtpvd = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                For i As Integer = 0 To dtpvd.Rows.Count - 1
                    If dtpvd.Rows(i)("LedgerId") > 0 Then
                        dtpvd.Rows(i)("ICURRENT_AMD") = "d"
                        Session("DT_PVDebitledger" + hidGID.Value) = dtpvd

                    End If
                Next
            Else
                Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
            End If

            If Not Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                Dim dtTDSD As DataTable

                dtTDSD = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                For i As Integer = 0 To dtTDSD.Rows.Count - 1
                    If dtTDSD.Rows(i)("LedgerId") > 0 Then
                        dtTDSD.Rows(i)("ICURRENT_AMD") = "d"
                        Session("DT_TDSDebitledger" + hidGID.Value) = dtTDSD

                    End If
                Next
            Else
                Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
            End If

            If Not Session("DT_TDSCreditledger" + hidGID.Value) Is Nothing Then
                Dim dtTDSC As DataTable
                dtTDSC = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                For i As Integer = 0 To dtTDSC.Rows.Count - 1
                    If dtTDSC.Rows(i)("LedgerId") > 0 Then
                        dtTDSC.Rows(i)("ICURRENT_AMD") = "d"
                        Session("DT_TDSCreditledger" + hidGID.Value) = dtTDSC

                    End If
                Next
            Else
                Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
            End If
            ' Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
            '  Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
            If DDlTds.SelectedValue = 1 Then
                If Not Session("DT_TDSCreditledger" + hidGID.Value) Is Nothing Then
                    Dim dtTDSCd As DataTable

                    dtTDSCd = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtTDSCd.Rows.Count - 1
                        If dtTDSCd.Rows(i)("LedgerId") > 0 Then
                            dtTDSCd.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_TDSCreditledger" + hidGID.Value) = dtTDSCd

                        End If
                    Next
                    '  Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()

                Else
                    Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
                End If
                TDSCreditBind()


                If Not Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                    Dim dtTDSDs As DataTable
                    dtTDSDs = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtTDSDs.Rows.Count - 1
                        If dtTDSDs.Rows(i)("LedgerId") > 0 Then
                            dtTDSDs.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_TDSDebitledger" + hidGID.Value) = dtTDSDs
                        End If
                    Next
                Else
                    Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                End If

                '  Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                BindTDSDebitGrid()
                pnltds.CssClass = "hiddencol"

            End If


            If DDlGST.SelectedValue = 1 And DDlType.SelectedValue = 2 Then

                If Not Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                    Dim dtpvds As DataTable
                    dtpvds = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                    For i As Integer = 0 To dtpvds.Rows.Count - 1
                        If dtpvds.Rows(i)("LedgerId") > 0 Then
                            dtpvds.Rows(i)("ICURRENT_AMD") = "d"
                            Session("DT_PVDebitledger" + hidGID.Value) = dtpvds
                        End If
                    Next
                Else
                    Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                End If

                '  Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                BindPVDebitGrid()
                PnlPVLinklbl.CssClass = "hiddencol"


            End If
            btnnew.Value = "New"
            DDlTds.Enabled = True
            DDlGST.Enabled = True
            DDlType.Enabled = True
        Else
            pnlfields.CssClass = "hiddencol"
        End If
        UpdatePanel1.Update()
    End Sub

    Protected Sub DDlType_SelectedIndexChanged(sender As Object, e As EventArgs)
        If DDlType.SelectedValue = 1 Then
            If DDlGST.SelectedValue = 2 Then
                hidSupplierID.Value = ""
                hidSupplierName.Value = ""
                usrctrlSupplier.UsrCtrlText = ""
                usrctrlSupplier.UsrCtrlValue = ""
                usrctrlSupplier.UsrCtrl_AcceptChanges()
                Session("Supplier") = Nothing
            End If
            pnlsupplier.CssClass = "viscol"
            pnlsupplier.Visible = True
        Else
            If DDlGST.SelectedValue = 2 Then
                pnlsupplier.CssClass = "hiddencol"
                hidSupplierID.Value = ""
                hidSupplierName.Value = ""
                usrctrlSupplier.UsrCtrlText = ""
                usrctrlSupplier.UsrCtrlValue = ""
                usrctrlSupplier.UsrCtrl_AcceptChanges()
                Session("Supplier") = Nothing
                Dim dt As New DataTable
                dt = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                '   dt.Rows.RemoveAt(e.RowIndex)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        If dt.Rows.Count > 0 Then
                            For i As Integer = 0 To dt.Rows.Count - 1
                                dt.Rows(i)("ICURRENT_AMD") = "d"
                            Next
                        End If
                        dt.AcceptChanges()
                    End If
                End If
                Session("DT_TDSCreditledger" + hidGID.Value) = dt

                Dim dtDebit As New DataTable
                dtDebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                '   dt.Rows.RemoveAt(e.RowIndex)
                If Not dtDebit Is Nothing Then
                    If dtDebit.Rows.Count > 0 Then
                        If dtDebit.Rows.Count > 0 Then
                            For i As Integer = 0 To dtDebit.Rows.Count - 1
                                dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                            Next
                        End If
                        dtDebit.AcceptChanges()
                    End If
                End If
                Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                pnltds.CssClass = "hiddencol"
            End If

        End If
        Dim dssupplier As New DataSet
        dssupplier = Session("Supplier")
        If pnlsupplier.CssClass = "viscol" Then
            If DDlType.SelectedValue = 2 Then
                PnlPVLinklbl.CssClass = "viscol"
                If hidid.Value = 0 Then
                    Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()


                    '-----Debit----
                    Dim DTDBPV As New DataTable
                    DTDBPV = Session("DT_PVDebitledger" + hidGID.Value)
                    '   DTDBPV = Session("DT_TDSDebitledger" + hidGID.Value)
                    If hidSupplierID.Value <> "" Then
                        If DTDBPV.Rows(0)("LedgerId") = 0 Then
                            DTDBPV.Rows.Clear()
                        End If                           ' 
                        Dim drtdsdb As DataRow = DTDBPV.NewRow()
                        If Not dssupplier Is Nothing Then

                            drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                        Else
                            drtdsdb("LedgerId") = hidSupplierID.Value
                            drtdsdb("RequiresBR") = HidSupplierBR.Value
                        End If
                        drtdsdb("Ledgers") = hidSupplierName.Value
                        drtdsdb("Amount") = 0
                        drtdsdb("ACType_id") = 2
                        drtdsdb("ICURRENT_AMD") = "I"
                        DTDBPV.Rows.Add(drtdsdb)
                        DTDBPV.AcceptChanges()
                    End If
                    Session("DT_PVDebitledger" + hidGID.Value) = DTDBPV
                    '-----Debit----
                    ' Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
                Else
                    Dim dt As New DataTable
                    Dim dtPvcr As New DataTable
                    dt = CreateLedgerTable()
                    dtPvcr = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
                    '   dt.Rows.RemoveAt(e.RowIndex)
                    If Not dtPvcr Is Nothing Then
                        If dtPvcr.Rows.Count >= 1 Then
                            If dtPvcr.Rows.Count > 0 Then
                                For i As Integer = 0 To dtPvcr.Rows.Count - 1
                                    dtPvcr.Rows(i)("ICURRENT_AMD") = "d"
                                Next
                            End If
                            dtPvcr.AcceptChanges()
                        End If
                        Dim drtdsdb As DataRow = dtPvcr.NewRow()
                        drtdsdb("LedgerId") = 0
                        drtdsdb("Ledgers") = ""
                        drtdsdb("Amount") = 0
                        drtdsdb("ACType_id") = 1
                        drtdsdb("ICURRENT_AMD") = "I"
                        drtdsdb("RequiresBR") = 0
                        dtPvcr.Rows.Add(drtdsdb)
                        dtPvcr.AcceptChanges()
                        Dim dtFinal As DataTable = dtPvcr.Copy()
                        '   dtFinal.Merge(dt)
                        Session("DT_PVCreditledger" + hidGID.Value) = dtFinal
                    Else
                        Session("DT_PVCreditledger" + hidGID.Value) = dt
                    End If



                    Dim dtdb As New DataTable
                    dtdb = CreateLedgerTable()
                    Dim dtDebit As New DataTable
                    dtDebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                    '   dt.Rows.RemoveAt(e.RowIndex)
                    If Not dtDebit Is Nothing Then
                        If dtDebit.Rows.Count > 0 Then
                            If dtDebit.Rows.Count > 0 Then
                                For i As Integer = 0 To dtDebit.Rows.Count - 1
                                    dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                                Next
                            End If
                            dtDebit.AcceptChanges()
                        End If

                        If hidSupplierID.Value <> "" Then
                            If dtDebit.Rows(0)("LedgerId") = 0 Then
                                dtDebit.Rows.Clear()
                            End If                           ' 
                            Dim drtdsdb As DataRow = dtDebit.NewRow()
                            If Not dssupplier Is Nothing Then

                                drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                                drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            Else
                                drtdsdb("LedgerId") = hidSupplierID.Value
                                drtdsdb("RequiresBR") = HidSupplierBR.Value
                            End If
                            'drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("Ledgers") = hidSupplierName.Value
                            drtdsdb("Amount") = 0
                            drtdsdb("ACType_id") = 2
                            drtdsdb("ICURRENT_AMD") = "I"
                            ' drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            dtDebit.Rows.Add(drtdsdb)
                            dtDebit.AcceptChanges()
                        End If
                        Session("DT_PVDebitledger" + hidGID.Value) = dtDebit
                    Else

                        If hidSupplierID.Value <> "" Then
                            If dtdb.Rows(0)("LedgerId") = 0 Then
                                dtdb.Rows.Clear()
                            End If                           ' 
                            Dim drtdsdb As DataRow = dtdb.NewRow()
                            If Not dssupplier Is Nothing Then

                                drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                                drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            Else
                                drtdsdb("LedgerId") = hidSupplierID.Value
                                drtdsdb("RequiresBR") = HidSupplierBR.Value
                            End If
                            ' drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("Ledgers") = hidSupplierName.Value
                            drtdsdb("Amount") = 0
                            drtdsdb("ACType_id") = 2
                            drtdsdb("ICURRENT_AMD") = "I"
                            '  drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            dtdb.Rows.Add(drtdsdb)
                            dtdb.AcceptChanges()
                        End If
                        Session("DT_PVDebitledger" + hidGID.Value) = dtdb

                    End If

                End If
            Else
                PnlPVLinklbl.CssClass = "hiddencol"
                If hidid.Value = 0 Then
                    Session("DT_PVDebitledger" + hidGID.Value) = CreateLedgerTable()
                    Session("DT_PVCreditledger" + hidGID.Value) = CreateLedgerTable()
                Else
                    Dim dt As New DataTable
                    dt = CType(Session("DT_PVCreditledger" + hidGID.Value), DataTable)
                    '   dt.Rows.RemoveAt(e.RowIndex)
                    If Not dt Is Nothing Then
                        If dt.Rows.Count > 0 Then
                            If dt.Rows.Count > 0 Then
                                For i As Integer = 0 To dt.Rows.Count - 1
                                    dt.Rows(i)("ICURRENT_AMD") = "d"
                                Next
                            End If
                            dt.AcceptChanges()
                        End If
                    End If
                    Session("DT_PVCreditledger" + hidGID.Value) = dt

                    Dim dtDebit As New DataTable
                    dtDebit = CType(Session("DT_PVDebitledger" + hidGID.Value), DataTable)
                    '   dt.Rows.RemoveAt(e.RowIndex)
                    If Not dtDebit Is Nothing Then
                        If dtDebit.Rows.Count > 0 Then
                            If dtDebit.Rows.Count > 0 Then
                                For i As Integer = 0 To dtDebit.Rows.Count - 1
                                    dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                                Next
                            End If
                            dtDebit.AcceptChanges()
                        End If
                    End If
                    Session("DT_PVDebitledger" + hidGID.Value) = dtDebit
                End If
            End If
        Else
            If hidid.Value > 0 Then
                If Not Session("DT_Creditledger" + hidGID.Value) Is Nothing Then
                    If DDlType.SelectedValue <> 1 Then
                        Dim DtBillCredit As DataTable
                        DtBillCredit = Session("DT_Creditledger" + hidGID.Value)
                        For i As Integer = 0 To DtBillCredit.Rows.Count - 1
                            If DtBillCredit.Rows(i)("LedgerId") > 0 Then
                                DtBillCredit.Rows(i)("ICURRENT_AMD") = "d"
                                '  Session("DT_Creditledger" + hidGID.Value) = DtBillCredit
                            End If
                        Next
                        Dim row As DataRow = DtBillCredit.NewRow()
                        If Not dssupplier Is Nothing Then

                            row("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")       ' or "" or DBNull.Value
                            row("Ledgers") = hidSupplierName.Value
                            row("Amount") = "0"
                            row("ACType_id") = 1
                            row("ICURRENT_AMD") = "I"
                            row("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            DtBillCredit.Rows.Add(row)
                            DtBillCredit.AcceptChanges()
                        Else
                            row("LedgerId") = 0      ' or "" or DBNull.Value
                            row("Ledgers") = ""
                            row("Amount") = "0"
                            row("ACType_id") = 1
                            row("ICURRENT_AMD") = "I"
                            row("RequiresBR") = 0
                            DtBillCredit.Rows.Add(row)
                            DtBillCredit.AcceptChanges()
                        End If
                        Session("DT_Creditledger" + hidGID.Value) = DtBillCredit
                    End If

                End If


                Dim dt As New DataTable
                dt = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                '   dt.Rows.RemoveAt(e.RowIndex)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        If dt.Rows.Count > 0 Then
                            For i As Integer = 0 To dt.Rows.Count - 1
                                dt.Rows(i)("ICURRENT_AMD") = "d"
                            Next
                        End If
                        dt.AcceptChanges()
                    End If
                End If
                Session("DT_TDSCreditledger" + hidGID.Value) = dt

                Dim dtDebit As New DataTable
                dtDebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                '   dt.Rows.RemoveAt(e.RowIndex)
                If Not dtDebit Is Nothing Then
                    If dtDebit.Rows.Count > 0 Then
                        If dtDebit.Rows.Count > 0 Then
                            For i As Integer = 0 To dtDebit.Rows.Count - 1
                                dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                            Next
                        End If
                        dtDebit.AcceptChanges()
                    End If
                End If
                Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                pnltds.CssClass = "hiddencol"

            Else
                Session("DT_Creditledger" + hidGID.Value) = CreateLedgerTable()
            End If
            End If
            DataBinder()
        DDlType.Focus()
        upnlhid.Update()
            UpdatePanel1.Update()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            '   Exit Sub
            Dim ds As DataSet
            Dim StrParam As String = ""
            Dim VoucherId As String = ""
            Dim ChkResult As String = ""
            Dim VouType() As String = cboVoucherType.SelectedValue.Split(":")
            Dim Checkvalidledger = ""
            Dim dtcr As New DataTable
            dtcr = Session("DT_Creditledger" + hidGID.Value)
            Dim dtdb As New DataTable
            dtdb = Session("DT_Debitledger" + hidGID.Value)
            Dim dtPvcr As New DataTable
            dtPvcr = Session("DT_PVCreditledger" + hidGID.Value)
            Dim dtPVdb As New DataTable
            dtPVdb = Session("DT_PVDebitledger" + hidGID.Value)
            Dim dtTDScr As New DataTable
            dtTDScr = Session("DT_TDSCreditledger" + hidGID.Value)
            Dim dtTDSdb As New DataTable
            dtTDSdb = Session("DT_TDSDebitledger" + hidGID.Value)
            ' Exit Sub
            Dim Duplication As String = ""
            If Not dtcr Is Nothing And Not dtdb Is Nothing Then
                If dtcr.Rows.Count > 0 And dtdb.Rows.Count > 0 Then

                    Dim commonLedgerIds = (From cr In dtcr.AsEnumerable()
                                            Where cr.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                                cr.Field(Of String)("ICURRENT_AMD") = "I"
                                          Join db In dtdb.AsEnumerable()
                                             On cr.Field(Of Integer)("LedgerId") Equals db.Field(Of Integer)("LedgerId")
                                          Where db.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                                db.Field(Of String)("ICURRENT_AMD") = "I"
                                         Select cr.Field(Of Integer)("LedgerId")).Distinct().ToList()

                    Dim hasDuplicate As Boolean = commonLedgerIds.Any()
                    If hasDuplicate = True Then
                        Duplication = " Ledger duplication found in Credit and debit Grids" + "<br>" + "<br>"
                    End If


                End If
            End If
            If Not dtPvcr Is Nothing And Not dtPVdb Is Nothing Then
                If dtPvcr.Rows.Count > 0 And dtPVdb.Rows.Count > 0 Then

                    Dim commonLedgerIds = (From cr In dtPvcr.AsEnumerable()
                                            Where cr.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                                  cr.Field(Of String)("ICURRENT_AMD") = "I"
                                             Join db In dtPVdb.AsEnumerable()
                                               On cr.Field(Of Integer)("LedgerId") Equals db.Field(Of Integer)("LedgerId")
                                            Where db.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                                  db.Field(Of String)("ICURRENT_AMD") = "I"
                                            Select cr.Field(Of Integer)("LedgerId")).Distinct().ToList()

                    Dim hasDuplicatePV As Boolean = commonLedgerIds.Any()

                    If hasDuplicatePV = True Then
                        Duplication += " Ledger duplication found in Credit and debit of Payment voucher Grids"
                    End If

                End If
            End If
            If Duplication <> "" Then
                lblmsg.Text = Duplication
                DataBinder()
                Exit Sub

            End If

            If Not dtcr Is Nothing And Not dtdb Is Nothing Then
                Dim Credit As New DataTable
                Dim Debit As New DataTable

                Dim rows() As DataRow = dtcr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If rows.Length > 0 Then
                    Credit = rows.CopyToDataTable()
                End If

                Dim Drows() As DataRow = dtdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If Drows.Length > 0 Then
                    Debit = Drows.CopyToDataTable()
                End If

                Dim dtFinal As DataTable = Credit.Copy()
                dtFinal.Merge(Debit)

                If dtFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtFinal.Rows.Count - 1
                        If i <> dtFinal.Rows.Count - 1 Then
                            ledgers += dtFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtFinal.Rows(i)("Ledgers")
                        End If
                    Next
                    Checkvalidledger = "Bill Voucher has More than one Bill Reference ledger - " + ledgers + "<br>" + "<br>"
                End If

            End If

            If Not dtPvcr Is Nothing And Not dtPVdb Is Nothing Then
                Dim PVCredit As New DataTable
                Dim PVDebit As New DataTable

                Dim PVrows() As DataRow = dtPvcr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If PVrows.Length > 0 Then
                    PVCredit = PVrows.CopyToDataTable()
                End If

                Dim PVDrows() As DataRow = dtPVdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If PVDrows.Length > 0 Then
                    PVDebit = PVDrows.CopyToDataTable()
                End If

                Dim dtPVFinal As DataTable = PVCredit.Copy()
                dtPVFinal.Merge(PVDebit)

                If dtPVFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtPVFinal.Rows.Count - 1
                        If i <> dtPVFinal.Rows.Count - 1 Then
                            ledgers += dtPVFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtPVFinal.Rows(i)("Ledgers")
                        End If
                    Next
                    Checkvalidledger += "Payment Voucher has More than one Bill Reference ledger " + ledgers + "<br>" + "<br>"
                End If
            End If

            If Not dtTDScr Is Nothing And Not dtTDSdb Is Nothing Then
                Dim TDSCredit As New DataTable
                Dim TDSDebit As New DataTable

                Dim TDSrows() As DataRow = dtTDScr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If TDSrows.Length > 0 Then
                    TDSCredit = TDSrows.CopyToDataTable()
                End If

                Dim TDSDrows() As DataRow = dtTDSdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If TDSDrows.Length > 0 Then
                    TDSDebit = TDSDrows.CopyToDataTable()
                End If

                Dim dtTDSFinal As DataTable = TDSCredit.Copy()
                dtTDSFinal.Merge(TDSDebit)

                If dtTDSFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtTDSFinal.Rows.Count - 1
                        If i <> dtTDSFinal.Rows.Count - 1 Then
                            ledgers += dtTDSFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtTDSFinal.Rows(i)("Ledgers")
                        End If
                    Next
                    Checkvalidledger += "TDS Payable Voucher has More than one Bill Reference ledger " + ledgers + "<br>" + "<br>"
                End If
            End If

            '  Exit Sub
            If Not dtcr Is Nothing Then
                If dtcr.Rows.Count > 0 Then
                    Dim creditledger As String = ValidLedger(VouType(0), dtcr, 1)
                    If creditledger <> "" Then
                        Checkvalidledger += "In Credit Grid The Ledger  - " + creditledger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If

            If Not dtdb Is Nothing Then
                If dtdb.Rows.Count > 0 Then
                    Dim DebitLedger As String = ValidLedger(VouType(0), dtdb, 2)

                    If DebitLedger <> "" Then
                        Checkvalidledger += "In Debit Grid The Ledger  - " + DebitLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If
            If Not dtPvcr Is Nothing Then
                If dtPvcr.Rows.Count > 0 Then
                    'Dim CreditPVLedger As String = ValidLedger(hidPaymentvouchertypeid.Value, dtPvcr, 1)

                    'If CreditPVLedger <> "" Then
                    '    Checkvalidledger += "In Payment Credit Grid The Ledger -  " + CreditPVLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    'End If
                End If
            End If
            If Not dtPVdb Is Nothing Then
                If dtPVdb.Rows.Count > 0 Then
                    Dim DebitPVLedger As String = ValidLedger(hidPaymentvouchertypeid.Value, dtPVdb, 2)

                    If DebitPVLedger <> "" Then
                        Checkvalidledger += "In Payment Debit Grid The Ledger  - " + DebitPVLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If
            If Not dtTDScr Is Nothing Then
                If dtTDScr.Rows.Count > 0 Then
                    Dim CreditTDSLedger As String = ValidLedger(hidtdspayabletypeid.Value, dtTDScr, 1)

                    If CreditTDSLedger <> "" Then
                        Checkvalidledger += "In TDS Credit Grid The Ledger - " + CreditTDSLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If


                    '  Checkvalidledger += ValidLedger(hidtdspayabletypeid.Value, dtTDScr, 1)
                End If
            End If
            If Not dtTDSdb Is Nothing Then
                If dtTDSdb.Rows.Count > 0 Then
                    Dim DebitTDSLedger As String = ValidLedger(hidtdspayabletypeid.Value, dtTDSdb, 2)

                    If DebitTDSLedger <> "" Then
                        Checkvalidledger += "In TDS Debit Grid The Ledger - " + DebitTDSLedger + " did not match Voucher Type" + "<BR>"
                    End If

                    ' Checkvalidledger += ValidLedger(hidtdspayabletypeid.Value, dtTDSdb, 2)
                End If
            End If

            If Checkvalidledger <> "" Then

                lblmsg.Text = Checkvalidledger
                DataBinder()
                Exit Sub
            End If


            StrParam = dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            StrParam &= dbac.fn_concat("VoucherClassificationId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(ddlVochClass.SelectedValue), 1)
            StrParam &= dbac.fn_concat("VoucherClassification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ddlVochClass.SelectedItem.Text, 1)
            StrParam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BRanchID"), 1)
            StrParam &= dbac.fn_concat("GST", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlGST.SelectedValue), 1)
            StrParam &= dbac.fn_concat("TDS", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlTds.SelectedValue), 1)

            StrParam &= dbac.fn_concat("TypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlType.SelectedValue), 1)
            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DDlType.SelectedItem.Text, 1)
            If hidSupplierID.Value <> "" Then
                StrParam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidSupplierID.Value), 1)
            Else
                StrParam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Nothing, 1)

            End If
            StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(VouType(0)), 1)
            StrParam &= dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, If(String.IsNullOrEmpty(cboTemplate.SelectedValue), Nothing, CInt(cboTemplate.SelectedValue)), 1)
            StrParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            StrParam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRef.Text, 1)
            StrParam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtnar.Text, 1)
            StrParam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtGSTNO.Text, 1)
            StrParam &= dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HidFileId.Value), 1)
            StrParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
            StrParam &= dbac.fn_concat("PayNarration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPaynarr.Text, 1)
            StrParam &= dbac.fn_concat("TDSNarration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtTDSnarr.Text, 0)



            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            VoucherId = dbac.fn_sp_ExecuteScalar("USP_IU_500130_TmVoucherUploads", StrParam)

            StrParam = ""
            Dim strResult As String = ""
            If ddlVochClass.SelectedValue <> "1" Then



                If dtcr.Rows.Count > 0 Then

                    For i As Integer = 0 To dtcr.Rows.Count - 1
                        If dtcr.Rows(i)("ICURRENT_AMD") = "I" Then
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                            StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(VoucherId), 1)
                            StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtcr.Rows(i)("LedgerId")), 1)
                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtcr.Rows(i)("Amount"), 1)
                            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500131_TxVoucherUploads_New", StrParam)
                        End If
                    Next


                End If

                If dtdb.Rows.Count > 0 Then
                    For i As Integer = 0 To dtdb.Rows.Count - 1
                        If dtdb.Rows(i)("ICURRENT_AMD") = "I" Then
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                            StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                            StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtdb.Rows(i)("LedgerId"), 1)
                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtdb.Rows(i)("Amount"), 1)
                            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500131_TxVoucherUploads_New", StrParam)
                        End If
                    Next
                End If


                If PnlPVLinklbl.CssClass = "viscol" Then

                    If dtPvcr.Rows.Count > 0 Then
                        For i As Integer = 0 To dtPvcr.Rows.Count - 1
                            If dtPvcr.Rows(i)("ICURRENT_AMD") = "I" Then
                                StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                                StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtPvcr.Rows(i)("LedgerId"), 1)
                                StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtPvcr.Rows(i)("Amount"), 1)
                                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500132_TxVoucherUploads_PaymentVoucher", StrParam)
                            End If
                        Next
                    End If



                    If dtPVdb.Rows.Count > 0 Then
                        For i As Integer = 0 To dtPVdb.Rows.Count - 1
                            If dtPVdb.Rows(i)("ICURRENT_AMD") = "I" Then
                                StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                                StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtPVdb.Rows(i)("LedgerId"), 1)
                                StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtPVdb.Rows(i)("Amount"), 1)
                                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500132_TxVoucherUploads_PaymentVoucher", StrParam)
                            End If
                        Next
                    End If

                End If


                If pnltds.CssClass = "viscol" Then

                    If dtTDScr.Rows.Count > 0 Then
                        For i As Integer = 0 To dtTDScr.Rows.Count - 1
                            If dtTDScr.Rows(i)("ICURRENT_AMD") = "I" Then
                                StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                                StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtTDScr.Rows(i)("LedgerId"), 1)
                                StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtTDScr.Rows(i)("Amount"), 1)
                                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500133_TxVoucherUploads_TDSPayable", StrParam)
                            End If
                        Next
                    End If



                    If dtTDSdb.Rows.Count > 0 Then
                        For i As Integer = 0 To dtTDSdb.Rows.Count - 1
                            If dtTDSdb.Rows(i)("ICURRENT_AMD") = "I" Then
                                StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                                StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtTDSdb.Rows(i)("LedgerId"), 1)
                                StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtTDSdb.Rows(i)("Amount"), 1)
                                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                                strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500133_TxVoucherUploads_TDSPayable", StrParam)
                            End If
                        Next
                    End If
                End If
            End If
            If strResult = "" Or strResult = Nothing Or VoucherId <> "" Then
                dtimage = Session("image" + hidGID.Value)
                If dtimage.Rows.Count > 0 Then
                    StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtimage.Rows(0)("FileID")), 1)
                    StrParam &= dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                    strResult = dbac.fn_sp_ExecuteScalar("USP_U_UploadedFiles", StrParam)
                End If
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VoucherFiledata, dbac.ModuleId, VoucherId, 1)

                dbac.CommitDBTransaction()
                lblmsg.Text = "Voucher Upload Added Successfully"
                btnAdd.Visible = False
                btnreset.Visible = False
                btnDelete.Visible = False
                DDlGST.Enabled = False
                DDlTds.Enabled = False
                DDlType.Enabled = False
                cboVoucherType.Enabled = False
                cboTemplate.Enabled = False
                ddlVochClass.Enabled = False
                usrctrlSupplier.UsrCtrlEnabled = False
                usrctrlSupplier.UsrCtrl_AcceptChanges()

                DataBinder()
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblmsg.Text = "Error During Insertion"
            DataBinder()
        End Try
        UpdatePanel1.Update()
        DataBinder()
    End Sub

    Protected Sub Btnupdate_Click(sender As Object, e As EventArgs) Handles Btnupdate.Click
        Try

            Dim ds As DataSet
            Dim StrParam As String = ""
            Dim VoucherId As String = ""
            '   Dim strResulttds As String = ""

            Dim dtFinal As DataTable
            Dim dtPVFinal As DataTable
            Dim dttdsFinal As DataTable

            Dim intVoucherID As Int64
            Dim intPayVoucherID As Int64
            Dim intTDSVoucherID As Int64
            Dim ledid As String = hidFA_LedgerType.Value
            '  Exit Sub
            Dim strVoucherID As String = ""
            Dim VouType() As String = cboVoucherType.SelectedValue.Split(":")

            Dim Checkvalidledger As String = ""
            Dim dtcr As New DataTable
            dtcr = Session("DT_Creditledger" + hidGID.Value)
            Dim dtdb As New DataTable
            dtdb = Session("DT_Debitledger" + hidGID.Value)
            Dim dtPvcr As New DataTable
            dtPvcr = Session("DT_PVCreditledger" + hidGID.Value)
            Dim dtPVdb As New DataTable
            dtPVdb = Session("DT_PVDebitledger" + hidGID.Value)
            Dim dtTDScr As New DataTable
            dtTDScr = Session("DT_TDSCreditledger" + hidGID.Value)
            Dim dtTDSdb As New DataTable
            dtTDSdb = Session("DT_TDSDebitledger" + hidGID.Value)
            '  Exit Sub
            Dim Duplication As String = ""
            If Not dtcr Is Nothing And Not dtdb Is Nothing Then
                If dtcr.Rows.Count > 0 And dtdb.Rows.Count > 0 Then

                    Dim commonLedgerIds = (From cr In dtcr.AsEnumerable()
                                            Where cr.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                          cr.Field(Of String)("ICURRENT_AMD") = "I"
                           Join db In dtdb.AsEnumerable()
                           On cr.Field(Of Integer)("LedgerId") Equals db.Field(Of Integer)("LedgerId")
                            Where db.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                          db.Field(Of String)("ICURRENT_AMD") = "I"
                           Select cr.Field(Of Integer)("LedgerId")).Distinct().ToList()

                    Dim hasDuplicate As Boolean = commonLedgerIds.Any()
                    If hasDuplicate = True Then
                        Duplication = " Ledger duplication found in Credit and debit Grids" + "<br>" + "<br>"
                    End If


                End If
            End If
            If Not dtPvcr Is Nothing And Not dtPVdb Is Nothing Then
                If dtPvcr.Rows.Count > 0 And dtPVdb.Rows.Count > 0 Then

                    Dim commonLedgerIds = (From cr In dtPvcr.AsEnumerable()
                                            Where cr.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                          cr.Field(Of String)("ICURRENT_AMD") = "I"
                           Join db In dtPVdb.AsEnumerable()
                           On cr.Field(Of Integer)("LedgerId") Equals db.Field(Of Integer)("LedgerId")
                            Where db.Field(Of Integer)("LedgerId") <> 0 AndAlso
                                          cr.Field(Of String)("ICURRENT_AMD") = "I"
                           Select cr.Field(Of Integer)("LedgerId")).Distinct().ToList()

                    Dim hasDuplicatePV As Boolean = commonLedgerIds.Any()

                    If hasDuplicatePV = True Then
                        Duplication += " Ledger duplication found in Credit and debit of Payment voucher Grids"
                    End If

                End If
            End If
            If Duplication <> "" Then
                lblmsg.Text = Duplication
                lblmsg.Visible = True
                Exit Try

            End If
            If Not dtcr Is Nothing And Not dtdb Is Nothing Then
                Dim Credit As New DataTable
                Dim Debit As New DataTable

                Dim Crows() As DataRow = dtcr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If Crows.Length > 0 Then
                    Credit = Crows.CopyToDataTable()
                End If

                Dim Drows() As DataRow = dtdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If Drows.Length > 0 Then
                    Debit = Drows.CopyToDataTable()
                End If

                Dim dtCDFinal As DataTable = Credit.Copy()
                dtCDFinal.Merge(Debit)

                If dtCDFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtCDFinal.Rows.Count - 1
                        If i <> dtCDFinal.Rows.Count - 1 Then
                            ledgers += dtCDFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtCDFinal.Rows(i)("Ledgers")
                        End If
                    Next

                    Checkvalidledger = "Bill Voucher has More than one Bill Reference ledger " + ledgers + "<br>" + "<br>"
                End If

            End If

            If Not dtPvcr Is Nothing And Not dtPVdb Is Nothing Then
                Dim PVCredit As New DataTable
                Dim PVDebit As New DataTable

                Dim PVrows() As DataRow = dtPvcr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If PVrows.Length > 0 Then
                    PVCredit = PVrows.CopyToDataTable()
                End If

                Dim PVDrows() As DataRow = dtPVdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If PVDrows.Length > 0 Then
                    PVDebit = PVDrows.CopyToDataTable()
                End If

                Dim dtPVBrFinal As DataTable = PVCredit.Copy()
                dtPVBrFinal.Merge(PVDebit)

                If dtPVBrFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtPVBrFinal.Rows.Count - 1
                        If i <> dtPVBrFinal.Rows.Count - 1 Then
                            ledgers += dtPVBrFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtPVBrFinal.Rows(i)("Ledgers")
                        End If
                    Next
                    Checkvalidledger += "Payment Voucher has More than one Bill Reference ledger " + ledgers + "<br>" + "<br>"
                End If

            End If

            If Not dtTDScr Is Nothing And Not dtTDSdb Is Nothing Then
                Dim TDSCredit As New DataTable
                Dim TDSDebit As New DataTable

                Dim TDSrows() As DataRow = dtTDScr.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If TDSrows.Length > 0 Then
                    TDSCredit = TDSrows.CopyToDataTable()
                End If

                Dim TDSDrows() As DataRow = dtTDSdb.Select("ICURRENT_AMD = 'I' And RequiresBR=1")
                If TDSDrows.Length > 0 Then
                    TDSDebit = TDSDrows.CopyToDataTable()
                End If

                Dim dtTDSbrFinal As DataTable = TDSCredit.Copy()
                dtTDSbrFinal.Merge(TDSDebit)

                If dtTDSbrFinal.Rows.Count > 1 Then
                    Dim ledgers As String = ""
                    For i As Integer = 0 To dtTDSbrFinal.Rows.Count - 1
                        If i <> dtTDSbrFinal.Rows.Count - 1 Then
                            ledgers += dtTDSbrFinal.Rows(i)("Ledgers") + " , "
                        Else
                            ledgers += dtTDSbrFinal.Rows(i)("Ledgers")
                        End If
                    Next
                    Checkvalidledger += "TDS Payable Voucher has More than one Bill Reference ledger " + ledgers + "<br>" + "<br>"
                End If
            End If


            If Not dtcr Is Nothing Then
                If dtcr.Rows.Count > 0 Then
                    Dim creditledger As String = ValidLedger(VouType(0), dtcr, 1)
                    If creditledger <> "" Then
                        Checkvalidledger = "In Credit Grid The Ledger  - " + creditledger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If

            If Not dtdb Is Nothing Then
                If dtdb.Rows.Count > 0 Then
                    Dim DebitLedger As String = ValidLedger(VouType(0), dtdb, 2)

                    If DebitLedger <> "" Then
                        Checkvalidledger += "In Debit Grid The Ledger  - " + DebitLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If
            If Not dtPvcr Is Nothing Then
                If dtPvcr.Rows.Count > 0 Then
                    'Dim CreditPVLedger As String = ValidLedger(hidPaymentvouchertypeid.Value, dtPvcr, 1)

                    'If CreditPVLedger <> "" Then
                    '    Checkvalidledger += "In Payment Credit Grid The Ledger -  " + CreditPVLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    'End If
                End If
            End If
            If Not dtPVdb Is Nothing Then
                If dtPVdb.Rows.Count > 0 Then
                    Dim DebitPVLedger As String = ValidLedger(hidPaymentvouchertypeid.Value, dtPVdb, 2)

                    If DebitPVLedger <> "" Then
                        Checkvalidledger += "In Payment Debit Grid The Ledger  - " + DebitPVLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If

                End If
            End If

            If Not dtTDScr Is Nothing Then
                If dtTDScr.Rows.Count > 0 Then
                    Dim CreditTDSLedger As String = ValidLedger(hidtdspayabletypeid.Value, dtTDScr, 1)

                    If CreditTDSLedger <> "" Then
                        Checkvalidledger += "In TDS Credit Grid The Ledger - " + CreditTDSLedger + " did not match Voucher Type" + "<BR>" + "<br>"
                    End If


                    '  Checkvalidledger += ValidLedger(hidtdspayabletypeid.Value, dtTDScr, 1)
                End If
            End If
            If Not dtTDSdb Is Nothing Then
                If dtTDSdb.Rows.Count > 0 Then
                    Dim DebitTDSLedger As String = ValidLedger(hidtdspayabletypeid.Value, dtTDSdb, 2)

                    If DebitTDSLedger <> "" Then
                        Checkvalidledger += "In TDS Debit Grid The Ledger - " + DebitTDSLedger + " did not match Voucher Type" + "<BR>"
                    End If

                    ' Checkvalidledger += ValidLedger(hidtdspayabletypeid.Value, dtTDSdb, 2)
                End If
            End If

            If Checkvalidledger <> "" Then

                lblmsg.Text = Checkvalidledger
                Exit Try
            End If

            StrParam = dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidid.Value), 1)
            StrParam &= dbac.fn_concat("VoucherClassificationId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(ddlVochClass.SelectedValue), 1)
            StrParam &= dbac.fn_concat("VoucherClassification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ddlVochClass.SelectedItem.Text, 1)
            StrParam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BRanchID"), 1)
            StrParam &= dbac.fn_concat("GST", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlGST.SelectedValue), 1)
            StrParam &= dbac.fn_concat("TDS", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlTds.SelectedValue), 1)
            StrParam &= dbac.fn_concat("TypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(DDlType.SelectedValue), 1)
            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DDlType.SelectedItem.Text, 1)
            If hidSupplierID.Value <> "" And pnlsupplier.CssClass = "viscol" Then
                StrParam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidSupplierID.Value), 1)
            Else
                StrParam &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Nothing, 1)

            End If
            StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(VouType(0)), 1)
            StrParam &= dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, If(String.IsNullOrEmpty(cboTemplate.SelectedValue), Nothing, CInt(cboTemplate.SelectedValue)), 1)
            StrParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            StrParam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRef.Text, 1)
            StrParam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtnar.Text, 1)
            StrParam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtGSTNO.Text, 1)
            StrParam &= dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HidFileId.Value), 1)
            StrParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
            StrParam &= dbac.fn_concat("PayNarration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPaynarr.Text, 1)
            StrParam &= dbac.fn_concat("TDSNarration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtTDSnarr.Text, 0)


            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            VoucherId = dbac.fn_sp_ExecuteScalar("USP_IU_500130_TmVoucherUploads", StrParam)


            StrParam = ""

            If ddlVochClass.SelectedValue <> "1" Then

                If dtcr.Rows.Count > 0 Then

                    For i As Integer = 0 To dtcr.Rows.Count - 1
                        If dtcr.Rows(i)("ICURRENT_AMD") = "I" Then
                            Dim value As Integer = 0

                            If dtcr.Columns.Contains("VoucherUploadDetailsID") Then
                                If Not IsDBNull(dtcr.Rows(i)("VoucherUploadDetailsID")) Then
                                    value = dtcr.Rows(i)("VoucherUploadDetailsID")
                                End If
                            End If
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                            StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(VoucherId), 1)
                            StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtcr.Rows(i)("LedgerId")), 1)
                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtcr.Rows(i)("Amount"), 1)
                            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500131_TxVoucherUploads_new", StrParam)
                        ElseIf dtcr.Columns.Contains("VoucherUploadDetailsID") AndAlso dtcr.Rows(i)("ICURRENT_AMD") = "d" Then
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtcr.Rows(i)("VoucherUploadDetailsID")), 0, dtcr.Rows(i)("VoucherUploadDetailsID")), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads", StrParam)
                        End If
                    Next


                End If

                If dtdb.Rows.Count > 0 Then
                    For i As Integer = 0 To dtdb.Rows.Count - 1
                        If dtdb.Rows(i)("ICURRENT_AMD") = "I" Then
                            Dim value As Integer = 0

                            If dtdb.Columns.Contains("VoucherUploadDetailsID") Then
                                If Not IsDBNull(dtdb.Rows(i)("VoucherUploadDetailsID")) Then
                                    value = dtdb.Rows(i)("VoucherUploadDetailsID")
                                End If
                            End If
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                            StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                            StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtdb.Rows(i)("LedgerId"), 1)
                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtdb.Rows(i)("Amount"), 1)
                            StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500131_TxVoucherUploads_new", StrParam)
                        ElseIf dtdb.Columns.Contains("VoucherUploadDetailsID") AndAlso dtdb.Rows(i)("ICURRENT_AMD") = "d" Then
                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtdb.Rows(i)("VoucherUploadDetailsID")), 0, dtdb.Rows(i)("VoucherUploadDetailsID")), 0)
                            strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads", StrParam)
                        End If
                    Next
                End If

                If Not dtPvcr Is Nothing Then
                    If PnlPVLinklbl.CssClass = "viscol" Or dtPvcr.Rows.Count Then

                        If Not dtPvcr Is Nothing AndAlso dtPvcr.Rows.Count > 0 Then
                            For i As Integer = 0 To dtPvcr.Rows.Count - 1
                                If dtPvcr.Rows(i)("ICURRENT_AMD") = "I" And dtPvcr.Rows(i)("LedgerId") <> 0 Then
                                    Dim value As Integer = 0

                                    If dtPvcr.Columns.Contains("VoucherUploadDetailsID") Then
                                        If Not IsDBNull(dtPvcr.Rows(i)("VoucherUploadDetailsID")) Then
                                            value = dtPvcr.Rows(i)("VoucherUploadDetailsID")
                                        End If
                                    End If
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                                    StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                    StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtPvcr.Rows(i)("LedgerId"), 1)
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtPvcr.Rows(i)("Amount"), 1)
                                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500132_TxVoucherUploads_PaymentVoucher", StrParam)
                                ElseIf dtPvcr.Columns.Contains("VoucherUploadDetailsID") AndAlso dtPvcr.Rows(i)("ICURRENT_AMD") = "d" Then
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtPvcr.Rows(i)("VoucherUploadDetailsID")), 0, dtPvcr.Rows(i)("VoucherUploadDetailsID")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_PaymentVoucher", StrParam)
                                End If
                            Next
                        End If



                        If Not dtPVdb Is Nothing AndAlso dtPVdb.Rows.Count > 0 Then
                            For i As Integer = 0 To dtPVdb.Rows.Count - 1

                                If dtPVdb.Rows(i)("ICURRENT_AMD") = "I" And dtPVdb.Rows(i)("LedgerId") <> 0 Then
                                    Dim value As Integer = 0

                                    If dtPVdb.Columns.Contains("VoucherUploadDetailsID") Then
                                        If Not IsDBNull(dtPVdb.Rows(i)("VoucherUploadDetailsID")) Then
                                            value = dtPVdb.Rows(i)("VoucherUploadDetailsID")
                                        End If
                                    End If
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                                    StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                    StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtPVdb.Rows(i)("LedgerId"), 1)
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtPVdb.Rows(i)("Amount"), 1)
                                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500132_TxVoucherUploads_PaymentVoucher", StrParam)
                                ElseIf dtPVdb.Columns.Contains("VoucherUploadDetailsID") AndAlso dtPVdb.Rows(i)("ICURRENT_AMD") = "d" Then
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtPVdb.Rows(i)("VoucherUploadDetailsID")), 0, dtPVdb.Rows(i)("VoucherUploadDetailsID")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_PaymentVoucher", StrParam)
                                End If
                            Next
                        End If
                    End If

                End If

                If Not dtTDScr Is Nothing Then


                    If pnltds.CssClass = "viscol" Or dtTDScr.Rows.Count > 0 Then

                        If Not dtTDScr Is Nothing AndAlso dtTDScr.Rows.Count > 0 Then
                            For i As Integer = 0 To dtTDScr.Rows.Count - 1
                                If dtTDScr.Rows(i)("ICURRENT_AMD") = "I" And dtTDScr.Rows(i)("LedgerId") <> 0 Then
                                    Dim value As Integer = 0

                                    If dtTDScr.Columns.Contains("VoucherUploadDetailsID") Then
                                        If Not IsDBNull(dtTDScr.Rows(i)("VoucherUploadDetailsID")) Then
                                            value = dtTDScr.Rows(i)("VoucherUploadDetailsID")
                                        End If
                                    End If
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                                    StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                    StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtTDScr.Rows(i)("LedgerId"), 1)
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtTDScr.Rows(i)("Amount"), 1)
                                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500133_TxVoucherUploads_TDSPayable", StrParam)
                                ElseIf dtTDScr.Columns.Contains("VoucherUploadDetailsID") AndAlso dtTDScr.Rows(i)("ICURRENT_AMD") = "d" Then
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtTDScr.Rows(i)("VoucherUploadDetailsID")), 0, dtTDScr.Rows(i)("VoucherUploadDetailsID")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_TDSPayable", StrParam)
                                End If
                            Next
                        End If



                        If Not dtTDSdb Is Nothing AndAlso dtTDSdb.Rows.Count > 0 Then
                            For i As Integer = 0 To dtTDSdb.Rows.Count - 1
                                If dtTDSdb.Rows(i)("ICURRENT_AMD") = "I" And dtTDSdb.Rows(i)("LedgerId") <> 0 Then
                                    Dim value As Integer = 0

                                    If dtTDSdb.Columns.Contains("VoucherUploadDetailsID") Then
                                        If Not IsDBNull(dtTDSdb.Rows(i)("VoucherUploadDetailsID")) Then
                                            value = dtTDSdb.Rows(i)("VoucherUploadDetailsID")
                                        End If
                                    End If
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, value, 1)
                                    StrParam &= dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VoucherId, 1)
                                    StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtTDSdb.Rows(i)("LedgerId"), 1)
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtTDSdb.Rows(i)("Amount"), 1)
                                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("USP_IU_500133_TxVoucherUploads_TDSPayable", StrParam)
                                ElseIf dtTDSdb.Columns.Contains("VoucherUploadDetailsID") AndAlso dtTDSdb.Rows(i)("ICURRENT_AMD") = "d" Then
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtTDSdb.Rows(i)("VoucherUploadDetailsID")), 0, dtTDSdb.Rows(i)("VoucherUploadDetailsID")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_TDSPayable", StrParam)
                                End If
                            Next
                        End If
                    End If
                End If
            End If
          
            If chkapproved.Checked = True Then

                Dim dtdbRowcount As Integer
                Dim dtcrRowcount As Integer
                Dim dtdbPVRowcount As Integer
                Dim dtcrPVRowcount As Integer
                Dim dtdbTDSRowcount As Integer
                Dim dtcrTDSRowcount As Integer

                Dim Rowcount As Integer
                Dim PVRowCount As Integer
                Dim TDSRowcount As Integer
                If Not HttpContext.Current.Session("SesshidFA_LedgerType" & hidGID.Value) Is Nothing Then
                    hidFA_LedgerType.Value = HttpContext.Current.Session("SesshidFA_LedgerType" & hidGID.Value)
                End If

                'dbac.OpenDatabase()
                'dbac.BeginDBTransaction()


                If Not Session("DT_Creditledger" + hidGID.Value) Is Nothing Then
                    dtcr = Session("DT_Creditledger" + hidGID.Value)
                    Dim rows() As DataRow = dtcr.Select("ICURRENT_AMD = 'I'")
                    dtcrRowcount = rows.Count
                End If

                If Not Session("DT_Debitledger" + hidGID.Value) Is Nothing Then
                    dtdb = Session("DT_Debitledger" + hidGID.Value)
                    Dim rows() As DataRow = dtdb.Select("ICURRENT_AMD = 'I'")
                    dtdbRowcount = rows.Count
                End If

                If Not Session("DT_PVCreditledger" + hidGID.Value) Is Nothing Then
                    dtPvcr = Session("DT_PVCreditledger" + hidGID.Value)
                    Dim rows() As DataRow = dtPvcr.Select("ICURRENT_AMD = 'I'")
                    dtcrPVRowcount = rows.Count
                End If

                If Not Session("DT_PVDebitledger" + hidGID.Value) Is Nothing Then
                    dtPVdb = Session("DT_PVDebitledger" + hidGID.Value)
                    Dim rows() As DataRow = dtPVdb.Select("ICURRENT_AMD = 'I'")
                    dtdbPVRowcount = rows.Count
                End If


                If Not Session("DT_TDSCreditledger" + hidGID.Value) Is Nothing Then
                    dtTDScr = Session("DT_TDSCreditledger" + hidGID.Value)
                    Dim rows() As DataRow = dtTDScr.Select("ICURRENT_AMD = 'I'")
                    dtcrTDSRowcount = rows.Count
                End If
                If Not Session("DT_TDSDebitledger" + hidGID.Value) Is Nothing Then
                    dtTDSdb = Session("DT_TDSDebitledger" + hidGID.Value)
                    Dim rows() As DataRow = dtTDSdb.Select("ICURRENT_AMD = 'I'")
                    dtdbTDSRowcount = rows.Count
                End If

                Rowcount = dtcrRowcount + dtdbRowcount
                PVRowCount = dtcrPVRowcount + dtdbPVRowcount
                TDSRowcount = dtcrTDSRowcount + dtdbTDSRowcount

                hidTotalamt.Value = 0
                If dtcr.Rows.Count > 0 Then

                    Dim cr As New DataTable
                    Dim rows() As DataRow = dtcr.Select("ICURRENT_AMD = 'I'")
                    If rows.Length > 0 Then
                        cr = rows.CopyToDataTable()
                    End If
                    For a As Integer = 0 To cr.Rows.Count - 1
                        hidTotalamt.Value += cr.Rows(a)("Amount")
                    Next


                End If


                StrParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("companyid")), 1)
                StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("BRanchID")), 1)
                StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(VouType(0)), 1)
                StrParam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("FinYear")), 1)
                StrParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                StrParam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRef.Text, 1)
                StrParam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtnar.Text, 1)
                StrParam &= dbac.fn_concat("External", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                StrParam &= dbac.fn_concat("DetailsCount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Rowcount, 1)
                StrParam &= dbac.fn_concat("AffectsBalance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                StrParam &= dbac.fn_concat("FromTo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                StrParam &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                StrParam &= dbac.fn_concat("ChequeNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                StrParam &= dbac.fn_concat("ChqDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                StrParam &= dbac.fn_concat("ToBeReconciled", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                StrParam &= dbac.fn_concat("Chequetype", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Nothing, 1)
                StrParam &= dbac.fn_concat("ImageNotRequired", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                StrParam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtGSTNO.Text, 1)
                StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, hidTotalamt.Value, 1)
                StrParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
                StrParam &= dbac.fn_concat("BillVouchingID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidid.Value), 0)

                strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", StrParam)


                If strResult.IndexOf(":") >= 1 Then
                    intVoucherID = Val(strResult)
                    strVoucherID = strResult
                End If
                Dim dtFilter() As DataRow
                Dim intDCount As Int16
                Dim intCRID, intDBID As Int16           'intCRID is first Cr LedgerID. intDBID is first Dr LedgerID
                Dim intCRCount, intDBCount As Int16
                dtFinal = dtcr.Copy()
                dtFinal.Merge(dtdb)


                'Filter Credit Row Count
                dtFilter = dtFinal.Select("ACType_id=" & 1)
                If dtFilter.Length > 0 Then
                    intCRID = dtFilter(0)("LedgerId")
                End If
                intCRCount = dtFilter.Length
                dtFinal.AcceptChanges()

                'Filter Debit Row Count
                dtFilter = dtFinal.Select("ACType_id=" & 2)
                If dtFilter.Length > 0 Then
                    intDBID = dtFilter(0)("LedgerId")
                End If
                intDBCount = dtFilter.Length
                dtFinal.AcceptChanges()

                StrParam = ""
                '  Dim strResult As String = ""
                If ddlVochClass.SelectedValue <> "1" Then
                    If dtFinal.Rows.Count > 0 Then


                        For inti = 0 To dtFinal.Rows.Count - 1
                            If dtFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                                StrParam = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                StrParam &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intVoucherID), 1) '<-- SESSION_VICKY
                                StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtFinal.Rows(inti)("LedgerID"), 1)
                                If dtFinal.Rows(inti)("ACType_ID") = 1 Then
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -dtFinal.Rows(inti)("Amount"), 1)
                                Else
                                    StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtFinal.Rows(inti)("Amount"), 1)
                                End If
                                If dtFinal.Rows(inti)("ACType_ID") = 1 Then
                                    StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDBID, 1)
                                Else
                                    StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCRID, 1)
                                End If
                                If dtFinal.Rows(inti)("ACType_ID") = 1 Then
                                    StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intDBCount, 1)
                                Else
                                    StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intCRCount, 1)
                                End If
                                StrParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)
                                strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", StrParam)

                                'If dtFinal.Rows(inti)("RequiresBR") = "1" Then

                                '    Dim strRefData As String = ""
                                '    Dim VoucherNo As String = ""
                                '    Dim Particulars As String = ""
                                '    Dim ds As New dataset
                                '    StrParam = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intVoucherID), 0)
                                '    ds = dbac.fn_sp_DataSetTblNm("SP_FA_01077_S_Voucher", StrParam, "Vouchers")

                                '    If Not ds Is Nothing Then
                                '        If Not ds.Tables("Vouchers").Rows.Count > 0 Then
                                '            If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherNo")) Then
                                '                VoucherNo = ds.Tables("Vouchers").Rows(0)("VoucherNo")
                                '                Particulars = VoucherNo + "/" + txtDate.Text
                                '            End If
                                '        End If
                                '    End If

                                '    strRefData = ""
                                '    strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                '    strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                '    strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intVoucherID), 1)
                                '    strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strResult, 1)
                                '    strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFinal.Rows(inti)("LedgerID"), 1)
                                '    strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                '    strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                '    strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Particulars, 1)
                                '    strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dtFinal.Rows(inti)("ACType_ID") = 1, -dtFinal(inti)("Amount"), dtFinal(inti)("Amount")), 0)

                                '    strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)

                                ' End If
                            ElseIf dtFinal.Rows(inti)("ICURRENT_AMD") = "d" Then
                                If dtFinal.Columns.Contains("VoucherUploadDetailsID") Then
                                    StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtFinal.Rows(inti)("VoucherUploadDetailsID")), 0, dtFinal.Rows(inti)("VoucherUploadDetailsID")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads", StrParam)
                                End If
                            End If
                        Next
                    End If




                    If PnlPVLinklbl.CssClass = "viscol" Then
                        hidTotalamt.Value = 0
                        If dtPvcr.Rows.Count > 0 Then
                            Dim Pvcr As New DataTable
                            Dim rows() As DataRow = dtPvcr.Select("ICURRENT_AMD = 'I'")
                            If rows.Length > 0 Then
                                Pvcr = rows.CopyToDataTable()
                            End If
                            For a As Integer = 0 To Pvcr.Rows.Count - 1
                                hidTotalamt.Value += Pvcr.Rows(a)("Amount")
                            Next
                        End If
                        Dim strResultPV As String = ""
                        Dim intPVVoucherID As Integer

                        StrParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("companyid")), 1)
                        StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("BRanchID")), 1)
                        If hidFA_LedgerType.Value <> "" AndAlso (hidFA_LedgerType.Value = 1 Or hidFA_LedgerType.Value = 2) Then
                            StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidPaymentvouchertypeid.Value, 1)
                        Else
                            StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidtdspayabletypeid.Value, 1)
                        End If
                        StrParam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("FinYear")), 1)
                        StrParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                        StrParam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRef.Text, 1)
                        StrParam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPaynarr.Text, 1)
                        StrParam &= dbac.fn_concat("External", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                        StrParam &= dbac.fn_concat("DetailsCount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Rowcount, 1)
                        StrParam &= dbac.fn_concat("AffectsBalance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                        StrParam &= dbac.fn_concat("FromTo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChequeNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChqDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                        StrParam &= dbac.fn_concat("ToBeReconciled", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                        StrParam &= dbac.fn_concat("Chequetype", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Nothing, 1)
                        StrParam &= dbac.fn_concat("ImageNotRequired", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                        StrParam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtGSTNO.Text, 1)
                        StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, hidTotalamt.Value, 1)
                        StrParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
                        StrParam &= dbac.fn_concat("BillVouchingID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidid.Value), 0)

                        strResultPV = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", StrParam)


                        If strResultPV.IndexOf(":") >= 1 Then
                            intPayVoucherID = Val(strResultPV)

                        End If
                        Dim dtPVFilter() As DataRow
                        Dim intPVDCount As Int16
                        Dim intPVCRID, intPVDBID As Int16           'intCRID is first Cr LedgerID. intDBID is first Dr LedgerID
                        Dim intPVCRCount, intPVDBCount As Int16
                        dtPVFinal = dtPvcr.Copy()
                        dtPVFinal.Merge(dtPVdb)


                        'Filter Credit Row Count
                        dtPVFilter = dtPVFinal.Select("ACType_id=" & 1)
                        If dtPVFilter.Length > 0 Then
                            intPVCRID = dtPVFilter(0)("LedgerId")
                        End If
                        intPVCRCount = dtPVFilter.Length
                        dtPVFinal.AcceptChanges()

                        'Filter Debit Row Count
                        dtPVFilter = dtPVFinal.Select("ACType_id=" & 2)
                        If dtPVFilter.Length > 0 Then
                            intPVDBID = dtPVFilter(0)("LedgerId")
                        End If
                        intPVDBCount = dtPVFilter.Length
                        dtPVFinal.AcceptChanges()

                        StrParam = ""
                        '  Dim strResult As String = ""

                        If dtPVFinal.Rows.Count > 0 Then


                            For inti = 0 To dtPVFinal.Rows.Count - 1

                                If dtPVFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                                    StrParam = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    StrParam &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intPayVoucherID), 1) '<-- SESSION_VICKY
                                    StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPVFinal.Rows(inti)("LedgerID"), 1)
                                    If dtPVFinal.Rows(inti)("ACType_ID") = 1 Then
                                        StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -dtPVFinal.Rows(inti)("Amount"), 1)
                                    Else
                                        StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtPVFinal.Rows(inti)("Amount"), 1)
                                    End If
                                    If dtPVFinal.Rows(inti)("ACType_ID") = 1 Then
                                        StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPVDBID, 1)
                                    Else
                                        StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intPVCRID, 1)
                                    End If
                                    If dtPVFinal.Rows(inti)("ACType_ID") = 1 Then
                                        StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intPVDBCount, 1)
                                    Else
                                        StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intPVCRCount, 1)
                                    End If
                                    StrParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", StrParam)
                                ElseIf dtPVFinal.Rows(inti)("ICURRENT_AMD") = "d" Then
                                    If dtPVFinal.Columns.Contains("VoucherUploadDetailsID") Then
                                        StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dtPVFinal.Rows(inti)("VoucherUploadDetailsID")), 0, dtPVFinal.Rows(inti)("VoucherUploadDetailsID")), 0)
                                        strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_PaymentVoucher", StrParam)

                                    End If
                                End If
                            Next
                        End If


                    End If



                    If pnltds.CssClass = "viscol" Then
                        hidTotalamt.Value = 0
                        If dtTDScr.Rows.Count > 0 Then
                            Dim TDScr As New DataTable
                            Dim rows() As DataRow = dtTDScr.Select("ICURRENT_AMD = 'I'")
                            If rows.Length > 0 Then
                                TDScr = rows.CopyToDataTable()
                            End If
                            For a As Integer = 0 To TDScr.Rows.Count - 1
                                hidTotalamt.Value += TDScr.Rows(a)("Amount")
                            Next
                        End If
                        Dim strResulttds As String = ""
                        '   Dim inttdsVoucherID As Integer

                        StrParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("companyid")), 1)
                        StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("BRanchID")), 1)
                        StrParam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidtdspayabletypeid.Value, 1)
                        StrParam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("FinYear")), 1)
                        StrParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                        StrParam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRef.Text, 1)
                        StrParam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtTDSnarr.Text, 1)
                        StrParam &= dbac.fn_concat("External", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                        StrParam &= dbac.fn_concat("DetailsCount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Rowcount, 1)
                        StrParam &= dbac.fn_concat("AffectsBalance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                        StrParam &= dbac.fn_concat("FromTo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChequeNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                        StrParam &= dbac.fn_concat("ChqDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
                        StrParam &= dbac.fn_concat("ToBeReconciled", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
                        StrParam &= dbac.fn_concat("Chequetype", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Nothing, 1)
                        StrParam &= dbac.fn_concat("ImageNotRequired", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
                        StrParam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtGSTNO.Text, 1)
                        StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, hidTotalamt.Value, 1)
                        StrParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
                        StrParam &= dbac.fn_concat("BillVouchingID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidid.Value), 0)
                        strResulttds = dbac.fn_sp_ExecuteScalar("SP_FA_01074_I_Vouchers", StrParam)


                        If strResulttds.IndexOf(":") >= 1 Then
                            intTDSVoucherID = Val(strResulttds)

                        End If
                        Dim dttdsFilter() As DataRow
                        Dim inttdsDCount As Int16
                        Dim inttdsCRID, inttdsDBID As Int16           'intCRID is first Cr LedgerID. intDBID is first Dr LedgerID
                        Dim inttdsCRCount, inttdsDBCount As Int16
                        dttdsFinal = dtTDScr.Copy()
                        dttdsFinal.Merge(dtTDSdb)


                        'Filter Credit Row Count
                        dttdsFilter = dttdsFinal.Select("ACType_id=" & 1)
                        If dttdsFilter.Length > 0 Then
                            inttdsCRID = dttdsFilter(0)("LedgerId")
                        End If
                        inttdsCRCount = dttdsFilter.Length
                        dttdsFinal.AcceptChanges()

                        'Filter Debit Row Count
                        dttdsFilter = dttdsFinal.Select("ACType_id=" & 2)
                        If dttdsFilter.Length > 0 Then
                            inttdsDBID = dttdsFilter(0)("LedgerId")
                        End If
                        inttdsDBCount = dttdsFilter.Length
                        dttdsFinal.AcceptChanges()

                        StrParam = ""
                        '  Dim strResult As String = ""
                        If ddlVochClass.SelectedValue <> "1" Then
                            If dttdsFinal.Rows.Count > 0 Then


                                For inti = 0 To dttdsFinal.Rows.Count - 1
                                    If dttdsFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                                        StrParam = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                        StrParam &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intTDSVoucherID), 1) '<-- SESSION_VICKY
                                        StrParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dttdsFinal.Rows(inti)("LedgerID"), 1)
                                        If dttdsFinal.Rows(inti)("ACType_ID") = 1 Then
                                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -dttdsFinal.Rows(inti)("Amount"), 1)
                                        Else
                                            StrParam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttdsFinal.Rows(inti)("Amount"), 1)
                                        End If
                                        If dttdsFinal.Rows(inti)("ACType_ID") = 1 Then
                                            StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, inttdsDBID, 1)
                                        Else
                                            StrParam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, inttdsCRID, 1)
                                        End If
                                        If dttdsFinal.Rows(inti)("ACType_ID") = 1 Then
                                            StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, inttdsDBCount, 1)
                                        Else
                                            StrParam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, inttdsCRCount, 1)
                                        End If
                                        StrParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)
                                        strResulttds = dbac.fn_sp_ExecuteScalar("SP_FA_01073_IU_VoucherDet", StrParam)
                                    ElseIf dttdsFinal.Rows(inti)("ICURRENT_AMD") = "d" Then
                                        If dttdsFinal.Columns.Contains("VoucherUploadDetailsID") Then
                                            StrParam = dbac.fn_concat("VoucherDetailUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, IIf(IsDBNull(dttdsFinal.Rows(inti)("VoucherUploadDetailsID")), 0, dttdsFinal.Rows(inti)("VoucherUploadDetailsID")), 0)
                                            strResult = dbac.fn_sp_ExecuteScalar("SP_D_TxVoucherUploads_TDSPayable", StrParam)
                                        End If

                                    End If
                                Next
                            End If


                        End If
                    End If
                End If
            End If
            If chkapproved.Checked = False Then
                If strResult = "" Or strResult = Nothing Or VoucherId <> "" Then
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VoucherFiledata, dbac.ModuleId, hidid.Value, 2)

                    dbac.CommitDBTransaction()
                    lblmsg.Text = " Voucher Upload Updated Successfully"
                    Btnupdate.Visible = False
                    btnreset.Visible = False
                    btnDelete.Visible = False
                    DDlGST.Enabled = False
                    DDlTds.Enabled = False
                    DDlType.Enabled = False
                    cboVoucherType.Enabled = False
                    cboTemplate.Enabled = False
                    ddlVochClass.Enabled = False
                    usrctrlSupplier.UsrCtrlEnabled = False
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                Else
                    dbac.RollbackDBTransaction()
                End If
            Else
                '    dbac.CommitDBTransaction()
                'End If


                If strResult <> "" Or strResult <> Nothing Or intVoucherID <> 0 Then

                    dbac.CommitDBTransaction()
                    Dim Srtre As String = ""
                    Dim SrtrePV As String = ""
                    Dim SrtreTDS As String = ""

                    If intVoucherID <> 0 Then
                        Srtre = AddBillVoucherBillRef(intVoucherID, dtFinal)
                    End If
                    If intPayVoucherID <> 0 Then
                        SrtrePV = AddPVVoucherBill(intPayVoucherID, dtPVFinal, intVoucherID)

                    End If
                    If intTDSVoucherID <> 0 Then
                        SrtreTDS = AddTDSVoucherBillREf(intTDSVoucherID, dttdsFinal, intVoucherID)
                    End If
                    If Srtre <> "" Then
                        strResult = (dbac.fn_sp_Execute("SP_FA_01078_D_Voucher", intVoucherID))
                    End If
                    If SrtrePV <> "" Then
                        strResult = (dbac.fn_sp_Execute("SP_FA_01078_D_Voucher", intPayVoucherID))
                    End If
                    If SrtreTDS <> "" Then
                        strResult = (dbac.fn_sp_Execute("SP_FA_01078_D_Voucher", intTDSVoucherID))
                    End If
                    If SrtreTDS = "" And Srtre = "" And SrtrePV = "" Then
                        dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VoucherFiledata, dbac.ModuleId, hidid.Value, 2)

                        lblmsg.Text = "Voucher Added Successfully"
                        saveimage(intVoucherID, intPayVoucherID, intTDSVoucherID)
                        UpdateuploadFiles(intVoucherID, intPayVoucherID, intTDSVoucherID)

                        Btnupdate.Visible = False
                        btnreset.Visible = False
                        btnDelete.Visible = False
                        DDlGST.Enabled = False
                        DDlTds.Enabled = False
                        DDlType.Enabled = False
                        cboVoucherType.Enabled = False
                        cboTemplate.Enabled = False
                        ddlVochClass.Enabled = False
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        DataBinder()
                    Else
                        lblmsg.Text = "Error During Insertion"
                        DataBinder()
                    End If
                Else
                    dbac.RollbackDBTransaction()
                End If
            End If

        Catch ex As Exception
            ' dbTrans.Rollback()
            dbac.RollbackDBTransaction()
            lblmsg.Text = ex.Message
        End Try
        UpdatePanel1.Update()
        DataBinder()
    End Sub

    Private Sub saveimage(intVoucherID, intPayVoucherID, intTDSVoucherID)
        Try

            If intVoucherID <> 0 Then
                Dim con As SqlConnection = New SqlConnection(strcon)

                Dim SQLcmd As SqlCommand = New SqlCommand("USP_IU_ImageManagerHandling", con)
                SQLcmd.CommandType = CommandType.StoredProcedure
                Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con)
                cmd1.CommandType = CommandType.StoredProcedure
                dtimage = Session("image" + hidGID.Value)
                If dtimage.Rows.Count > 0 Then
                    SQLcmd.Parameters.AddWithValue("@ImgID", 0)
                    SQLcmd.Parameters.AddWithValue("@TransRefID", intVoucherID)
                    SQLcmd.Parameters.AddWithValue("@TransModID", 150)
                    SQLcmd.Parameters.AddWithValue("@ImgName", dtimage.Rows(0)("FileName"))
                    SQLcmd.Parameters.AddWithValue("@PrimaryImg", 1)
                    SQLcmd.Parameters.AddWithValue("@OrgImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@ThmbImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@OrgImageht", "")
                    SQLcmd.Parameters.AddWithValue("@OrgImageWidth", "")
                    SQLcmd.Parameters.AddWithValue("@CreatedOn", CDate(hidcurdate.Value))
                    SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(Session("empid")))
                    SQLcmd.Parameters.AddWithValue("@UpdatedOn", "")
                    SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", "")
                    Dim filename As String = ""
                    filename = dtimage.Rows(0)("FileName")

                    If filename.Contains("pdf") Then
                        SQLcmd.Parameters.AddWithValue("@FileType", "application/pdf")
                    Else
                        SQLcmd.Parameters.AddWithValue("@FileType", "")
                    End If
                    SQLcmd.Parameters.AddWithValue("@PDFData", IIf(IsDBNull(dtimage.Rows(0)("FileContent")), 0, dtimage.Rows(0)("FileContent")))
                    cmd1.Parameters.AddWithValue("@VoucherID", intVoucherID)
                    con.Open()
                    Dim ImgId As Integer = SQLcmd.ExecuteScalar()
                    cmd1.ExecuteScalar()
                    con.Dispose()
                End If

            End If


            If intPayVoucherID <> 0 Then
                Dim con As SqlConnection = New SqlConnection(strcon)

                Dim SQLcmd As SqlCommand = New SqlCommand("USP_IU_ImageManagerHandling", con)
                SQLcmd.CommandType = CommandType.StoredProcedure
                Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con)
                cmd1.CommandType = CommandType.StoredProcedure
                dtimage = Session("image" + hidGID.Value)
                If dtimage.Rows.Count > 0 Then
                    SQLcmd.Parameters.AddWithValue("@ImgID", 0)
                    SQLcmd.Parameters.AddWithValue("@TransRefID", intPayVoucherID)
                    SQLcmd.Parameters.AddWithValue("@TransModID", 150)
                    SQLcmd.Parameters.AddWithValue("@ImgName", dtimage.Rows(0)("FileName"))
                    SQLcmd.Parameters.AddWithValue("@PrimaryImg", 1)
                    SQLcmd.Parameters.AddWithValue("@OrgImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@ThmbImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@OrgImageht", "")
                    SQLcmd.Parameters.AddWithValue("@OrgImageWidth", "")
                    SQLcmd.Parameters.AddWithValue("@CreatedOn", CDate(hidcurdate.Value))
                    SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(Session("empid")))
                    SQLcmd.Parameters.AddWithValue("@UpdatedOn", "")
                    SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", "")
                    Dim filename As String = ""
                    filename = dtimage.Rows(0)("FileName")

                    If filename.Contains("pdf") Then
                        SQLcmd.Parameters.AddWithValue("@FileType", "application/pdf")
                    Else
                        SQLcmd.Parameters.AddWithValue("@FileType", "")
                    End If
                    SQLcmd.Parameters.AddWithValue("@PDFData", IIf(IsDBNull(dtimage.Rows(0)("FileContent")), 0, dtimage.Rows(0)("FileContent")))
                    cmd1.Parameters.AddWithValue("@VoucherID", intPayVoucherID)
                    con.Open()
                    Dim ImgId As Integer = SQLcmd.ExecuteScalar()
                    cmd1.ExecuteScalar()
                    con.Dispose()
                End If

            End If


            If intTDSVoucherID <> 0 Then
                Dim con As SqlConnection = New SqlConnection(strcon)

                Dim SQLcmd As SqlCommand = New SqlCommand("USP_IU_ImageManagerHandling", con)
                SQLcmd.CommandType = CommandType.StoredProcedure
                Dim cmd1 As New SqlCommand("USP_10095_U_voucherImageReQuire", con)
                cmd1.CommandType = CommandType.StoredProcedure
                dtimage = Session("image" + hidGID.Value)
                If dtimage.Rows.Count > 0 Then
                    SQLcmd.Parameters.AddWithValue("@ImgID", 0)
                    SQLcmd.Parameters.AddWithValue("@TransRefID", intTDSVoucherID)
                    SQLcmd.Parameters.AddWithValue("@TransModID", 150)
                    SQLcmd.Parameters.AddWithValue("@ImgName", dtimage.Rows(0)("FileName"))
                    SQLcmd.Parameters.AddWithValue("@PrimaryImg", 1)
                    SQLcmd.Parameters.AddWithValue("@OrgImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@ThmbImgData", dtimage.Rows(0)("FileContent"))
                    SQLcmd.Parameters.AddWithValue("@OrgImageht", "")
                    SQLcmd.Parameters.AddWithValue("@OrgImageWidth", "")
                    SQLcmd.Parameters.AddWithValue("@CreatedOn", CDate(hidcurdate.Value))
                    SQLcmd.Parameters.AddWithValue("@Created_ExecutiveID", CInt(Session("empid")))
                    SQLcmd.Parameters.AddWithValue("@UpdatedOn", "")
                    SQLcmd.Parameters.AddWithValue("@Updated_ExecutiveID", "")
                    Dim filename As String = ""
                    filename = dtimage.Rows(0)("FileName")

                    If filename.Contains("pdf") Then
                        SQLcmd.Parameters.AddWithValue("@FileType", "application/pdf")
                    Else
                        SQLcmd.Parameters.AddWithValue("@FileType", "")
                    End If
                    SQLcmd.Parameters.AddWithValue("@PDFData", IIf(IsDBNull(dtimage.Rows(0)("FileContent")), 0, dtimage.Rows(0)("FileContent")))
                    cmd1.Parameters.AddWithValue("@VoucherID", intTDSVoucherID)
                    con.Open()
                    Dim ImgId As Integer = SQLcmd.ExecuteScalar()
                    cmd1.ExecuteScalar()
                    con.Dispose()
                End If

            End If

        Catch ex As Exception
            lblmsg.Text = "Error While saving file"
        End Try
    End Sub

    Private Sub UpdateuploadFiles(ByVal intvoucherid As Integer, ByVal intpayvoucherid As Integer, ByVal inttdsvoucherid As Integer)
        Try
            Dim StrParam As String = ""
            Dim strResult As String = ""
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            dtimage = Session("image" + hidGID.Value)
            If dtimage.Rows.Count > 0 Then
                StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtimage.Rows(0)("FileID")), 1)
                StrParam &= dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 0)

                strResult = dbac.fn_sp_ExecuteScalar("USP_U_UploadedFiles", StrParam)
            End If

            StrParam = dbac.fn_concat("VoucherUploadId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidid.Value), 1)
            StrParam &= dbac.fn_concat("Iscompleted", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            StrParam &= dbac.fn_concat("intvoucherid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intvoucherid), 1)
            StrParam &= dbac.fn_concat("intpayvoucherid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intpayvoucherid), 1)
            StrParam &= dbac.fn_concat("inttdsvoucherid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(inttdsvoucherid), 1)
            StrParam &= dbac.fn_concat("Approvedby", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(HttpContext.Current.Session("empid")), 1)
            StrParam &= dbac.fn_concat("IsApproved", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)


            strResult = dbac.fn_sp_ExecuteScalar("USP_U_VoucherUploadsVocherids", StrParam)

            If strResult = "" Then
                dbac.CommitDBTransaction()
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblmsg.Text = "Error During Updation"
        End Try
    End Sub

    Protected Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click

        Response.Redirect("../Admin/AM_UploadedFilesaspx.aspx")

    End Sub

    Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender
        If hidFiledata.Value <> "" Then
            pdfPreview.Src = hidFiledata.Value
        End If
    End Sub

    Protected Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Session("sessionquery") = " tfv.branchid =" & Session("branchid") & " and  tfv.Iscompleted=0"
        Response.Redirect("../Admin/AM_PendingVoucherFiles.aspx")
    End Sub

    Protected Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        Response.Redirect("../Reports/RP_VoucherUploadRegister.aspx")
    End Sub

    Private Function ValidLedger(ByVal VtypeID As Int16, ByVal dt As DataTable, ByVal type As Int16, Optional valledger As Int16 = 0) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim ArParam As New ArrayList
            Dim ArSql As New ArrayList
            Dim ArTabN As New ArrayList
            Dim strdata As String = ""
            Dim intj As Int16
            Dim RetError As String = ""
            Dim RetErrorT As String = ""

            If valledger = 0 Then
                If type = 1 Then
                    ArParam.Clear()
                    ArSql.Clear()
                    ArTabN.Clear()
                    strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
                    ArSql.Add("SP_FA_01079_S_Voucherdet")
                    ArParam.Add(strdata)
                    ArTabN.Add("CreditL")
                    ds.Clear()
                    ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTabN)

                    Dim missingLedgers = Enumerable.Empty(Of Object)()

                    If dt IsNot Nothing AndAlso ds IsNot Nothing AndAlso ds.Tables.Contains("CreditL") Then
                        missingLedgers = From t1 In dt.AsEnumerable()
                           Where t1.Field(Of String)("ICURRENT_AMD") = "I" AndAlso
                           Not ds.Tables("CreditL").AsEnumerable().Any(Function(t2) _
                               t2.Field(Of Integer)("FA_LedgerID") = t1.Field(Of Integer)("LedgerId") AndAlso
                               t2.Field(Of String)("ICURRENT_AMD") = "I")
                           Select New With {
                        .LedgerName = t1.Field(Of String)("Ledgers")
                           }

                    End If
                    Dim result As String = ""
                    If Not missingLedgers.Any() Then
                        ' No missing ledgers
                    Else
                        result = String.Join(", ",
                                  missingLedgers.Select(Function(x) x.LedgerName))
                    End If

                    If result <> "" Then
                        RetErrorT = result
                    End If


                End If


                If type = 2 Then
                    ArParam.Clear()
                    ArSql.Clear()
                    ArTabN.Clear()

                    strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
                    strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
                    ArSql.Add("SP_FA_01079_S_Voucherdet")
                    ArParam.Add(strdata)
                    ArTabN.Add("DebitL")
                    ds.Clear()
                    ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTabN)

                    Dim missingLedgers = Enumerable.Empty(Of Object)()

                    If dt IsNot Nothing AndAlso ds IsNot Nothing AndAlso ds.Tables.Contains("DebitL") Then
                        missingLedgers = From t1 In dt.AsEnumerable()
                           Where t1.Field(Of String)("ICURRENT_AMD") = "I" AndAlso
                           Not ds.Tables("DebitL").AsEnumerable().Any(Function(t2) _
                               t2.Field(Of Integer)("FA_LedgerID") = t1.Field(Of Integer)("LedgerId") AndAlso
                               t2.Field(Of String)("ICURRENT_AMD") = "I")
                           Select New With {
                        .LedgerName = t1.Field(Of String)("Ledgers")
                           }

                    End If
                    Dim result As String = ""
                    If Not missingLedgers.Any() Then
                        ' No missing ledgers
                    Else
                        result = String.Join(", ",
          missingLedgers.Select(Function(x) x.LedgerName))
                    End If



                    If result <> "" Then
                        RetErrorT = result
                    End If


                End If
            Else

                If type = 1 Then
                    ArParam.Clear()
                    ArSql.Clear()
                    ArTabN.Clear()

                    strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                    strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
                    ArSql.Add("SP_FA_01079_S_Voucherdet")
                    ArParam.Add(strdata)
                    ArTabN.Add("CreditL")
                    ds.Clear()
                    ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTabN)

                    Dim missingLedgers = Enumerable.Empty(Of Object)()

                    If dt IsNot Nothing AndAlso ds IsNot Nothing AndAlso ds.Tables.Contains("CreditL") Then
                        missingLedgers = From t1 In dt.AsEnumerable()
                           Where Not ds.Tables("CreditL").AsEnumerable().Any(Function(t2) _
                               t2.Field(Of Integer)("FA_LedgerID") = t1.Field(Of Integer)("FA_LedgerID"))


                    End If
                    Dim result As String = ""
                    If Not missingLedgers.Any() Then
                        ' No missing ledgers
                    Else
                        result = "Selected Supplier - " + hidSupplierName.Value + " Did not match"
                    End If



                    If result <> "" Then
                        RetErrorT = result
                    End If

                End If


                If type = 2 Then
                    ArParam.Clear()
                    ArSql.Clear()
                    ArTabN.Clear()

                    strdata = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
                    strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, VtypeID, 0)
                    ArSql.Add("SP_FA_01079_S_Voucherdet")
                    ArParam.Add(strdata)
                    ArTabN.Add("DebitL")
                    ds.Clear()
                    ds = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTabN)

                    Dim missingLedgers = Enumerable.Empty(Of Object)()

                    If dt IsNot Nothing AndAlso ds IsNot Nothing AndAlso ds.Tables.Contains("DebitL") Then
                        missingLedgers = From t1 In dt.AsEnumerable()
                           Where Not ds.Tables("DebitL").AsEnumerable().Any(Function(t2) _
                               t2.Field(Of Integer)("FA_LedgerID") = t1.Field(Of Integer)("FA_LedgerID"))


                    End If
                    Dim result As String = ""
                    If Not missingLedgers.Any() Then
                        ' No missing ledgers
                    Else
                        result = "Selected Supplier - " + hidSupplierName.Value + " Did not match"
                    End If



                    If result <> "" Then
                        RetErrorT = result
                    End If

                End If
            End If


            Return RetErrorT
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    <System.Web.Services.WebMethod()>
    Public Shared Function UpdateCreditLedgerRow(gid As String, rowIndex As Integer, ledgerId As Integer, ledgerName As String, RequiresBR As Integer) As String

        Try

            Dim dt As DataTable = CType(HttpContext.Current.Session("DT_Creditledger" & gid), DataTable)
            Dim Drows() As DataRow
            Dim filteredTable As DataTable
            If Not dt Is Nothing Then

                Drows = dt.Select("ICURRENT_AMD = 'd'")
                Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
                If rows.Length > 0 Then
                    filteredTable = rows.CopyToDataTable()

                    '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                    dt = filteredTable

                End If
            End If
            Dim index As String = rowIndex - 2
            If dt IsNot Nothing AndAlso dt.Rows.Count >= index Then

                dt.Rows(index)("LedgerId") = ledgerId
                dt.Rows(index)("Ledgers") = ledgerName
                '   dt.Rows(index)("Amount") = 0
                dt.Rows(index)("RequiresBR") = RequiresBR
                dt.AcceptChanges()
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
                HttpContext.Current.Session("DT_Creditledger" & gid) = dt
                ' DataBinder()
            End If

            Return "OK"

        Catch ex As Exception
            Return "ERROR: " & ex.Message   ' 👈 IMPORTANT
        End Try

    End Function


    <System.Web.Services.WebMethod()>
    Public Shared Function UpdatedebitLedgerRow(gid As String, rowIndex As Integer, ledgerId As Integer, ledgerName As String, RequiresBR As Integer) As String

        Try

            Dim dt As DataTable = CType(HttpContext.Current.Session("DT_Debitledger" & gid), DataTable)
            Dim Drows() As DataRow
            Dim filteredTable As DataTable
            If Not dt Is Nothing Then

                Drows = dt.Select("ICURRENT_AMD = 'd'")
                Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
                If rows.Length > 0 Then
                    filteredTable = rows.CopyToDataTable()

                    '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                    dt = filteredTable

                End If
            End If
            Dim index As String = rowIndex - 2
            If dt IsNot Nothing AndAlso dt.Rows.Count >= index Then

                dt.Rows(index)("LedgerId") = ledgerId
                dt.Rows(index)("Ledgers") = ledgerName
                'dt.Rows(index)("Amount") = 0
                dt.Rows(index)("RequiresBR") = RequiresBR
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next
                HttpContext.Current.Session("DT_Debitledger" & gid) = dt

            End If

            Return "OK"

        Catch ex As Exception
            Return "ERROR: " & ex.Message   ' 👈 IMPORTANT
        End Try

    End Function



    <System.Web.Services.WebMethod()>
    Public Shared Function UpdatePVCreditLedgerRow(gid As String, rowIndex As Integer, ledgerId As Integer, ledgerName As String, RequiresBR As Integer, FA_LedgerTypeID As String) As String

        Try

            Dim dt As DataTable = CType(HttpContext.Current.Session("DT_PVCreditledger" & gid), DataTable)
            Dim Drows() As DataRow
            Dim filteredTable As DataTable
            If Not dt Is Nothing Then

                Drows = dt.Select("ICURRENT_AMD = 'd'")
                Dim rows() As DataRow = dt.Select("ICURRENT_AMD = 'I'")
                If rows.Length > 0 Then
                    filteredTable = rows.CopyToDataTable()

                    '   Session("DT_TDSCreditledger" + hidGID.Value) = filteredTable
                    dt = filteredTable

                End If
            End If
            Dim index As String = rowIndex - 2
            If dt IsNot Nothing AndAlso dt.Rows.Count >= index Then

                dt.Rows(index)("LedgerId") = ledgerId

                dt.Rows(index)("Ledgers") = ledgerName
                'dt.Rows(index)("Amount") = 0
                dt.Rows(index)("RequiresBR") = RequiresBR
                For Each dr As DataRow In Drows
                    dt.ImportRow(dr)
                Next

                HttpContext.Current.Session("DT_PVCreditledger" & gid) = dt
                HttpContext.Current.Session("SesshidFA_LedgerType" & gid) = FA_LedgerTypeID
            End If

            Return "OK"

        Catch ex As Exception
            Return "ERROR: " & ex.Message   ' 👈 IMPORTANT
        End Try

    End Function

  

    Private Function ledgercheck(ByVal n As String)
        Dim gst() As String
        Dim strparam As String = ""
        strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_02212_S_SupplierFAandGST", strparam, "GST")
        Dim ledgervalid As String
        Dim payment As String = ""
        Dim TDS As String = ""
        Dim creditgrid As String = ""
        If n = "1" Then
            If DDlType.SelectedValue = 2 Then
                payment = ValidLedger(hidPaymentvouchertypeid.Value, ds.Tables("GST"), 2, 1)
                If payment <> "" Then
                    ledgervalid = "For Payment Voucher " + payment + "<BR>"
                End If
            End If

            If DDlTds.SelectedValue = 1 Then
                TDS = ValidLedger(hidtdspayabletypeid.Value, ds.Tables("GST"), 2, 1)

                If TDS <> "" Then
                    ledgervalid += "For TDS Payable " + TDS
                End If
            End If
        Else
            Dim VouType() As String = cboVoucherType.SelectedValue.Split(":")
            creditgrid = ValidLedger(VouType(0), ds.Tables("GST"), 1, 1)
            If creditgrid <> "" Then
                ledgervalid += "For This Voucher type  " + creditgrid
            End If
        End If
        Return ledgervalid
    End Function

    Private Function AddBillVoucherBillRef(intVoucherID As Long, dtFinal As DataTable)
        Try
            Dim strRefData As String = ""
            Dim Particulars As String = ""
            Dim filterdata As New DataTable
            If dtFinal.Rows.Count > 0 Then

              
                For inti = 0 To dtFinal.Rows.Count - 1
                    If dtFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                        If dtFinal.Rows(inti)("RequiresBR") = "1" Then


                            Dim VoucherNo As String = ""

                            Dim ds As New DataSet
                            Dim row() As DataRow

                            strRefData = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intVoucherID), 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_FA_01077_S_Voucher", strRefData, "Vouchers")

                            If Not ds Is Nothing Then
                                If ds.Tables("Vouchers").Rows.Count > 0 Then
                                    If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherNo")) Then
                                        VoucherNo = ds.Tables("Vouchers").Rows(0)("VoucherNo")
                                        Particulars = VoucherNo + "/" + txtDate.Text
                                    End If
                                End If
                                If ds.Tables("Vouchers1").Rows.Count > 0 Then
                                    Dim dt As New DataTable
                                    dt = ds.Tables("Vouchers1")
                                    row = dt.Select("RequiresBR=1")
                                    If row.Count > 0 Then
                                        filterdata = row.CopyToDataTable
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next

                For inti = 0 To dtFinal.Rows.Count - 1
                    If dtFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                        If dtFinal.Rows(inti)("RequiresBR") = "1" Then
                            If filterdata.Rows.Count > 0 Then
                                dbac.OpenDatabase()
                                dbac.BeginDBTransaction()
                                If dtFinal.Rows(inti)("LedgerID") = filterdata.Rows(0)("LedgerID") Then
                                    strRefData = ""
                                    strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intVoucherID), 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, filterdata.Rows(0)("FA_VoucherDetailsID"), 1)
                                    strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtFinal.Rows(inti)("LedgerID"), 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Particulars, 1)
                                    strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dtFinal.Rows(inti)("ACType_ID") = 1, -dtFinal(inti)("Amount"), dtFinal(inti)("Amount")), 0)

                                    strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)
                                End If
                                dbac.CommitDBTransaction()
                            End If

                        End If
                    End If
                Next

            End If

            Return ""
        Catch ex As Exception
            dbac.RollbackDBTransaction()

            Return strResult
        End Try


    End Function

    Private Function AddPVVoucherBill(intPayVoucherID As Long, dtPVFinal As DataTable, intVoucherID As Integer)
        Try
            Dim Count As Integer = 0
            If dtPVFinal.Rows.Count > 0 Then


                For inti = 0 To dtPVFinal.Rows.Count - 1
                    If dtPVFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                        If dtPVFinal.Rows(inti)("RequiresBR") = "1" Then

                            Dim strRefData As String = ""
                            Dim VoucherNo As String = ""
                            Dim Particulars As String = ""
                            Dim ds As New DataSet
                            Dim row() As DataRow
                            Dim filterdata As New DataTable
                            strRefData = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intVoucherID), 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_FA_01077_S_Voucher", strRefData, "Vouchers")

                            If Not ds Is Nothing Then
                                If ds.Tables("Vouchers").Rows.Count > 0 Then
                                    If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherNo")) Then
                                        VoucherNo = ds.Tables("Vouchers").Rows(0)("VoucherNo")
                                        Particulars = VoucherNo + "/" + txtDate.Text
                                    End If
                                End If
                                If ds.Tables("Vouchers1").Rows.Count > 0 Then
                                    Dim dt As New DataTable
                                    dt = ds.Tables("Vouchers1")
                                    row = dt.Select("RequiresBR=1")
                                    If row.Count > 0 Then
                                        filterdata = row.CopyToDataTable
                                    End If
                                End If
                            End If
                          
                            If filterdata.Rows.Count > 0 Then
                                dbac.OpenDatabase()
                                dbac.BeginDBTransaction()
                                If dtPVFinal.Rows(inti)("LedgerID") = filterdata.Rows(0)("LedgerID") Then
                                    strRefData = ""
                                    strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intPayVoucherID), 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, filterdata.Rows(0)("FA_VoucherDetailsID"), 1)
                                    strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPVFinal.Rows(inti)("LedgerID"), 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Particulars, 1)
                                    strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dtPVFinal.Rows(inti)("ACType_ID") = 1, -dtPVFinal(inti)("Amount"), dtPVFinal(inti)("Amount")), 0)

                                    strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)
                                    Count = Count + 1
                                End If
                            End If

                        End If
                    End If
                Next
                If Count > 0 Then
                    dbac.CommitDBTransaction()
                End If
            End If

            Return ""
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return strResult
        End Try
    End Function

    Private Function AddTDSVoucherBillREf(intTDSVoucherID As Long, dttdsFinal As DataTable, intVoucherID As Integer)
        Try
            Dim Count As Integer = 0
            If dttdsFinal.Rows.Count > 0 Then


                For inti = 0 To dttdsFinal.Rows.Count - 1
                    If dttdsFinal.Rows(inti)("ICURRENT_AMD") = "I" Then
                        If dttdsFinal.Rows(inti)("RequiresBR") = "1" Then

                            Dim strRefData As String = ""
                            Dim VoucherNo As String = ""
                            Dim Particulars As String = ""
                            Dim ds As New DataSet
                            Dim row() As DataRow
                            Dim filterdata As New DataTable
                            strRefData = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(intVoucherID), 0)
                            ds = dbac.fn_sp_DataSetTblNm("SP_FA_01077_S_Voucher", strRefData, "Vouchers")

                            If Not ds Is Nothing Then
                                If ds.Tables("Vouchers").Rows.Count > 0 Then
                                    If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("VoucherNo")) Then
                                        VoucherNo = ds.Tables("Vouchers").Rows(0)("VoucherNo")
                                        Particulars = VoucherNo + "/" + txtDate.Text
                                    End If
                                End If
                                If ds.Tables("Vouchers1").Rows.Count > 0 Then
                                    Dim dt As New DataTable
                                    dt = ds.Tables("Vouchers1")
                                    row = dt.Select("RequiresBR=1")
                                    If row.Count > 0 Then
                                        filterdata = row.CopyToDataTable
                                    End If
                                End If
                            End If
                            If filterdata.Rows.Count > 0 Then
                                dbac.OpenDatabase()
                                dbac.BeginDBTransaction()
                                If dttdsFinal.Rows(inti)("LedgerID") = filterdata.Rows(0)("LedgerID") Then
                                    strRefData = ""
                                    strRefData = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(intTDSVoucherID), 1)
                                    strRefData &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, filterdata.Rows(0)("FA_VoucherDetailsID"), 1)
                                    strRefData &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttdsFinal.Rows(inti)("LedgerID"), 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                                    strRefData &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Particulars, 1)
                                    strRefData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(dttdsFinal.Rows(inti)("ACType_ID") = 1, -dttdsFinal(inti)("Amount"), dttdsFinal(inti)("Amount")), 0)
                                    strResult = dbac.fn_sp_ExecuteScalar("USP_20189_IU_BillReference", strRefData)
                                    Count = Count + 1
                                End If
                            End If

                        End If
                    End If
                Next
                If Count > 0 Then
                    dbac.CommitDBTransaction()
                End If

            End If
            '    dbac.CommitDBTransaction()
            Return ""
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return strResult
        End Try
    End Function

  
    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim StrParam As String = "'"

            dtimage = Session("image" + hidGID.Value)
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            'If dtimage.Rows.Count > 0 Then
            '    StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtimage.Rows(0)("FileID")), 1)
            '    StrParam &= dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
            '    strResult = dbac.fn_sp_ExecuteScalar("USP_U_UploadedFiles", StrParam)
            'End If

      
        If dtimage.Rows.Count > 0 Then
            StrParam = dbac.fn_concat("FileId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(dtimage.Rows(0)("FileID")), 0)
            '  StrParam &= dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
            strResult = dbac.fn_sp_ExecuteScalar("USP_D_UploadedFiles", StrParam)
        End If

        StrParam = ""
        StrParam = dbac.fn_concat("IsUsed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
        strResult = dbac.fn_sp_ExecuteScalar("USP_D_VoucherUploads", StrParam)

        If strResult = "" Or strResult = Nothing Then
            dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VoucherFiledata, dbac.ModuleId, hidid.Value, 3)

            dbac.CommitDBTransaction()
            lblmsg.Text = "Voucher Upload Deleted Successfully"
            btnAdd.Visible = False
            btnreset.Visible = False
            btnDelete.Visible = False
            Btnupdate.Visible = False
            DataBinder()
        End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()

        End Try
    End Sub

    Protected Sub DDlTds_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDlTds.SelectedIndexChanged
        Try
            Dim dssupplier As New DataSet
            dssupplier = Session("Supplier")

            If pnlsupplier.CssClass = "viscol" Then
                If DDlTds.SelectedValue = 1 Then
                    pnltds.CssClass = "viscol"
                    If hidid.Value = 0 Then
                        '---- Add Mode---------
                        Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                        Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
                        Dim dtDebit As New DataTable
                        Dim dtCrTDS As New DataTable

                        '-----Credit----
                        dtCrTDS = Session("DT_TDSCreditledger" + hidGID.Value)
                        dtCrTDS.Rows.Clear()
                        Dim drtds As DataRow = dtCrTDS.NewRow()
                        drtds("LedgerId") = HidTDSPayableLedgerid.Value
                        drtds("Ledgers") = "TDS Payable"
                        If dtCrTDS.Rows.Count > 0 Then
                            If Not IsDBNull(dtCrTDS.Rows(0)("Amount")) Then
                                If dtCrTDS.Rows(0)("Amount") <> 0 Then
                                    drtds("Amount") = dtCrTDS.Rows(0)("Amount")
                                End If
                            End If
                        Else
                            drtds("Amount") = 0
                        End If
                        drtds("ACType_id") = 1
                        drtds("ICURRENT_AMD") = "I"

                        drtds("RequiresBR") = 0
                        dtCrTDS.Rows.Add(drtds)
                        dtCrTDS.AcceptChanges()
                        Session("DT_TDSCreditledger" + hidGID.Value) = dtCrTDS
                        '-----Credit----


                        '-----Debit----

                        dtDebit = Session("DT_TDSDebitledger" + hidGID.Value)
                        If hidSupplierID.Value <> "" Then
                            If dtDebit.Rows(0)("LedgerId") = 0 Then
                                dtDebit.Rows.Clear()
                            End If                           ' 
                            Dim drtdsdb As DataRow = dtDebit.NewRow()
                            If Not dssupplier Is Nothing Then

                                drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                                drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            Else
                                drtdsdb("LedgerId") = hidSupplierID.Value
                                drtdsdb("RequiresBR") = HidSupplierBR.Value
                            End If
                            ' drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            drtdsdb("Ledgers") = hidSupplierName.Value
                            drtdsdb("Amount") = 0
                            drtdsdb("ACType_id") = 2
                            drtdsdb("ICURRENT_AMD") = "I"
                            ' drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                            dtDebit.Rows.Add(drtdsdb)
                            dtDebit.AcceptChanges()
                        End If
                        Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                        '-----Debit----
                        '---- Add Mode---------
                    Else
                        '------Update Mode-----------
                        Dim dt As New DataTable
                        Dim dtCrTDS As New DataTable
                        dt = CreateLedgerTable()


                        '-----Credit----
                        dtCrTDS = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                        If Not dtCrTDS Is Nothing Then
                            If dtCrTDS.Rows.Count >= 1 Then
                                If dtCrTDS.Rows.Count > 0 Then
                                    For i As Integer = 0 To dtCrTDS.Rows.Count - 1
                                        dtCrTDS.Rows(i)("ICURRENT_AMD") = "d"
                                    Next
                                End If
                                dtCrTDS.AcceptChanges()
                            End If
                            Dim drtds As DataRow = dtCrTDS.NewRow()
                            drtds("LedgerId") = HidTDSPayableLedgerid.Value
                            drtds("Ledgers") = "TDS Payable"
                            If dtCrTDS.Rows.Count > 0 Then
                                If Not IsDBNull(dtCrTDS.Rows(0)("Amount")) AndAlso dtCrTDS.Rows(0)("Amount") <> 0 Then
                                    drtds("Amount") = dtCrTDS.Rows(0)("Amount")
                                Else
                                    drtds("Amount") = 0
                                End If
                            Else
                                drtds("Amount") = 0
                            End If
                            drtds("ACType_id") = 1
                            drtds("ICURRENT_AMD") = "I"

                            drtds("RequiresBR") = 0
                            dtCrTDS.Rows.Add(drtds)
                            dtCrTDS.AcceptChanges()
                            ' Dim dtFinal As DataTable = dtCrTDS.Copy()
                            'dtFinal.Merge(dt)
                            Session("DT_TDSCreditledger" + hidGID.Value) = dtCrTDS
                        Else

                            dt.Rows.Clear()
                            Dim drtds As DataRow = dt.NewRow()
                            drtds("LedgerId") = HidTDSPayableLedgerid.Value
                            drtds("Ledgers") = "TDS Payable"
                            If dt.Rows.Count > 0 Then
                                If dt.Rows(0)("Amount") <> 0 Then
                                    drtds("Amount") = dt.Rows(0)("Amount")
                                End If
                            Else
                                drtds("Amount") = 0
                            End If
                            drtds("ACType_id") = 1
                            drtds("ICURRENT_AMD") = "I"

                            drtds("RequiresBR") = 0
                            dt.Rows.Add(drtds)
                            dt.AcceptChanges()
                            Session("DT_TDSCreditledger" + hidGID.Value) = dt
                        End If
                        '-----Credit----


                        '-----Debit----
                        Dim dtdb As New DataTable
                        dtdb = CreateLedgerTable()
                        Dim dtDebit As New DataTable
                        dtDebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                        If dtDebit Is Nothing Then
                            dtDebit = dtdb
                        End If
                        If Not dtDebit Is Nothing Then
                            If dtDebit.Rows.Count >= 1 Then
                                If dtDebit.Rows.Count > 0 Then
                                    For i As Integer = 0 To dtDebit.Rows.Count - 1
                                        dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                                    Next
                                End If
                            End If
                            If dtDebit.Rows(0)("LedgerId") = 0 Then
                                dtDebit.Rows.Clear()
                            End If                           ' 
                            Dim drtdsdb As DataRow = dtDebit.NewRow()
                            If Not dssupplier Is Nothing Then

                                drtdsdb("RequiresBR") = dssupplier.Tables("GST").Rows(0)("RequiresBR")
                                drtdsdb("LedgerId") = dssupplier.Tables("GST").Rows(0)("FA_LedgerID")
                            Else

                                drtdsdb("RequiresBR") = HidSupplierBR.Value
                                drtdsdb("LedgerId") = hidSupplierID.Value
                            End If
                            drtdsdb("Ledgers") = hidSupplierName.Value
                            drtdsdb("Amount") = 0
                            drtdsdb("ACType_id") = 2
                            drtdsdb("ICURRENT_AMD") = "I"
                            dtDebit.Rows.Add(drtdsdb)
                            dtDebit.AcceptChanges()
                            '     Dim dtFinal As DataTable = dtDebit.Copy()
                            ' dtFinal.Merge(dtdb)
                            Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                        Else
                            Session("DT_TDSDebitledger" + hidGID.Value) = dtdb
                        End If
                        '-----Debit----

                    End If
                Else
                    pnltds.CssClass = "hiddencol"
                    If hidid.Value = 0 Then
                        Session("DT_TDSDebitledger" + hidGID.Value) = CreateLedgerTable()
                        Session("DT_TDSCreditledger" + hidGID.Value) = CreateLedgerTable()
                    Else
                        Dim dt As New DataTable
                        dt = CType(Session("DT_TDSCreditledger" + hidGID.Value), DataTable)
                        If Not dt Is Nothing Then
                            If dt.Rows.Count >= 1 Then
                                If dt.Rows.Count > 0 Then
                                    For i As Integer = 0 To dt.Rows.Count - 1
                                        dt.Rows(i)("ICURRENT_AMD") = "d"
                                    Next
                                End If
                                dt.AcceptChanges()
                            End If
                        End If
                        Session("DT_TDSCreditledger" + hidGID.Value) = dt
                        Dim dtDebit As New DataTable
                        dtDebit = CType(Session("DT_TDSDebitledger" + hidGID.Value), DataTable)
                        If Not dtDebit Is Nothing Then
                            If dtDebit.Rows.Count >= 1 Then
                                If dtDebit.Rows.Count > 0 Then
                                    For i As Integer = 0 To dtDebit.Rows.Count - 1
                                        dtDebit.Rows(i)("ICURRENT_AMD") = "d"
                                    Next
                                End If
                                dtDebit.AcceptChanges()
                            End If
                        End If
                        Session("DT_TDSDebitledger" + hidGID.Value) = dtDebit
                    End If
                End If
            End If
            DataBinder()
            DDlTds.Focus()
            UpdatePanel1.Update()

        Catch ex As Exception
        End Try
    End Sub


    Function sb_checksimilarity()
        Try
            Dim similarity As Double
            Dim FileID As String
            Dim dtimage As DataTable
            dtimage = Session("image" + hidGID.Value)
            Dim Filter() = Nothing
            Dim GSTNO As String = ""
            Dim ds As New DataSet
            GSTNO = SB_GETGSTNO()
            If Not GSTNO Is Nothing Then
                Filter = GSTNO.Split("^")

            End If
            ' Fetch file from database
            Using con As New SqlConnection(strcon)
                '  Using cmd As New SqlCommand("SELECT FileID, FileName,  FileContent FROM UploadedFiles WHERE FileID = @FileID", con)
                Using cmd As New SqlCommand("USP_S_FileSimilaritycheck", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                    If Not Filter(0) Is Nothing AndAlso Filter(0) <> "" Then
                        cmd.Parameters.Add("@GSTNO", SqlDbType.VarChar).Value = Filter(0)
                    Else
                        cmd.Parameters.Add("@GSTNO", SqlDbType.VarChar).Value = ""
                    End If
                    If Not Filter(1) Is Nothing AndAlso Filter(1) <> "" Then
                        cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = Filter(1)
                    Else
                        cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = ""
                    End If
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(ds)
                        '  Session("image" + hidGID.Value) = dtimage
                    End Using
                End Using
            End Using
            Dim newHash As String = dtimage.Rows(0)("PerceptualHash")

            ' =========================
            ' STEP 3: SIMILARITY CHECK
            ' =========================
            Dim isSimilar As Boolean = False
            Dim matchDetails As String = ""

            For Each row As DataRow In ds.Tables(0).Rows

                Dim oldHash As String = row("PerceptualHash").ToString()

                similarity =
                    GetSimilarity(newHash, oldHash)

                If similarity >= 90 Then
                    isSimilar = True
                    matchDetails =
                        "Similar File Found: " &
                        " (" & similarity.ToString("0.00") & "%)"
                    Exit For
                End If

            Next

            ' =========================
            ' STEP 4: DECISION
            ' =========================
            If isSimilar Then

                FileID &= ds.Tables(0).Rows(0)("FileID")


            End If
            Return FileID
        Catch ex As Exception
        End Try
    End Function
    Function SB_GETGSTNO()
        Try
            Dim GSTNO As String = ""
            Using con As New SqlConnection(strcon)
                '  Using cmd As New SqlCommand("SELECT FileID, FileName,  FileContent FROM UploadedFiles WHERE FileID = @FileID", con)
                Using cmd As New SqlCommand("USP_S_GetGSTNO", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@FileID", SqlDbType.Int).Value = HidFileId.Value
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(ds)
                        '  Session("image" + hidGID.Value) = dtimage
                    End Using
                End Using
            End Using

            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    GSTNO = IIf(IsDBNull(ds.Tables(0).Rows(0)("GSTNO")), "", ds.Tables(0).Rows(0)("GSTNO"))
                End If
                If ds.Tables(0).Rows.Count > 0 Then
                    GSTNO &= "^" & IIf(IsDBNull(ds.Tables(0).Rows(0)("SupplierName")), "", ds.Tables(0).Rows(0)("SupplierName"))
                End If
            End If

            Return GSTNO
        Catch ex As Exception

        End Try
    End Function


    Public Function GetSimilarity(hash1 As String, hash2 As String) As Double

        If String.IsNullOrEmpty(hash1) OrElse String.IsNullOrEmpty(hash2) Then
            Return 0
        End If

        Dim len As Integer = Math.Min(hash1.Length, hash2.Length)
        Dim diff As Integer = 0

        For i As Integer = 0 To len - 1
            If hash1(i) <> hash2(i) Then diff += 1
        Next

        Return (1 - (diff / len)) * 100

    End Function


End Class
