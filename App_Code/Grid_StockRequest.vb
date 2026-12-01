Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_StockRequest
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
            Dim usrctrl1 As New usrctrl_IdeaGridVer21
            usrctrl1 = CType(usrctrl.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessStockRequest" + "_" + GID), DataTable)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow


            If (Not HttpContext.Current.Session("SalesRequestflag") Is Nothing And HttpContext.Current.Request.QueryString("id") <> 0) Then
                Dim StockRequestID As String = HttpContext.Current.Request.QueryString("id")
                If Not StockRequestID Is Nothing Then
                    If StockRequestID <> 0 Then
                        Dim ds As DataSet
                        Dim astrData As New ArrayList
                        Dim astrSql As New ArrayList
                        Dim astrNme As New ArrayList
                        astrData.Add(dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockRequestID, 0))
                        astrSql.Add("SP_10910_S_tmStockRequests")
                        astrNme.Add("StkRequest")
                        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        If Not ds Is Nothing Then
                            dt = ds.Tables("StkRequest1")
                            HttpContext.Current.Session("SessStockRequest" + "_" + GID) = dt
                            usrctrl1.GridViewDataBind("SessStockRequest" + "_" + GID)
                            objGridGen.sb_FocusDDL("txt_PartNum", ParentObj, usrctrl1)
                        End If
                    End If
                End If
            End If
            If (GVIdeaGrid.Rows.Count >= 0) Then
                usrctrlSecondLevel.GridHeader()
            End If
            Dim intIndex As Integer
            Dim bolAllowDelete As Boolean
            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If Val(dt.Rows(intIndex)("AllowDeletion")) > 0 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                End If
            Next

            Dim AMDVC As Object
            AMDVC = ParentObj.Parent.FindControl("AMDVC")

            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(AMDVC.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If
            objGridGen.sbSelectMaxUomScale("SessStockRequest" + "_" + GID, usrctrl)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
       objGridGen.sb_FocusDDL("txt_PartNum", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_PartNum", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_PartNum", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_itemid"), HiddenField)
            Dim dtMulItem As DataTable = CType(HttpContext.Current.Session("SessStockRequest" + "_" + GID), DataTable)
            Dim dr() As DataRow

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                End If
            Next

            'dr = dtMulItem.Select("ItemID=" & txtItemID.Value)
            'If dr.Length > 0 Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
            Dim usrctrl1 As New usrctrl_IdeaGridVer21
            usrctrl1 = CType(usrctrl.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim strErrMsg As String = ""


            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessStockRequest" + "_" + GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
                strErrMsg = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed. already referred"
            End If
            lblerrmsg.Text = strErrMsg
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusDDL("txt_PartNum", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessStockRequest" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
