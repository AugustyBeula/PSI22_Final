Imports System.Text.RegularExpressions
Imports System.Globalization
Imports System.Collections.Generic

''' <summary>
''' Reads header details from the text of an uploaded customer PO (or a signed copy of our quotation).
''' Items are NOT read. Text comes from iTextSharp / pdftotext for digital PDFs, or Tesseract for scans.
''' Every field is a suggestion: the Sales Order page shows it for the user to confirm.
''' </summary>
Public Class POHeader
    Public DocType As String = ""          ' "PO" (customer PO / work order) or "QUOTATION" (our quotation, signed)
    Public CustomerGSTIN As String = ""
    Public CustomerName As String = ""
    Public PONo As String = ""
    Public PODate As String = ""           ' dd-MMM-yyyy
    Public QuotationRef As String = ""     ' our quotation / offer number quoted by the customer
    Public PaymentTerms As String = ""
    Public DeliveryAddress As String = ""
    Public DeliveryDate As String = ""     ' dd-MMM-yyyy
    Public SalesExecutive As String = ""   ' only on our own quotation format
    Public Notes As New List(Of String)
End Class

Public Class POHeaderExtractor

    Private ReadOnly _ownGstins As New List(Of String)

    ''' <param name="ownGstins">Our company's GSTINs, never taken as the customer's.</param>
    Public Sub New(ByVal ownGstins As IEnumerable(Of String))
        For Each g As String In ownGstins
            If Not String.IsNullOrEmpty(g) Then _ownGstins.Add(g.Trim().ToUpperInvariant())
        Next
    End Sub

    Public Function Extract(ByVal rawText As String) As POHeader
        Dim h As New POHeader()
        If String.IsNullOrEmpty(rawText) Then Return h
        Dim text As String = rawText.Replace(ChrW(&HC), vbLf).Replace(vbCr, "")
        Dim lines() As String = text.Split(ControlChars.Lf)

        h.DocType = DetectDocType(text)
        h.CustomerGSTIN = FindCustomerGstin(lines, h.DocType)
        h.PONo = FindPONo(lines, h.DocType)
        h.PODate = FindPODate(lines, h.DocType)
        h.QuotationRef = FindQuotationRef(lines, h.DocType)
        h.PaymentTerms = FindPaymentTerms(lines)
        h.DeliveryAddress = FindDeliveryAddress(lines)
        h.DeliveryDate = FindLabelledDate(lines, "(?:Delivery\s*Date|Deliv\.?\s*date|Due\s*Date|Delivery\s*Schedule)")
        h.CustomerName = FindCustomerName(lines, h.DocType)
        If h.DocType = "QUOTATION" Then
            ' our own quotation format carries the executive: "Sales Executive : Deepa"
            Dim em As Match = Regex.Match(text, "Sales\s*Executive\s*[:\-;]?\s*([A-Za-z][A-Za-z .]{1,40}?)(?:\s{2,}|\r|\n|$)", RegexOptions.IgnoreCase)
            If em.Success Then h.SalesExecutive = em.Groups(1).Value.Trim().TrimEnd("y"c, "."c)
        End If
        Return h
    End Function

    ' ---------------------------------------------------------------- document type
    Private Function DetectDocType(ByVal text As String) As String
        Dim isPO As Boolean = Regex.IsMatch(text, "PURCHASE\s*ORDER|WORK\s*ORDER|SERVICE\s*ORDER|JOB\s*WORK\s*ORDER|ORDER\s*No", RegexOptions.IgnoreCase)
        Dim isQuote As Boolean = Regex.IsMatch(text, "Q\s*U\s*O\s*T\.?\s*A\s*T\s*I\s*O\s*N", RegexOptions.IgnoreCase) AndAlso
                                 Regex.IsMatch(text, "Cust\s*Ref|To\s*:?\s*M\s*[/i]\s*s", RegexOptions.IgnoreCase)
        If isQuote AndAlso Not Regex.IsMatch(text, "PURCHASE\s*ORDER|WORK\s*ORDER|SERVICE\s*ORDER", RegexOptions.IgnoreCase) Then Return "QUOTATION"
        If isPO Then Return "PO"
        If isQuote Then Return "QUOTATION"
        Return "PO"
    End Function

    ' ---------------------------------------------------------------- GSTIN
    Private Const GST_CHARS As String = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"

    ' Valid GSTINs on one line (15 chars, tolerant of OCR confusions, check digit verified), our own excluded.
    Private Function GstinsIn(ByVal s As String) As List(Of String)
        Dim out As New List(Of String)
        Dim cand As MatchCollection = Regex.Matches(s.ToUpperInvariant(), "[0-9OSIL]{2}[A-Z0-9]{5}[0-9OSILBZ]{4}[A-Z0-9][0-9A-Z][Z2][0-9A-Z]")
        For Each m As Match In cand
            Dim g As String = FixGstin(m.Value)
            If g IsNot Nothing AndAlso Not _ownGstins.Contains(g) Then out.Add(g)
        Next
        Return out
    End Function

    ' Which GSTIN is the customer's?
    '  - On our quotation the customer is the "To : M/s ..." party: take the GSTIN in that block.
    '  - Otherwise skip GSTINs printed in our own block (the lines after "IDEATEC") and in a quotation's letterhead.
    Private Function FindCustomerGstin(ByVal lines() As String, ByVal docType As String) As String
        Dim toIdx As Integer = -1
        For i As Integer = 0 To lines.Length - 1
            If Regex.IsMatch(lines(i), "To\s*[:\-]?\s*M\s*[/i]+\s*s", RegexOptions.IgnoreCase) Then toIdx = i : Exit For
        Next
        If toIdx >= 0 Then
            For j As Integer = toIdx To Math.Min(lines.Length - 1, toIdx + 8)
                Dim g As List(Of String) = GstinsIn(lines(j))
                If g.Count > 0 Then Return g(0)
            Next
        End If
        Dim skip As New HashSet(Of Integer)
        For i As Integer = 0 To lines.Length - 1
            If Regex.IsMatch(lines(i), "IDEATEC", RegexOptions.IgnoreCase) Then
                For j As Integer = i To Math.Min(lines.Length - 1, i + 4) : skip.Add(j) : Next
            End If
        Next
        If docType = "QUOTATION" AndAlso toIdx > 0 Then
            For j As Integer = 0 To toIdx - 1 : skip.Add(j) : Next
        End If
        Dim fallback As String = ""
        For i As Integer = 0 To lines.Length - 1
            Dim g As List(Of String) = GstinsIn(lines(i))
            If g.Count = 0 Then Continue For
            If Not skip.Contains(i) Then Return g(0)
            If fallback = "" Then fallback = g(0)
        Next
        Return fallback
    End Function

    Private Function FixGstin(ByVal s As String) As String
        Dim c() As Char = s.ToCharArray()
        Dim digitPos() As Integer = {0, 1, 7, 8, 9, 10}
        Dim letterPos() As Integer = {2, 3, 4, 5, 6, 11}
        For Each p As Integer In digitPos
            c(p) = ToDigit(c(p))
        Next
        For Each p As Integer In letterPos
            c(p) = ToLetter(c(p))
        Next
        c(13) = "Z"c
        Dim g As String = New String(c)
        If Not Regex.IsMatch(g, "^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][0-9A-Z]Z[0-9A-Z]$") Then Return Nothing
        If GstCheckChar(g.Substring(0, 14)) <> g(14) Then Return Nothing
        Return g
    End Function

    Private Function ToDigit(ByVal ch As Char) As Char
        Select Case ch
            Case "O"c, "D"c : Return "0"c
            Case "I"c, "L"c : Return "1"c
            Case "S"c : Return "5"c
            Case "B"c : Return "8"c
            Case "Z"c : Return "2"c
        End Select
        Return ch
    End Function

    Private Function ToLetter(ByVal ch As Char) As Char
        Select Case ch
            Case "0"c : Return "O"c
            Case "1"c : Return "I"c
            Case "5"c : Return "S"c
            Case "8"c : Return "B"c
            Case "2"c : Return "Z"c
        End Select
        Return ch
    End Function

    Public Shared Function GstCheckChar(ByVal first14 As String) As Char
        Dim factor As Integer = 1, total As Integer = 0
        For Each ch As Char In first14
            Dim d As Integer = factor * GST_CHARS.IndexOf(ch)
            factor = If(factor = 1, 2, 1)
            total += (d \ 36) + (d Mod 36)
        Next
        Return GST_CHARS((36 - (total Mod 36)) Mod 36)
    End Function

    ' ---------------------------------------------------------------- PO number
    Private Const TOKEN As String = "([A-Z0-9][A-Z0-9/\-\.]{0,30}[A-Z0-9]|[0-9])"

    Private ReadOnly _poLabels() As String = {
        "Purchase\s*Order\s*\(\s*No\.?\s*:",
        "Purchase\s*Order\s*(?:No|Number|#)\.?",
        "Purchase\s*Order\s*#",
        "(?:Service|Work|Job\s*Work)\s*[OC]rder\s*(?:No|Number|#)\.?",
        "P\s*\.?\s*O\s*\.?\s*(?:No|Number|NUMBER|#)\.?",
        "W\s*\.?\s*O\s*\.?\s*(?:No|NO|#)\.?",
        "Order\s*(?:No|Number)\.?",
        "Document\s*Number",
        "Order\s*Number",
        "Purchase\s*Order\s*:",
        "Service\s*[OC]rder\s*:",
        "(?<![A-Za-z])PO\s*:",
        "^\s*Number",
        "(?<![A-Za-z])R[ce]\s*\.?\s*No\.?",
        "Purchase\s*Order(?=\s+[0-9]{5,})"
    }
    Private Const SEP As String = "\s*[:#\-=|‘’'"">.]*\s*"

    Private Function FindPONo(ByVal rawLines() As String, ByVal docType As String) As String
        If docType = "QUOTATION" Then Return ""
        ' join "FAC/ 26-27 / 974" and "SRETH / 2627-00016" into one token
        Dim lines(rawLines.Length - 1) As String
        For i As Integer = 0 To rawLines.Length - 1
            lines(i) = Regex.Replace(rawLines(i), "(?<=[A-Za-z0-9])\s*/\s*(?=[A-Za-z0-9])", "/")
        Next
        For Each lbl As String In _poLabels
            Dim re As New Regex(lbl & SEP & TOKEN, RegexOptions.IgnoreCase)
            For i As Integer = 0 To lines.Length - 1
                Dim m As Match = re.Match(lines(i))
                If m.Success AndAlso IsLikelyNumber(m.Groups(1).Value) Then Return CleanToken(m.Groups(1).Value)
                ' label alone at end of its column: value sits under it on the next line
                Dim lm As Match = Regex.Match(lines(i), lbl & SEP & "($|\s{2,})", RegexOptions.IgnoreCase)
                If lm.Success AndAlso i + 1 < lines.Length Then
                    Dim v As String = ValueBelow(lines(i + 1), lm.Index)
                    If IsLikelyNumber(v) Then Return CleanToken(v)
                End If
            Next
        Next
        ' Tally-style header: "Voucher No.   Dated" with the values on the next line
        For i As Integer = 0 To Math.Min(lines.Length - 2, 40)
            Dim vm As Match = Regex.Match(lines(i), "Voucher\s*No", RegexOptions.IgnoreCase)
            If vm.Success Then
                Dim m As Match = Regex.Match(lines(i + 1).Substring(Math.Min(lines(i + 1).Length, Math.Max(0, vm.Index - 12))), "\(?([A-Z0-9][A-Z0-9&/\-]*[0-9][A-Z0-9/\-]*)", RegexOptions.IgnoreCase)
                If m.Success Then Return CleanToken(m.Groups(1).Value.Replace("I2", "/2"))
            End If
        Next
        ' "4500148907/01.07.2026": number and date together
        For Each ln As String In lines
            Dim m As Match = Regex.Match(ln, "\b([0-9]{8,12})\s*(?:\(\))?\s*/\s*" & DATE_RX, RegexOptions.IgnoreCase)
            If m.Success Then Return m.Groups(1).Value
        Next
        ' a "PO/..." reference anywhere: "PO/P/0071/26-27", "E2E/PO/26-27/061"
        For Each ln As String In lines
            Dim m As Match = Regex.Match(ln, "\b((?:[A-Z0-9]+/)*PO/[A-Z0-9/\-]*[0-9])", RegexOptions.IgnoreCase)
            If m.Success Then Return m.Groups(1).Value
        Next
        ' top of page: "NCPL/1119/26-27  27-Aug-26" (reference followed by a date)
        For i As Integer = 0 To Math.Min(lines.Length - 1, 15)
            Dim m As Match = Regex.Match(lines(i), "\b([A-Z0-9]{1,8}/[A-Z0-9/\-]*[0-9][A-Z0-9/\-]*)\s+" & DATE_RX, RegexOptions.IgnoreCase)
            If m.Success AndAlso ParseDate(m.Groups(2).Value) <> "" Then Return m.Groups(1).Value
        Next
        Return ""
    End Function

    Private Function IsLikelyNumber(ByVal v As String) As Boolean
        If String.IsNullOrEmpty(v) Then Return False
        If Not Regex.IsMatch(v, "[0-9]") Then Return False
        If ParseDate(v) <> "" AndAlso Not Regex.IsMatch(v, "[A-Z]", RegexOptions.IgnoreCase) Then
            ' a bare date is not a PO number (but 2627-0281 style is fine)
            If Regex.IsMatch(v, "^[0-9]{1,2}[./\-][0-9]{1,2}[./\-][0-9]{2,4}$") Then Return False
        End If
        Return True
    End Function

    Private Function ValueBelow(ByVal nextLine As String, ByVal col As Integer) As String
        If nextLine.Length <= col Then Return ""
        Dim m As Match = Regex.Match(nextLine.Substring(Math.Max(0, col - 2)), TOKEN, RegexOptions.IgnoreCase)
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

    Private Function CleanToken(ByVal v As String) As String
        Return v.Trim().TrimEnd("."c, "-"c, "/"c)
    End Function

    ' ---------------------------------------------------------------- dates
    Private Const DATE_RX As String = "([0-9]{1,2}\s*[./\-]\s*[0-9]{1,2}\s*[./\-]\s*[0-9]{2,4}|[0-9]{1,2}[\s\-./]*(?:JAN|FEB|MAR|APR|MAY|JUN|JUL|AUG|SEP|OCT|NOV|DEC)[A-Z]*[\s\-./,]*[0-9]{2,4}|[0-3][0-9][01][0-9]20[0-9]{2})"

    Private Function FindPODate(ByVal lines() As String, ByVal docType As String) As String
        Dim labels() As String
        If docType = "QUOTATION" Then
            labels = {"(?:Dat(?:e)?)"}
        Else
            ' specific labels first; a bare "Date" may belong to delivery or terms
            labels = {"(?:Purchase\s*Order\s*Date|P\s*\.?\s*O\s*\.?\s*(?:Date|Dt)|Order\s*Date|ORDERDATE|W\s*\.?\s*O\s*\.?\s*Date|Version\s*Date)",
                      "(?<![A-Za-z]\.?\s?)(?:Dated|Date)(?!\s*of)"}
        End If
        Dim d As String
        For Each lbl As String In labels
            d = FindLabelledDate(lines, lbl)
            If d <> "" Then Return d
            If lbl Is labels(0) AndAlso docType <> "QUOTATION" Then
                ' "4500148907/01.07.2026": number and date together, before trying a bare "Date"
                For Each ln As String In lines
                    Dim nm As Match = Regex.Match(ln, "[0-9]{6,}\s*(?:\(\))?\s*/\s*" & DATE_RX, RegexOptions.IgnoreCase)
                    If nm.Success AndAlso ParseDate(nm.Groups(1).Value) <> "" Then Return ParseDate(nm.Groups(1).Value)
                Next
            End If
        Next
        ' Tally-style header: "Voucher No.   Dated" with the values on the next line
        For i As Integer = 0 To Math.Min(lines.Length - 2, 40)
            If Regex.IsMatch(lines(i), "Voucher\s*No.*Dated", RegexOptions.IgnoreCase) Then
                Dim m As Match = Regex.Match(lines(i + 1), DATE_RX, RegexOptions.IgnoreCase)
                If m.Success AndAlso ParseDate(m.Groups(1).Value) <> "" Then Return ParseDate(m.Groups(1).Value)
            End If
        Next
        ' top of page: "NCPL/1119/26-27  27-Aug-26"
        For i As Integer = 0 To Math.Min(lines.Length - 1, 15)
            Dim m As Match = Regex.Match(lines(i), "[A-Z0-9]/[A-Z0-9/\-]*[0-9]\s+" & DATE_RX, RegexOptions.IgnoreCase)
            If m.Success AndAlso ParseDate(m.Groups(1).Value) <> "" Then Return ParseDate(m.Groups(1).Value)
        Next
        ' "4500148907/01.07.2026" style: number/date together
        For Each ln As String In lines
            Dim m As Match = Regex.Match(ln, "[0-9]{6,}\s*/\s*" & DATE_RX, RegexOptions.IgnoreCase)
            If m.Success Then Return ParseDate(m.Groups(1).Value)
        Next
        Return ""
    End Function

    Private Function FindLabelledDate(ByVal lines() As String, ByVal labelRx As String) As String
        Dim re As New Regex(labelRx & "[\s:\-=|.]*" & DATE_RX, RegexOptions.IgnoreCase)
        For i As Integer = 0 To lines.Length - 1
            Dim m As Match = re.Match(lines(i))
            If m.Success Then
                Dim d As String = ParseDate(m.Groups(1).Value)
                If d <> "" Then Return d
            End If
            Dim lm As Match = Regex.Match(lines(i), labelRx & "\s*[:\-=|.]*\s*($|\s{2,})", RegexOptions.IgnoreCase)
            If lm.Success AndAlso i + 1 < lines.Length AndAlso lines(i + 1).Length > lm.Index Then
                Dim m2 As Match = Regex.Match(lines(i + 1).Substring(Math.Max(0, lm.Index - 4)), DATE_RX, RegexOptions.IgnoreCase)
                If m2.Success Then
                    Dim d As String = ParseDate(m2.Groups(1).Value)
                    If d <> "" Then Return d
                End If
            End If
        Next
        Return ""
    End Function

    Private Shared ReadOnly _fmts() As String = {
        "d.M.yyyy", "d/M/yyyy", "d-M-yyyy", "d.M.yy", "d/M/yy", "d-M-yy",
        "d-MMM-yyyy", "d-MMM-yy", "d MMM yyyy", "d MMM yy", "dMMMyyyy", "d-MMMM-yyyy", "d MMMM yyyy", "d.MMM.yyyy", "ddMMyyyy"}

    Public Shared Function ParseDate(ByVal s As String) As String
        Dim v As String = Regex.Replace(s.Trim(), "\s*([./\-])\s*", "$1")
        v = Regex.Replace(v, ",", " ").Trim()
        v = Regex.Replace(v, "\s+", " ")
        If Regex.IsMatch(v, "[A-Za-z]") Then v = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(v.ToLowerInvariant())
        Dim dt As DateTime
        If DateTime.TryParseExact(v, _fmts, CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then
            ' ignore old dates quoted in terms & conditions (e.g. "notification dated 30 December 2015")
            If dt.Year >= 2020 AndAlso dt.Year <= 2099 Then Return dt.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)
        End If
        Return ""
    End Function

    ' ---------------------------------------------------------------- our quotation reference
    Private Function FindQuotationRef(ByVal lines() As String, ByVal docType As String) As String
        Dim pats() As String
        If docType = "QUOTATION" Then
            pats = {"Q\s*\.?\s*No\.?\s*[:\->=]?\s*([0-9]{1,6})", "QUOTATION\s*No\.?\s*[:\->=]?\s*([0-9]{1,6})", "Quot(?:ation)?\s*No\.?\s*[:\->=]?\s*([0-9]{1,6})"}
        Else
            pats = {"Q\s*\.?\s*No\.?\s*[:\-]?\s*([0-9]{1,6})",
                    "Qtn\.?\s*No\.?\s*[:\-]?\s*([0-9]{1,6})",
                    "(?:your\s*)?quotation\s*(?:no|number|ref)?\.?\s*[:\-]?\s*([0-9]{1,6})(?![0-9./\-]*[0-9]{4})",
                    "(?:your\s*)?offer\s*(?:no\.?)?\s*[:\-]?\s*([0-9]{1,6})",
                    "(?:Supplier|Suplr\.?|Your)\s*Ref(?:erence)?\.?\s*(?:No\.?)?\s*[:\-]?\s*(?:RPO:)?\s*([0-9]{1,6})(?![0-9])",
                    "Bid\s*id\s*No\s*[:\-]?\s*([0-9]{1,6})",
                    "DOC\s*ID\s*[:\-]?\s*([0-9]{1,6})(?![0-9\-])"}
        End If
        For Each p As String In pats
            Dim re As New Regex(p, RegexOptions.IgnoreCase)
            For Each ln As String In lines
                Dim m As Match = re.Match(ln)
                If m.Success Then Return m.Groups(1).Value
            Next
        Next
        Return ""
    End Function

    ' ---------------------------------------------------------------- payment terms
    Private Function FindPaymentTerms(ByVal lines() As String) As String
        Dim re As New Regex("(?:Terms\s*of\s*Payment|Payment\s*Terms?|Mode/Terms\s*of\s*Payment|PAYMENTS?\s*TERMS|Pay(?:ment)?\s*Term)\s*[:\-=|]*\s*(.*)", RegexOptions.IgnoreCase)
        For i As Integer = 0 To lines.Length - 1
            Dim m As Match = re.Match(lines(i))
            If Not m.Success Then Continue For
            Dim v As String = FirstColumn(m.Groups(1).Value)
            If v.Length < 3 AndAlso i + 1 < lines.Length Then
                ' value under the label, in the label's own column (not the first column of the page)
                Dim nxt As String = lines(i + 1)
                v = If(nxt.Length > m.Index, FirstColumn(nxt.Substring(Math.Max(0, m.Index - 2))), "")
            End If
            v = v.Trim(" "c, ":"c, "-"c, "|"c, "="c)
            v = Regex.Replace(v, "\s*(Bank|IFSC|A/c).*$", "", RegexOptions.IgnoreCase)
            v = Regex.Replace(v, "\s+[0-9]{1,2}\.\s*[A-Z].*$", "")   ' next numbered clause is not part of the terms
            ' fragments of other text: lower-case start, a signature line, or another label
            If Regex.IsMatch(v, "^[a-z]|^For\s|^(?:b\)\s*)?Delivery|Conditions\s*:", RegexOptions.None) Then v = ""
            If v.Length >= 3 AndAlso Regex.IsMatch(v, "[A-Za-z0-9]") Then
                If v.Length > 120 Then v = v.Substring(0, 120)
                Return v
            End If
        Next
        Return ""
    End Function

    ' text up to the next run of 3+ spaces (layout column break)
    Private Function FirstColumn(ByVal s As String) As String
        Dim parts() As String = Regex.Split(s.Trim(), "\s{3,}")
        If parts.Length = 0 Then Return ""
        Return parts(0).Trim()
    End Function

    ' ---------------------------------------------------------------- delivery address
    Private Function FindDeliveryAddress(ByVal lines() As String) As String
        Dim re As New Regex("(Delivery\s*Address|Shipping\s*Address|Ship\s*To|Deliver(?:y)?\s*At|Delivery\s*Location|Destination|Consignee)\s*[:\-|]*\s*(.*)", RegexOptions.IgnoreCase)
        For i As Integer = 0 To lines.Length - 1
            Dim m As Match = re.Match(lines(i))
            If Not m.Success Then Continue For
            Dim sameLine As String = FirstColumn(Regex.Replace(m.Groups(2).Value, "^\s*\(Ship\s*to\)\s*", "", RegexOptions.IgnoreCase))
            ' another label sitting to the right is not an address
            If Regex.IsMatch(sameLine, "On\s*or\s*Before|Dispatch|Bank|E-?Mail|Terms|Details|Through|Schedule|^Name$", RegexOptions.IgnoreCase) Then sameLine = ""
            If sameLine.Length >= 3 Then Return sameLine
            ' address block under the label, same column, up to 5 lines
            Dim col As Integer = m.Index
            Dim parts As New List(Of String)
            For j As Integer = i + 1 To Math.Min(i + 6, lines.Length - 1)
                Dim ln As String = lines(j)
                If ln.Trim() = "" Then
                    If parts.Count > 0 Then Exit For Else Continue For
                End If
                Dim seg As String = If(ln.Length > col, ln.Substring(Math.Max(0, col - 2)), ln)
                seg = FirstColumn(seg)
                If seg = "" Then Exit For
                If Regex.IsMatch(seg, "^(Item|Sl|S\.No|Unloading|Terms|GSTIN|Name|E-?Mail|Phone|Bank)", RegexOptions.IgnoreCase) Then Exit For
                parts.Add(seg)
            Next
            If parts.Count > 0 Then Return String.Join(", ", parts.ToArray())
        Next
        Return ""
    End Function

    ' ---------------------------------------------------------------- customer name (hint only)
    Private Function FindCustomerName(ByVal lines() As String, ByVal docType As String) As String
        For Each ln As String In lines
            Dim m As Match = Regex.Match(ln, "To\s*[:\-]?\s*M\s*[/i]+\s*s\.?\s*(.+?)(\s{2,}|QUOT|$)", RegexOptions.IgnoreCase)
            If m.Success AndAlso m.Groups(1).Value.Trim().Length > 2 Then Return m.Groups(1).Value.Trim()
        Next
        If docType = "QUOTATION" Then Return ""
        For i As Integer = 0 To Math.Min(lines.Length - 1, 25)
            Dim ln As String = FirstColumn(lines(i))
            If Regex.IsMatch(ln, "IDEATEC", RegexOptions.IgnoreCase) Then Continue For
            Dim m As Match = Regex.Match(ln, "([A-Z][A-Za-z&.,\- ]{2,60}?(?:LIMITED|LTD\.?|PVT\.?\s*LTD\.?|PRIVATE\s*LIMITED|INDUSTRIES|MILLS?|COMPANY|CORPORATION|PROCESS(?:ING)?|TEXTILES?))\b", RegexOptions.IgnoreCase)
            If m.Success Then Return m.Groups(1).Value.Trim()
        Next
        Return ""
    End Function
End Class
