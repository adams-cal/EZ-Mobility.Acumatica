IF OBJECT_ID('dbo.CALTXC_TaxCategory') IS NULL
    CREATE TABLE CALTXC_TaxCategory (
        -- Reference Key
        CompanyID INT NOT NULL,
        TaxCategoryID NVARCHAR(15),

        -- Extension Properties
        AlternateTaxCategoryID NVARCHAR(15),

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_TaxCategory 
        PRIMARY KEY NONCLUSTERED (CompanyID, TaxCategoryID)
    );