IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Accounts] (
        [NurseID] int NOT NULL IDENTITY,
        [UserName] nvarchar(100) NOT NULL,
        [UserPassword] nvarchar(255) NOT NULL,
        [UserFirstName] nvarchar(100) NOT NULL,
        [UserLastName] nvarchar(100) NOT NULL,
        [UserAddress] nvarchar(255) NOT NULL,
        [UserContactNumber] nvarchar(30) NOT NULL,
        [LogAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Accounts] PRIMARY KEY ([NurseID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Calendars] (
        [CalendarID] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [EventDescription] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [TimeZone] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Calendars] PRIMARY KEY ([CalendarID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryID] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(150) NOT NULL,
        [CategoryDescription] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Feedbacks] (
        [FeedbackID] int NOT NULL IDENTITY,
        [Form] nvarchar(200) NOT NULL,
        [FormLink] nvarchar(500) NOT NULL,
        [QuickResponseCode] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Feedbacks] PRIMARY KEY ([FeedbackID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Inventories] (
        [InventoryID] int NOT NULL IDENTITY,
        [QuantityStatus] nvarchar(100) NOT NULL,
        [LogAt] datetime2 NOT NULL,
        [AccessedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Inventories] PRIMARY KEY ([InventoryID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [StudentEHRs] (
        [StudentEHRID] int NOT NULL IDENTITY,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [StudentProgram] nvarchar(150) NOT NULL,
        [PhoneNumber] nvarchar(30) NOT NULL,
        [DateOfBirth] date NOT NULL,
        [Gender] nvarchar(20) NOT NULL,
        [Height] float NOT NULL,
        [Weight] float NOT NULL,
        [BloodType] nvarchar(10) NOT NULL,
        [GuardianName] nvarchar(150) NOT NULL,
        [GuardianContactNumber] nvarchar(30) NOT NULL,
        [BloodPressure] nvarchar(30) NOT NULL,
        [PermanentAddress] nvarchar(255) NOT NULL,
        CONSTRAINT [PK_StudentEHRs] PRIMARY KEY ([StudentEHRID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Suppliers] (
        [SupplierID] int NOT NULL IDENTITY,
        [SupplierName] nvarchar(150) NOT NULL,
        [SupplierContact] nvarchar(100) NOT NULL,
        [SupplierDescription] nvarchar(500) NOT NULL,
        [Address] nvarchar(255) NOT NULL,
        [EmailAddress] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierID])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Events] (
        [EventID] int NOT NULL IDENTITY,
        [CalendarID] int NULL,
        [Title] nvarchar(200) NOT NULL,
        [EventDescription] nvarchar(500) NOT NULL,
        [Location] nvarchar(200) NOT NULL,
        [IsRecurring] bit NOT NULL,
        [RecurrenceRule] nvarchar(200) NOT NULL,
        [EventType] nvarchar(100) NOT NULL,
        [StartAt] datetime2 NOT NULL,
        [EndAt] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Events] PRIMARY KEY ([EventID]),
        CONSTRAINT [FK_Events_Calendars_CalendarID] FOREIGN KEY ([CalendarID]) REFERENCES [Calendars] ([CalendarID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [EmergencyPlans] (
        [PlanID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [EmergencyContact] nvarchar(150) NOT NULL,
        [EmergencyDescription] nvarchar(500) NOT NULL,
        [InitialAssessment] nvarchar(500) NOT NULL,
        [CaseList] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_EmergencyPlans] PRIMARY KEY ([PlanID]),
        CONSTRAINT [FK_EmergencyPlans_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [FamilyHistories] (
        [FamilyHistoryID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [RelativeType] nvarchar(100) NOT NULL,
        [IllnessName] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_FamilyHistories] PRIMARY KEY ([FamilyHistoryID]),
        CONSTRAINT [FK_FamilyHistories_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [HospitalizationRecords] (
        [HospitalizationID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [ReasonOfHospitalization] nvarchar(300) NOT NULL,
        [Year] int NOT NULL,
        [Hospital] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_HospitalizationRecords] PRIMARY KEY ([HospitalizationID]),
        CONSTRAINT [FK_HospitalizationRecords_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [MedicalHistories] (
        [MedicalHistoryID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [IllnessName] nvarchar(200) NOT NULL,
        [DiagnosedAt] date NOT NULL,
        CONSTRAINT [PK_MedicalHistories] PRIMARY KEY ([MedicalHistoryID]),
        CONSTRAINT [FK_MedicalHistories_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [MedicationBackgrounds] (
        [MedicationBackgroundID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [MedicationStatus] nvarchar(150) NOT NULL,
        [MedicationAllergy] nvarchar(250) NOT NULL,
        CONSTRAINT [PK_MedicationBackgrounds] PRIMARY KEY ([MedicationBackgroundID]),
        CONSTRAINT [FK_MedicationBackgrounds_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [OperationRecords] (
        [OperationID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [OperationPerformed] nvarchar(250) NOT NULL,
        [Year] int NOT NULL,
        [Hospital] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_OperationRecords] PRIMARY KEY ([OperationID]),
        CONSTRAINT [FK_OperationRecords_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [OutpatientRecords] (
        [OutpatientRecordID] int NOT NULL IDENTITY,
        [StudentEHRID] int NULL,
        [LogAt] datetime2 NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [Diagnosis] nvarchar(300) NOT NULL,
        [Medication] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_OutpatientRecords] PRIMARY KEY ([OutpatientRecordID]),
        CONSTRAINT [FK_OutpatientRecords_StudentEHRs_StudentEHRID] FOREIGN KEY ([StudentEHRID]) REFERENCES [StudentEHRs] ([StudentEHRID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Items] (
        [ItemID] int NOT NULL IDENTITY,
        [InventoryID] int NULL,
        [CategoryID] int NULL,
        [SupplierID] int NULL,
        [ItemName] nvarchar(150) NOT NULL,
        [ItemDescription] nvarchar(500) NOT NULL,
        [ItemQuantity] int NOT NULL,
        [QuantityThreshold] int NOT NULL,
        [ItemUnitPrice] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Items] PRIMARY KEY ([ItemID]),
        CONSTRAINT [FK_Items_Categories_CategoryID] FOREIGN KEY ([CategoryID]) REFERENCES [Categories] ([CategoryID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Items_Inventories_InventoryID] FOREIGN KEY ([InventoryID]) REFERENCES [Inventories] ([InventoryID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Items_Suppliers_SupplierID] FOREIGN KEY ([SupplierID]) REFERENCES [Suppliers] ([SupplierID]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Reminders] (
        [ReminderID] int NOT NULL IDENTITY,
        [EventID] int NULL,
        [RemindAt] datetime2 NOT NULL,
        [MethodChoice] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Reminders] PRIMARY KEY ([ReminderID]),
        CONSTRAINT [FK_Reminders_Events_EventID] FOREIGN KEY ([EventID]) REFERENCES [Events] ([EventID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderID] int NOT NULL IDENTITY,
        [ItemID] int NULL,
        [SupplierID] int NULL,
        [ItemQuantity] int NOT NULL,
        [OrderAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderID]),
        CONSTRAINT [FK_Orders_Items_ItemID] FOREIGN KEY ([ItemID]) REFERENCES [Items] ([ItemID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Orders_Suppliers_SupplierID] FOREIGN KEY ([SupplierID]) REFERENCES [Suppliers] ([SupplierID]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE TABLE [Stocks] (
        [StockID] int NOT NULL IDENTITY,
        [ItemID] int NULL,
        [ItemUnitInStock] int NOT NULL,
        [DateProcured] date NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Stocks] PRIMARY KEY ([StockID]),
        CONSTRAINT [FK_Stocks_Items_ItemID] FOREIGN KEY ([ItemID]) REFERENCES [Items] ([ItemID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Accounts_UserName] ON [Accounts] ([UserName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EmergencyPlans_StudentEHRID] ON [EmergencyPlans] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Events_CalendarID] ON [Events] ([CalendarID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FamilyHistories_StudentEHRID] ON [FamilyHistories] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_HospitalizationRecords_StudentEHRID] ON [HospitalizationRecords] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Items_CategoryID] ON [Items] ([CategoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Items_InventoryID] ON [Items] ([InventoryID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Items_SupplierID] ON [Items] ([SupplierID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MedicalHistories_StudentEHRID] ON [MedicalHistories] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MedicationBackgrounds_StudentEHRID] ON [MedicationBackgrounds] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OperationRecords_StudentEHRID] ON [OperationRecords] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_ItemID] ON [Orders] ([ItemID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_SupplierID] ON [Orders] ([SupplierID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OutpatientRecords_StudentEHRID] ON [OutpatientRecords] ([StudentEHRID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reminders_EventID] ON [Reminders] ([EventID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Stocks_ItemID] ON [Stocks] ([ItemID]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204165727_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204165727_InitialCreate', N'8.0.34');
END;
GO

COMMIT;
GO

