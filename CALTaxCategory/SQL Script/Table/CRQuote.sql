IF OBJECT_ID('dbo.CALTXC_CRQuote') IS NULL
    CREATE TABLE CALTXC_CRQuote (
        -- Reference Key
        CompanyID INT NOT NULL,
        QuoteID UNIQUEIDENTIFIER NOT NULL,

        -- Extension Properties
        PrescriptionProvided BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_CRQuote 
        PRIMARY KEY NONCLUSTERED (CompanyID, QuoteID)
    );