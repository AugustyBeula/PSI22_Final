Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_JC_Labour
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim lblerrmsg1 As Label
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strparam As String
    Dim ParentObj As Object
    Dim objSL As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrFourthdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim intRow As Int16

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            ' usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrFourthdLevel = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrFourthdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            ' usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrFourthdLevel = CType(ParentObj.FindControl("FourthLevel"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)

            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)

            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try
            CalculateTotals()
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


        'Cancel = True
        Try
            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            '  Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            'Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("gd_jc_labour"), DataTable)
            'Dim dr() As DataRow
            'dr = dtPurBill.Select("Description='" & txtDesc.Text & "'")
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg1.Text = "Description - Duplication"
            'Else
            '    Cancel = True
            'End If
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim SaleServiceDetailID As HiddenField = CType(headerRow.FindControl("txt_JobServiceID"), HiddenField)
            Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), DataTable)
            Dim dr() As DataRow
            dr = dtPurBill.Select("Description='" & txtDesc.Text & "' AND JobServiceID <> " & SaleServiceDetailID.Value)
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg1.Text = "Description - Duplication"
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 1 Then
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
            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Dim GVIdeaGrid As GridView = CType(usrctrFourthdLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            '  Dim jobstatus As DropDownList = CType(ParentObj.parent.FindControl("jobstatus"), DropDownList)
            Dim dt As New DataTable
            Dim dbac As New DBAccess.DBAccess
            ' Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            '    Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            ' txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txtJobCompletedDate As TextBox = CType(ParentObj.Parent.FindControl("txtCompleteDate"), TextBox)

            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 1)
            strparam &= dbac.fn_concat("JobCompletedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtJobCompletedDate.Text, 0)

            astrData.Add(strparam)
            astrSql.Add("SP_00966_S_JobCompletion")
            astrNme.Add("Seljc")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                If ds.Tables("Seljc").Rows.Count > 0 Then
                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then
                        HttpContext.Current.Session("gd_jc_labour" + "_" + GID) = ds.Tables("Seljc1")
                        If ds.Tables("Seljc1").Rows.Count > 0 Then
                            usrctrlSecondLevel.GridViewDataBind("gd_jc_labour" + "_" + GID)
                            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
                        End If
                    Else
                        HttpContext.Current.Session("gd_jc_labour" + "_" + GID) = ds.Tables("Seljc1")
                        If ds.Tables("Seljc1").Rows.Count > 0 Then
                            usrctrlSecondLevel.GridViewDataBind("gd_jc_labour" + "_" + GID)
                            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
                        End If
                    End If
                End If
            End If

            Dim JobStatus As DropDownList = CType(Me.ParentObj.FindControl("JobStatus"), DropDownList)
            If JobStatus.Enabled = False Then
                objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
            End If
            CalculateTotals()
            If JobStatus.SelectedValue <> 1 Then
                Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
                btnGridAdd.Style.Add("display", "none")
            Else
                Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
                btnGridAdd.Style.Add("display", "table-cell")
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub



    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txtDesc.Text Then
                    Cancel = False
                    lblerrmsg1.Text = "Description - Duplication"
                    Exit For
                End If
            Next

            'dr = dtPurBill.Select("Description='" & txtDesc.Text & "'")
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg1.Text = "Description - Duplication"
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Cancel = True
            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            'objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("FourthLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), DataTable)
            Dim dr() As DataRow
            dr = dtPurBill.Select("Description='" & txtDesc.Text & "'")
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg1.Text = "Description - Duplication"
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "gd_jc_labour" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try

            If HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Request.QueryString("StockOutSPflag") <> Nothing Then
                objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
            End If
            CalculateTotals()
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

            dt = CType(HttpContext.Current.Session("gd_jc_spares" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


            If (Not HttpContext.Current.Session("gd_jc_spares" + "_" + GID) Is Nothing) Then
                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtlabour As System.Data.DataTable

            dtlabour = CType(HttpContext.Current.Session("gd_jc_labour" + "_" + GID), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double

            Dim drlabour() As Data.DataRow
            drlabour = dbac.fn_UpdateDetail_Dt_DX(dtlabour)


            If (Not HttpContext.Current.Session("gd_jc_labour" + "_" + GID) Is Nothing) Then
                For intj = 0 To drlabour.Length - 1
                    dbltotothamt += CDbl(drlabour(intj)("Amount"))
                Next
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

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
