Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_JC_Spares
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim lblerrmsg1 As Label
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strparam As String
    Dim ParentObj As Object
    Dim objSL As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim intRow As Int16
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            Dim cboJobStatus As DropDownList = CType(ParentObj.Parent.FindControl("JobStatus"), DropDownList)
            Dim pnlJobStatus As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlJobStatus"), UpdatePanel)
            cboJobStatus.Enabled = False
            pnlJobStatus.Update()
            Cancel = True
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Cancel = True
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("gd_jc_spares" + "_" + GID), DataTable)
            'If dt.Rows(intRow)("AllowDeletion") = 1 Or dt.Rows(intRow)("isservice") = 0 Then
            If dt.Rows(intRow)("isservice") = 0 Then
                lbex.Text = "Cannot be removed"
                Cancel = False
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            Dim cboJobStatus As DropDownList = CType(ParentObj.Parent.FindControl("JobStatus"), DropDownList)
            Dim pnlJobStatus As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlJobStatus"), UpdatePanel)
            cboJobStatus.Enabled = True
            pnlJobStatus.Update()
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)

            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txtJobCompletedDate As TextBox = CType(ParentObj.Parent.FindControl("txtCompleteDate"), TextBox)
            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            txtqty.Attributes.Add("disabled", True)

            Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            Dim txtFixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txtSaleRate.Attributes.Add("disabled", True)
                ''txtFixedRate.Attributes.Add("disabled", True)
                txt_IDisPer.Attributes.Add("disabled", True)
                txt_CDisPer.Attributes.Add("disabled", True)
            End If

            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 1)
            strparam &= dbac.fn_concat("JobCompletedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtJobCompletedDate.Text, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_00966_S_JobCompletion")
            astrNme.Add("Seljc")

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables("seljc").Rows.Count > 0 Then
                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then
                        If ds.Tables("Seljc").Rows(0)("JobStatus") = 1 Then
                            HttpContext.Current.Session("gd_jc_spares" + "_" + GID) = ds.Tables("Seljc2")
                            If ds.Tables("Seljc2").Rows.Count > 0 Then
                                usrctrlSecondLevel.GridViewDataBind("gd_jc_spares" + "_" + GID)
                                objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
                            End If
                            'shan  End If
                        Else
                            HttpContext.Current.Session("gd_jc_spares") = ds.Tables("Seljc3")
                            If ds.Tables("Seljc3").Rows.Count > 0 Then
                                usrctrlSecondLevel.GridViewDataBind("gd_jc_spares" + "_" + GID)
                                objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
                            End If
                        End If
                    End If
                End If
            End If
            'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "none")

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'Dim dt As DataTable = CType(HttpContext.Current.Session("SessSOB"), DataTable)
            'Dim dritem() As DataRow
            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboJobStatus As DropDownList = CType(ParentObj.Parent.FindControl("JobStatus"), DropDownList)
            Dim pnlJobStatus As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlJobStatus"), UpdatePanel)
            cboJobStatus.Enabled = False
            pnlJobStatus.Update()
            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Cancel = True
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("gd_jc_spares" + "_" + GID), DataTable)
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            If dt.Rows(intRow)("isservice") = 0 Then
                lbex.Text = "Cannot be update"
                Cancel = True
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "gd_jc_spares" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            CalculateTotals()
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("gd_jc_spares" + "_" + GID, usrctrThirdLevel)
            If HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Request.QueryString("StockOutSPflag") <> Nothing Then
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            End If
            'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "none")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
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

    Public Sub CalculateTotals()

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim hidtotamount As HiddenField = CType(ParentObj.Parent.FindControl("hidtotamount"), HiddenField)
            Dim totalamt As Double, j As Integer
            Dim dt As DataTable
            '    hidtotamount.Value = 0
            dt = CType(HttpContext.Current.Session("gd_jc_spares" + "_" + GID), System.Data.DataTable)
            If Not dt Is Nothing Then
                Dim Dvaq() As Data.DataRow

                Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


                If (Not HttpContext.Current.Session("gd_jc_spares" + "_" + GID) Is Nothing) Then
                    For j = 0 To Dvaq.Length - 1
                        totalamt += Dvaq(j)("Amount")
                    Next
                    ' hidtotamount.Value = totalamt
                End If

            End If
            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtlabour As System.Data.DataTable

            dtlabour = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double
            If Not dtlabour Is Nothing Then
                Dim drlabour() As Data.DataRow
                drlabour = dbac.fn_UpdateDetail_Dt_DX(dtlabour)


                If (Not HttpContext.Current.Session("gd_jc_labour" + "_" + GID) Is Nothing) Then
                    For intj = 0 To drlabour.Length - 1
                        dbltotothamt += CDbl(drlabour(intj)("Amount"))
                    Next
                End If

            End If


            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

            Dim Total As HiddenField = CType(ParentObj.Parent.FindControl("hidamount"), HiddenField)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Service Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Spares Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt + dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            dttot.AcceptChanges()


            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            hidtotamount.Value = Format(totalamt + dbltotothamt, "F")
            pnlGridTotal.Update()


        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    'Public Sub CalculateTotals()
    '    Try

    '        Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
    '        Dim dt As DataTable = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)
    '        Dim Dvaq() As Data.DataRow

    '        If Not HttpContext.Current.Session("SessSI") Is Nothing Then


    '            Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

    '            For j = 0 To Dvaq.Length - 1
    '                totalamt += Dvaq(j)("Amount")
    '            Next
    '        End If

    '        Dim dttax As DataTable = CType(HttpContext.Current.Session("InvTax"), System.Data.DataTable)

    '        If Not HttpContext.Current.Session("InvTax") Is Nothing Then

    '            Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
    '            For j = 0 To Dvaq.Length - 1
    '                totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
    '            Next
    '        End If


    '        Dim dtother As System.Data.DataTable

    '        dtother = CType(HttpContext.Current.Session("DT_OthCharge"), System.Data.DataTable)

    '        Dim intj As Integer

    '        If (Not HttpContext.Current.Session("DT_OthCharge") Is Nothing) Then
    '            For intj = 0 To dtother.Rows.Count - 1
    '                dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
    '            Next
    '        End If


    '        Dim dtlcg As System.Data.DataTable

    '        dtlcg = CType(HttpContext.Current.Session("InvLabChg"), System.Data.DataTable)
    '        Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal

    '        If (Not HttpContext.Current.Session("InvLabChg") Is Nothing) Then
    '            For intj = 0 To dtlcg.Rows.Count - 1
    '                totalSeramt += CDbl(dtlcg.Rows(intj)("Amount_Item"))
    '                totalSerTaxAmt += CDbl(dtlcg.Rows(intj)("Amount_Tax"))
    '            Next
    '        End If


    '        Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
    '        Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

    '        Dim dttot As New DataTable()
    '        Dim drtot As DataRow
    '        Dim Description As New DataColumn("Description")
    '        Dim Amount As New DataColumn("Amount")

    '        dttot.Columns.Add(Description)
    '        dttot.Columns.Add(Amount)

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Total Amount"
    '        drtot("Amount") = Format(totalamt, "F")
    '        dttot.Rows.Add(drtot)

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Total Tax Amount"
    '        drtot("Amount") = Format(totaltaxamt, "F")
    '        dttot.Rows.Add(drtot)

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Total Other Amount"
    '        drtot("Amount") = Format(dbltotothamt, "F")
    '        dttot.Rows.Add(drtot)

    '        Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
    '        If ddagainst.SelectedValue = "4" Then
    '            drtot = dttot.NewRow
    '            drtot("Description") = "Total Labor Charges"
    '            drtot("Amount") = Format(totalSeramt, "F")
    '            dttot.Rows.Add(drtot)

    '            Dim hidservicetaxyesno As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxyesno"), HiddenField)

    '            If hidservicetaxyesno.Value = "yes" Then
    '                drtot = dttot.NewRow
    '                drtot("Description") = "Total Service Tax Amount"
    '                drtot("Amount") = Format(totalSerTaxAmt, "F")
    '                dttot.Rows.Add(drtot)
    '            End If
    '        End If

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Sub Total Amount"
    '        drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt, "F")
    '        dttot.Rows.Add(drtot)

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Round Off"
    '        drtot("Amount") = Format(Math.Round(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt) - (dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt), "F")
    '        dttot.Rows.Add(drtot)

    '        drtot = dttot.NewRow
    '        drtot("Description") = "Grand Total Amount"
    '        drtot("Amount") = Format(Math.Round(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt), "F")
    '        dttot.Rows.Add(drtot)
    '        dttot.AcceptChanges()
    '        gvtotal.DataSource = dttot
    '        gvtotal.DataBind()
    '        pnlGridTotal.Update()
    '    Catch ex As Exception
    '        CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

End Class
