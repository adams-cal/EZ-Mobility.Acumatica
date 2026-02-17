IF OBJECT_ID('dbo.CALTXC_FSServiceOrder') IS NULL
    CREATE TABLE CALTXC_FSServiceOrder (
        -- Reference Key
        CompanyID INT NOT NULL,
        SrvOrdType CHAR(4) NOT NULL,
        RefNbr NVARCHAR(15) NOT NULL,

        -- Extension Properties
        PrescriptionProvided BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_FSServiceOrder
        PRIMARY KEY NONCLUSTERED (CompanyID, SrvOrdType, RefNbr)
    );