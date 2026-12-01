-- Stock Statement > Barcode Print : serial numbers available for one item.
-- In stock  : latest serial-history row is an inward (InOut = 1; batch items: BalQuantity > 0)
--             at the branch / stock point, received on or before @AsOnDate.
-- In transit: (only when @ReqTransit = 1) latest row is a Stock Out Branch (138) /
--             Stock Out Stock Point (136) not yet received, destined for the branch / stock point.
IF OBJECT_ID('USP_S_50130_StockStatement_BarcodeSerials') IS NOT NULL
    DROP PROCEDURE USP_S_50130_StockStatement_BarcodeSerials
GO
CREATE PROCEDURE USP_S_50130_StockStatement_BarcodeSerials
    @ItemID       INT,
    @BranchID     INT = NULL,
    @StockPointID INT = NULL,
    @AsOnDate     SMALLDATETIME = NULL,
    @ReqTransit   INT = 0
AS
BEGIN
    SET NOCOUNT ON

    IF @BranchID IN (0, -1)     SET @BranchID = NULL
    IF @StockPointID IN (0, -1) SET @StockPointID = NULL
    IF @AsOnDate IS NULL        SET @AsOnDate = GETDATE()

    DECLARE @SerialNo_Type INT
    SELECT @SerialNo_Type = SerialNo_Type FROM mItems WHERE ItemID = @ItemID

    SELECT xsS.HSerialID,
           xsS.SerialNo,
           CASE WHEN @SerialNo_Type = 3 THEN xsS.BalQuantity ELSE xsS.VoucherQuantity END AS Qty,
           mB.Name  AS Branch,
           mS.Name  AS StockPoint,
           ISNULL(zM.Name, '') AS RefModule,
           xsS.VoucherDate     AS RefDate,
           0                   AS IsTransit
      FROM xsSerialHistory xsS
INNER JOIN mBranches mB     ON mB.BranchID     = xsS.BranchID
INNER JOIN mStockPoints mS  ON mS.StockPointID = xsS.StockPointID
 LEFT JOIN zModules zM      ON zM.ModuleID     = xsS.ModuleID
     WHERE xsS.ItemID = @ItemID
       AND xsS.NextHSerialID IS NULL
       AND ((@SerialNo_Type = 3 AND xsS.BalQuantity > 0) OR (@SerialNo_Type <> 3 AND xsS.InOut = 1))
       AND xsS.BranchID     = ISNULL(@BranchID, xsS.BranchID)
       AND xsS.StockPointID = ISNULL(@StockPointID, xsS.StockPointID)
       AND xsS.VoucherDate <= @AsOnDate

    UNION ALL

    -- Branch transfer not yet received (no destination stock point until receipt)
    SELECT xsS.HSerialID,
           xsS.SerialNo,
           xsS.VoucherQuantity,
           mB.Name,
           'In transit from ' + mBF.Name,
           ISNULL(zM.Name, ''),
           tmSOB.[Date],
           1
      FROM xsSerialHistory xsS
INNER JOIN tmStockOut_Branches tmSOB ON tmSOB.StockOutBID = xsS.VoucherID
INNER JOIN mBranches mB  ON mB.BranchID  = tmSOB.ToBranchID
INNER JOIN mBranches mBF ON mBF.BranchID = tmSOB.BranchID
 LEFT JOIN zModules zM   ON zM.ModuleID  = xsS.ModuleID
     WHERE @ReqTransit = 1
       AND xsS.ItemID = @ItemID
       AND xsS.ModuleID = 138
       AND xsS.InOut = 2
       AND xsS.NextHSerialID IS NULL
       AND tmSOB.ToBranchID = ISNULL(@BranchID, tmSOB.ToBranchID)
       AND tmSOB.[Date] <= @AsOnDate

    UNION ALL

    -- Stock point transfer not yet received
    SELECT xsS.HSerialID,
           xsS.SerialNo,
           xsS.VoucherQuantity,
           mB.Name,
           mS.Name,
           ISNULL(zM.Name, ''),
           tmSOS.[Date],
           1
      FROM xsSerialHistory xsS
INNER JOIN tmStockOut_StockPoints tmSOS ON tmSOS.StockOutSPID = xsS.VoucherID
INNER JOIN mStockPoints mS ON mS.StockPointID = tmSOS.ToStockPointID
INNER JOIN mBranches mB    ON mB.BranchID     = mS.BranchID
 LEFT JOIN zModules zM     ON zM.ModuleID     = xsS.ModuleID
     WHERE @ReqTransit = 1
       AND xsS.ItemID = @ItemID
       AND xsS.ModuleID = 136
       AND xsS.InOut = 2
       AND xsS.NextHSerialID IS NULL
       AND mS.BranchID         = ISNULL(@BranchID, mS.BranchID)
       AND tmSOS.ToStockPointID = ISNULL(@StockPointID, tmSOS.ToStockPointID)
       AND tmSOS.[Date] <= @AsOnDate

    ORDER BY SerialNo
END
GO
