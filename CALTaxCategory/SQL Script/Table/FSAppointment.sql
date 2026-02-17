IF OBJECT_ID('dbo.CALTXC_FSAppointment') IS NULL
    CREATE TABLE CALTXC_FSAppointment (
        -- Reference Key
        CompanyID INT NOT NULL,
        SrvOrdType CHAR(4) NOT NULL,
        RefNbr NVARCHAR(20) NOT NULL,

        -- Extension Properties
        PrescriptionProvided BIT,

        -- Required Maintenance Field
        tstamp TIMESTAMP NULL,
  
        CONSTRAINT PK_CALTXC_FSAppointment 
        PRIMARY KEY NONCLUSTERED (CompanyID, SrvOrdType, RefNbr)
    );