Imports Microsoft.VisualBasic

Public Interface ITIdeaGRIDEvents
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
    Sub AfterRowUpdate(ByVal intRow As Int16)
    Sub AfterRowEdit(ByVal intRow As Int16)
    Sub AfterRowDelete(ByVal RowIndex As Short)
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)


    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)

    Sub ControlClear(ByRef Cancel As Boolean)
    Function fnSessionNm() As String
    Sub GridFill()
    Sub loadDropdown()
    Sub HideCol()
    Sub sb_ctrlEnable()
    Sub loadtaxdropdown()


End Interface
