Imports Microsoft.VisualBasic
Imports System.Net
Imports System.IO
Imports System.Linq
Imports System.Data

Public Class EInvoiceNew
    Public AuthToken As String
    Public AuthtokenExpiry As String
    Dim dbac As New DBAccess.DBAccess
    Public Function fnGenerateEinvoice(ByVal filepath As String, ByVal strEmail As String, ByVal strUserName As String, ByVal strPassWord As String, ByVal strIPAddress As String, ByVal strClientID As String, ByVal strClientSecret As String, ByVal strGSTIN As String, ByVal strAuthtoken As String, ByVal strTokenExpiry As String) As String

        Dim uri As String = "https://api.mastergst.com/einvoice/type/GENERATE/version/V1_03?email=pathy%40ideatec.co.in"
        Dim ourUri As New Uri(uri)
        Dim request As WebRequest = WebRequest.Create(uri)
        Dim response As WebResponse
        Dim IRN As String = Nothing
        Dim read
        Dim DiffTime As Integer
        'Dim reader As StreamReader
        'Dim rawresponse As String
        Try
            Dim strdateTime As String = DateAndTime.Now
            If strTokenExpiry <> "" Then
                DiffTime = DateDiff("n", strdateTime, strTokenExpiry)
            Else
                DiffTime = 0
            End If

            If strAuthtoken <> "" And DiffTime > 0 Then
                request.ContentType = "application/json"
                request.Method = "POST"
                request.Headers.Add("email", strEmail)
                request.Headers.Add("ip_address", strIPAddress)
                request.Headers.Add("client_id", strClientID)
                request.Headers.Add("client_secret", strClientSecret)
                request.Headers.Add("username", strUserName)
                request.Headers.Add("auth-token", strAuthtoken)
                request.Headers.Add("gstin", strGSTIN)
                'Dim postdata As String = File.ReadAllText(filepath)
                Dim postdata As String = filepath
                request.ContentLength = postdata.Length
                Dim requestWriter As StreamWriter = New StreamWriter(request.GetRequestStream())
                requestWriter.Write(postdata)
                requestWriter.Close()
                'response = DirectCast(request.GetResponse(), HttpWebResponse)
                'reader = New StreamReader(response.GetResponseStream())
                'rawresponse = reader.ReadToEnd()
                'txtoutput.Text = rawresponse
                'Dim read = Newtonsoft.Json.Linq.JObject.Parse(reader.ReadToEnd)
                'Dim IRN As String = read.Item("data")("Irn").ToString + Date.Now.ToShortTimeString
                'MsgBox("IRN : " + IRN)
                response = request.GetResponse()
                Dim reader As New StreamReader(response.GetResponseStream())
                Dim streamText As String = reader.ReadToEnd()
                'txtoutput.Text = streamText
                'Dim json As String = JsonConvert.SerializeObject(streamText, Formatting.None)
                'Dim read = Newtonsoft.Json.Linq.JObject.Parse(streamText)
                If streamText.Contains("data") Then
                    streamText = streamText.Replace("{", "").Replace("}", "").Replace("""", "")
                    Dim strsplit As String() = streamText.Split(",")
                    read = streamText
                    'read = strsplit(2).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Trim("{"c, "}"c)).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0).Trim(""), Function(s) s(1))
                    'IRN = read.Item("Irn").ToString
                Else
                    'End If
                    'If streamText.Contains("status_cd") Then
                    streamText = streamText.Replace("{", "").Replace("}", "").Replace("""", "").Replace("\", "").Replace("[", "").Replace("]", "")
                    Dim strsplit As String() = streamText.Split(",")
                    Dim inti As Integer
                    Dim StrError As String = "E-Invoice - "
                    For inti = 0 To strsplit.Length - 1
                        If strsplit(inti).Contains("ErrorMessage:") Then
                            StrError &= strsplit(inti).Replace("ErrorMessage:", "") & vbCr & vbLf
                        End If
                    Next
                    read = StrError

                    'Dim read = strsplit(2).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Trim("{"c, "}"c)).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0).Trim(""), Function(s) s(1))
                End If

                'MsgBox("IRN : " + IRN)
                If Not read Is Nothing Then
                    Return read
                Else
                    Return "Error"
                End If
            Else
                If fnChkConnection(strUserName, strPassWord, strIPAddress, strClientID, strClientSecret, strGSTIN) = True Then
                    request.ContentType = "application/json"
                    request.Method = "POST"
                    request.Headers.Add("email", strEmail)
                    request.Headers.Add("ip_address", strIPAddress)
                    request.Headers.Add("client_id", strClientID)
                    request.Headers.Add("client_secret", strClientSecret)
                    request.Headers.Add("username", strUserName)
                    request.Headers.Add("auth-token", AuthToken)
                    request.Headers.Add("gstin", strGSTIN)
                    'Dim postdata As String = File.ReadAllText(filepath)
                    Dim postdata As String = filepath
                    request.ContentLength = postdata.Length
                    Dim requestWriter As StreamWriter = New StreamWriter(request.GetRequestStream())
                    requestWriter.Write(postdata)
                    requestWriter.Close()
                    'response = DirectCast(request.GetResponse(), HttpWebResponse)
                    'reader = New StreamReader(response.GetResponseStream())
                    'rawresponse = reader.ReadToEnd()
                    'txtoutput.Text = rawresponse
                    'Dim read = Newtonsoft.Json.Linq.JObject.Parse(reader.ReadToEnd)
                    'Dim IRN As String = read.Item("data")("Irn").ToString + Date.Now.ToShortTimeString
                    'MsgBox("IRN : " + IRN)
                    response = request.GetResponse()
                    Dim reader As New StreamReader(response.GetResponseStream())
                    Dim streamText As String = reader.ReadToEnd()
                    'txtoutput.Text = streamText
                    'Dim json As String = JsonConvert.SerializeObject(streamText, Formatting.None)
                    'Dim read = Newtonsoft.Json.Linq.JObject.Parse(streamText)
                    If streamText.Contains("data") Then
                        streamText = streamText.Replace("{", "").Replace("}", "").Replace("""", "")
                        Dim strsplit As String() = streamText.Split(",")
                        read = streamText
                        'read = strsplit(2).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Trim("{"c, "}"c)).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0).Trim(""), Function(s) s(1))
                        'IRN = read.Item("Irn").ToString
                    Else
                        'End If
                        'If streamText.Contains("status_cd") Then
                        streamText = streamText.Replace("{", "").Replace("}", "").Replace("""", "").Replace("\", "").Replace("[", "").Replace("]", "")
                        Dim strsplit As String() = streamText.Split(",")
                        Dim inti As Integer
                        Dim StrError As String = "E-Invoice - "
                        For inti = 0 To strsplit.Length - 1
                            If strsplit(inti).Contains("ErrorMessage:") Then
                                StrError &= strsplit(inti).Replace("ErrorMessage:", "") & vbCr & vbLf
                            End If
                        Next
                        read = StrError

                        'Dim read = strsplit(2).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Trim("{"c, "}"c)).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0).Trim(""), Function(s) s(1))
                    End If

                    'MsgBox("IRN : " + IRN)
                    If Not read Is Nothing Then
                        Return read
                    Else
                        Return "Error"
                    End If
                Else
                    Return "Check Connection"
                End If
            End If
        Catch ex As Exception
            Return (ex.ToString)
        End Try
    End Function

    Public Function fnChkConnection(ByVal strUserName As String, ByVal strPassWord As String, ByVal strIPAddress As String, ByVal strClientID As String, ByVal strClientSecret As String, ByVal strGSTIN As String) As Boolean
        Try
            Dim alSQL As New ArrayList
            Dim alParam As New ArrayList
            Dim alTblNm As New ArrayList
            Dim strParam As String = ""
            Dim strresult As String = ""

            Dim uri As String = "https://api.mastergst.com/einvoice/authenticate?email=pathy%40ideatec.co.in"
            Dim ourUri As New Uri(uri)
            Dim request As WebRequest = WebRequest.Create(uri)
            Dim response As WebResponse
            request.Method = "GET"
            'request.Headers.Add("username", "mastergst")
            'request.Headers.Add("password", "Malli#123")
            'request.Headers.Add("ip_address", "122.165.225.235")
            'request.Headers.Add("client_id", "44e06c1b-8e0a-4bd3-a03c-aac5bd990436")
            'request.Headers.Add("client_secret", "6db47ef9-d5e5-42ac-a030-16d6ef6c21f6")
            'request.Headers.Add("gstin", "29AABCT1332L000")
            request.Headers.Add("username", strUserName)
            request.Headers.Add("password", strPassWord)
            request.Headers.Add("ip_address", strIPAddress)
            request.Headers.Add("client_id", strClientID)
            request.Headers.Add("client_secret", strClientSecret)
            request.Headers.Add("gstin", strGSTIN)
            response = request.GetResponse()
            Dim reader As New StreamReader(response.GetResponseStream())
            Dim streamText As String = reader.ReadToEnd()
            'Dim json As String = JsonConvert.SerializeObject(streamText, Formatting.None)
            If streamText.Contains("data") Then
                streamText = streamText.Replace("{", "").Replace("}", "").Replace("""", "")
                Dim strsplit As String() = streamText.Split(",")
                Dim read = strsplit(4).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0), Function(s) s(1))
                AuthToken = read.Item("AuthToken")
                Dim read1 = strsplit(1).Split(New String() {"}{"}, StringSplitOptions.RemoveEmptyEntries).[Select](Function(s) s.Split(":"c)).ToDictionary(Function(s) s(0), Function(s) s(1))

                'AuthtpkenExpiry = read.Item("TokenExpiry")
                Dim TokenExpiry As String = strsplit(1).ToString
                Dim strsplitTE As String() = TokenExpiry.Split(":")
                AuthtokenExpiry = strsplitTE(1) + ":" + strsplitTE(2) + ":" + strsplitTE(3)

                strParam = dbac.fn_concat("AuthToken", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, AuthToken, 1)
                strParam &= dbac.fn_concat("AuthTokendate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, AuthtokenExpiry, 0)
                'dbac.fn_sp_ExecuteScalar("USP_00071_IU_tmSales", strParamdel)
                alSQL.Add("USP_00220_U_zGSTAPISettings")
                alParam.Add(strParam)
                alTblNm.Add("")
                strresult = dbac.fn_InsMasDet_RetAutos(alSQL, alParam, 360000)
            End If

            If Not AuthToken Is Nothing Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            Return False
        End Try
    End Function
End Class
