Imports System.Data
Imports System.Xml
Partial Class Search_GN_SalesInvoiceJobSearchVer1
    Inherits System.Web.UI.Page
    Dim strCustomerTypeID As String
    Dim HidGuid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        strCustomerTypeID = Request.QueryString("customerTypeID")
        Session("sessionPopUpQuery") = " customerid =" & Request.QueryString("customerid") & " And cast(REPLACE(CONVERT(VARCHAR(19),date,106),' ','-') as datetime) <= REPLACE(CONVERT(VARCHAR(19)," & Request.QueryString("Date") & ",106),' ','-') and jobbranchid=" & Session("branchid") & " and JobID NOT IN (SELECT ISNULL(JobID,0) FROM txSales)"
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm As String
            HidGuid = Request.QueryString("GUID")
            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_SalesInvoiceVer1"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            Dim inti As Integer
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            For inti = dt.Rows.Count - 1 To 0 Step -1
                If CInt(dt.Rows(inti)("InvDetailId")) = 0 Then
                    dt.Rows(inti).Delete()
                    dt.AcceptChanges()
                End If
            Next

            'dt.Select("InvDetailId <> " & 0)
            'dt.AcceptChanges()
            'Session(strSessDtNm) = dt

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim IA00__JobID, CA02__JobNO As Int16
            Dim dbac As New DBAccess.DBAccess

            Dim DeleteItms As String = ""
            Dim SelectItms As String = ""

            IA00__JobID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__JobID")
            CA02__JobNO = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__Job NO")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("chkSelect"), HtmlInputCheckBox) Is Nothing) Then
                    If CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = True Then
                        SelectItms = SelectItms & "," & row.Cells(IA00__JobID).Text
                    Else
                        DeleteItms = DeleteItms & "," & row.Cells(IA00__JobID).Text
                    End If
                End If
            Next

            If DeleteItms <> "" Then
                DeleteItms = DeleteItms.Substring(1)
            End If

            If SelectItms <> "" Then
                SelectItms = SelectItms.Substring(1)
            End If


            Dim dssel As DataSet
            Dim strParam As String = ""
            strParam = dbac.fn_concat("JobIDs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SelectItms, 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strParam &= dbac.fn_concat("CustomerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("customerTypeID"), 0)

            dssel = dbac.fn_sp_DataSetTblNm("SP_00500_S_GetJobDetails", strParam, "JD")

            Dim intcnt As Integer
            If Not dssel Is Nothing Then
                If dssel.Tables("JD").Rows.Count > 0 Then
                    For intcnt = 0 To dssel.Tables("JD").Rows.Count - 1

                        Dim drSpares() As DataRow

                        drSpares = dt.Select("Item_DetailId_id='" & dssel.Tables("JD").Rows(intcnt)("ItemID") & "," & dssel.Tables("JD").Rows(intcnt)("JobSparesID") & "'")

                        If drSpares.Length <= 0 Then

                            Dim dr As DataRow = dt.NewRow()
                            dr("NO") = dssel.Tables("JD").Rows(intcnt)("JobNo")
                            dr("ID") = dssel.Tables("JD").Rows(intcnt)("JobID")
                            dr("Item_DetailId") = dssel.Tables("JD").Rows(intcnt)("PartNumber")
                            'Nathan changes for 8-Oct-2008
                            'dr("Item_DetailId_id") = dssel.Tables("JD").Rows(intcnt)("ItemID") & "," & dssel.Tables("JD").Rows(intcnt)("JobSparesID")
                            dr("Item_DetailId_id") = dssel.Tables("JD").Rows(intcnt)("JobSparesID")
                            dr("PartNumber") = dssel.Tables("JD").Rows(intcnt)("PartNumber")
                            dr("ItemName") = dssel.Tables("JD").Rows(intcnt)("ItemDesc")
                            dr("ItemId") = dssel.Tables("JD").Rows(intcnt)("ItemID")
                            dr("Qty") = dssel.Tables("JD").Rows(intcnt)("Quantity")
                            dr("TaxPercent") = dssel.Tables("JD").Rows(intcnt)("TaxPercent")
                            dr("TaxID") = dssel.Tables("JD").Rows(intcnt)("TaxID")

                            If Request.QueryString("IsVat") = "1" Or Request.QueryString("IsVat") = "3" Then
                                dr("Rate") = CDec(dssel.Tables("JD").Rows(intcnt)("ItemRate") / (1 + (dssel.Tables("JD").Rows(intcnt)("TaxPercent") / 100)))
                            Else
                                Dim ds2 As New DataSet
                                Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("taxid"), 0)
                                ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                If Not ds2 Is Nothing Then
                                    If ds2.Tables("Tax").Rows.Count > 0 Then
                                        dr("Rate") = CDec(dssel.Tables("JD").Rows(intcnt)("ItemRate") / (1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                    End If
                                End If
                            End If


                            dr("SaleRate") = CDec(dr("Rate") - ((dr("Rate") / 100) * dssel.Tables("JD").Rows(intcnt)("ItemDiscount")) - ((dr("Rate") / 100) * dssel.Tables("JD").Rows(intcnt)("CustomerDiscount")))
                            dr("IDisPer") = dssel.Tables("JD").Rows(intcnt)("ItemDiscount")
                            dr("CDisPer") = dssel.Tables("JD").Rows(intcnt)("CustomerDiscount")
                            dr("FixedRate") = dssel.Tables("JD").Rows(intcnt)("ItemRate")
                            dr("Amount") = CDec(dr("SaleRate") * dr("Qty"))
                            dr("UOM") = dssel.Tables("JD").Rows(intcnt)("UOMName")
                            dr("UOMId") = dssel.Tables("JD").Rows(intcnt)("UOMID")
                            dr("InvDetailId") = 0
                            dr("UOMScale") = dssel.Tables("JD").Rows(intcnt)("Scale")
                            dr("AllowDeletion") = 1
                            dr("CommodityID") = dssel.Tables(0).Rows(intcnt)("CommodityID")
                            dr("Commoditycode") = dssel.Tables(0).Rows(intcnt)("Commoditycode")
                            dr("ICURRENT_AMD") = "I"


                            dr("RateType") = dssel.Tables("JD").Rows(intcnt)("RateType")
                            dr("SerialNoType") = dssel.Tables("JD").Rows(intcnt)("SerialNo_Type")
                            dr("SerialNoName") = dssel.Tables("JD").Rows(intcnt)("SerialNoName")
                            dr("PKG") = dssel.Tables("JD").Rows(intcnt)("PKG")
                            dr("isService") = dssel.Tables("JD").Rows(intcnt)("IsService") 'Labour Charges Service=1  Umai 30-Jun-2017


                            If dr("SaleRate") = 0 Then
                                Dim lbl As Label = CType(GRID.FindControl("lblhead"), Label)
                                lbl.Text = "Rate is missing for " & dr("ItemName")
                                Exit Sub
                            End If
                            dt.Rows.Add(dr)
                        End If
                    Next
                End If

                Dim DelIds As String

                If Not Session("SessSIID" + "_" + HidGuid) Is Nothing Then
                    DelIds = Session("SessSIID" + "_" + HidGuid)
                Else
                    DelIds = ""
                End If

                If DeleteItms <> "" Then
                    Dim DrDel As DataRow() = dt.Select("ID IN (" & DeleteItms & ")")
                    If DrDel.Length > 0 Then
                        Dim intcntr As Integer
                        For intcntr = 0 To DrDel.Length - 1
                            Dim delIndex As Int16 = dt.Rows.IndexOf(DrDel(intcntr))
                            If DelIds <> "" Then
                                If dt.Rows(delIndex)("InvDetailID") <> 0 Then
                                    DelIds = DelIds & "," & dt.Rows(delIndex)("InvDetailID")
                                End If
                            Else
                                If dt.Rows(delIndex)("InvDetailID") <> 0 Then
                                    DelIds = dt.Rows(delIndex)("InvDetailID")
                                End If
                            End If
                            dt.Rows(delIndex).Delete()
                        Next
                    End If
                End If

                Session("SessSIID" + "_" + HidGuid) = DelIds

                Dim DTLC As DataTable = CType(Session("InvLabChg" + "_" + HidGuid), DataTable)

                If dssel.Tables("JD1").Rows.Count > 0 Then
                    For intcnt = 0 To dssel.Tables("JD1").Rows.Count - 1
                        Dim DRLC() As DataRow = DTLC.Select("JobServiceID=" & dssel.Tables("JD1").Rows(intcnt)("JobServiceID"))
                        'Dim s As Decimal = (CDec(Request.QueryString("servicetaxpercent")) + CDec(Request.QueryString("swacchtaxpercent")))
                        If DRLC.Length <= 0 Then
                            Dim dr As DataRow = DTLC.NewRow()
                            dr("JobNo") = dssel.Tables("JD1").Rows(intcnt)("JobNo")
                            dr("SaleServiceDetailID") = 0
                            dr("SaleID") = 0
                            dr("JobID") = dssel.Tables("JD1").Rows(intcnt)("JobID")
                            dr("JobServiceID") = dssel.Tables("JD1").Rows(intcnt)("JobServiceID")
                            dr("Description") = dssel.Tables("JD1").Rows(intcnt)("Description")
                            dr("Amount_Item") = (dssel.Tables("JD1").Rows(intcnt)("Amount") / (1 + ((CDec(Request.QueryString("servicetaxpercent")) + CDec(Request.QueryString("swacchtaxpercent")) + CDec(Request.QueryString("krishtaxpercent"))) / 100)))
                            dr("Amount_TaxPer") = CDec(Request.QueryString("servicetaxpercent"))
                            dr("Amount_Tax") = (dr("Amount_Item") * CDec(Request.QueryString("servicetaxpercent"))) / 100
                            dr("SwachhB_Cess_Per") = CDec(Request.QueryString("swacchtaxpercent"))
                            dr("SwachhB_Cess_Amount") = (dr("Amount_Item") * CDec(Request.QueryString("swacchtaxpercent"))) / 100
                            dr("Krishi_Kalyan_Cess_Per") = CDec(Request.QueryString("krishtaxpercent"))
                            dr("Krishi_Kalyan_Cess_Amount") = (dr("Amount_Item") * CDec(Request.QueryString("krishtaxpercent"))) / 100
                            dr("Amount") = dssel.Tables("JD1").Rows(intcnt)("Amount")
                            dr("ICURRENT_AMD") = "I"
                            DTLC.Rows.Add(dr)
                        End If
                    Next
                End If


                If Not Session("InvLabChgDel" + "_" + HidGuid) Is Nothing Then
                    DelIds = Session("InvLabChgDel" + "_" + HidGuid)
                Else
                    DelIds = ""
                End If

                If DeleteItms <> "" Then
                    Dim DrDel As DataRow() = DTLC.Select("JOBID IN (" & DeleteItms & ")")
                    If DrDel.Length > 0 Then
                        Dim intcntr As Integer
                        For intcntr = 0 To DrDel.Length - 1
                            Dim delIndex As Int16 = DTLC.Rows.IndexOf(DrDel(intcntr))
                            If DelIds <> "" Then
                                If DTLC.Rows(delIndex)("SaleServiceDetailID") <> 0 Then
                                    DelIds = DelIds & "," & DTLC.Rows(delIndex)("SaleServiceDetailID")
                                End If
                            Else
                                If DTLC.Rows(delIndex)("SaleServiceDetailID") <> 0 Then
                                    DelIds = DTLC.Rows(delIndex)("SaleServiceDetailID")
                                End If
                            End If
                            DTLC.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                DTLC.AcceptChanges()
                For intcnt = 0 To DTLC.Rows.Count - 1
                    DTLC.Rows(intcnt)("SNO") = intcnt + 1
                Next


                Session("InvLabChgDel" + "_" + HidGuid) = DelIds
                Session("InvLabChg" + "_" + HidGuid) = DTLC

            End If

            dt.AcceptChanges()
            srfn.sb_DataTblFilter(dt, "Qty")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Response.Write(ex.Message.ToString)
        End Try
    End Sub

    Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
        Dim col As New Collection
        Dim GVItems As New GridView
        Dim row As GridViewRow
        GVItems = Me.GRID.FindControl("DbGrid")
        Dim IA00__JobID As Int16
        Dim srfn As New SearchFns()
        IA00__JobID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__JobID")
        HidGuid = Request.QueryString("GUID")
        Dim dt As New DataTable, dr() As DataRow
        dt = CType(Session("sesssi" + "_" + HidGuid), DataTable)

        dr = dt.Select("ICURRENT_AMD<>'X'")

        Dim intcnt As Integer

        For intcnt = 0 To dr.Length - 1
            If Not col.Contains(dr(intcnt)("ID").ToString) Then
                For Each row In GVItems.Rows
                    If row.Cells(IA00__JobID).Text = dr(intcnt)("ID").ToString Then
                        If (Not CType(row.FindControl("chkSelect"), HtmlInputCheckBox) Is Nothing) Then
                            CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = True
                        End If
                    End If
                Next
                col.Add(dr(intcnt)("ID"), dr(intcnt)("ID").ToString)
            End If
        Next
    End Sub
End Class
