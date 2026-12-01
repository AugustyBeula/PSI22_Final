Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_ServiceGrid
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim intGenInterface As ITIdeaGRIDEvents
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub test()
        Me.SECONDLEVEL.bolHeaderFlag = False
        Me.SECONDLEVEL.GridView_DataBind()
        Me.SECONDLEVEL.GridHeader()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntServiceIndex As Int16
            IntServiceIndex = Session("ServiceIndex1")
            Select Case IntServiceIndex
                Case 1 ' Job Completion Labour
                    Session("tagNm") = "GD_JC_Labour"
                    Dim grdlab As New Grid_JC_Labour
                    intGenInterface = CType(grdlab, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("JobCompletion_Labour", "  <script language='JavaScript' src='../js/Grid_JC_Labour.js' type='text/javascript' ></script>")
                    
            End Select



            SECONDLEVEL.bolAfterGridLoadCancel = True

            AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad

            AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
            AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd

            AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate

            AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate


            AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
            AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit

            AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
            AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
            AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
            AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
            AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
            AddHandler SECONDLEVEL.AfterRowDelete, AddressOf Me.AfterRowDelete
        Catch ex As Exception

            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            SECONDLEVEL.bolAfterGridLoadCancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.AfterGridLoad(bolAfterGridLoadCancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.AfterRowAdd(intRowIndex)

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowAdd(intRow, Cancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowEdit(intRow, Cancel)

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeRowUpdate(intRow, Cancel)
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowUpdate(intRow)

    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowEdit(intRow)
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowDelete(intRow, Cancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)

        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowDelete(RowIndex)

    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeColumnEdit(intRow, intCol, Value)
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeColumnUpdate(intRow, intCol, Value)
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterColumnUpdate(intRow, intCol, Value)
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.ControlClear(Cancel)
    End Sub
    Public Sub gridFill()

        Try
            intGenInterface.GetParentObj(Me.Parent)
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim dt As DataTable



            dt = CType(Session(intGenInterface.fnSessionNm()), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("ICURRENT_AMD='X'")
            If (dt.Rows.Count = 0 Or dt Is Nothing Or dr.Length = 1) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(intGenInterface.fnSessionNm())
            End If
            intGenInterface.GridFill()


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    'Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
    '    Try
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour


    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub

    'Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
    '    Try
    '        Dim GVIdeaGrid As GridView
    '        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '        SECONDLEVEL.bolAfterGridLoadCancel = True
    '        Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
    '        GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
    '        Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour
    '                Dim grdjc As New Grid_JC_Labour
    '                grdjc.GetParentObj(Me.Parent)
    '                '     grdjc.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"), Me.SECONDLEVEL)
    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try

    'End Sub
    'Sub AfterRowAdd(ByVal intRowIndex As Int16)
    '    Try
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour


    '                Dim grdlc As New Grid_JC_Labour
    '                grdlc.GetParentObj(Me.Parent)
    '                grdlc.CalculateTotals()


    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub

    'Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
    '    Try
    '        Cancel = True
    '        Dim GVIdeaGrid As GridView
    '        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour
    '                Dim jcl As New Grid_JC_Labour
    '                jcl.GetParentObj(Me.Parent)
    '                '            jcl.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label))

    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
    'Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
    '    Try
    '        Cancel = True
    '        Dim GVIdeaGrid As GridView
    '        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour
    '                Dim jcl As New Grid_JC_Labour
    '                jcl.GetParentObj(Me.Parent)
    '                ' jcl.sb_BeforeRowEdit(GVIdeaGrid, CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label), intRow, Cancel)

    '        End Select

    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub

    'Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub
    'Sub AfterRowUpdate(ByVal intRow As Int16)
    '    Dim IntServiceIndex As Int16
    '    IntServiceIndex = Session("ServiceIndex1")
    '    Select Case IntServiceIndex
    '        Case 1 ' Job Completion Labour

    '            Dim grdlc As New Grid_JC_Labour
    '            grdlc.GetParentObj(Me.Parent)
    '            grdlc.CalculateTotals()
    '    End Select
    'End Sub
    'Sub AfterRowEdit(ByVal intRow As Int16)
    '    Dim IntServiceIndex As Int16
    '    IntServiceIndex = Session("ServiceIndex1")
    '    Select Case IntServiceIndex
    '        Case 1 ' Job Completion Labour
    '            Dim grdlc As New Grid_JC_Labour
    '            grdlc.GetParentObj(Me.Parent)
    '            grdlc.CalculateTotals()

    '    End Select
    'End Sub
    'Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
    '    Try
    '        Cancel = True
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour


    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
    'Sub AfterRowDelete(ByVal RowIndex As Short)
    '    Try
    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour

    '                Dim grdlc As New Grid_JC_Labour
    '                grdlc.GetParentObj(Me.Parent)
    '                grdlc.CalculateTotals()
    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
    'Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    'End Sub
    'Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    'End Sub
    'Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)

    'End Sub
    'Sub ControlClear(ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub

    'Public Sub gridFill()

    '    Try
    '        Dim GVIdeaGrid As GridView
    '        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
    '        Dim dt As DataTable
    '        dt = Nothing
    '        Dim IntGeneralIndex As Int16
    '        IntGeneralIndex = Session("GeneralIndex")
    '        Select Case IntGeneralIndex
    '            Case 1 ' Customer
    '                dt = CType(Session("gd_jc_labour"), DataTable)
    '                Dim grdlc As New Grid_JC_Labour
    '                grdlc.GetParentObj(Me.Parent)
    '                grdlc.CalculateTotals()
    '            Case 2 'Supplier
    '                dt = CType(Session("Sesssupplier"), DataTable)
    '            Case 3
    '                dt = CType(Session("SessSOSP"), DataTable)
    '            Case 4
    '                dt = CType(Session("SessSPST"), DataTable)
    '            Case 5
    '                dt = CType(Session("SessSOB"), DataTable)
    '            Case 6
    '                dt = CType(Session("SessSTB"), DataTable)
    '            Case 9
    '                dt = CType(Session("SessSpareIss"), DataTable)
    '        End Select

    '        Dim IntServiceIndex As Int16
    '        IntServiceIndex = Session("ServiceIndex1")
    '        Select Case IntServiceIndex
    '            Case 1 ' Job Completion Labour
    '                dt = CType(Session("gd_jc_labour"), DataTable)
    '                Dim grdlc As New Grid_JC_Labour
    '                grdlc.GetParentObj(Me.Parent)
    '                grdlc.CalculateTotals()
    '        End Select


    '        If (dt.Rows.Count = 0 Or dt Is Nothing) Then
    '            Me.SECONDLEVEL.bolHeaderFlag = False
    '            Me.SECONDLEVEL.GridView_DataBind()
    '            Me.SECONDLEVEL.GridHeader()
    '            GVIdeaGrid.FooterRow.Visible = False
    '            GVIdeaGrid.Rows(0).Visible = False
    '        Else
    '            GVIdeaGrid.DataSource = dt
    '            GVIdeaGrid.DataBind()
    '            If (GVIdeaGrid.Rows.Count >= 1) Then
    '                Me.SECONDLEVEL.GridHeader()
    '            End If
    '        End If
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
End Class
