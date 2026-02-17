IF OBJECT_ID('dbo.CALTXC_CROpportunity') IS NULL
    CREATE TABLE CALTXC_CROpportunity (
        -- Reference Key
        CompanyID INT NOT NULL,
        OpportunityID NVARCHAR(15) NOT NULL,

        -- Extension Properties
        PrescriptionProvided BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_CROpportunity 
        PRIMARY KEY NONCLUSTERED (CompanyID, OpportunityID)
    );