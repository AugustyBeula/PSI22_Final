/*  Sales Order from uploaded PO: remembers which item a customer's PO text means.
    Filled when a Sales Order made from an uploaded file is saved (SOUploadAutoFill.AfterSave);
    read when the next PO from the same customer is opened, so those lines fill in directly.
    The application works without this table (it then only matches against the Item Master).  */

IF OBJECT_ID('dbo.tCustomerItemMap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tCustomerItemMap
    (
        MapID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tCustomerItemMap PRIMARY KEY,
        CustomerID   INT            NOT NULL,
        POTextKey    VARCHAR(200)   NOT NULL,   -- normalised words of the PO line (POItemMatcher.TextKey)
        POText       NVARCHAR(400)  NULL,       -- the PO line as read, for reference
        ItemID       INT            NOT NULL,
        UseCount     INT            NOT NULL CONSTRAINT DF_tCustomerItemMap_UseCount DEFAULT (1),
        LastUsedOn   DATETIME       NULL,
        CreatedBy    INT            NULL,
        CONSTRAINT UQ_tCustomerItemMap UNIQUE (CustomerID, POTextKey)
    );
END
GO
