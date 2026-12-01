-- Stock Statement > Barcode Print : serial-number type for a comma separated list of items
-- (the Detailed stock statement result set does not carry SerialNo_Type).
IF OBJECT_ID('USP_S_50131_Items_SerialNoType') IS NOT NULL
    DROP PROCEDURE USP_S_50131_Items_SerialNoType
GO
CREATE PROCEDURE USP_S_50131_Items_SerialNoType
    @ItemIDs VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON
    SELECT mI.ItemID, ISNULL(mI.SerialNo_Type, 0) AS SerialNo_Type
      FROM mItems mI
     WHERE ',' + @ItemIDs + ',' LIKE '%,' + LTRIM(mI.ItemID) + ',%'
END
GO
