IF OBJECT_ID('dbo.CALQPC_BranchBAccount') IS NULL
    CREATE TABLE CALQPC_BranchBAccount (
        -- Reference Key
        CompanyID INT NOT NULL,
        AcctCD NVARCHAR(30) NOT NULL,

        -- Extension Properties
        UseMobiWork    BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALQPC_BranchBAccount
        PRIMARY KEY NONCLUSTERED (CompanyID, AcctCD)
    );