IF OBJECT_ID('dbo.CALQPC_FSSetup') IS NULL
    CREATE TABLE CALQPC_FSSetup (
        -- Reference Key
        CompanyID INT NOT NULL,

        -- Extension Properties
        SrvOrdType CHAR(4),
        BranchLocationID INT,
        EvaluationSrvLineID INT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALQPC_FSSetup
        PRIMARY KEY NONCLUSTERED (CompanyID)
    );