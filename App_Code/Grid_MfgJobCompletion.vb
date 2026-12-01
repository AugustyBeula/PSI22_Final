Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Collections
Imports System.Collections.Generic

Public Class Grid_MfgJobCompletion
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As New System.Web.UI.Control
    Dim objGridGen As New GridGen
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As New Label
    Dim lblerrmsg1 As Label

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessJC_Consumable"), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim cboJobItem As DropDownList = CType(ParentObj.Parent.FindControl("cboJobItem"), DropDownList)
            Dim strparam As String = ""

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim dbltxValue As Double

                    strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboJobItem.SelectedValue, 0)

                    astrData.Add(strparam)
                    astrSql.Add("SP_02613_S_txmfg_ConsumableCosts")
                    astrNme.Add("ConsumableCosts")


                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                    'HttpContext.Current.Session("DT_ConsumableGrid") = ds.Tables("ConsumableCosts")

                    If Not ds Is Nothing Then
                        dt = ds.Tables("ConsumableCosts")
                        If dt.Rows.Count > 0 Then
                            HttpContext.Current.Session("SessJC_Consumable") = dt
                            'HttpContext.Current.Session("DT_ConsumableGrid") = dt
                            usrctrlSecondLevel.GridViewDataBind("SessJC_Consumable")
                            objGridGen.sb_FocusTxt("txt_Description", ParentObj, usrctrlSecondLevel)
                        End If
                        If ds.Tables("ConsumableCosts1").Rows.Count > 0 Then
                            Dim dblAllowAdd As Double = 0
                            dblAllowAdd = IIf(IsDBNull(ds.Tables("ConsumableCosts1").Rows(0)("FormStatus")), 0, ds.Tables("ConsumableCosts1").Rows(0)("FormStatus"))
                            If dblAllowAdd = 0 Then
                                btnGridAdd.Style.Add("display", "none")
                            Else
                                btnGridAdd.Style.Add("display", "table-cell")
                            End If
                        End If
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If



           

            'Dim intIndex As Integer, bolAllowDelete As Boolean
            ''For intIndex = 0 To dt.Rows.Count - 1
            ''    If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
            ''        If dt.Rows(intIndex)("AllowDeletion") > 0 Then
            ''            bolAllowDelete = False
            ''            Exit For
            ''        Else
            ''            bolAllowDelete = True
            ''        End If
            ''    End If
            ''Next
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'If bolAllowDelete = False Then
            '    Dim btnDelete As HtmlInputButton
            '    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '    btnDelete.Disabled = True
            'End If
            'shanmuga/*
            'Dim dtSummary As DataTable
            'dtSummary = CType(HttpContext.Current.Session("dtSummary"), DataTable)
            'If Not dtSummary Is Nothing Then
            'sbLoadExciseGrid()

            'Else
            ExciseGrid()
            'End If
            '*/
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub ExciseGrid()
        Try
            Dim intIndex As Integer
            Dim ds As New DataSet
            Dim dblgvTotal As Double
            Dim upnlgvwSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlgvwSummary"), UpdatePanel)
            Dim gvwSummary As GridView = CType(ParentObj.Parent.FindControl("gvwSummary"), GridView)
            Dim hidSummaryFlag As HiddenField = CType(ParentObj.Parent.FindControl("hidSummaryFlag"), HiddenField)
            Dim Hidid As HiddenField = CType(ParentObj.Parent.FindControl("hidid"), HiddenField)
            Dim cboJobItem As DropDownList = CType(ParentObj.Parent.FindControl("cboJobItem"), DropDownList)
            
            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Persent As New DataColumn("%")
            Dim Value As New DataColumn("Value")
            dttot.Columns.Add(Description)
            dttot.Columns.Add(Persent)
            dttot.Columns.Add(Value)
            Dim Dv() As Data.DataRow
            dblgvTotal = GridTotalSummary()
           
            Dim strParamval As String = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
            strParamval &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboJobItem.SelectedValue, 0)
            ds = dbac.fn_sp_DataSet("SP_02613_S_GetSummaryDetail", strParamval)

            Dim dbltxValue As Double
            Dim dbltmJobStatus As Double
            Dim dsSummary As New DataSet
            dsSummary = dbac.fn_sp_DataSet("SP_02613_S_txMfgjobs", strParamval)
            If Not dsSummary Is Nothing Then
                If dsSummary.Tables(0).Rows.Count > 0 Then
                    dbltmJobStatus = IIf(IsDBNull(dsSummary.Tables(0).Rows(dsSummary.Tables(0).Rows.Count - 1)("JobStatus")), 0, dsSummary.Tables(0).Rows(dsSummary.Tables(0).Rows.Count - 1)("JobStatus"))
                    dbltxValue = IIf(IsDBNull(dsSummary.Tables(0).Rows(dsSummary.Tables(0).Rows.Count - 1)("Value")), 0, dsSummary.Tables(0).Rows(dsSummary.Tables(0).Rows.Count - 1)("Value"))
                End If
            End If

            If (dbltxValue > 0) And (dbltmJobStatus = 1) Then
                HttpContext.Current.Session("gvSummary") = dsSummary.Tables(0)
                gvwSummary.DataSource = dsSummary.Tables(0)
                gvwSummary.DataBind()
                upnlgvwSummary.Update()
                For intIndex = 0 To dsSummary.Tables(0).Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    Dim lblValue As Label = CType(gvwSummary.Rows(intIndex).FindControl("lblValue"), Label)
                    txtPercent.Text = IIf(IsDBNull(dsSummary.Tables(0).Rows(intIndex)("%")), "", dsSummary.Tables(0).Rows(intIndex)("%"))
                Next
            Else
                Dim dblProcessLoss As Double
                Dim dblExciseDuty As Double
                Dim dblIndirectExpenses As Double


                If ds.Tables(0).Rows.Count > 0 Then
                    dblProcessLoss = IIf(IsDBNull(ds.Tables(0).Rows(0)("Value")), 0, ds.Tables(0).Rows(0)("Value"))
                    dblExciseDuty = IIf(IsDBNull(ds.Tables(0).Rows(1)("Value")), 0, ds.Tables(0).Rows(1)("Value"))
                    dblIndirectExpenses = IIf(IsDBNull(ds.Tables(0).Rows(2)("Value")), 0, ds.Tables(0).Rows(2)("Value"))
                Else
                    dblProcessLoss = 0
                    dblExciseDuty = 0
                    dblIndirectExpenses = 0
                End If



                Dim dblRowtot As Double
                dblRowtot = 0

                'Row for Raw Meterial Cost
                drtot = dttot.NewRow
                drtot("Description") = "Raw Material Cost"
                drtot("%") = System.DBNull.Value
                Dim dblRawMaterialCost As Double
                If ds.Tables(1).Rows.Count > 0 Then
                    dblRawMaterialCost = IIf(IsDBNull(ds.Tables(1).Rows(0)("RMC")), "0", ds.Tables(1).Rows(0)("RMC"))
                Else
                    dblRawMaterialCost = 0
                End If
                drtot("Value") = Format(dblRawMaterialCost, "F")
                dblRowtot = dblRawMaterialCost
                dttot.Rows.Add(drtot)


                'Row for Process Loss
                drtot = dttot.NewRow
                drtot("Description") = "Process Loss %"
                Dim dblPLPercent As Double
                dblPLPercent = dblProcessLoss
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Process Loss %" Then
                        dblPLPercent = CDbl(txtPercent.Text)
                    End If
                Next
                drtot("%") = Format(dblPLPercent, "F")
                Dim dblProcessLossValue As Double
                Dim dblPercentPL As Double
                dblPercentPL = 0
                dblProcessLossValue = Format(((dblRowtot * dblProcessLoss) / 100), "F")
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Process Loss %" Then
                        If txtPercent.Text = "" Then
                            txtPercent.Text = dblProcessLoss
                        End If
                        dblPercentPL = CDbl(txtPercent.Text)
                        If dblRowtot = 0 Then
                        Else
                            dblProcessLossValue = Format(((dblRowtot * dblPercentPL) / 100), "F")
                        End If
                    End If
                Next
                dblRowtot = dblRowtot + dblProcessLossValue
                drtot("Value") = Format(dblProcessLossValue, "F")
                dttot.Rows.Add(drtot)


                'Row for Direct Expenses
                drtot = dttot.NewRow
                drtot("Description") = "Direct Expenses"
                Dim dblDEPercent As Double
                dblDEPercent = 0
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Direct Expenses" Then
                        dblDEPercent = CDbl(txtPercent.Text)
                    End If
                Next
                drtot("%") = Format(dblDEPercent, "F")
                Dim dblDirectExpValue As Double
                dblDirectExpValue = 0
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Direct Expenses" Then
                        If txtPercent.Text = "" Then
                            txtPercent.Text = "0"
                        End If
                        dblDirectExpValue = CDbl(txtPercent.Text)

                    End If
                Next
                drtot("Value") = Format(dblDirectExpValue, "F")
                dblRowtot = dblRowtot + dblDirectExpValue
                dttot.Rows.Add(drtot)

                'Row for Consumable Cost
                drtot = dttot.NewRow
                drtot("Description") = "Consumable Cost"
                drtot("%") = System.DBNull.Value
                drtot("Value") = Format(dblgvTotal, "F")
                dblRowtot = dblRowtot + dblgvTotal
                dttot.Rows.Add(drtot)

                'Row for Production Expenses
                drtot = dttot.NewRow
                drtot("Description") = "Production Expenses"
                Dim dtPE As New DataTable
                Dim dblPETotal As Double = 0
                dtPE = CType(HttpContext.Current.Session("dtProductionExpenses"), DataTable)
                For intIndex = 0 To dtPE.Rows.Count - 1
                    dblPETotal = dblPETotal + dtPE.Rows(intIndex)("Value")
                Next
                drtot("%") = System.DBNull.Value
                drtot("Value") = Format(dblPETotal, "F")
                dblRowtot = dblRowtot + dblPETotal
                dttot.Rows.Add(drtot)


                'Row for Packing Cost
                drtot = dttot.NewRow
                drtot("Description") = "Packing Cost"
                Dim dblPCPercent As Double
                dblPCPercent = 0
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Packing Cost" Then
                        dblPCPercent = CDbl(txtPercent.Text)
                    End If
                Next
                drtot("%") = Format(dblPCPercent, "F")
                Dim dblPCValue As Double
                dblPCValue = 0
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Packing Cost" Then
                        If txtPercent.Text = "" Then
                            txtPercent.Text = 0
                        End If
                        dblPCValue = CDbl(txtPercent.Text)
                    End If
                Next
                drtot("Value") = Format(dblPCValue, "F")
                dblRowtot = dblRowtot + dblPCValue
                dttot.Rows.Add(drtot)

                ''Row for Excise Duty
                'drtot = dttot.NewRow
                'drtot("Description") = "Excise Duty %"
                'Dim dblEDPercent As Double
                'dblEDPercent = dblExciseDuty
                'For intIndex = 0 To gvwSummary.Rows.Count - 1
                '    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                '    If gvwSummary.Rows(intIndex).Cells(0).Text = "Excise Duty" Then
                '        dblEDPercent = CDbl(txtPercent.Text)
                '    End If
                'Next
                'drtot("%") = Format(dblEDPercent, "F")
                'Dim dblEDValue As Double
                'dblEDValue = ((dblRowtot * dblExciseDuty) / 100)
                'For intIndex = 0 To gvwSummary.Rows.Count - 1
                '    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                '    If gvwSummary.Rows(intIndex).Cells(0).Text = "Excise Duty" Then
                '        If txtPercent.Text = "" Then
                '            txtPercent.Text = dblExciseDuty
                '        End If
                '        dblEDValue = ((dblRowtot * CDbl(txtPercent.Text)) / 100)
                '    End If
                'Next
                'drtot("Value") = Format(dblEDValue, "F")
                'dblRowtot = dblRowtot + dblEDValue
                'dttot.Rows.Add(drtot)

                'Row for Indirect Expenses
                drtot = dttot.NewRow
                drtot("Description") = "Indirect Expenses %"
                Dim dblIEPercent As Double
                dblIEPercent = dblIndirectExpenses
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Indirect Expenses %" Then
                        dblIEPercent = CDbl(txtPercent.Text)
                    End If
                Next
                drtot("%") = Format(dblIEPercent, "F")
                Dim dblIEValue As Double
                dblIEValue = ((dblRowtot * dblIndirectExpenses) / 100)
                For intIndex = 0 To gvwSummary.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    If gvwSummary.Rows(intIndex).Cells(0).Text = "Indirect Expenses %" Then
                        If txtPercent.Text = "" Then
                            txtPercent.Text = dblIndirectExpenses
                        End If
                        dblIEValue = ((dblRowtot * CDbl(txtPercent.Text)) / 100)
                    End If
                Next
                drtot("Value") = Format(dblIEValue, "F")
                dblRowtot = dblRowtot + dblIEValue
                dttot.Rows.Add(drtot)

                'Row for total 
                drtot = dttot.NewRow
                drtot("Description") = "Total"
                drtot("%") = System.DBNull.Value
                drtot("Value") = Format(dblRowtot, "F")
                dttot.Rows.Add(drtot)
                dttot.AcceptChanges()

                HttpContext.Current.Session("gvSummary") = dttot
                gvwSummary.DataSource = dttot
                gvwSummary.DataBind()
                upnlgvwSummary.Update()

                

                'Enable the particular controls of the gird 
                For intIndex = 0 To dttot.Rows.Count - 1
                    Dim txtPercent As TextBox = CType(gvwSummary.Rows(intIndex).FindControl("txtPercent"), TextBox)
                    Dim lblValue As Label = CType(gvwSummary.Rows(intIndex).FindControl("lblValue"), Label)
                    txtPercent.Text = IIf(IsDBNull(dttot.Rows(intIndex)("%")), "", dttot.Rows(intIndex)("%"))
                    If dttot.Rows(intIndex)("Description") = "Process Loss %" Then
                        txtPercent.Enabled = True
                    End If
                    If dttot.Rows(intIndex)("Description") = "Direct Expenses" Then
                        txtPercent.Enabled = True
                    End If
                    If dttot.Rows(intIndex)("Description") = "Packing Cost" Then
                        txtPercent.Enabled = True
                    End If
                    If dttot.Rows(intIndex)("Description") = "Indirect Expenses %" Then
                        txtPercent.Enabled = True
                    End If
                Next
            End If

            Disable_AMDV()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub Disable_AMDV()
        Dim amdvc As Object
        Dim UpdatePanelCtrl As UpdatePanel
        UpdatePanelCtrl = ParentObj.Parent.FindControl("UpdatePanelCtrl")
        amdvc = ParentObj.Parent.FindControl("AMDVC")
        Dim btnDelete As HtmlInputButton
        btnDelete = CType(amdvc.FindControl("btnDel"), HtmlInputButton)
        btnDelete.Style.Add("display", "none")
        Dim btnlist As HtmlInputButton
        btnlist = CType(amdvc.FindControl("btnSearch"), HtmlInputButton)
        btnlist.Style.Add("display", "none")
        Dim btnreport As HtmlInputButton
        btnreport = CType(amdvc.FindControl("btnReport"), HtmlInputButton)
        btnreport.Style.Add("display", "none")
        Dim btnPrint As HtmlInputButton
        btnPrint = CType(amdvc.FindControl("btnPrint"), HtmlInputButton)
        btnPrint.Style.Add("display", "none")
        UpdatePanelCtrl.Update()
    End Sub
    Public Function GridTotalSummary() As Double
        Dim intIndex As Integer
        Dim dtgvIdea As New DataTable
        Dim dblgvTot As Double
        dblgvTot = 0
        dtgvIdea = CType(HttpContext.Current.Session("SessJC_Consumable"), DataTable)
        For intIndex = 0 To dtgvIdea.Rows.Count - 1
            dblgvTot = dblgvTot + IIf(IsDBNull(dtgvIdea.Rows(intIndex)("Value")), 0, dtgvIdea.Rows(intIndex)("Value"))
        Next
        Return dblgvTot
    End Function

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        ExciseGrid()
        'UpdateConsumableGrid()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        ExciseGrid()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        ExciseGrid()
        'UpdateConsumableGrid()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdCConsumableCostGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDecription As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)

           

            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessJC_Consumable"), DataTable)
            Dim dr() As DataRow
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(1).Text = Trim(txtDecription.Text) Then
                    Cancel = False
                    lblerrmsg.Text = "Description - Duplication"
                    Exit For
                End If
            Next
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
          
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Return "SessJC_Consumable"
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("grdCConsumableCostGrid"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        ExciseGrid()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    'Public Sub UpdateConsumableGrid()
    '    Try
    '        Dim dtConsumableGrid As DataTable
    '        Dim dtJobBasedConsuGrid As DataTable
    '        dtConsumableGrid = HttpContext.Current.Session("DT_ConsumableGrid")
    '        dtJobBasedConsuGrid = HttpContext.Current.Session("SessJC_Consumable")
    '        Dim dr() As DataRow
    '        For inti As Integer = 0 To dtJobBasedConsuGrid.Rows.Count - 1
    '            If dtConsumableGrid.Rows.Count > 0 Then
    '                dr = dtConsumableGrid.Select("BaseItemID =" & dtJobBasedConsuGrid.Rows(inti)("BaseItemID") & "AND Description = '" & Trim(dtJobBasedConsuGrid.Rows(inti)("Description")) & "'")
    '                If dr.Length > 0 Then
    '                    dr(0)("Value") = dr(0)("Value")
    '                    dtConsumableGrid.AcceptChanges()
    '                Else
    '                    dtConsumableGrid.ImportRow(dtJobBasedConsuGrid.Rows(inti))
    '                    dtConsumableGrid.AcceptChanges()
    '                End If
    '            Else
    '                dtConsumableGrid.ImportRow(dtJobBasedConsuGrid.Rows(inti))
    '                dtConsumableGrid.AcceptChanges()
    '            End If
    '        Next

    '        HttpContext.Current.Session("DT_ConsumableGrid") = dtConsumableGrid

    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class
