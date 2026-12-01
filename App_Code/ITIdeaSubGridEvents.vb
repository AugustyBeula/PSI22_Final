Imports Microsoft.VisualBasic

Public Interface ITIdeaSubGridEvents
    Sub sb_LoadGridCol()
    Sub grdSubGrid_RowCommand()
    Sub grdSubGrid_RowDeleting(ByVal intind As Integer)
    Sub sb_LoadGrid()
    Sub sb_GridSessionAdd()
    Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control)
End Interface
