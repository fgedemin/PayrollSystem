create database [PayrollDB]
go

use [PayrollDB]
go

create table [dbo].[Positions] (
	[PositionID]	int identity(1,1)	not null,
	[Name]			nvarchar(64)		not null,
	[RatePerHour]	decimal(14,4)		not null

	constraint [PK_Positions] primary key clustered (
		[PositionID] asc
	) with (
		pad_index					= off,
		statistics_norecompute		= off,
		ignore_dup_key				= off,
		allow_row_locks				= on,
		allow_page_locks			= on,
		optimize_for_sequential_key = off
	) on [PRIMARY]
) on [PRIMARY]
go

create table [dbo].[Employees] (
	[EmployeeID]			int identity(1,1)	not null,
	[Fullname]				nvarchar(256)		not null,
	[Address]				nvarchar(512)		not null,
	[BirthDate]				date				not null,
	[Gender]				char(1)				not null,
	[EmploymentStartDate]	date				not null,
	[EmploymentEndDate]		date				null,
	[PositionID]			int					null
	
	constraint [PK_Employees] primary key clustered	(
		[EmployeeID] asc
	) 
	
	with (
		pad_index					= off,
		statistics_norecompute		= off,
		ignore_dup_key				= off,
		allow_row_locks				= on,
		allow_page_locks			= on,
		optimize_for_sequential_key = off
	) on [PRIMARY]
) on [PRIMARY]
go

create table [dbo].[PayrollEntries] (
	[PayrollEntryID]	int identity(1,1)	not null,
	[EmployeeID]		int					not null,
	[CurrentPositionID]	int					not null,
	[HoursWorked]		float				not null,
	[HoursOvertime]		float				not null,
	[StartDate]			date				not null,
	[EndDate]			date				not null,

	constraint [PK_PayrollEntries] primary key clustered (
		[PayrollEntryID] asc
	) with (
		pad_index					= off,
		statistics_norecompute		= off,
		ignore_dup_key				= off,
		allow_row_locks				= on,
		allow_page_locks			= on,
		optimize_for_sequential_key = off
	) on [PRIMARY]
) on [PRIMARY]
go

create table [dbo].[SalaryAdjustmentDetails] (
	[SalaryAdjustmentDetailID]	int identity(1,1)	not null,
	[PayrollEntryID]			int					not null,
	[SalaryAdjustmentID]		int					not null,
	[Ratio]						float				not null,
	[Value]						decimal(14,4)		not null

	constraint [PK_SalaryAdjustmentDetails] primary key clustered (
		[SalaryAdjustmentDetailID] asc
	) with (
		pad_index					= off,
		statistics_norecompute		= off,
		ignore_dup_key				= off,
		allow_row_locks				= on,
		allow_page_locks			= on,
		optimize_for_sequential_key = off
	) on [PRIMARY]
) on [PRIMARY]
go

create table [dbo].[SalaryAdjustments] (
	[SalaryAdjustmentID]	int identity(1,1)										 not null,
	[Code]					nvarchar(16)		collate SQL_Latin1_General_CP1_CS_AS not null,
	[Description]			nvarchar(max)									         null

	constraint [PK_SalaryAdjustments] primary key clustered (
		[SalaryAdjustmentID] asc
	) with (
		pad_index					= off,
		statistics_norecompute		= off,
		ignore_dup_key				= off,
		allow_row_locks				= on,
		allow_page_locks			= on,
		optimize_for_sequential_key = off
	) on [PRIMARY]
) on [PRIMARY]
textimage_on [PRIMARY]
go

alter table [dbo].[Employees] 
with check
add constraint [FK_Employees_Positions]
foreign key([PositionID])
references [dbo].[Positions] ([PositionID])
on delete set null
go

alter table [dbo].[Employees] 
check constraint [FK_Employees_Positions]
go

alter table [dbo].[PayrollEntries] 
with check
add constraint [FK_PayrollEntries_Employees]
foreign key([EmployeeID])
references [dbo].[Employees] ([EmployeeID])
on delete cascade
go

alter table [dbo].[PayrollEntries] 
check constraint [FK_PayrollEntries_Employees]
go

alter table [dbo].[PayrollEntries]
with check
add constraint [FK_PayrollEntries_Positions]
foreign key([CurrentPositionID])
references [dbo].[Positions] ([PositionID])
go

alter table [dbo].[PayrollEntries]
check constraint [FK_PayrollEntries_Positions]
go

alter table [dbo].[SalaryAdjustmentDetails]
with check
add constraint [FK_SalaryAdjustmentDetails_SalaryAdjustments]
foreign key([SalaryAdjustmentID])
references [dbo].[SalaryAdjustments] ([SalaryAdjustmentID])
go

alter table [dbo].[SalaryAdjustmentDetails]
check constraint [FK_SalaryAdjustmentDetails_SalaryAdjustments]
go

alter table [dbo].[SalaryAdjustmentDetails]
with check
add constraint [FK_SalaryAdjustmentDetails_PayrollEntries]
foreign key([PayrollEntryID])
references [dbo].[PayrollEntries] ([PayrollEntryID])
on delete cascade
go

alter table [dbo].[SalaryAdjustmentDetails]
check constraint [FK_SalaryAdjustmentDetails_PayrollEntries]
go

create unique nonclustered index [IX_Positions] on [dbo].[Positions] (
	[Name] asc
) with (
	pad_index					= off,
	statistics_norecompute		= off,
	sort_in_tempdb				= off,
	ignore_dup_key				= off,
	drop_existing				= off,
	online						= off,
	allow_row_locks				= on,
	allow_page_locks			= on,
	optimize_for_sequential_key = off
) on [PRIMARY]
go

create unique nonclustered index [IX_SalaryAdjustmentDetails] on [dbo].[SalaryAdjustmentDetails] (
	[PayrollEntryID] asc,
	[SalaryAdjustmentID] asc
)with (
	pad_index					= off,
	statistics_norecompute		= off,
	sort_in_tempdb				= off,
	ignore_dup_key				= off,
	drop_existing				= off,
	online						= off,
	allow_row_locks				= on,
	allow_page_locks			= on,
	optimize_for_sequential_key = off
) on [PRIMARY]
go

create unique nonclustered index [IX_SalaryAdjustments] on [dbo].[SalaryAdjustments] (
	[Code] asc
) with (
	pad_index					= off,
	statistics_norecompute		= off,
	sort_in_tempdb				= off,
	ignore_dup_key				= off,
	drop_existing				= off,
	online						= off,
	allow_row_locks				= on,
	allow_page_locks			= on,
	optimize_for_sequential_key = off
) on [PRIMARY]
go

if object_id(N'[dbo].[__EFMigrationsHistory]') is null
begin
    create table [dbo].[__EFMigrationsHistory] (
        [MigrationId]    nvarchar(150) not null,
        [ProductVersion] nvarchar(32)  not null,
        constraint [PK___EFMigrationsHistory] primary key ([MigrationId])
    );
end
go

if not exists (select 1 from [dbo].[__EFMigrationsHistory] where [MigrationId] = N'20261213065717_InitialSqlServer')
begin
    insert into [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    values (N'20261213065717_InitialSqlServer', N'10.0.16');
end
go
