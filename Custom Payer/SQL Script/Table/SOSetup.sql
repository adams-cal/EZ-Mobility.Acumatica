IF OBJECT_ID('dbo.CALTPP_SOSetup') IS NULL
    CREATE TABLE CALTPP_SOSetup (
        -- Primary Key
        CompanyID INT NOT NULL,

        -- Extension Properties
        ClearAcctID INT,
        ClearSubID INT,
        TaxCategoryID NVARCHAR(15),

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTPP_SOSetup 
        PRIMARY KEY NONCLUSTERED (CompanyID)
    );