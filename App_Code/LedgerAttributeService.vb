Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class LedgerAttributeService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess

    <WebMethod(EnableSession:=True)> _
     Public Overridable Overloads Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try

            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arSqlDS As String()
            Dim strData As String
            Dim strSql As String
            Dim astrData As String()
            Dim astrSql As String()
            Dim intCnt As Integer
            arSqlDS = strparam.Split("^")
            strSql = arSqlDS(0)
            strData = arSqlDS(1)
            astrData = strData.Split("|")
            astrSql = strSql.Split("*")
            For intCnt = LBound(astrData) To UBound(astrData)
                If intCnt > 0 Then
                    arData.Add(astrData(intCnt))
                End If
            Next
            For intCnt = LBound(astrSql) To UBound(astrSql)
                If intCnt > 0 Then
                    Select Case astrSql(intCnt)
                        Case "T"
                            arSql.Add("USP_10424_I_LedgerAttributes_TextBox")
                        Case "D"
                            arSql.Add("USP_10425_I_LedgerAttributes_DropDown")
                        Case "N"
                            arSql.Add("USP_10426_I_LedgerAttributes_Number")

                    End Select
                End If
            Next
            Return (dbac.fn_sp_Execute(arSql, arData))
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim arSql As New ArrayList
            Dim arData As New ArrayList

            arSql.Add("USP_10434_D_PropertyGroup")
            arData.Add(strparam)

            Return (dbac.fn_sp_Execute_Del(arSql, arData))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
     Public Overridable Overloads Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim astrData As String()
            Dim astrType As String()
            Dim astrType1 As String()
            Dim strPar As String
            Dim astrData1 As String()
            Dim strPar2 As String
            Dim astrPreSca As String()
            Dim intCnt As Integer
            astrData = strparam.Split("|")
            For intCnt = LBound(astrData) To UBound(astrData)
                If intCnt > 0 Then
                    astrType = astrData(intCnt).Split("~")
                    astrType = astrType(2).Split("$")
                    astrType1 = astrData(intCnt).Split("~")
                    astrType1 = astrType1(3).Split("$")
                    astrType1 = astrType1(2).Split("`")
                    astrData1 = astrData(intCnt).Split("~")
                    strPar2 = astrData1(0) & "~" & astrData1(1) & "~" & astrData1(2)

                    Select Case astrType(2)
                        Case "1"

                            Select Case astrType1(2)
                                Case "I"
                                    arSql.Add("USP_10424_I_LedgerAttributes_TextBox")
                                    strPar = strPar2
                                    strPar &= "~@Text_MaxLength$3$" & astrType1(0)
                                    arData.Add(strPar)
                                Case "U"
                                    arSql.Add("USP_10428_U_LedgerAttributes_TextBox")
                                    strPar = "@AttributeID$3$" & astrType1(1) & "~" & strPar2
                                    strPar &= "~@Text_MaxLength$3$" & astrType1(0)
                                    arData.Add(strPar)
                                Case "D"
                                    arSql.Add("USP_10429_D_LedgerAttributes_TextBox_Number")
                                    arData.Add("@AttributeID$3$" & astrType1(1))
                            End Select

                        Case "2"

                            Select Case astrType1(2)
                                Case "I"
                                    arSql.Add("USP_10425_I_LedgerAttributes_DropDown")
                                    strPar = strPar2
                                    strPar &= "~@Details$200$" & astrType1(0)
                                    arData.Add(strPar)
                                Case "U"
                                    arSql.Add("USP_10430_U_LedgerAttributes_DropDown")
                                    strPar = "@AttributeID$3$" & astrType1(1) & "~" & strPar2
                                    strPar &= "~@Details$200$" & astrType1(0)
                                    arData.Add(strPar)
                                Case "D"
                                    arSql.Add("USP_10433_D_LedgerAttributes_DropDown")
                                    arData.Add("@AttributeID$3$" & astrType1(1))
                            End Select

                        Case "3"

                            Select Case astrType1(2)
                                Case "I"
                                    arSql.Add("USP_10426_I_LedgerAttributes_Number")
                                    astrPreSca = astrType1(0).Split(",")
                                    strPar = strPar2
                                    strPar &= "~@Number_Precision$3$" & astrPreSca(0) & "~@Number_Scale$3$" & astrPreSca(1)
                                    arData.Add(strPar)
                                Case "U"
                                    arSql.Add("USP_10431_U_LedgerAttributes_Number")
                                    astrPreSca = astrType1(0).Split(",")
                                    strPar = "@AttributeID$3$" & astrType1(1) & "~" & strPar2
                                    strPar &= "~@Number_Precision$3$" & astrPreSca(0) & "~@Number_Scale$3$" & astrPreSca(1)
                                    arData.Add(strPar)
                                Case "D"
                                    arSql.Add("USP_10432_D_LedgerAttributes_TextBox_Number")
                                    arData.Add("@AttributeID$3$" & astrType1(1))
                            End Select
                    End Select
                End If
            Next

            If arSql.Count > 0 Then
                Return (dbac.fn_sp_Execute(arSql, arData))
            Else
                Return 1
            End If
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("LedgerAttributeflag") Is Nothing) Then
                Session("LedgerAttributeflag") = Nothing
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Overridable Overloads Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "-1"
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Overridable Overloads Function CheckGroupDuplication(ByVal strPropertyGroup As String) As String
        Try
            Dim ds As DataSet = New DataSet()
            ds = dbac.fn_sp_DataSet("USP_10423_S_LedgerAttributes_GetGroupDuplication", strPropertyGroup)
            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    Return True
                Else
                    Return False
                End If
            End If
            Return False
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

End Class
