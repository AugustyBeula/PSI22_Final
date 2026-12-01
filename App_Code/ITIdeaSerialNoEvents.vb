Imports Microsoft.VisualBasic

Public Interface ITIdeaSerialNoEvents
    Sub sb_LoadSerialNo()
    Sub grdSerialNo_RowCommand()
    Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer)
    Sub sb_SerialNo()
    Sub sb_SNoSessionAdd()
    Sub sb_GetParentObj(ByRef varParentObj As System.Web.UI.Control)
End Interface
