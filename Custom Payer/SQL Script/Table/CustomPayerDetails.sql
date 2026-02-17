IF OBJECT_ID('dbo.CALTPP_CustomPayerDetails') IS NULL
    CREATE TABLE CALTPP_CustomPayerDetails (
        -- Primary Key
        CompanyID INT NOT NULL,
        RecordID INT IDENTITY(1,1) NOT NULL,

        -- Extension Properties
        BAccountID INT,
        Amount NUMERIC(19,4),
        InvoiceNbr NVARCHAR(15),
        InvoiceType CHAR(3),
        SourceInvoiceNbr NVARCHAR(15),
        SourceInvoiceType CHAR(3),
        OpportunityID NVARCHAR(15),
        ServiceOrderType CHAR(4),
        ServiceOrderNbr NVARCHAR(15),
        SalesOrderType CHAR(2),
        SalesOrderNbr NVARCHAR(15),

        -- Required Maintenance Field
        CreatedByID UNIQUEIDENTIFIER,
        CreatedByScreenID CHAR(8),
        CreatedDateTime DATETIME,
        LastModifiedByID UNIQUEIDENTIFIER,
        LastModifiedByScreenID CHAR(8),
        LastModifiedDateTime DATETIME,
        tstamp TIMESTAMP NULL,
        NoteID UNIQUEIDENTIFIER,
  
        CONSTRAINT PK_CALTPP_CustomPayerDetails 
        PRIMARY KEY NONCLUSTERED (CompanyID, RecordID)
    );