
--Client entity
CREATE TABLE [dbo].[Clients] (
    [ClientId]       INT            IDENTITY (1, 1) NOT NULL,
    [Name]           NVARCHAR (100) NOT NULL,
    [ContactDetails] NVARCHAR (100) NOT NULL,
    [Region]         NVARCHAR (100) NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY CLUSTERED ([ClientId] ASC)
);


--Contract entity
CREATE TABLE [dbo].[Contracts] (
    [ContractId]   INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]     INT            NOT NULL,
    [StartDate]    DATETIME2 (7)  NOT NULL,
    [EndDate]      DATETIME2 (7)  NOT NULL,
    [Status]       INT            NOT NULL,
    [ServiceLevel] NVARCHAR (100) NULL,
    CONSTRAINT [PK_Contracts] PRIMARY KEY CLUSTERED ([ContractId] ASC),
    CONSTRAINT [FK_Contracts_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_Contracts_ClientId]
    ON [dbo].[Contracts]([ClientId] ASC);


--ServiceRequests Entity
CREATE TABLE [dbo].[ServiceRequests] (
    [ServiceRequestId] INT             IDENTITY (1, 1) NOT NULL,
    [ContractId]       INT             NOT NULL,
    [Description]      NVARCHAR (255)  NOT NULL,
    [Cost]             DECIMAL (18, 2) NOT NULL,
    [Status]           INT             NOT NULL,
    CONSTRAINT [PK_ServiceRequests] PRIMARY KEY CLUSTERED ([ServiceRequestId] ASC),
    CONSTRAINT [FK_ServiceRequests_Contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[Contracts] ([ContractId]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ServiceRequests_ContractId]
    ON [dbo].[ServiceRequests]([ContractId] ASC);


