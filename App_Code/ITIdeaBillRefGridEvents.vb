Imports Microsoft.VisualBasic

Public Interface ITIdeaBillRefGridEvents
    Sub sb_LoadGridCol()
    Sub grdBillRefGrid_RowCommand()
    Sub grdBillRefGrid_RowDeleting(ByVal intind As Integer)
    Sub sb_LoadGrid()
    Sub sb_GridSessionAdd()
    Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control)
End Interface
