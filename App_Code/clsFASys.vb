Imports Microsoft.VisualBasic
Imports System.Data

Public Class clsFASys
    Dim dbac As New DBAccess.DBAccess

    'Get Stock Value
    Public Function fnGetStockValue(ByVal intCompanyID As Integer, ByVal intBranchID As Integer, ByVal intFinYear As Integer, ByVal dteDate As Date, ByVal intIsOpening As Integer) As Double
        Dim dsStockValue As New DataSet
        Dim strparam As String
        Try
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intCompanyID, 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(intBranchID = -1, "", intBranchID), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFinYear, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dteDate, 1)
            strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltStockInHand, 1)
            strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intIsOpening, 1)
            strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

            dsStockValue = dbac.fn_sp_DataSet("RP_FA_00026_OpeningnClosingStockValues", strparam)

            If Not dsStockValue Is Nothing Then
                If dsStockValue.Tables.Count > 0 Then
                    If dsStockValue.Tables(0).Rows.Count > 0 Then
                        Return dsStockValue.Tables(0).Rows(0)("Amount")
                    End If
                End If
            End If

            Return 0
        Catch ex As System.Exception
            Throw ex
        End Try
    End Function

    'Profit and Loss
    Public Function fnGetProfitnLoss(ByVal intCompanyID As Integer, ByVal intBranchID As Integer, ByVal intFinYear As Integer, ByVal dteFromDate As Date, ByVal dteToDate As Date) As Double
        Dim dsProfitnLoss As New DataSet
        Dim strparam As String
        Dim dblProfitnLoss As Double = 0
        Try
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, intCompanyID, 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(intBranchID = -1, "", intBranchID), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFinYear, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dteFromDate, 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dteToDate, 1)
            strparam &= dbac.fn_concat("IsAudited", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)
            strparam &= dbac.fn_concat("IsRecons", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)
            strparam &= dbac.fn_concat("IsConsiderOpenings", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)

            dsProfitnLoss = dbac.fn_sp_DataSet("RP_FA_00009_ProfitnLoss", strparam)

            If Not dsProfitnLoss Is Nothing Then
                If dsProfitnLoss.Tables.Count > 0 Then
                    If dsProfitnLoss.Tables(0).Rows.Count > 0 Then
                        dblProfitnLoss = dsProfitnLoss.Tables(0).Rows(0)(0)
                    End If
                End If
            End If
            dblProfitnLoss = dblProfitnLoss + (fnGetStockValue(intCompanyID, intBranchID, intFinYear, dteFromDate, 1) - fnGetStockValue(intCompanyID, intBranchID, intFinYear, dteToDate, 0))

            Return dblProfitnLoss
        Catch ex As System.Exception
            Throw ex
        End Try
    End Function
End Class
