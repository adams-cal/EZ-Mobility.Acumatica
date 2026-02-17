IF OBJECT_ID('dbo.CALQPC_CROpportunity') IS NULL
    CREATE TABLE CALQPC_CROpportunity (
        -- Reference Key
        CompanyID INT NOT NULL,
        OpportunityID NVARCHAR(15) NOT NULL,

        -- Extension Properties
        SalesPersonCD NVARCHAR(15),

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALQPC_CROpportunity
        PRIMARY KEY NONCLUSTERED (CompanyID, OpportunityID)
    );