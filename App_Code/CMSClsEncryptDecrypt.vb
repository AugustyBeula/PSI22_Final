Imports System.IO
Imports System.Xml
Imports System.Text
Imports System.Security.Cryptography
Public Class CMSClsEncryptDecrypt
    Private key() As Byte = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24}
    'Private iv() As Byte = {65, 110, 68, 26, 69, 178, 200, 219}
    Private iv() As Byte = {3, 15, 15, 12, 13, 18, 15, 14}
    'Function to Encrypt a plain text
    Public Function Encrypt(ByVal plainText As String) As Byte()
        Try
            ' Declare a UTF8Encoding object so we may use the GetByte 
            ' method to transform the plainText into a Byte array. 
            Dim utf8encoder As UTF8Encoding = New UTF8Encoding
            Dim inputInBytes() As Byte = utf8encoder.GetBytes(plainText)
            ' Create a new TripleDES service provider 
            Dim tdesProvider As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider

            ' The ICryptTransform interface uses the TripleDES 
            ' crypt provider along with encryption key and init vector 
            ' information 
            Dim cryptoTransform As ICryptoTransform = tdesProvider.CreateEncryptor(Me.key, Me.iv)
            ' All cryptographic functions need a stream to output the 
            ' encrypted information. Here we declare a memory stream 
            ' for this purpose. 
            Dim encryptedStream As MemoryStream = New MemoryStream
            Dim cryptStream As CryptoStream = New CryptoStream(encryptedStream, cryptoTransform, CryptoStreamMode.Write)

            ' Write the encrypted information to the stream. Flush the information 
            ' when done to ensure everything is out of the buffer. 
            cryptStream.Write(inputInBytes, 0, inputInBytes.Length)
            cryptStream.FlushFinalBlock()
            encryptedStream.Position = 0

            ' Read the stream back into a Byte array and return it to the calling 
            ' method. 
            Dim result(encryptedStream.Length - 1) As Byte
            encryptedStream.Read(result, 0, encryptedStream.Length)
            cryptStream.Close()
            Return result
        Catch ex As Exception

        End Try
    End Function
    'Function to Decrypt byte stream
    Public Function Decrypt(ByVal inputInBytes() As Byte) As String
        Try
            ' UTFEncoding is used to transform the decrypted Byte Array 
            ' information back into a string. 
            Dim utf8encoder As UTF8Encoding = New UTF8Encoding
            Dim tdesProvider As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider

            ' As before we must provide the encryption/decryption key along with 
            ' the init vector. 
            Dim cryptoTransform As ICryptoTransform = tdesProvider.CreateDecryptor(Me.key, Me.iv)

            ' Provide a memory stream to decrypt information into 
            Dim decryptedStream As MemoryStream = New MemoryStream
            Dim cryptStream As CryptoStream = New CryptoStream(decryptedStream, cryptoTransform, CryptoStreamMode.Write)
            cryptStream.Write(inputInBytes, 0, inputInBytes.Length)
            cryptStream.FlushFinalBlock()
            decryptedStream.Position = 0

            ' Read the memory stream and convert it back into a string 
            Dim result(decryptedStream.Length - 1) As Byte
            decryptedStream.Read(result, 0, decryptedStream.Length)
            cryptStream.Close()
            Dim myutf As UTF8Encoding = New UTF8Encoding
            Return myutf.GetString(result)
        Catch ex As Exception
        End Try
    End Function
    'function to Get Encrypted string
    Public Function GetEncryptedString(ByVal strData As String) As String
        Try
            Dim s As New SHA1Managed
            Convert.ToBase64String(s.ComputeHash(Encoding.ASCII.GetBytes(strData)))
            Dim arrEncByteData() As Byte = ASCIIEncoding.ASCII.GetBytes(strData)
            Dim strEncString As String = Convert.ToBase64String(arrEncByteData)
            GetEncryptedString = strEncString
        Catch ex As Exception

        End Try
    End Function
    'Function to get Decrypted string
    Public Function GetDecryptedString(ByVal strData As String) As String
        Try
            Dim arrDecByteData() As Byte = Convert.FromBase64String(strData)
            Dim strDecString As String = ASCIIEncoding.ASCII.GetString(arrDecByteData)
            GetDecryptedString = strDecString
        Catch ex As Exception

        End Try
    End Function
    Public Function gDecrypt(ByVal strText As String)
        Dim I As Integer, c As Integer
        Dim strBuff As String
        Const ST_ENCRYPTPWD = "IDEATec is a Super [STS]$%MJ MN@#Duper Company"

        'Decrypt string
        If Len(ST_ENCRYPTPWD) Then
            For I = 1 To strText.Length
                c = Asc(Mid$(strText, I, 1))
                c = c - Asc(Mid$(ST_ENCRYPTPWD, (I Mod Len(ST_ENCRYPTPWD)) + 1, 1))
                strBuff = strBuff & Chr(c And &HFF)
            Next
        Else
            strBuff = strText
        End If
        gDecrypt = strBuff
    End Function

    'Encrypt text
    Public Function gEncrypt(ByVal strText As String)
        Dim I As Integer, c As Integer
        Dim strBuff As String
        Const ST_ENCRYPTPWD = "IDEATec is a Super [STS]$%MJ MN@#Duper Company"

        'Encrypt string
        If Len(ST_ENCRYPTPWD) Then
            For I = 1 To strText.Length
                c = Asc(Mid$(strText, I, 1))
                c = c + Asc(Mid$(ST_ENCRYPTPWD, (I Mod Len(ST_ENCRYPTPWD)) + 1, 1))
                strBuff = strBuff & Chr(c And &HFF)
            Next
        Else
            strBuff = strText
        End If
        gEncrypt = strBuff
    End Function
End Class
