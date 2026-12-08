Imports System.Text.RegularExpressions
Imports System.Globalization
Imports System.Collections.Generic

''' <summary>One item row read from a customer PO.</summary>
Public Class POItemLine
    Public Description As String = ""
    Public Hsn As String = ""
    Public Uom As String = ""
    Public Qty As Decimal
    Public Rate As Decimal
    Public Amount As Decimal
End Class

''' <summary>
''' Reads item rows from PO text (layout text from UploadedDocText).
''' A line is an item row when three of its numbers satisfy qty x rate = amount (within 1%);
''' the description is the text before those numbers plus wrapped text lines below it.
''' </summary>
Public Class POItemReader
    Private Shared ReadOnly NUM_RX As New Regex("(?<![A-Za-z0-9/\-])[0-9]{1,3}(?:,[0-9]{2,3})+(?:\.[0-9]{1,4})?(?![0-9A-Za-z/\-])|(?<![A-Za-z0-9/\-])[0-9]+(?:\.[0-9]{1,4})?(?![0-9A-Za-z/\-])")
    Private Shared ReadOnly UOMS As New Regex("\b(NOS|NO|NUMBERS?|EA|EACH|PCS|PC|SET|SETS|JOB|LOT|UNIT|UNITS|KG|MTR|M|LTR|L|BOX|PKT|YEAR|YR|MONTH|SERVICE|AU|LS)\b\.?", RegexOptions.IgnoreCase)
    Private Shared ReadOnly SKIP As New Regex("(sub\s*total|total|grand|cgst|sgst|igst|gst\s*@|tax|round|freight|amount\s*in\s*words|rupees|discount|basic|net\s*value|taxable)", RegexOptions.IgnoreCase)
    Private Shared ReadOnly MONEY As New Regex("[0-9]{3,}\.[0-9]{2}")

    Private Class NumTok
        Public V As Decimal
        Public S As String
        Public I As Integer
    End Class

    Public Shared Function ReadRows(ByVal text As String) As List(Of POItemLine)
        Dim out As New List(Of POItemLine)
        If String.IsNullOrEmpty(text) Then Return out
        Dim lines() As String = text.Replace(vbCr, "").Split(ControlChars.Lf)
        For i As Integer = 0 To lines.Length - 1
            Dim ln As String = lines(i)
            If SKIP.IsMatch(ln) Then Continue For
            Dim nums As New List(Of NumTok)
            For Each m As Match In NUM_RX.Matches(ln)
                Dim v As Decimal
                If Decimal.TryParse(m.Value.Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, v) Then nums.Add(New NumTok With {.V = v, .S = m.Value, .I = m.Index})
            Next
            If nums.Count < 3 Then Continue For

            Dim bestQ, bestR, bestAmt As Decimal, bestScore As Integer = -1, firstIdx As Integer = 0
            For a As Integer = 0 To nums.Count - 1
                For b As Integer = 0 To nums.Count - 1
                    For c As Integer = 0 To nums.Count - 1
                        If a = b OrElse b = c OrElse a = c OrElse c <= Math.Max(a, b) Then Continue For
                        Dim q As Decimal = nums(a).V, r As Decimal = nums(b).V, amt As Decimal = nums(c).V
                        If q <= 0 OrElse q > 100000 OrElse r <= 0 OrElse amt < 10 Then Continue For
                        If Math.Abs(q * r - amt) > Math.Max(1D, amt * 0.01D) Then Continue For
                        If q = amt AndAlso r = 1 Then Continue For
                        ' "1500 2" style: the smaller whole number is the quantity
                        If Not nums(b).S.Contains(".") AndAlso Not nums(b).S.Contains(",") AndAlso r < 10 AndAlso q > r Then
                            Dim t As Decimal = q : q = r : r = t
                        End If
                        Dim score As Integer = If(nums(c).S.Contains("."), 2, 0) + If(q < r, 1, 0) + c
                        If score > bestScore Then
                            bestScore = score : bestQ = q : bestR = r : bestAmt = amt : firstIdx = nums(Math.Min(a, b)).I
                        End If
                    Next
                Next
            Next
            If bestScore < 0 Then Continue For

            Dim hm As Match = Regex.Match(ln, "\b(99[0-9]{4}|[0-9]{8})\b")
            Dim um As Match = UOMS.Match(ln)
            Dim desc As String = ln.Substring(0, firstIdx)
            desc = Regex.Replace(desc, "^\s*[0-9]{1,3}[.)|\s]+", "")
            desc = Regex.Replace(desc, "\b(99[0-9]{4}|[0-9]{8}|[0-9]{6})\b", "")
            desc = UOMS.Replace(desc, "")
            desc = Regex.Replace(desc.Replace("|", " "), "\s{2,}", " ").Trim()
            ' wrapped description lines below
            For j As Integer = i + 1 To Math.Min(i + 3, lines.Length - 1)
                Dim nx As String = lines(j).Trim()
                If nx = "" OrElse MONEY.IsMatch(nx) OrElse SKIP.IsMatch(nx) OrElse nx.Length > 90 Then Exit For
                If Regex.IsMatch(nx, "^[0-9]{1,3}[.)\s]") Then Exit For
                desc &= " " & Regex.Replace(nx, "\s{2,}", " ")
            Next
            ' description on the line above when the row has none
            If Regex.Replace(desc, "[^A-Za-z]", "").Length < 3 Then
                For k As Integer = i - 1 To Math.Max(0, i - 3) Step -1
                    Dim pv As String = lines(k).Trim()
                    If pv <> "" AndAlso Not MONEY.IsMatch(pv) AndAlso Not Regex.IsMatch(pv, "Item|Description|Qty|Rate|Sir|submit|price\s*for|Terms", RegexOptions.IgnoreCase) Then
                        desc = Regex.Replace(pv, "\s{2,}", " ") & " " & desc
                        Exit For
                    End If
                Next
            End If
            If Regex.Replace(desc, "[^A-Za-z]", "").Length < 4 Then Continue For   ' total / amount rows misread as items

            Dim row As New POItemLine()
            row.Description = If(desc.Trim().Length > 160, desc.Trim().Substring(0, 160), desc.Trim())
            row.Hsn = If(hm.Success, hm.Groups(1).Value, "")
            row.Uom = If(um.Success, um.Groups(1).Value.ToUpperInvariant(), "")
            row.Qty = bestQ : row.Rate = bestR : row.Amount = bestAmt
            out.Add(row)
        Next
        Return out
    End Function
End Class

''' <summary>An item of the Item Master as used for matching.</summary>
Public Class MatchItem
    Public ItemID As Integer
    Public ItemCode As String = ""
    Public Name As String = ""
    Public Description As String = ""
    Friend Tokens As HashSet(Of String)
End Class

Public Class MatchResult
    Public Item As MatchItem
    Public Score As Double
End Class

''' <summary>Ranks Item Master items against a PO line description (word overlap, spelling variants, part number).</summary>
Public Class POItemMatcher
    Private Shared ReadOnly STOPW As New HashSet(Of String)(New String() {"the", "and", "for", "with", "of", "to", "in", "on", "per", "is", "nos", "no", "supply", "item", "code", "sku", "qty", "each", "by", "as", "basis", "charge"})
    Private Shared ReadOnly SYN As New Dictionary(Of String, String) From {
        {"convertor", "converter"}, {"convert", "converter"}, {"rs486", "rs485"}, {"485", "rs485"}, {"signor", "signer"},
        {"datalogger", "logger"}, {"msg", "message"}, {"messages", "message"}, {"amc", "maintenance"}, {"woqw", "wqw"},
        {"commisioning", "commissioning"}, {"adapter", "adaptor"}, {"electromagnetic", "emfm"}, {"falconmini", "falcon"}, {"pi", "raspberry"}}
    Private ReadOnly _items As List(Of MatchItem)

    Public Sub New(ByVal items As List(Of MatchItem))
        _items = items
        For Each it As MatchItem In _items
            it.Tokens = New HashSet(Of String)(Tokens(it.Name & " " & it.ItemCode & " " & it.Description))
        Next
    End Sub

    Public Shared Function Tokens(ByVal s As String) As List(Of String)
        Dim out As New List(Of String)
        For Each t As String In Regex.Split(If(s, "").ToLowerInvariant(), "[^a-z0-9]+")
            ' long numbers are years, PO numbers, HSN codes or dates: never item words
            If t.Length < 2 OrElse STOPW.Contains(t) OrElse Regex.IsMatch(t, "^[0-9]{4,}$") Then Continue For
            Dim v As String = If(SYN.ContainsKey(t), SYN(t), Regex.Replace(t, "s$", ""))
            out.Add(v)
        Next
        Return out
    End Function

    ''' <summary>Key used for the customer item map: first 8 normalised words of the PO text.</summary>
    Public Shared Function TextKey(ByVal poText As String) As String
        Dim t As List(Of String) = Tokens(poText)
        If t.Count > 8 Then t = t.GetRange(0, 8)
        Dim k As String = String.Join(" ", t.ToArray())
        If k.Length > 200 Then k = k.Substring(0, 200)
        Return k
    End Function

    Public Function Rank(ByVal line As POItemLine, ByVal top As Integer) As List(Of MatchResult)
        ' dates ("16-SEP-2026", "15.09.2027") are not part of what the item is
        Dim desc As String = Regex.Replace(line.Description, "\b[0-9]{1,2}[\-./ ]+([A-Za-z]{3,9}|[0-9]{1,2})[\-./ ]+[0-9]{2,4}\b", " ")
        Dim a As List(Of String) = Tokens(desc)
        Dim res As New List(Of MatchResult)
        If a.Count = 0 Then Return res
        Dim upperDesc As String = desc.ToUpperInvariant()
        For Each it As MatchItem In _items
            Dim seen As New HashSet(Of String)
            Dim wordHit As Boolean = False
            For Each t As String In a
                If it.Tokens.Contains(t) Then
                    seen.Add(t)
                    If Regex.IsMatch(t, "[a-z]") Then wordHit = True
                End If
            Next
            If Not wordHit Then seen.Clear()   ' a number alone ("820", "2") never makes a match
            Dim s As Double = seen.Count / Math.Min(it.Tokens.Count, Math.Max(3, seen.Count + 2))
            ' part number written on the PO: must contain a letter and stand as a whole word
            If it.ItemCode.Length >= 4 AndAlso Regex.IsMatch(it.ItemCode, "[A-Za-z]") AndAlso
               Regex.IsMatch(upperDesc, "(?<![A-Z0-9])" & Regex.Escape(it.ItemCode.ToUpperInvariant()) & "(?![A-Z0-9])") Then s += 0.3
            If s > 0 Then res.Add(New MatchResult With {.Item = it, .Score = Math.Min(1.0, s)})
        Next
        res.Sort(Function(x, y) y.Score.CompareTo(x.Score))
        If res.Count > top Then res = res.GetRange(0, top)
        Return res
    End Function
End Class
