Imports Microsoft.VisualBasic
Imports System.Data
Public Class ModuleRights
    Public Moduleid As String
    Dim dbac As New DBAccess.DBAccess
    Public Enum ModuleEnumtype
        'PORT = 100
        'COUNTRY = 101
        'TAX = 107
        'ITEMATTRIBUTE = 102
        'ITEMPROPERTY = 103
        'STOCKPOINT = 119
        'COMPLAINT = 110
        'ITEM = 114
        'PROFORMAINVOICE = 134
        'SERVICESSTATUS = 111
        'UOM = 113
        'BANK = 115
        'PO = 135
        'DCPURCHASE = 124
        'PURRECEIPT = 127
        'PurRet = 129
        'DCPURCHASEBILL = 125
        'DCPURCHASERETURN = 128
        'SO = 140
        'MACHINEGROUP = 108
        SO = 130
        PO = 124
        COMPANY = 100
        ITEMATTRIBUTE = 101
        ITEMPROPERTY = 102
        CUSTOMER = 103
        EXECUTIVE = 104
        SUPPLIER = 105
        DEPARTMENT = 106
        BRANCH = 107
        TAX = 108
        MACHINEGROUP = 109
        MACHINEMODEL = 110
        COMPLAINT = 111
        SERVICESTATUS = 112
        OTHERCHARGE = 113
        UOM = 114
        ITEM = 115
        BANK = 116
        COUNTRY = 117
        CURRENCY = 118
        PORTS = 119
        STOCKPOINT = 120
        PHYSICALSTOCK = 121
        OPENINGSTOCK = 122
        ITEMPRICING = 123
        PURCHASEORDER = 124
        DCPURCHASE = 125
        PURCHASEBILL = 126
        PURCHASERECEIPT = 127
        DCPURCHASERETURN = 128
        PURCHASERETURN = 129
        SALESORDER = 130
        SALESDELIVERY = 131
        DELIVERYRETURN = 132
        INVOICE = 133
        PROFORMAINVOICE = 134
        SALESRETURN = 135
        STOCKOUTSP = 136
        STOCKINSP = 137
        STOCKOUTBRANCH = 138
        STOCKINBRANCH = 139
        MRN = 140
        JobCard = 141
        JOBCOMPLETION = 142
        MACHINEDELIVERY = 143
        SPARESDETAILS = 144
        SPAREISSUES = 145
        SPARERETURNS = 146
        LEDGERTYPES = 147
        OPENINGLEDGER = 148
        VOUCHERTYPES = 149
        VOUCHER = 150
        LEDGER = 151
        RECEIPTS = 152
        PAYMENTS = 153
        GDELIVERY = 154
        GINWARD = 155
        CUSTOMERITEMRATE = 156
        QUOTATION = 157
        STOCKMODIFICATION = 158
        ADHOCSTOCKOUT = 159
        ADHOCSTOCKIN = 160
        EXCHANGERATE = 161
        PURCHASERATE = 164
        SALERATE = 165
        STOCKRATE = 166
        CURRENTFINYEAR = 171
        ITEMPROPERTYDDLS = 167
        RP_STOCKVALUESTATEMENT = 173
        TAXAREA = 174
        LEDGERBINDING = 175
        FA_BALANCESHEET = 176
        FA_REGISTERS = 177
        FA_CONSOLIDATEDSUMMARY = 178
        BOOKSANDLEDGERS = 179
        TRIALBALANCE = 180
        FA_OUTSTANDINGS = 181
        FA_PROFITNLOSS = 182
        FA_AGEINGOUTSTANDINGS = 183

        SALESPERFORMANCE = 184
        CONSOLIDATEDBILLSTMT = 185
        SALESORDERSTATUS = 186
        RECEIVABLEBILLWISE = 187
        RECEIVABLESIMPLE = 188
        DAILYSUMMARYREPORT = 189
        PURCHASEORDERSTATUS = 190

        VATINPUT = 191
        VATOUTPUT = 192

        PAYABLEBILLWISE = 193
        PAYABLESIMPLE = 194
        PENDINGJOBS = 195
        OPENINGSTOCKREPORT = 198
        STOCKSTATEMENT = 199
        'STOCKREGISTER = 200
        ' ITEMLEDGER = 201
        STOCKINTRANSIT = 202
        STOCKOUTTRANSIT = 203
        PURCHASEREGISTER = 196
        DCPURCHASEBILLSTATUS = 204
        GENERALINWARDSTATUS = 205
        GENERALOUTWARDSTATUS = 206
        ADHOCINSTATUS = 207
        ADHOCOUTSTATUS = 208
        RP_ITEMLEDGER = 201
        RP_STOCKREGISTER = 200
        RP_RECEIVABLEBILLWISE_EXECUTIVE = 209
        RP_PriceList = 211
        PriceComparisonReport = 212
        WorkAllocationCompletion = 213
        StockAging = 214
        CUSTOMERROPERTYDDLS = 215
        CustomerProperty = 216
        ITEMPRICINGCOMMAN = 217
        DESPATCHADVICE = 218
        MachineDeliveryRegister = 221
        SupplierRegister = 220
        RP_MECHANICPERFORMANCE = 222  '--- Exesting 220
        PRODUCTDESIGN = 229
        PRECOSTING = 230
        RECONCILE = 225
        StockRequest = 226
        RP_COMMONITEMPRICING = 227
        LEDGERATTRIBUTE = 224
        ItemPricing_Bulk = 235
        StockRequestGiven = 231
        StockRequestReceived = 232
        MultiItem = 233
        CollectionPerformance = 236

        EXECUTIVE_TARGET = 234
        EXECUTIVESTARGETREPORT = 237
        CostCentre = 228
        CostCentreReport = 250

        WorkOrder = 241
        MFGPRODUCTIONISSUES = 242
        MFGJOBCARD = 243
        MFGPRODUCTIONRETURN = 244
        MFGPRODUCTIONDETAILS = 245
        MFGPRODUCTIONENTRY = 246
        MFGJOBCOMPLETION = 247
        GOODSRECEIVEDNOTE = 248
        VIEWJOBCARD = 249

        ProductionReport = 253
        WORKORDERSTATUS = 254
        JobStatus = 255
        SerialNoTracking = 256
        ITEMCONVERSION = 257
        AgeingOutstandingReport = 258
        VATAnnexureA2 = 261
        VATANNEXUREIA = 262
        COMMODITYMASTER = 263
        COMMODITYITEMGROUP = 264
        VATPERCENT = 260
        ProductionExpenses = 265

        WorkOrderReport = 266
        ProductionIssueReport = 267
        JobCardReport = 268
        ProductionEntryReport = 269
        FinishedGoodsReport = 270
        ProductionReturnReport = 271
        ProductionExpensesReport = 272
        QuotationReport = 273
        StockModificationReport = 274
        PreCostingReport = 275
        StockRequestReport = 276
        MasterFormulationReport = 277
        DailyBalanceLedgerReport = 252
        BOOKSANDLEDGERSFINYEARWISE = 278
        BooksAndLedgersGroupedMultiYearReport = 284
        BooksAndLedgersGrouped = 302

        Designation = 281
        OptionSettings = 285

        GSTFiling = 300
        GSTFilingReport = 301

        LEDGERPROPERTYDDLS = 303
        AgeingDefinitionFA = 304
        AgeingDefinitionStock = 305
        DCSalePendingStatusReport = 306
        RPRECEIVABLEBILLWISEWITHFINANCE_EXECUTIVE = 307
        TransactionReconciliation = 308
        ComparitiveProfitLoss = 309
        ReferencewiseOutstanding = 310
        MonthWiseProfitLoss = 311
        PURCHASERATEHISTORY = 312

        PartyItemLedgerReport = 313
        PartyItemLedgerReport_DevExp = 314
        CollectionFollowUpReport = 315
        SalesInvoiceRegisterNew = 316

        Escalate = 317
        FeedBack = 318
        AuditingFacility = 319
        QuotataionStatusReport = 322
        QuotationFollowUpInHandReport = 323
        QuotationEscalate = 324
        QuotationFeedBack = 325
        QuotationCompletion = 326

        FormProperty = 327
        FormPropertyDDLS = 328
        ModuleFormProperty = 329

        CancelledEinvoiceRegister = 286
        GSTR2BRegisterReport = 330
        GSTR2B = 331
        ComputervsPhysicalReport = 332
        GSTR2BReconcilation = 333
        GSTR2BMissingVouchers = 334
        BankStatement = 335
        FileUploader = 336
        CreateTemplate = 337
        Voucheruploads = 338
        PedingFileDetails = 339
        VoucherFiledata = 340
        ChatKeyWords = 343
    End Enum
    'Public Enum ModuleOptions
    '    PO = 100
    '    DCPurchase = 101
    '    IsServiceTaxRequired_Invoice = 132
    '    ServiceTaxPercent_Invoice = 133
    '    ServiceTaxLedgerID = 134
    '    IsJobRequired_Invoice = 135
    '    IsSDCRequired_Invoice = 136
    '    IsSORequired_Invoice = 137
    'End Enum
    Public Enum ModuleOptions
        PO = 100
        DCPurchase = 101
        IsSORequired = 102
        'IsSDCRequired_Invoice = 103
        'IsServiceTaxRequired_Invoice = 104
        'ServiceTaxPercent_Invoice = 105
        ''ServiceTaxLedgerID = 106
        'IsJobRequired_Invoice = 107
        Discount = 138
        'IsSORequired_Invoice = 110

        IsServiceTaxRequired_Invoice = 132
        ServiceTaxPercent_Invoice = 133
        ServiceTaxLedgerID = 134
        IsJobRequired_Invoice = 135
        IsSDCRequired_Invoice = 136
        IsSORequired_Invoice = 137
        IsAMCRequired_Invoice = 150
        IsJobAssesmentRequired_Invoice = 182

        ProcessLossPercent = 30001
        DirectExpenses = 30002
        InDirectExpenses = 30003

        ExciseDuty = 151
        EdCess = 152
        HSecCess = 153
        MultipleUom = 161
        AdhocStkOutBranch = 178
        StockOutBranch = 179
        SwachhTaxPercent_Invoice = 193
        KrishiKTaxPercent_Invoice = 195
        IsProformaInvoiceRequired_SalesOrder = 222


        IsDemoGSTValidation = 70006
        GSTEmailID = 70009
        GSTClientID = 70007
        GSTClientSecretID = 70008
        GSTSecretKey = 70011
        PaymentVouchertypeid = 70013
        TDSPayableVouchertypeid = 70014
        TDSPayableLedgerid = 70015
    End Enum
    Public Sub sb_RightsProc(ByRef ArSQL As ArrayList, ByRef ArTblNm As ArrayList, ByRef ArParam As ArrayList, ByVal Moduleid As String, ByVal empid As Integer)
        Dim strparam As String = ""
        ArSQL.Add("SP_00261_S_UserRights")
        ArTblNm.Add("ModulesUserRights")
        strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Moduleid, 1)
        strparam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empid, 0)
        ArParam.Add(strparam)
    End Sub
    Public Sub sb_aDefaultvalues(ByRef ArSQL As ArrayList, ByRef ArTblNm As ArrayList, ByRef ArParam As ArrayList, ByVal Moduleid As String)
        Dim strparam As String = ""
        strparam = dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Moduleid, 0)
        ArParam.Add(strparam)
        ArSQL.Add("SP_01219_S_DefaultValue")
        ArTblNm.Add("aOptionsMACGRP")
    End Sub
 
    Public Sub sb_aoptions(ByRef ArSQL As ArrayList, ByRef ArParam As ArrayList, ByRef ArTblNm As ArrayList, ByVal ModuleOptions As String)
        Dim strparam As String = ""
        strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleOptions, 0)
        ArParam.Add(strparam)
        ArSQL.Add("SP_01220_S_options")
        ArTblNm.Add("aOptions")
    End Sub

End Class
