Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Web.UI.CssClassPropertyAttribute
Public Class Grid_ProductionIssues
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim ds As DataSet = New DataSet()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim lblerrmsg As New Label
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            '    Dim txt_Itemid As HiddenField
            '    Dim txtItem As TextBox
            '    Dim txt_Rate As TextBox
            '    Dim txt_uom As TextBox
            '    Dim txt_uomid As HiddenField
            '    Dim txt_Amount As TextBox
            '    Dim txt_QtyIssued As TextBox
            '    Dim txtPartnumber As TextBox
            '    Dim txtUOMScale As HiddenField
            '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            '    Dim dbac As New DBAccess.DBAccess

            '    txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            '    txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            '    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            '    txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            '    txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            '    txt_QtyIssued = CType(headerRow.FindControl("txt_QtyIssued"), TextBox)
            '    txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            '    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            '    txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            '    Dim ds As DataSet = New DataSet()


            '    Dim strparam As String = ""

            '    strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0)
            '    ds = dbac.fn_sp_DataSetTblNm("sp_00894_S_ItemsDet", strparam, "SIss")

            '    If Not ds Is Nothing Then
            '        If (ds.Tables("SIss").Rows.Count > 0) Then
            '            txtItem.Text = ds.Tables("SIss").Rows(0)("itemname")
            '            txt_Itemid.Value = ds.Tables("SIss").Rows(0)("itemid")
            '            txt_QtyIssued.Text = "0"
            '            txt_uom.Text = ds.Tables("SIss").Rows(0)("UOMName")
            '            txt_uomid.Value = ds.Tables("SIss").Rows(0)("UOMId")
            '            txtUOMScale.Value = ds.Tables("SIss").Rows(0)("uomscale")
            '        End If
            '    End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_spiss As HtmlInputHidden = CType(Me.ParentObj.FindControl("hidspiss"), HtmlInputHidden)
            Dim dt As New DataTable
            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)
            Dim grdJobDetails As GridView = CType(Me.ParentObj.FindControl("grdJobDetails"), GridView)
            Dim upnlGrdJobDet As UpdatePanel = CType(Me.ParentObj.FindControl("upnlGrdJobDet"), UpdatePanel)

            Dim cboStage As DropDownList = CType(Me.ParentObj.FindControl("cboStage"), DropDownList)
            'Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)

            Dim ArSQL As New ArrayList
            Dim ArTblNm As New ArrayList
            Dim ArParam As New ArrayList
            Dim strGrdItemDet As String = ""

            Dim dtPIssueSno As New DataTable

            ''If Not HttpContext.Current.Session("SeessReAssignProdIssue") Is Nothing Then
            ''    Dim dtTemp As New DataTable
            ''    dtTemp = CType(HttpContext.Current.Session("SeessReAssignProdIssue"), DataTable)
            ''    HttpContext.Current.Session("SessProductionIss") = dtTemp
            ''End If
            
            If (cboStage.SelectedItem.Value <> "-1") And (cboStage.Items.Count > 2) And (hid_spiss.Value = 0) Then
                Dim dsProdIss As DataSet
                Dim strProdIss As String
                strProdIss = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                strProdIss &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStage.SelectedItem.Value, 0)
                dsProdIss = dbac.fn_sp_DataSet("SP_20354_S_ProdIssueItemDetls", strProdIss)
                HttpContext.Current.Session("SessProductionIss" + "_" + GID) = dsProdIss.Tables(0)
                usrctrlSecondLevel.GridViewDataBind("SessProductionIss" + "_" + GID)
            End If

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdIssueflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_10418_S_ProdIssueDetails", dbac.fn_concat("ProductionIssueId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))

                If Not ds.Tables(1) Is Nothing Then
                    If ds.Tables(1).Rows.Count > 0 Then
                        dt = ds.Tables(1)
                        HttpContext.Current.Session("SessProductionIss" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessProductionIss" + "_" + GID)
                    End If
                End If

                If Not ds.Tables(3) Is Nothing Then
                    If ds.Tables(3).Rows.Count > 0 Then
                        dtPIssueSno = ds.Tables(3)
                        HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) = dtPIssueSno
                        sb_SerialAfterGridLoad()
                    End If
                End If


                objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            End If

            If (HttpContext.Current.Request.QueryString("jobid") <> "0" And HttpContext.Current.Request.QueryString("jobid") <> Nothing) Then
                Dim dsJobId As DataSet


                strGrdItemDet = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("jobid"), 0)
                ArSQL.Add("SP_10422_S_grdJobDetails")
                ArTblNm.Add("grdJobDet")
                ArParam.Add(strGrdItemDet)

                strGrdItemDet = ""
                strGrdItemDet = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0)
                ArSQL.Add("SP_10423_JobCardVsItems")
                ArTblNm.Add("aOptions")
                ArParam.Add(strGrdItemDet)

                strGrdItemDet = ""
                strGrdItemDet = dbac.fn_concat("ProductionIssueId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("jobid"), 0)
                ArSQL.Add("SP_10415_AutoFillGridItems")
                ArTblNm.Add("DetGrid")
                ArParam.Add(strGrdItemDet)

                dsJobId = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


                If Not dsJobId Is Nothing Then

                    If LCase(dsJobId.Tables("aOptions").Rows(0)("Value")) = "one" Then
                        grdJobDetails.DataSource = dsJobId.Tables("grdJobDet")
                        grdJobDetails.DataBind()
                        grdJobDetails.Style.Add("display", "table-cell")
                        upnlGrdJobDet.Update()
                    End If

                End If

                dt = dsJobId.Tables("DetGrid")
                If dt.Rows.Count > 0 Then
                    HttpContext.Current.Session("SessProductionIss" + "_" + GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SessProductionIss" + "_" + GID)
                    objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
                    objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                    Dim uclJobNo As Usr_Ctrl_SearchListVer2 = CType(Me.ParentObj.Parent.FindControl("txtJobNo"), Usr_Ctrl_SearchListVer2)
                    Dim UpdatePaneljobno As UpdatePanel = CType(Me.ParentObj.Parent.FindControl("UpdatePaneljobno"), UpdatePanel)

                    uclJobNo.UsrCtrlText = dt.Rows(0)("No")
                    uclJobNo.UsrCtrlValue = dt.Rows(0)("jobid")
                    uclJobNo.UsrCtrlEnabled = False
                    uclJobNo.UsrCtrl_AcceptChanges()
                    Dim hid_JobDate As HiddenField = CType(Me.ParentObj.FindControl("hid_JobDate"), HiddenField)
                    hid_JobDate.Value = dt.Rows(0)("Date")
                    UpdatePaneljobno.Update()
                Else
                    lblerrmsg1.Text = "Invalid Job Number / This Job Is Not Approved"
                    Exit Sub
                End If
            End If

            Dim i As Integer, bolAllowDelete, bolAllowupdate As Boolean

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)("AllowDeletion") = 1 Then
                    bolAllowDelete = False
                    bolAllowupdate = False
                    Exit For
                Else
                    bolAllowDelete = True
                    bolAllowupdate = True
                End If
            Next
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If Not bolAllowDelete Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If

            If Not bolAllowupdate Then
                Dim btnUpdate As HtmlInputButton
                btnUpdate = CType(amdvc.findcontrol("btnMod"), HtmlInputButton)
                btnUpdate.Disabled = True
            End If

            'Deletion Condition


            'If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdIssueflag") <> Nothing) Then
            '    Dim strparam1 As String
            '    Dim arsql As New ArrayList
            '    Dim ardata As New ArrayList
            '    For i = 0 To dt.Rows.Count - 1
            '        strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
            '        strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
            '        strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
            '        ardata.Add(strparam1)
            '        arsql.Add("SP_00892_s_ChkQty")
            '    Next
            '    ds = dbac.fn_sp_DataSet(arsql, ardata)
            '    For i = 0 To dt.Rows.Count - 1
            '        If (Not ds Is Nothing) Then
            '            If (CInt(ds.Tables(i).Rows(0)("RetQty")) > 0) Then
            '                bolAllowDelete = False
            '            End If
            '        End If
            '    Next
            '    If Not bolAllowDelete Then
            '        Dim btnDelete As HtmlInputButton
            '        btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '        btnDelete.Disabled = True
            '    End If
            'End If
            HideCol()
            
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd

        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txtUomID As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txtTransUomID As HiddenField = CType(headerRow.FindControl("txt_transuomid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtitemid.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Item - Duplication"
                    Exit For
                Else
                    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                    If txt_SerialNoType.Value <> 0 Then
                        sb_SerialBeforeRowAdd(intRow)
                    End If
                End If
            Next


            'If dt.Rows.Count > 0 Then
            '    'dritem = dt.Select("ItemId=" & txtitemid.Value & " And TransUOMID<>" & txtTransUomID.Value)
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        'lblerrmsg1.Text = "PartNumber - With same UOM should be allowed"
            '        lblerrmsg1.Text = "Item - Duplication"
            '    Else
            '        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '        If txt_SerialNoType.Value <> 0 Then
            '            sb_SerialBeforeRowAdd(intRow)
            '        End If
            '    End If
            'End If
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

        Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        'Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        'If txt_SerialNoType.Value <> 0 Then
        '    sb_SerialBeforeRowAdd(intRow)
        'End If

        Dim dt As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + GID), DataTable)

        'If Not dt Is Nothing Then
        '    Dim dr() As DataRow
        '    dr = dbac.fn_UpdateDetail_Dt_X(dt)
        '    If dr.Length > 0 Then
        '        If fnIIsDBNull(dr(intRowIndex)("SerialNoType"), 0) <> 0 Then
        '            sb_SerialBeforeRowAdd(intRowIndex)
        '        End If
        '    End If
        'End If

        objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
        HideCol()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialAfterRowEdit(intRow)
        End If
        HideCol()
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()
        HideCol()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim i As Integer
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + GID), DataTable)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                    If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If
                Else
                    Cancel = False
                    Dim inti As Int16
                    For inti = 0 To dtDC.Rows.Count - 1
                        If dtDC.Rows(intRow)("AllowDeletion") = 1 Then
                            lblerrmsg1.Text = dtDC.Rows(intRow)("PartNumber") & " : " & "Cannot be deleted, already referred"
                        End If
                    Next
                End If
            End If

            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            'Deletion Condition
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdIssueflag") <> Nothing) Then
                Dim strparam1 As String
                Dim arsql As New ArrayList
                Dim ardata As New ArrayList
                Dim arTBNm As New ArrayList

                strparam1 = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                strparam1 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("ItemId"), 1)
                strparam1 &= dbac.fn_concat("ProdIssueDetID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("PIssDetailID"), 0)
                ardata.Add(strparam1)
                arsql.Add("SP_10419_S_ProdReturnQty")
                arTBNm.Add("Delflag")

                ds = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTBNm)

                If (Not ds Is Nothing) Then
                    Cancel = False
                    Dim inti As Int16
                    If ds.Tables("Delflag").Rows.Count > 0 Then
                        If CDbl(ds.Tables("Delflag").Rows(0)("ProductionReturn_Quantity") > 0) Then
                            Cancel = False
                            lbex.Text = "Item - Already Refered"
                        Else
                            Cancel = True
                        End If
                    Else
                        Cancel = True
                    End If
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dts As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        If Not (HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) Is Nothing) Then
            dts = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dts
        End If
        grdSerialNo.DataSource = dts
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()
        HideCol()
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessProductionIss" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProductionIss" + "_" + GID, usrctrThirdLevel)
        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

            'If txt_SerialNoType.Value <> 0 Then
            sb_SerialBeforeRowEdit(intRow)
            'End If
            objGridGen.sb_FocusTxt("txt_QtyIssued", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            
            Dim inti As Integer
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim issueAgainst As New DropDownList
            issueAgainst = CType(ParentObj.FindControl("cboIssueAgainst"), DropDownList)
            Dim ShowAll As New CheckBox
            ShowAll = CType(ParentObj.FindControl("chkShowAll"), CheckBox)

            Dim GV_AddBtn As New Button
            GV_AddBtn = CType(usrctrl1.FindControl("GridView_btnAdd"), Button)
            'If issueAgainst.SelectedValue = 1 And ShowAll.Checked = False Then
            '    GV_AddBtn.Style.Add("display", "none")
            'Else
            '    GV_AddBtn.Style.Add("display", "table-cell")
            'End If
            '
            'If ShowAll.Checked = True Then
            '    GV_AddBtn.Style.Add("display", "table-cell")
            'Else
            '    GV_AddBtn.Style.Add("display", "none")
            'End If

            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'Dim dt As DataTable = CType(HttpContext.Current.Session("SessProductionIss"), DataTable)
            'Dim dritem() As DataRow
            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg1.Text = "Item - Duplication"
            '    End If
            'End If
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

            'Ramakrishnan 23-Apr-2012
            headerRow.Cells(headerRow.Cells.Count - 15).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 15).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 15).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 15).Enabled = False
            Next


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    'Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    'End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
            Next
            dtSnoSummary.AcceptChanges()
        End If
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()

    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim intIndexJ As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then
            For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                        If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                            End If
                        Else
                            If dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemId") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") Then
                                dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                            End If
                        End If
                    End If
                Next
            Next

            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                End If
            Next
            dtSnoSummary.AcceptChanges()
        End If
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        'Serial No Summary
        If Not HttpContext.Current.Session("serialSummaryDelFlag" + "_" + GID) Is Nothing Then
            Dim strDel As String = HttpContext.Current.Session("serialSummaryDelFlag" + "_" + GID)
            Dim strDelSummaryFlag() As String = strDel.Split(",")
            Dim inti, intJ, intk As Integer
            intk = dtSnoSummary.Rows.Count - 1
            For inti = intk To 0 Step -1
                For intJ = 0 To strDelSummaryFlag.Length - 1
                    If CInt(Trim(dtSnoSummary.Rows(inti)("EHSerialID"))) = CInt(Trim(strDelSummaryFlag(intJ))) Then
                        dtSnoSummary.Rows(inti).Delete()
                        dtSnoSummary.AcceptChanges()
                        Exit For
                    End If
                Next
            Next
            dtSnoSummary.AcceptChanges()
        End If
        HttpContext.Current.Session("serialSummaryDelFlag" + "_" + GID) = Nothing
        HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + GID), DataTable)
        Dim HidUpdateMod As HiddenField = CType(ParentObj.Parent.FindControl("HidUpdateMod"), HiddenField)
        Dim UpnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlHidden"), UpdatePanel)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidPackCount As HiddenField = CType(ParentObj.Parent.FindControl("HidPackCount"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim dblQuantity As Double
        For intIndex = 0 To dtSNoSummary.Rows.Count - 1
            '  If dtSNoSummary.Rows(intIndex)("ItemID") = dtDCret.Rows(intRow)("ItemID") Then
            If dtSNoSummary.Rows(intIndex)("VoucherLineID") = dtDCret.Rows(intRow)("PIssDetailID") And dtSNoSummary.Rows(intIndex)("ItemID") = dtDCret.Rows(intRow)("ItemId") Then
                dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
            End If
        Next
        dtSerialNo.AcceptChanges()
        For intIndex = 0 To dtSerialNo.Rows.Count - 1
            If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
            End If
        Next
        dtSerialNo.AcceptChanges()
        HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID) = dtSerialNo
        HidAllowedSoQty.Value = dblQuantity
        HidPackCount.Value = dtSerialNo.Rows.Count
        HidUpdateMod.Value = "1"
        UpnlHidden.Update()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()
    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        'Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        HidSerialType.Value = txt_SerialNoType.Value
        'pnlHidden.Update()
    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + GID), DataTable)
        Dim HidUpdateMod As HiddenField = CType(ParentObj.Parent.FindControl("HidUpdateMod"), HiddenField)
        Dim UpnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlHidden"), UpdatePanel)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidPackCount As HiddenField = CType(ParentObj.Parent.FindControl("HidPackCount"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)

        For intIndex = dtSNoSummary.Rows.Count - 1 To 0 Step -1
            If dtSNoSummary.Rows(intIndex)("ItemID") = dtDCret.Rows(intRow)("ItemID") Then
                If dtSNoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                    dtSNoSummary.Rows(intIndex).Delete()
                    dtSNoSummary.AcceptChanges()
                Else
                    dtSNoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                    dtSNoSummary.AcceptChanges()
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_PIssuesSNoSummary" + "_" + GID) = dtSNoSummary
        grdSNOSummary.DataSource = dtSNoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function


    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
