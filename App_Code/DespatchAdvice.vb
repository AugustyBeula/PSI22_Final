Imports System.Web
Imports System.Web.Services
Imports System.Net.Mail
Imports System.Net
Imports System.IO
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class DespatchAdvice
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim strResult As String
    Dim dbac As New DBAccess.DBAccess()
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim ds As Data.DataSet
            Dim strOrderNo As String
            Dim strToMailID As String
            Dim strCustomer As String
            Dim strInvoiceNo As String
            Dim strBranch As String
            Dim strDespatchRefNo As String
            Dim strDespatchDate As String
            Dim strDespatchThrough As String
            Dim mailBody As String
            Dim alAttachment As New ArrayList

            Dim strSaleID As String = dbac.fn_StrRetVal(strparam, "SaleID")

            Dim strMsg As String

            Dim strdata As New ArrayList
            Dim strsp As New ArrayList
            strdata.Add(strparam)
            strsp.Add("SP_10701_U_DespatchAdvice")
            strResult = dbac.fn_sp_Execute(strsp, strdata)


            If strResult = "1" Then
                strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSaleID, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_10705_S_ONCustomerEmail", strparam, "Customer")

                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        strOrderNo = ds.Tables("Customer").Rows(0)("OrderNo")
                        strToMailID = ds.Tables("Customer").Rows(0)("Email")
                        strDespatchRefNo = ds.Tables("Customer").Rows(0)("DespatchRefNo")
                        strDespatchDate = ds.Tables("Customer").Rows(0)("DespatchDate")
                        strDespatchThrough = ds.Tables("Customer").Rows(0)("DespatchThrough")
                        strCustomer = ds.Tables("Customer").Rows(0)("Name")
                        strInvoiceNo = ds.Tables("Customer").Rows(0)("InvoiceNo")
                        strBranch = ds.Tables("Customer").Rows(0)("BranchName")
                    End If
                End If

                mailBody &= "Dear " & strCustomer & ","
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<table width=600 cellpaddiing=1 cellspacing=1 border=0>"
                mailBody &= "<tr style='Background-color:#A3CAF6;font-family:Verdana; font-weight:bold; font-size:12px; color:#000000; text-align:left; width:120'><td><b>Order No</b></td><td><b>Invoice No</b></td><td><b>Branch Name</b></td><td><b>Despatch Date</b></td><td><b>Despatch Document No</b></td><td><b>Despatch Through</b></td></tr>"
                mailBody &= "<tr style='Background-color:#EBF3FB;font-family:Verdana; font-size:12px; color:#000000; text-align:left;'><td>" & strOrderNo & "</td><td>" & strInvoiceNo & "</td><td>" & strBranch & "</td><td>" & strDespatchDate & "</td><td>" & strDespatchRefNo & "</td><td>" & strDespatchThrough & "</td></tr>"
                mailBody &= "</table>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "Thanks/Regards, "
                mailBody &= "<br>"
                mailBody &= ConfigurationManager.AppSettings("FromMailId")

                strMsg = sentmail(ConfigurationManager.AppSettings("FromMailId"), strToMailID, "Regarding - Despatch Advice", mailBody, alAttachment)

            End If

            strResult = strResult & ":" & strMsg
            Return strResult

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function sentmail(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String, ByVal alAttachments As ArrayList) As String
        Try
            If strMailTo <> "" Then
                Dim intLoop As Integer

                Dim MyMail As New MailMessage
                MyMail.From = New MailAddress(strMailFrom)
                MyMail.To.Add(strMailTo)
                MyMail.IsBodyHtml = True
                MyMail.Body = strMailBody
                MyMail.Subject = strMailSubject

                For intLoop = 0 To alAttachments.Count - 1
                    MyMail.Attachments.Add(New Attachment(alAttachments(intLoop)))
                Next intLoop

                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                smtpclient.Send(MyMail)
            End If
            Return "1"
        Catch ex As System.Exception
            Return "0"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim ds As Data.DataSet
            Dim strOrderNo As String
            Dim strToMailID As String
            Dim strCustomer As String
            Dim strInvoiceNo As String
            Dim strBranch As String
            Dim strDespatchRefNo As String
            Dim strDespatchDate As String
            Dim strDespatchThrough As String
            Dim mailBody As String
            Dim alAttachment As New ArrayList

            Dim strSaleID As String = dbac.fn_StrRetVal(strparam, "SaleID")

            Dim strMsg As String

            Dim strdata As New ArrayList
            Dim strsp As New ArrayList
            strdata.Add(strparam)
            strsp.Add("SP_10701_U_DespatchAdvice")
            strResult = dbac.fn_sp_Execute(strsp, strdata)


            If strResult = "1" Then
                strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSaleID, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_10705_S_ONCustomerEmail", strparam, "Customer")

                If Not ds Is Nothing Then
                    If (ds.Tables(0).Rows.Count > 0) Then
                        strOrderNo = ds.Tables("Customer").Rows(0)("OrderNo")
                        strToMailID = ds.Tables("Customer").Rows(0)("Email")
                        strDespatchRefNo = ds.Tables("Customer").Rows(0)("DespatchRefNo")
                        strDespatchDate = ds.Tables("Customer").Rows(0)("DespatchDate")
                        strDespatchThrough = ds.Tables("Customer").Rows(0)("DespatchThrough")
                        strCustomer = ds.Tables("Customer").Rows(0)("Name")
                        strInvoiceNo = ds.Tables("Customer").Rows(0)("InvoiceNo")
                        strBranch = ds.Tables("Customer").Rows(0)("BranchName")
                    End If
                End If

                mailBody &= "Dear " & strCustomer & ","
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<table width=600 cellpaddiing=1 cellspacing=1 border=0>"
                mailBody &= "<tr style='Background-color:#A3CAF6;font-family:Verdana; font-weight:bold; font-size:12px; color:#000000; text-align:left; width:120'><td><b>Order No</b></td><td><b>Invoice No</b></td><td><b>Branch Name</b></td><td><b>Despatch Date</b></td><td><b>Despatch Document No</b></td><td><b>Despatch Through</b></td></tr>"
                mailBody &= "<tr style='Background-color:#EBF3FB;font-family:Verdana; font-size:12px; color:#000000; text-align:left;'><td>" & strOrderNo & "</td><td>" & strInvoiceNo & "</td><td>" & strBranch & "</td><td>" & strDespatchDate & "</td><td>" & strDespatchRefNo & "</td><td>" & strDespatchThrough & "</td></tr>"
                mailBody &= "</table>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "<br>"
                mailBody &= "Thanks/Regards, "
                mailBody &= "<br>"
                mailBody &= ConfigurationManager.AppSettings("FromMailId")

                strMsg = sentmail(ConfigurationManager.AppSettings("FromMailId"), strToMailID, "Regarding - Despatch Advice", mailBody, alAttachment)

            End If

            strResult = strResult & ":" & strMsg
            Return strResult

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    <WebMethod(enableSession:=True)> _
 Public Function fnCustomer(ByVal strParam As String) As String
        Try
            Dim ds As Data.DataSet
            Dim ret As String = ""
            Dim strCustomerName As String = ""
            Dim strDate As String = ""

            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParam, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10703_S_Customer", strParam, "Customer")

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strCustomerName = ds.Tables("Customer").Rows(0)("Name")
                    strDate = ds.Tables("Customer").Rows(0)("Date")
                End If
            End If

            Return strCustomerName & "^" & strDate

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(enableSession:=True)> _
    Public Function fnInvoiceNo(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim ret As String = ""
            ds = dbac.fn_sp_DataSetTblNm("SP_10702_S_InvoiceNo", "", "InvoiceNo")
            Dim cv As New ConvertDtToStr

            ret = cv.ConvertDtToStr(ds.Tables("InvoiceNo"), "No", "SaleID")
            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
