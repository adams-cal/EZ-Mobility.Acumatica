IF OBJECT_ID('dbo.CALTXC_SOOrder') IS NULL
    CREATE TABLE CALTXC_SOOrder (
        -- Reference Key
        CompanyID INT NOT NULL,
        OrderType CHAR(2) NOT NULL,
        OrderNbr NVARCHAR(15) NOT NULL,

        -- Extension Properties
        PrescriptionProvided BIT,
        TaxZoneID NVARCHAR(10),

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_SOOrder 
        PRIMARY KEY NONCLUSTERED (CompanyID, OrderType, OrderNbr)
    );