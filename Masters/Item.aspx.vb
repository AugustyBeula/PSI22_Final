Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml
Imports System.IO
Imports System.Data.SqlClient
Partial Class Masters_Item
    Inherits System.Web.UI.Page
    Dim gv As GridView
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New System.Data.DataSet
    Dim modRights As New ModuleRights
    Dim dtBranch As New DataTable()
    Dim dtcol As DataColumn
    Dim inti As Int16
    Public Shared intind As Int16
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Dim strSngMltid As String




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
 
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
           

            If Not Page.IsPostBack Then
                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString

                BtnManageimg.Style.Add("display", "none")
            Else
            
            End If



          


            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)
            specificRootName = "GD_Items"
        
            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")


            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If
 
            'With retrys and delays Makes XML load easier while working in multiple systems at same time
            Dim maxRetries As Integer = 3
            Dim retryDelay As Integer = 2000 ' milliseconds
            Dim retryCount As Integer = 0
            While retryCount < maxRetries
                Try
                    Dim xmlFilePath As String = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
                    xmlDoc.Save(xmlFilePath)
                    Exit While ' Exit loop if save is successful
                Catch ex As IOException
                    retryCount += 1
                    System.Threading.Thread.Sleep(retryDelay)
                End Try
            End While

            If retryCount >= maxRetries Then
                ' Handle failure after multiple retries
                MsgBox("Failed to save XML file after multiple retries.")
            End If



            If Not Page.IsPostBack Then
                If Not Request.QueryString("SngMltid") Is Nothing Then
                    hid_SngMlt.Value = Request.QueryString("SngMltid")
                    Session("SngMltid") = hid_SngMlt.Value
                End If
                If Not Request.QueryString("flag") Is Nothing Then
                    hidUnload.Value = Request.QueryString("flag")
                    Session("Row") = Request.QueryString("id")
                End If
                strSngMltid = CType(Session("SngMltid"), String)
                If Request.QueryString("id") Is Nothing Then
                    If strSngMltid = "1" Then
                        THIRDLEVEL.Visible = False

                        txtcode.Style.Add("visibility", "")
                        'txtDisplayName.Style.Add("visibility", "")
                        lblCode.Style.Add("visibility", "")
                        lblDisplayName.Style.Add("visibility", "")
                    Else
                        THIRDLEVEL.Visible = True
                        txtcode.Style.Add("visibility", "hidden")
                        'txtDisplayName.Style.Add("visibility", "hidden")
                        lblCode.Style.Add("visibility", "hidden")
                        lblDisplayName.Style.Add("visibility", "hidden")
                    End If
                End If
            End If
            sb_ModuleDet()
           

            Session("MasterIndex") = "3" 'Selvakumar(21-Feb-2011)

            'txtcode.Focus()
            If Not Page.IsPostBack Then

                Dim Branch_Id As New DataColumn("Branch_Id")
                Dim TaxArea_ID As New DataColumn("TaxArea_ID")
                Dim Tax_ID As New DataColumn("Tax_ID")
                Dim ItemDetailsID As New DataColumn("ItemDetailsID")
                Dim ItemID As New DataColumn("ItemID")
                Dim Branch As New DataColumn("Branch")
                Dim Dis As New DataColumn("Dis")
                Dim Rack As New DataColumn("Rack")
                Dim Row As New DataColumn("Row")
                Dim Col As New DataColumn("Col")
                Dim Bin As New DataColumn("Bin")
                Dim MinSL As New DataColumn("MinSL")
                Dim MaxSL As New DataColumn("MaxSL")
                Dim ROL As New DataColumn("ROL")
                Dim MinPurQty As New DataColumn("MinPurQty")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dtBranch.Columns.Add(Branch)
                dtBranch.Columns.Add(Branch_Id)
                dtBranch.Columns.Add(TaxArea_ID)
                dtBranch.Columns.Add(Tax_ID)
                dtBranch.Columns.Add(ItemDetailsID)
                dtBranch.Columns.Add(ItemID)
                dtBranch.Columns.Add(Dis)
                dtBranch.Columns.Add(Rack)
                dtBranch.Columns.Add(Row)
                dtBranch.Columns.Add(Col)
                dtBranch.Columns.Add(Bin)
                dtBranch.Columns.Add(MinSL)
                dtBranch.Columns.Add(MaxSL)
                dtBranch.Columns.Add(ROL)
                dtBranch.Columns.Add(MinPurQty)
                dtBranch.Columns.Add(ICURRENT_AMD)
                Session("BranchDetails") = dtBranch

                'hidTypeChanged_ValueChanged(Nothing, Nothing) 'Selvakumar(21-Feb-2011)
            End If

            If strSngMltid = "1" Then
                txtcode.Focus()
            End If
            '**Shanmuga 08-Aug-2014**
            If strSngMltid = "2" Then
                'pnlCode.Visible = False
                pnlCode.Style.Add("display", "none")

            End If
            '**

            hid_valuechanged.Value = 0
            hid_msg.Value = 0

            'If Page.IsPostBack Then Exit Sub
            If Not Page.IsPostBack Then
                If Not Request.QueryString("id") Is Nothing Then
                    h_PropIds.Value = Request.QueryString("id")
                    h_PropIds2.Value = Request.QueryString("id")
                Else
                    h_PropIds2.Value = "0"
                End If

                'IdeaTec Nathan 9-May-2008
                If (Not Request.QueryString("popup") Is Nothing) Then
                    hidpopup.Value = Request.QueryString("popup").ToString()
                    Session("itemflag") = Request.QueryString("popup").ToString()
                Else
                    hidpopup.Value = 0
                    'Session("itemflag") = Nothing
                End If

                'IdeaTec Nathan 9-May-2008
                'IdeaTec Nathan 15-Dec-2009
                If (Not Request.QueryString("PopID") Is Nothing) Then
                    Session("itemflag") = Request.QueryString("PopID")
                    Request.QueryString("PopID").Remove(0, 1)
                End If

                'IdeaTec Nathan 15-Dec-2009
                If (Session("itemflag") <> Nothing And h_PropIds2.Value <> "0") Then
                    hidmode.Value = Session("itemflag")
                    'Session("itemflag") = Nothing
                Else
                    hidmode.Value = "0"
                End If

                Me.ClientScript.RegisterStartupScript(Me.GetType, "close1sdfdsf", "<script language='javascript'>fnload(1);</script>")

                Dim strparam As String = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                Dim arSql As New ArrayList
                Dim arData As New ArrayList
                Dim ArTblNm As New ArrayList


                'User Rights
                modRights.sb_RightsProc(arSql, ArTblNm, arData, dbac.ModuleId, Session("empid"))
                'User Rights

                'Default Value
                modRights.sb_aDefaultvalues(arSql, ArTblNm, arData, dbac.ModuleId)
                'Default Value

                arSql.Add("SP_00227_S_PropertyGroup_Property") : arData.Add(strparam)
                ArTblNm.Add("Property")
                arSql.Add("SP_00228_S_PropertyGroup_Attribute") : arData.Add(strparam)
                ArTblNm.Add("Attribute")
                arSql.Add("SP_00230_S_UOM") : arData.Add(strparam)
                ArTblNm.Add("UOM")
                arSql.Add("SP_00231_S_VAT") : arData.Add(strparam)
                ArTblNm.Add("VAT")
                'UMA-10-7-09
                arSql.Add("SP_02009_S_Branch") : arData.Add(strparam)
                ArTblNm.Add("Branch")



                If Session("itemflag") <> "0" And h_PropIds.Value <> "0" Then
                    ' Hide the Multiple Items grid only when an existing item is opened (h_PropIds2 = item id);
                    ' for a new item h_PropIds2 is "0" and h_PropIds is empty, so the grid must stay visible.
                    If h_PropIds2.Value <> "0" Then Me.THIRDLEVEL.Visible = False
                    If (Not Request.QueryString("id") Is Nothing) Then
                        h_PropIds.Value = Request.QueryString("id").ToString()
                        hidImage_ValueChanged(sender, e)
                    Else
                        ImgBtnItem.ImageUrl = Nothing
                        Hvrimg.Src = Nothing
                        DivIMG.Visible = False
                        ImgBtnItem.Visible = False
                        UplImage.Update()

                        DivPDF.Visible = False
                        UpnlPdf.Update()
                    End If
                    strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_PropIds.Value, 0)

                    arData.Add(strparam)
                    arSql.Add("SP_00236_S_mItems")
                    ArTblNm.Add("mItems")
                    arData.Add(strparam)
                    arSql.Add("SP_00237_S_mxItem_Attributes_2")
                    ArTblNm.Add("mxItemAttributes")
                    arData.Add(strparam)
                    arSql.Add("SP_00238_S_mxItem_Properties_2")
                    ArTblNm.Add("mxItemProperties")
                    arData.Add(strparam)

                    'UMA-10-7-09
                    arSql.Add("SP_02010_S_mxItems")
                    ArTblNm.Add("mxItems")

                    'P.Panneer On 5-May-2009
                    arSql.Add("SP_01308_S_TaxAreaVAT") : arData.Add(strparam)
                    ArTblNm.Add("TAVAT")

                    'Ramakrishnan 02-Aug-2012 for getting Stock
                    strparam = ""
                    strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_PropIds2.Value, 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("RepType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 0)

                    'arSql.Add("sp_00842_S_Stock")
                    'ArTblNm.Add("AvailStock")
                    'arData.Add(strparam)
                Else
                    'P.Panneer On 5-May-2009
                    arSql.Add("SP_01308_S_TaxAreaVAT") : arData.Add(strparam)
                    ArTblNm.Add("TAVAT")
                End If
                    Dim dsComPropertyID As New DataSet
                    Dim strComparam As String
                    strComparam = ""
                    strComparam = dbac.fn_concat("@Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                    dsComPropertyID = dbac.fn_sp_DataSetTblNm("SP_01345_GetComodityPropertyID", strComparam, "dtComPropertyID")
                    hid_ComodityPropertyID.Value = dsComPropertyID.Tables("dtComPropertyID").Rows(0)("Value").ToString

                    ds = dbac.fn_sp_DataSetTblNm(arSql, arData, ArTblNm)


                    If Not ds Is Nothing Then


                        sb_Rights()
                        dbac.sb_SelectInAssign_SI(cboPropertyGroup, "PropertyGroup", "PropertyGroup", ds.Tables("Property"))
                        'dbac.sb_SelectInList(cboPropertyGroup, "-1")

                        dbac.sb_SelectInAssign_SI(cboAttributeGroup, "PropertyGroup", "PropertyGroup", ds.Tables("Attribute"))
                        ' dbac.sb_SelectInList(cboAttributeGroup, "-1")

                        dbac.sb_SelectInAssign_SI(cboUOM, "Name", "UOMID", ds.Tables("UOM"))
                        dbac.sb_SelectInAssign_SI(cboAlternativeUOM, "Name", "UOMID", ds.Tables("UOM"))

                        'Panneer On 05-May-2009
                        Session("dtVAT" + "_" + hidGID.Value) = ds.Tables("VAT")
                        Session("dtVatDetails" + "_" + hidGID.Value) = ds.Tables("TAVAT")

                        gvwVAT.DataSource = ds.Tables("TAVAT")
                        gvwVAT.DataBind()

                        ''dbac.sb_SelectInAssign_SI(cboVAT, "Name", "TaxID", ds.Tables("VAT"))
                        '  dbac.sb_SelectInList(cboVAT, "-1")


                        If cboAttributeGroup.Items.Count >= 2 Then
                        Else
                            cboAttributeGroup.Style.Add("display", "none")
                            pnlAttrMain.Style.Add("display", "none")


                        End If


                        If h_PropIds2.Value <> "0" Then
                        BtnManageimg.Style.Add("display", "table-cell")
                            cboUOM.Enabled = False
                            txtcode.Text = ds.Tables("mItems").Rows(0)("ItemCode")
                            txtdisplayName.Text = ds.Tables("mItems").Rows(0)("Name")
                            cboUOM.SelectedValue = ds.Tables("mItems").Rows(0)("UOMID")
                            cboAlternativeUOM.SelectedValue = ds.Tables("mItems").Rows(0)("AlternativeUOMID")

                            cboPropertyGroup.SelectedValue = ds.Tables("mItems").Rows(0)("PropertyGroup")
                            cboSerialNoType.SelectedValue = ds.Tables("mItems").Rows(0)("SerialNo_Type")
                            If CInt(ds.Tables("mItems").Rows(0)("BItemID")) >= 1 Then
                                txtBPartNo.UsrCtrlText = ds.Tables("mItems").Rows(0)("BItemCode")
                                txtBPartNo.UsrCtrlValue = ds.Tables("mItems").Rows(0)("BItemID")
                                txtBPartNo.UsrCtrlEnabled = False
                                txtBPartNo.UsrCtrl_AcceptChanges()
                            End If


                            ''If ds.Tables("mItems").Rows(0)("SerialNo_Type") >= 0 Then
                            ''    cboSerialNoType.Enabled = False
                            ''Else
                            ''    cboSerialNoType.Enabled = True
                            ''End If

                            'Ramakrishnan lock if serial number Raised 02-Aug-2012
                            ''Dim inti As Integer
                            ''If ds.Tables("AvailStock").Rows.Count > 0 Then
                            ''    For inti = 0 To ds.Tables("AvailStock").Rows.Count - 1
                            ''        If ds.Tables("AvailStock").Rows(inti)("stock") > 0 Then
                            cboSerialNoType.Enabled = False
                            ''    End If
                            ''            Next
                            ''End If

                            If (Not IsDBNull(ds.Tables("mItems1").Rows(0)("IsSerialNoRaised"))) Then
                                If CInt(ds.Tables("mItems1").Rows(0)("IsSerialNoRaised")) >= 1 Then
                                    cboSerialNoType.Enabled = False
                                End If
                            End If

                            txtItemDescription.Text = ds.Tables("mItems").Rows(0)("Description")

                            If CInt(ds.Tables("mItems").Rows(0)("AlternativeUOMID")) >= 1 Then
                                cboAlternativeUOM.Enabled = False
                            ElseIf ds.Tables("mItems").Rows(0)("SerialNo_Type") >= 0 Then
                                cboAlternativeUOM.Enabled = False
                            Else
                                cboAlternativeUOM.Enabled = True
                            End If


                            If (Not IsDBNull(ds.Tables("mItems").Rows(0)("AttributeGroup"))) Then
                                cboAttributeGroup.SelectedValue = ds.Tables("mItems").Rows(0)("AttributeGroup")
                            End If

                            If cboAttributeGroup.SelectedValue <> "-1" Then
                                cboAttributeGroup.Enabled = False
                            End If

                            cboPropertyGroup.Enabled = False
                            chkActive.Visible = True

                            If ds.Tables("mItems").Rows(0)("IsActive") = 0 Then
                                chkActive.Checked = False
                            Else
                                chkActive.Checked = True
                            End If

                            If ds.Tables("mItems").Rows(0)("IsService") = 0 Then
                                chkService.Checked = False
                            Else
                                chkService.Checked = True
                            End If
                            chkService.Enabled = False

                            If ds.Tables("mItems").Rows(0)("isConsolidatedItem") = 0 Then
                                chkConsolidateditems.Checked = False
                            Else
                                chkConsolidateditems.Checked = True
                            End If
                            chkConsolidateditems.Enabled = False

                            Dim dr As Data.DataRow

                            For Each dr In ds.Tables("mxItemAttributes").Rows
                                hid_attributeData.Value &= "`" & dr("ItemAttributeID")
                                hid_attributeData.Value &= "~" & dr("AttributeID")
                                hid_attributeData.Value &= "~" & dr("Value")
                            Next

                            If ds.Tables("mxItemAttributes").Rows.Count > 0 Then
                                hid_attributeData.Value = Right(hid_attributeData.Value, Len(hid_attributeData.Value) - 1)
                            End If

                            For Each dr In ds.Tables("mxItemProperties").Rows
                                hid_propertyData.Value &= "`" & dr("ItemPropertyID")
                                hid_propertyData.Value &= "~" & dr("PropertyID")
                                hid_propertyData.Value &= "~" & dr("Value")
                            Next
                            If ds.Tables("mxItemProperties").Rows.Count > 0 Then
                                hid_propertyData.Value = Right(hid_propertyData.Value, Len(hid_propertyData.Value) - 1)
                            End If
                        End If

                        Dim tblrow As New HtmlTableRow
                        Dim intcount As Integer
                        'UMA-10-7-09
                        If Session("itemflag") <> "0" And h_PropIds2.Value <> "0" Then
                            If ds.Tables("mxItems").Rows.Count > 0 Then
                                Dim dtBr As New DataTable
                                dtBr = CType(Session("BranchDetails"), DataTable)
                                dtBr = ds.Tables("mxItems")
                                Session("BranchDetails") = dtBr
                                If dtBr.Rows.Count > 0 Then
                                    gvwBranch.DataSource = dtBr
                                    gvwBranch.DataBind()
                                    For intcount = 0 To gvwBranch.Rows.Count - 1
                                        Dim txtDiscount As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtDiscount"), TextBox)
                                        Dim txtRack As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRack"), TextBox)
                                        Dim txtRow As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRow"), TextBox)
                                        Dim txtCol As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtCol"), TextBox)
                                        Dim txtBin As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtBin"), TextBox)
                                        Dim txtMinStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinStockLevel"), TextBox)
                                        Dim txtMaxStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMaxStockLevel"), TextBox)
                                        Dim txtROL As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtROL"), TextBox)
                                        Dim txtMinPurQty As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinPurQty"), TextBox)
                                        txtDiscount.Text = ds.Tables("mxItems").Rows(intcount)("Dis")
                                        txtRack.Text = ds.Tables("mxItems").Rows(intcount)("Rack")
                                        txtRow.Text = ds.Tables("mxItems").Rows(intcount)("Row")
                                        txtCol.Text = ds.Tables("mxItems").Rows(intcount)("Col")
                                        txtBin.Text = ds.Tables("mxItems").Rows(intcount)("Bin")
                                        If ds.Tables("mxItems").Rows(intcount)("MinSL") <> 0 Then
                                            txtMinStockLevel.Text = Math.Round(ds.Tables("mxItems").Rows(intcount)("MinSL"), 0)
                                        Else
                                            txtMinStockLevel.Text = ""
                                        End If
                                        If ds.Tables("mxItems").Rows(intcount)("MaxSL") <> 0 Then
                                            txtMaxStockLevel.Text = Math.Round(ds.Tables("mxItems").Rows(intcount)("MaxSL"), 0)
                                        Else
                                            txtMaxStockLevel.Text = ""
                                        End If
                                        If ds.Tables("mxItems").Rows(intcount)("ROL") <> 0 Then
                                            txtROL.Text = Math.Round(ds.Tables("mxItems").Rows(intcount)("ROL"), 0)
                                        Else
                                            txtROL.Text = ""
                                        End If
                                        If ds.Tables("mxItems").Rows(intcount)("MinPurQty") <> 0 Then
                                            txtMinPurQty.Text = Math.Round(ds.Tables("mxItems").Rows(intcount)("MinPurQty"), 0)
                                        Else
                                            txtMinPurQty.Text = ""
                                        End If

                                    Next
                                End If
                            End If
                        Else
                            If ds.Tables("Branch").Rows.Count > 0 Then
                                Dim dtBr As New DataTable
                                dtBr = CType(Session("BranchDetails"), DataTable)
                                dtBr = ds.Tables("Branch")
                                Session("BranchDetails") = dtBr
                                If dtBr.Rows.Count > 0 Then
                                    gvwBranch.DataSource = dtBr
                                    gvwBranch.DataBind()

                                    For intcount = 0 To gvwBranch.Rows.Count - 1
                                        Dim txtDiscount As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtDiscount"), TextBox)
                                        Dim txtRack As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRack"), TextBox)
                                        Dim txtRow As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRow"), TextBox)
                                        Dim txtCol As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtCol"), TextBox)
                                        Dim txtBin As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtBin"), TextBox)
                                        Dim txtMinStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinStockLevel"), TextBox)
                                        Dim txtMaxStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMaxStockLevel"), TextBox)
                                        Dim txtROL As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtROL"), TextBox)
                                        Dim txtMinPurQty As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinPurQty"), TextBox)
                                        txtDiscount.Text = ds.Tables("Branch").Rows(intcount)("Dis")
                                        txtRack.Text = ds.Tables("Branch").Rows(intcount)("Rack")
                                        txtRow.Text = ds.Tables("Branch").Rows(intcount)("Row")
                                        txtCol.Text = ds.Tables("Branch").Rows(intcount)("Col")
                                        txtBin.Text = ds.Tables("Branch").Rows(intcount)("Bin")
                                        txtMinStockLevel.Text = ds.Tables("Branch").Rows(intcount)("MinSL")
                                        txtMaxStockLevel.Text = ds.Tables("Branch").Rows(intcount)("MaxSL")
                                        txtROL.Text = ds.Tables("Branch").Rows(intcount)("ROL")
                                        txtMinPurQty.Text = ds.Tables("Branch").Rows(intcount)("MinPurQty")
                                    Next
                                End If
                            End If
                        End If


                        'Commented By Uma

                        'Dim inti As Int16 = 0

                        'Dim intCellIndex As Int16 = 0
                        'Dim intRowIndex As Int16 = 0

                        'Dim dr As DataRow, drdt As DataRow


                        'For Each dr In ds.Tables("Branch").Rows

                        '    Dim tblcell As New HtmlTableCell

                        '    tblcell.Attributes.Add("onclick", "fnTabColor(" & intCellIndex & "," & ds.Tables("Branch").Rows.Count - 1 & "," & intRowIndex & "," & inti & ")")
                        '    intCellIndex = intCellIndex + 1


                        '    tblcell.BorderColor = "black"
                        '    tblcell.Align = "center"


                        '    Dim IsFilled As Boolean = False

                        '    If h_PropIds2.Value <> "0" Then
                        '        For Each drdt In ds.Tables("mxItem").Rows

                        '            P.Panneer On 5-May-2009
                        '            If drdt("BranchID") = dr(0) Then
                        '                tblcell.Style.Add("font-family", "Verdana, Arial, Helvetica, sans-serif")
                        '                tblcell.Style.Add("font-size", "11px")
                        '                tblcell.Style.Add("color", "#ebf3fb")
                        '                tblcell.Style.Add("text-align", "center")
                        '                tblcell.Style.Add("text-decoration", "none")
                        '                tblcell.Style.Add("font-weight", "bold")
                        '                tblcell.Style.Add("height", "20px")
                        '                tblcell.Style.Add("cursor", "pointer")
                        '                tblcell.InnerHtml = "<input  runat=server type =hidden value=" & dr(0) & "  id=h_branchid" & inti & ">" & _
                        '                                   "<input  runat=server type =hidden value=""" & drdt("TaxID") & "@" & drdt("DiscountPercent") & "@" & drdt("BL_Rack") & "@" & drdt("BL_Row") & "@" & drdt("BL_Column") & "@" & drdt("SL_Min") & "@" & drdt("SL_Max") & "@" & drdt("SL_ReOrder") & "@" & drdt("SL_MinPurchase") & """  id=h_br_data" & inti & ">" & dr(1) & _
                        '                                   "<input  runat=server type =hidden value=" & drdt("ItemDetailsID") & "  id=hid_itemdetailsid" & inti & ">" & _
                        '                                   "<input  runat=server type =hidden value=""N""  id=hid_mode" & inti & ">" & _
                        '                                   "<input  runat=server type =hidden value=""" & dr("TaxAreaID") & """ id=hid_TaxAreaID" & inti & ">"
                        '                IsFilled = True
                        '                Exit For
                        '            End If
                        '        Next

                        '    End If

                        '    If IsFilled = False Then
                        '        tblcell.Style.Add("font-family", "Verdana, Arial, Helvetica, sans-serif")
                        '        tblcell.Style.Add("font-size", "11px")
                        '        tblcell.Style.Add("color", "#ebf3fb")
                        '        tblcell.Style.Add("text-align", "center")
                        '        tblcell.Style.Add("text-decoration", "none")
                        '        tblcell.Style.Add("font-weight", "bold")
                        '        tblcell.Style.Add("height", "20px")
                        '        tblcell.Style.Add("cursor", "pointer")
                        '        tblcell.InnerHtml = "<input  runat=server type =hidden value=" & dr(0) & "  id=h_branchid" & inti & ">" & _
                        '                            "<input  runat=server type =hidden value=""" & "@0@@@@@@@" & """ id=h_br_data" & inti & ">" & dr(1) & _
                        '                            "<input  runat=server type =hidden value=""0"" id=hid_itemdetailsid" & inti & ">" & _
                        '                            "<input  runat=server type =hidden value=""I""  id=hid_mode" & inti & ">" & _
                        '                            "<input  runat=server type =hidden value=""" & dr("TaxAreaID") & """ id=hid_TaxAreaID" & inti & ">"
                        '    End If

                        '    tblrow.Cells.Add(tblcell)

                        '    If (intCellIndex = 6) Then
                        '        tblbranch.Rows.Add(tblrow)
                        '        tblrow = New HtmlTableRow
                        '        intRowIndex = intRowIndex + 1
                        '        intCellIndex = 0
                        '    End If

                        '    inti = inti + 1

                        'Next

                        'tblbranch.Rows.Add(tblrow)
                        'tblbranch.Rows(0).Visible = False

                        'Commented By Uma

                        'P.Panneer On 06-May-2009
                        'cboVAT.Attributes.Add("onchange", "SaveBrClick()")


                        Me.ClientScript.RegisterStartupScript(Me.GetType, "ed1", "<SCRIPT type='text/javascript'>LoadAttributes(); </SCRIPT>")

                        Me.ClientScript.RegisterStartupScript(Me.GetType, "ed2", "<SCRIPT type='text/javascript'>LoadProperties(); </SCRIPT>")



                        'txtMinPurchaseQty.Attributes.Add("onchange", "SaveBrClick()")



                    End If

                    'P.Panneer On 8-May-2009
                    'Me.RegisterStartupScript("close2", "<script language='javascript'>fnTabColor(0," & ds.Tables("Branch").Rows.Count - 1 & ",0,0);LoadAttributes();LoadProperties()</script>")
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "close2", "<script language='javascript'>fnTabColor(0," & ds.Tables("Branch").Rows.Count - 1 & ",0,0);LoadProperties()</script>")

                End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        If Not Session("SngMltid") Is Nothing Then
            strSngMltid = CType(Session("SngMltid"), String)
            If strSngMltid = "1" Then
                dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEM
                hidModuleID.Value = dbac.ModuleId
            Else
                dbac.ModuleId = ModuleRights.ModuleEnumtype.MultiItem
            End If
        End If
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_OptionalChanges(ByVal flag)
        Try

            If (flag = True) Then
                If (ds.Tables("aOptionsMACGRP").Rows.Count > 0) Then

                    Dim dr() As DataRow = ds.Tables("aOptionsMACGRP").Select("FieldName='UOM'")
                    If (dr.Length = 1) Then
                        cboUOM.SelectedValue = dr(0)("DefaultValue")
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='PropertyGroup'")
                    If (dr.Length = 1) Then
                        cboPropertyGroup.SelectedValue = dr(0)("DefaultValue")
                        hid_PropertyDft.Value = dr(0)("DefaultValue")
                    End If

                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Sub sb_ADefault(ByVal sender As Object, ByVal e As EventArgs) Handles hid_DefaultValue.ValueChanged
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, ModuleRights.ModuleEnumtype.ITEM)
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        sb_OptionalChanges(True)
        cboPropertyGroup.Enabled = True
        'If cboPropertyGroup.Items.Count = 2 Then
        '    cboPropertyGroup.SelectedIndex = 1
        'Else
        '    cboPropertyGroup.SelectedValue = "-1"
        'End If

        If cboAttributeGroup.Items.Count >= 2 Then
            cboAttributeGroup.Enabled = True
            If cboAttributeGroup.Items.Count = 2 Then
                cboAttributeGroup.SelectedIndex = 1
            Else
                cboAttributeGroup.SelectedValue = "-1"
            End If
        Else
            cboAttributeGroup.Style.Add("display", "none")
            pnlAttrMain.Style.Add("display", "none")

        End If
        chkActive.Visible = False

        ScriptManager1.SetFocus(txtcode)
    End Sub

    ' ''P.Panneer On 7-May-2009
    'Protected Sub gvwVAT_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwVAT.RowCreated
    '    Dim strTemp As String
    '    e.Row.Cells(0).Visible = False
    '    e.Row.Cells(2).Visible = = False
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        '"<input  runat=server type =hidden value=""" & dr("TaxAreaID") & """ id=hid_TaxAreaID" & inti & ">"
    '        e.Row.Cells(1).Text = ""
    '        e.Row.Cells(2).Text = 0
    '    End If
    'End Sub

    Protected Sub gvwVAT_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwVAT.RowDataBound
        Try
            Dim dt As DataTable

            Dim dsComCode As New DataSet
            Dim TaxID As Integer
            Dim ComodityID As Integer
            Dim arData As New ArrayList
            Dim arSql As New ArrayList
            Dim strparam As String
            Dim ArTblNm As New ArrayList
            Dim TaxAreaID As String

           

            If Not Session("dtVAT" + "_" + hidGID.Value) Is Nothing Then
                dt = CType(Session("dtVAT" + "_" + hidGID.Value), DataTable)
                If dt Is Nothing Then Exit Sub

                If e.Row.RowType = DataControlRowType.DataRow Then
                    Dim cbo As DropDownList = CType(e.Row.FindControl("cboVAT"), DropDownList)
                    dbac.sb_SelectInAssign_SI(cbo, "Name", "TaxID", dt)

                    If IsNumeric(IISDBNull(e.Row.Cells(2).Text)) Then
                        TaxID = Int32.Parse(e.Row.Cells(2).Text)
                        cbo.SelectedValue = TaxID
                    End If
                End If
            End If

            '**************Shanmuga (22-Jul-2014)- ComodityCode Column for Taxgrid
            TaxAreaID = 0
            'Dim drv As DataRowView = DirectCast(e.Row.DataItem, DataRowView)
            'Dim catName As String = Convert.ToString(drv("TaxArea"))
            If e.Row.RowType = DataControlRowType.DataRow Then
                TaxAreaID = DataBinder.Eval(e.Row.DataItem, "TaxAreaID").ToString()
            End If
            strparam = dbac.fn_concat("TaxAreaID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, TaxAreaID, 0)
            arSql.Add("SP_00232_S_ComodityCode") : arData.Add(strparam)
            ArTblNm.Add("dtComodityCode")
            dsComCode = dbac.fn_sp_DataSetTblNm(arSql, arData, ArTblNm)
            If Not dsComCode Is Nothing Then
                If dsComCode.Tables("dtComodityCode") Is Nothing Then Exit Sub
                If e.Row.RowType = DataControlRowType.DataRow Then
                    Dim cboComcode As DropDownList = CType(e.Row.FindControl("cboComodityCode"), DropDownList)
                    dbac.sb_SelectInAssign_SI(cboComcode, "Commoditycode", "CommodityID", dsComCode.Tables("dtComodityCode"))
                    If IsNumeric(IISDBNull(e.Row.Cells(4).Text)) Then
                        ComodityID = Int32.Parse(e.Row.Cells(4).Text)
                        cboComcode.SelectedValue = ComodityID
                    End If
                End If
            End If
            '*********************
           
        Catch ex As Exception

        End Try
    End Sub

    Private Function IISDBNull(ByVal objValue As Object, Optional ByVal objDefault As Object = "") As Object
        If IsDBNull(objValue) Then
            Return objDefault
        Else
            Return objValue
        End If

    End Function

    Protected Sub gvwBranch_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwBranch.RowDataBound
        'Dim dt As DataTable
        'Dim inti As Integer

        'If Not Session("BranchDetails") Is Nothing Then
        '    dt = CType(Session("BranchDetails"), DataTable)
        '    If dt Is Nothing Then Exit Sub

        '    If e.Row.RowType = DataControlRowType.DataRow Then
        '        For inti = 0 To dt.Rows.Count - 1
        '            Dim txtDiscount As TextBox = CType(e.Row.FindControl("txtDiscount"), TextBox)
        '            Dim txtRack As TextBox = CType(e.Row.FindControl("txtRack"), TextBox)
        '            Dim txtRow As TextBox = CType(e.Row.FindControl("txtRow"), TextBox)
        '            Dim txtCol As TextBox = CType(e.Row.FindControl("txtCol"), TextBox)
        '            Dim txtMinStockLevel As TextBox = CType(e.Row.FindControl("txtMinStockLevel"), TextBox)
        '            Dim txtMaxStockLevel As TextBox = CType(e.Row.FindControl("txtMaxStockLevel"), TextBox)
        '            Dim txtROL As TextBox = CType(e.Row.FindControl("txtROL"), TextBox)
        '            Dim txtMinPurQty As TextBox = CType(e.Row.FindControl("txtMinPurQty"), TextBox)

        '            txtDiscount.Text = dt.Rows(inti)("Dis")
        '            txtRack.Text = dt.Rows(inti)("Rack")
        '            txtRow.Text = dt.Rows(inti)("Row")
        '            txtCol.Text = dt.Rows(inti)("Col")
        '            txtMinStockLevel.Text = dt.Rows(inti)("MinSL")
        '            txtMaxStockLevel.Text = dt.Rows(inti)("MaxSL")
        '            txtROL.Text = dt.Rows(inti)("ROL")
        '            txtMinPurQty.Text = dt.Rows(inti)("MinPurQty")
        '        Next
        '    End If
        'End If
    End Sub

    Protected Sub hid_valuechanged_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_valuechanged.ValueChanged
        'Dim intcount As Integer
        'dtBranch = Session("BranchDetails")
        'If gvwBranch.Rows.Count > 0 Then

        '    For intcount = 0 To gvwBranch.Rows.Count - 1

        '        Dim txtDiscount As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtDiscount"), TextBox)
        '        Dim txtRack As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRack"), TextBox)
        '        Dim txtRow As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtRow"), TextBox)
        '        Dim txtCol As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtCol"), TextBox)
        '        Dim txtMinStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinStockLevel"), TextBox)
        '        Dim txtMaxStockLevel As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMaxStockLevel"), TextBox)
        '        Dim txtROL As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtROL"), TextBox)
        '        Dim txtMinPurQty As TextBox = CType(gvwBranch.Rows(intcount).FindControl("txtMinPurQty"), TextBox)

        '        dtBranch.Rows(intcount)("Dis") = txtDiscount.Text
        '        dtBranch.Rows(intcount)("Rack") = txtRack.Text
        '        dtBranch.Rows(intcount)("Row") = txtRow.Text
        '        dtBranch.Rows(intcount)("Col") = txtCol.Text
        '        dtBranch.Rows(intcount)("MinSL") = txtMinStockLevel.Text
        '        dtBranch.Rows(intcount)("MaxSL") = txtMaxStockLevel.Text
        '        dtBranch.Rows(intcount)("ROL") = txtROL.Text
        '        dtBranch.Rows(intcount)("MinPurQty") = txtMinPurQty.Text

        '    Next
        '    
        'End If
       
    End Sub

    Protected Sub hid_vat_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_vat.ValueChanged
        Dim intcount As Integer
        Dim dtvat As New DataTable
        dtvat = CType(Session("dtVatDetails" + "_" + hidGID.Value), DataTable)
        ' Dim TaxAreaID As HiddenField = CType(gvwVAT.FindControl("TaxAreaID"), HiddenField)
        If Not dtvat Is Nothing Then
            If dtvat.Rows.Count > 0 Then
                For intcount = 0 To dtvat.Rows.Count - 1
                    Dim cbo As DropDownList = CType(gvwVAT.Rows(intcount).FindControl("cboVAT"), DropDownList)
                    dtvat.Rows(intcount)("TaxID") = cbo.SelectedValue
                    dtvat.Rows(intcount)("TaxAreaID") = gvwVAT.Rows(intcount).Cells(0).Text
                Next
            End If
            Session("dtVatDetails" + "_" + hidGID.Value) = dtvat
        End If

    End Sub
    Protected Sub hidTypeChanged_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidTypeChanged.ValueChanged
        strSngMltid = CType(Session("SngMltid" + "_" + hidGID.Value), String)
        If strSngMltid = "1" Then
            THIRDLEVEL.Visible = False
            txtcode.Style.Add("visibility", "")
            txtDisplayName.Style.Add("visibility", "")
            lblCode.Style.Add("visibility", "")
            lblDisplayName.Style.Add("visibility", "")

        Else
            THIRDLEVEL.Visible = True
            txtcode.Style.Add("visibility", "hidden")
            txtDisplayName.Style.Add("visibility", "hidden")
            lblCode.Style.Add("visibility", "hidden")
            lblDisplayName.Style.Add("visibility", "hidden")
        End If
    End Sub
    'Sub sb_FocusDDL(ByVal StrctrlNm As String)
    '    Try
    '        Dim txtVoc As TextBox = CType(Me.txtVoucher, TextBox)
    '        Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
    '        scr.SetFocus(txtVoc)
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    Sub sb_SessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessClear.ValueChanged
        Try
            Session("itemflag") = Nothing

            If Not (Session("SessMulItem" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As System.Data.DataTable
                dt = CType(HttpContext.Current.Session("SessMulItem" + "_" + hidGID.Value), System.Data.DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessMulItem" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
            UplImage.Update()
            DivPDF.Visible = False
            ImgBtnItem.Style.Add("display", "none")
            UpnlPdf.Update()
            BtnManageimg.Style.Add("display", "none")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub ImageViewer()
        Dim MainFolderName As String
        Dim SubFolderImage As String
        Dim SubFolderThmb As String

        MainFolderName = ConfigurationManager.AppSettings("MainFolder")
        SubFolderImage = ConfigurationManager.AppSettings("SubFolderImage")
        SubFolderThmb = ConfigurationManager.AppSettings("SubFolderThumb")

        Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
        Dim dS As New DataSet
        Dim dt As New DataTable
        Dim Path, Thmpath, FPath, imgName As String
        Path = Server.MapPath("~/")
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Dim cmd As New SqlCommand("USP_S_PrimaryImageViewer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(h_PropIds.Value))
        cmd.Parameters.AddWithValue("@TransModID", CInt(hidModuleID.Value))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        If dS IsNot Nothing Then
            dt = dS.Tables(0)
            If dt.Rows.Count > 0 Then
                imgName = dt.Rows(0)("ImgName")
                For intI As Integer = 0 To dt.Rows.Count - 1
                    FPath = Path + MainFolderName + "\" + SubFolderImage + "\"
                    Dim fileStream As New FileStream(FPath + dt.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intI)("OrgImgData"), 0, dt.Rows(intI)("OrgBytLength"))
                    fileStream.Close()
                Next
                For intJ As Integer = 0 To dt.Rows.Count - 1
                    Path = Server.MapPath("~/")
                    Thmpath = Path + MainFolderName + "\" + SubFolderThmb + "\thumb_"
                    Dim fileStream As New FileStream(Thmpath + dt.Rows(intJ)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intJ)("ThmbImgData"), 0, dt.Rows(intJ)("ThmbBytLength"))
                    fileStream.Close()
                Next
                hid_Imght.Value = dt.Rows(0)("OrgImageht")
                hid_ImgWidth.Value = dt.Rows(0)("OrgImageWidth")
                hid_PImgURL.Value = "~/" + MainFolderName + "/" + SubFolderImage + "/" + imgName
                'ImageEnlargerView.ImageUrl = hid_PImgURL.Value
                'ImgBtnItem.Visible = True
                'ImgBtnItem.ImageUrl = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                DivIMG.Visible = True
                'Hvrimg.Src = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                Hvrimg.Src = "~/images/FA_Image.png"
                con.Close()
            Else
                ImgBtnItem.ImageUrl = Nothing
                ImgBtnItem.Visible = False
                Hvrimg.Src = Nothing
                DivIMG.Visible = False
            End If
        Else
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
        End If
        UplImage.Update()
    End Sub
    Protected Sub hidImage_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidImage.ValueChanged
        Try
            Dim strSQL As String
            Dim ds As New DataSet
            Dim strparam As String
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1sdfdsf", "<script language='javascript'>fnload(1);</script>")

            If Not Session("TBLPRIMARYV" & "_" & hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPRIMARYV" & "_" & hidGID.Value) = ds.Tables
            End If

            If Not Session("TBLPDF" & "_" & hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPDF" & "_" & hidGID.Value) = ds.Tables
            End If
            strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_PropIds.Value, 1)
            strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidModuleID.Value, 0)
            strSQL = "USP_S_ImagePDFViewer"
            ds = DBAC.fn_sp_DataSet(strSQL, strparam, 300)
            Session("TBLPRIMARY" & "_" & hidGID.Value) = ds.Tables(0)
            Dim DT As New DataTable
            DT = Session("TBLPRIMARY" & "_" & hidGID.Value)
            If ds.Tables(0).Rows.Count > 0 Then
                If DT.Rows(0)("FileType") = "application/pdf" Then
                    PDFViewer()
                    ImgBtnItem.ImageUrl = ""
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    'BtnPdfItem.Visible = True
                    DivPDF.Visible = True
                Else
                    ImageViewer()
                    'ImgBtnItem.Visible = True
                    'BtnPdfItem.Visible = False
                    DivIMG.Visible = True
                    DivPDF.Visible = False
                End If
            Else
                DivPDF.Visible = False
                DivIMG.Visible = False
            End If
            UplImage.Update()
            UpnlPdf.Update()
            If Not Page.IsPostBack Then
                ImageViewer()
            End If
            'PDFViewer()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub PDFViewer()
        Dim strSQL As String
        Dim ds As New DataSet
        Dim strparam As String
        strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_PropIds.Value, 1)
        strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidModuleID.Value, 0)
        strSQL = "USP_S_ImagePDFViewerSET"
        ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
        Session("TBLPDF" & "_" & hidGID.Value) = ds.Tables(0)
        Dim dt As New DataTable
        dt = Session("TBLPDF" & "_" & hidGID.Value)
        If ds.Tables(0).Rows.Count > 0 Then
            'BtnPdfItem.Visible = True
            DivPDF.Visible = True
        Else
            'BtnPdfItem.Visible = False
            DivPDF.Visible = False
        End If
        UpnlPdf.Update()
    End Sub

    Protected Sub hid_ComodityPropertyID_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_ComodityPropertyID.ValueChanged

    End Sub
    
    
    
End Class
