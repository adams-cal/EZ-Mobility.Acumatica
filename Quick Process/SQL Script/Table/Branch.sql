IF OBJECT_ID('dbo.CALQPC_Branch') IS NULL
    CREATE TABLE CALQPC_Branch (
        -- Reference Key
        CompanyID INT NOT NULL,
        BranchID INT NOT NULL,

        -- Extension Properties
        UseMobiWork    BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALQPC_Branch
        PRIMARY KEY NONCLUSTERED (CompanyID, BranchID)
    );