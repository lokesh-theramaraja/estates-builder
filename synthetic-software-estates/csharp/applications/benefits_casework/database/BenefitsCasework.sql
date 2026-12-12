CREATE TABLE dbo.BenefitPlan
(
    PlanCode varchar(32) NOT NULL CONSTRAINT PK_BenefitPlan PRIMARY KEY,
    DisplayName nvarchar(80) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_BenefitPlan_IsActive DEFAULT (1)
);

CREATE TABLE dbo.BenefitChangeRequest
(
    Reference varchar(40) NOT NULL CONSTRAINT PK_BenefitChangeRequest PRIMARY KEY,
    EmployeeId varchar(24) NOT NULL,
    PlanCode varchar(32) NOT NULL,
    EffectiveDate date NOT NULL,
    CorrelationId varchar(80) NOT NULL,
    Status varchar(24) NOT NULL,
    Version int NOT NULL CONSTRAINT DF_BenefitChangeRequest_Version DEFAULT (1),
    SubmittedAtUtc datetime2(0) NOT NULL,
    CONSTRAINT FK_BenefitChangeRequest_Plan
        FOREIGN KEY (PlanCode) REFERENCES dbo.BenefitPlan(PlanCode),
    CONSTRAINT CK_BenefitChangeRequest_Status
        CHECK (Status IN ('PENDING_REVIEW', 'APPROVED', 'DECLINED')),
    CONSTRAINT CK_BenefitChangeRequest_Version CHECK (Version > 0)
);

CREATE INDEX IX_BenefitChangeRequest_Employee_Status
    ON dbo.BenefitChangeRequest(EmployeeId, Status, SubmittedAtUtc DESC);

CREATE TABLE dbo.BenefitDecisionAudit
(
    AuditId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_BenefitDecisionAudit PRIMARY KEY,
    Reference varchar(40) NOT NULL,
    ActorId varchar(24) NOT NULL,
    Outcome varchar(24) NOT NULL,
    ReasonCode varchar(48) NOT NULL,
    CorrelationId varchar(80) NOT NULL,
    OccurredAtUtc datetime2(0) NOT NULL,
    CONSTRAINT FK_BenefitDecisionAudit_Request
        FOREIGN KEY (Reference) REFERENCES dbo.BenefitChangeRequest(Reference)
);

INSERT INTO dbo.BenefitPlan (PlanCode, DisplayName)
VALUES ('MEDICAL_STANDARD', N'Medical - Standard'),
       ('MEDICAL_PLUS', N'Medical - Plus'),
       ('DENTAL_BASIC', N'Dental - Basic'),
       ('VISION', N'Vision');
