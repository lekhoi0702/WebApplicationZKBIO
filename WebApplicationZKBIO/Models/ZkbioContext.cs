using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationZKBIO.Models;

public partial class ZkbioContext : DbContext
{
    public ZkbioContext()
    {
    }

    public ZkbioContext(DbContextOptions<ZkbioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccAlarmBeventnum> AccAlarmBeventnums { get; set; }

    public virtual DbSet<AccAlarmMonitor> AccAlarmMonitors { get; set; }

    public virtual DbSet<AccAlarmmonitorHistory> AccAlarmmonitorHistories { get; set; }

    public virtual DbSet<AccAntipassback> AccAntipassbacks { get; set; }

    public virtual DbSet<AccAuxin> AccAuxins { get; set; }

    public virtual DbSet<AccAuxout> AccAuxouts { get; set; }

    public virtual DbSet<AccCombopenComb> AccCombopenCombs { get; set; }

    public virtual DbSet<AccCombopenDoor> AccCombopenDoors { get; set; }

    public virtual DbSet<AccCombopenPerson> AccCombopenPeople { get; set; }

    public virtual DbSet<AccCombopendoorBid> AccCombopendoorBids { get; set; }

    public virtual DbSet<AccCombopenpersonBid> AccCombopenpersonBids { get; set; }

    public virtual DbSet<AccDevice> AccDevices { get; set; }

    public virtual DbSet<AccDeviceBid> AccDeviceBids { get; set; }

    public virtual DbSet<AccDeviceEvent> AccDeviceEvents { get; set; }

    public virtual DbSet<AccDeviceOption> AccDeviceOptions { get; set; }

    public virtual DbSet<AccDeviceVerifymode> AccDeviceVerifymodes { get; set; }

    public virtual DbSet<AccDoor> AccDoors { get; set; }

    public virtual DbSet<AccDoorVerifymoderule> AccDoorVerifymoderules { get; set; }

    public virtual DbSet<AccDstime> AccDstimes { get; set; }

    public virtual DbSet<AccDstimeBid> AccDstimeBids { get; set; }

    public virtual DbSet<AccExtDevice> AccExtDevices { get; set; }

    public virtual DbSet<AccFirstinLastout> AccFirstinLastouts { get; set; }

    public virtual DbSet<AccFirstopen> AccFirstopens { get; set; }

    public virtual DbSet<AccGlobalapb> AccGlobalapbs { get; set; }

    public virtual DbSet<AccGlobalinterlock> AccGlobalinterlocks { get; set; }

    public virtual DbSet<AccGlobalinterlockDoor> AccGlobalinterlockDoors { get; set; }

    public virtual DbSet<AccGlobalinterlockGroup> AccGlobalinterlockGroups { get; set; }

    public virtual DbSet<AccGlobalinterlockMid> AccGlobalinterlockMids { get; set; }

    public virtual DbSet<AccGloballinkage> AccGloballinkages { get; set; }

    public virtual DbSet<AccGloballinkageIa> AccGloballinkageIas { get; set; }

    public virtual DbSet<AccGloballinkageIn> AccGloballinkageIns { get; set; }

    public virtual DbSet<AccGloballinkageMedium> AccGloballinkageMedia { get; set; }

    public virtual DbSet<AccGloballinkageOut> AccGloballinkageOuts { get; set; }

    public virtual DbSet<AccGloballinkagePerson> AccGloballinkagePeople { get; set; }

    public virtual DbSet<AccGloballinkageTrigger> AccGloballinkageTriggers { get; set; }

    public virtual DbSet<AccGloballinkageVid> AccGloballinkageVids { get; set; }

    public virtual DbSet<AccHoliday> AccHolidays { get; set; }

    public virtual DbSet<AccInterlock> AccInterlocks { get; set; }

    public virtual DbSet<AccLevel> AccLevels { get; set; }

    public virtual DbSet<AccLevelDept> AccLevelDepts { get; set; }

    public virtual DbSet<AccLevelDoor> AccLevelDoors { get; set; }

    public virtual DbSet<AccLevelPerson> AccLevelPeople { get; set; }

    public virtual DbSet<AccLinkage> AccLinkages { get; set; }

    public virtual DbSet<AccLinkageIa> AccLinkageIas { get; set; }

    public virtual DbSet<AccLinkageIndex> AccLinkageIndices { get; set; }

    public virtual DbSet<AccLinkageInout> AccLinkageInouts { get; set; }

    public virtual DbSet<AccLinkageMedium> AccLinkageMedia { get; set; }

    public virtual DbSet<AccLinkageTrigger> AccLinkageTriggers { get; set; }

    public virtual DbSet<AccLinkageVid> AccLinkageVids { get; set; }

    public virtual DbSet<AccMap> AccMaps { get; set; }

    public virtual DbSet<AccMapPo> AccMapPos { get; set; }

    public virtual DbSet<AccMusterPoint> AccMusterPoints { get; set; }

    public virtual DbSet<AccMusterpointDept> AccMusterpointDepts { get; set; }

    public virtual DbSet<AccMusterpointReport> AccMusterpointReports { get; set; }

    public virtual DbSet<AccMusterpointSignpoint> AccMusterpointSignpoints { get; set; }

    public virtual DbSet<AccOccupancy> AccOccupancies { get; set; }

    public virtual DbSet<AccPerson> AccPeople { get; set; }

    public virtual DbSet<AccPersonCombopenperson> AccPersonCombopenpeople { get; set; }

    public virtual DbSet<AccPersonFirstopen> AccPersonFirstopens { get; set; }

    public virtual DbSet<AccPersonGlobalapb> AccPersonGlobalapbs { get; set; }

    public virtual DbSet<AccPersonLastaddr> AccPersonLastaddrs { get; set; }

    public virtual DbSet<AccPersonPersonlimit> AccPersonPersonlimits { get; set; }

    public virtual DbSet<AccPersonPersonlimitzone> AccPersonPersonlimitzones { get; set; }

    public virtual DbSet<AccPersonVerifymoderule> AccPersonVerifymoderules { get; set; }

    public virtual DbSet<AccPersonlimit> AccPersonlimits { get; set; }

    public virtual DbSet<AccPersonlimitZone> AccPersonlimitZones { get; set; }

    public virtual DbSet<AccPersonlimitzoneDetail> AccPersonlimitzoneDetails { get; set; }

    public virtual DbSet<AccReader> AccReaders { get; set; }

    public virtual DbSet<AccReaderOption> AccReaderOptions { get; set; }

    public virtual DbSet<AccReaderZone> AccReaderZones { get; set; }

    public virtual DbSet<AccTimeseg> AccTimesegs { get; set; }

    public virtual DbSet<AccTimesegBid> AccTimesegBids { get; set; }

    public virtual DbSet<AccTopdoorByPerson> AccTopdoorByPeople { get; set; }

    public virtual DbSet<AccTransaction> AccTransactions { get; set; }

    public virtual DbSet<AccTriggergroup> AccTriggergroups { get; set; }

    public virtual DbSet<AccTriggergroupAddr> AccTriggergroupAddrs { get; set; }

    public virtual DbSet<AccVerifymodeRule> AccVerifymodeRules { get; set; }

    public virtual DbSet<AccZone> AccZones { get; set; }

    public virtual DbSet<AccZonePerson> AccZonePeople { get; set; }

    public virtual DbSet<ActEvtLog> ActEvtLogs { get; set; }

    public virtual DbSet<ActGeBytearray> ActGeBytearrays { get; set; }

    public virtual DbSet<ActGeProperty> ActGeProperties { get; set; }

    public virtual DbSet<ActHiActinst> ActHiActinsts { get; set; }

    public virtual DbSet<ActHiAttachment> ActHiAttachments { get; set; }

    public virtual DbSet<ActHiComment> ActHiComments { get; set; }

    public virtual DbSet<ActHiDetail> ActHiDetails { get; set; }

    public virtual DbSet<ActHiEntitylink> ActHiEntitylinks { get; set; }

    public virtual DbSet<ActHiIdentitylink> ActHiIdentitylinks { get; set; }

    public virtual DbSet<ActHiProcinst> ActHiProcinsts { get; set; }

    public virtual DbSet<ActHiTaskinst> ActHiTaskinsts { get; set; }

    public virtual DbSet<ActHiTskLog> ActHiTskLogs { get; set; }

    public virtual DbSet<ActHiVarinst> ActHiVarinsts { get; set; }

    public virtual DbSet<ActIdBytearray> ActIdBytearrays { get; set; }

    public virtual DbSet<ActIdGroup> ActIdGroups { get; set; }

    public virtual DbSet<ActIdInfo> ActIdInfos { get; set; }

    public virtual DbSet<ActIdPriv> ActIdPrivs { get; set; }

    public virtual DbSet<ActIdPrivMapping> ActIdPrivMappings { get; set; }

    public virtual DbSet<ActIdProperty> ActIdProperties { get; set; }

    public virtual DbSet<ActIdToken> ActIdTokens { get; set; }

    public virtual DbSet<ActIdUser> ActIdUsers { get; set; }

    public virtual DbSet<ActProcdefInfo> ActProcdefInfos { get; set; }

    public virtual DbSet<ActReDeployment> ActReDeployments { get; set; }

    public virtual DbSet<ActReModel> ActReModels { get; set; }

    public virtual DbSet<ActReProcdef> ActReProcdefs { get; set; }

    public virtual DbSet<ActRuActinst> ActRuActinsts { get; set; }

    public virtual DbSet<ActRuDeadletterJob> ActRuDeadletterJobs { get; set; }

    public virtual DbSet<ActRuEntitylink> ActRuEntitylinks { get; set; }

    public virtual DbSet<ActRuEventSubscr> ActRuEventSubscrs { get; set; }

    public virtual DbSet<ActRuExecution> ActRuExecutions { get; set; }

    public virtual DbSet<ActRuExternalJob> ActRuExternalJobs { get; set; }

    public virtual DbSet<ActRuHistoryJob> ActRuHistoryJobs { get; set; }

    public virtual DbSet<ActRuIdentitylink> ActRuIdentitylinks { get; set; }

    public virtual DbSet<ActRuJob> ActRuJobs { get; set; }

    public virtual DbSet<ActRuSuspendedJob> ActRuSuspendedJobs { get; set; }

    public virtual DbSet<ActRuTask> ActRuTasks { get; set; }

    public virtual DbSet<ActRuTimerJob> ActRuTimerJobs { get; set; }

    public virtual DbSet<ActRuVariable> ActRuVariables { get; set; }

    public virtual DbSet<AdmsAccDeviceLog> AdmsAccDeviceLogs { get; set; }

    public virtual DbSet<AdmsAttDeviceLog> AdmsAttDeviceLogs { get; set; }

    public virtual DbSet<AdmsAuthDevice> AdmsAuthDevices { get; set; }

    public virtual DbSet<AdmsCmdId> AdmsCmdIds { get; set; }

    public virtual DbSet<AdmsDevcmd> AdmsDevcmds { get; set; }

    public virtual DbSet<AdmsDevice> AdmsDevices { get; set; }

    public virtual DbSet<AdmsDeviceOption> AdmsDeviceOptions { get; set; }

    public virtual DbSet<AdmsPosAllowLog> AdmsPosAllowLogs { get; set; }

    public virtual DbSet<AdmsPosBuyLog> AdmsPosBuyLogs { get; set; }

    public virtual DbSet<AdmsPosFullLog> AdmsPosFullLogs { get; set; }

    public virtual DbSet<AdmsProduct> AdmsProducts { get; set; }

    public virtual DbSet<AttAdjust> AttAdjusts { get; set; }

    public virtual DbSet<AttAreaPerson> AttAreaPeople { get; set; }

    public virtual DbSet<AttAutoexport> AttAutoexports { get; set; }

    public virtual DbSet<AttBreakTime> AttBreakTimes { get; set; }

    public virtual DbSet<AttClass> AttClasses { get; set; }

    public virtual DbSet<AttCustomRule> AttCustomRules { get; set; }

    public virtual DbSet<AttCustomRuleOrg> AttCustomRuleOrgs { get; set; }

    public virtual DbSet<AttCyclesch> AttCyclesches { get; set; }

    public virtual DbSet<AttDayCardDetail> AttDayCardDetails { get; set; }

    public virtual DbSet<AttDeptsch> AttDeptsches { get; set; }

    public virtual DbSet<AttDevice> AttDevices { get; set; }

    public virtual DbSet<AttDeviceOpLog> AttDeviceOpLogs { get; set; }

    public virtual DbSet<AttDeviceOption> AttDeviceOptions { get; set; }

    public virtual DbSet<AttGroup> AttGroups { get; set; }

    public virtual DbSet<AttGroupPerson> AttGroupPeople { get; set; }

    public virtual DbSet<AttGroupsch> AttGroupsches { get; set; }

    public virtual DbSet<AttHoliday> AttHolidays { get; set; }

    public virtual DbSet<AttLeave> AttLeaves { get; set; }

    public virtual DbSet<AttLeavetype> AttLeavetypes { get; set; }

    public virtual DbSet<AttOut> AttOuts { get; set; }

    public virtual DbSet<AttOvertime> AttOvertimes { get; set; }

    public virtual DbSet<AttPerson> AttPeople { get; set; }

    public virtual DbSet<AttPersonsch> AttPersonsches { get; set; }

    public virtual DbSet<AttPoint> AttPoints { get; set; }

    public virtual DbSet<AttRecord> AttRecords { get; set; }

    public virtual DbSet<AttShift> AttShifts { get; set; }

    public virtual DbSet<AttSign> AttSigns { get; set; }

    public virtual DbSet<AttSignAddress> AttSignAddresses { get; set; }

    public virtual DbSet<AttSignAddressArea> AttSignAddressAreas { get; set; }

    public virtual DbSet<AttTempsch> AttTempsches { get; set; }

    public virtual DbSet<AttTimeslot> AttTimeslots { get; set; }

    public virtual DbSet<AttTiming> AttTimings { get; set; }

    public virtual DbSet<AttTransaction> AttTransactions { get; set; }

    public virtual DbSet<AttTrip> AttTrips { get; set; }

    public virtual DbSet<AuthApiLog> AuthApiLogs { get; set; }

    public virtual DbSet<AuthApiToken> AuthApiTokens { get; set; }

    public virtual DbSet<AuthApp> AuthApps { get; set; }

    public virtual DbSet<AuthAppmenu> AuthAppmenus { get; set; }

    public virtual DbSet<AuthAppmenusChild> AuthAppmenusChildren { get; set; }

    public virtual DbSet<AuthArea> AuthAreas { get; set; }

    public virtual DbSet<AuthBiotemplate> AuthBiotemplates { get; set; }

    public virtual DbSet<AuthCompany> AuthCompanies { get; set; }

    public virtual DbSet<AuthDepartment> AuthDepartments { get; set; }

    public virtual DbSet<AuthPermission> AuthPermissions { get; set; }

    public virtual DbSet<AuthRole> AuthRoles { get; set; }

    public virtual DbSet<AuthSecurityParam> AuthSecurityParams { get; set; }

    public virtual DbSet<AuthShortcutMenu> AuthShortcutMenus { get; set; }

    public virtual DbSet<AuthUser> AuthUsers { get; set; }

    public virtual DbSet<BaseCustomReport> BaseCustomReports { get; set; }

    public virtual DbSet<BaseCustomReportField> BaseCustomReportFields { get; set; }

    public virtual DbSet<BaseDbbackup> BaseDbbackups { get; set; }

    public virtual DbSet<BaseDictionary> BaseDictionaries { get; set; }

    public virtual DbSet<BaseDictionaryValue> BaseDictionaryValues { get; set; }

    public virtual DbSet<BaseLangRe> BaseLangRes { get; set; }

    public virtual DbSet<BaseLanguage> BaseLanguages { get; set; }

    public virtual DbSet<BaseMail> BaseMails { get; set; }

    public virtual DbSet<BaseMediaFile> BaseMediaFiles { get; set; }

    public virtual DbSet<BaseMessage> BaseMessages { get; set; }

    public virtual DbSet<BaseOplog> BaseOplogs { get; set; }

    public virtual DbSet<BasePrintParam> BasePrintParams { get; set; }

    public virtual DbSet<BasePrintTemplate> BasePrintTemplates { get; set; }

    public virtual DbSet<BaseRegister> BaseRegisters { get; set; }

    public virtual DbSet<BaseSysparam> BaseSysparams { get; set; }

    public virtual DbSet<BaseTimeSeg> BaseTimeSegs { get; set; }

    public virtual DbSet<BaseTimeSegSlice> BaseTimeSegSlices { get; set; }

    public virtual DbSet<DataSource> DataSources { get; set; }

    public virtual DbSet<FlwChannelDefinition> FlwChannelDefinitions { get; set; }

    public virtual DbSet<FlwEvDatabasechangelog> FlwEvDatabasechangelogs { get; set; }

    public virtual DbSet<FlwEvDatabasechangeloglock> FlwEvDatabasechangeloglocks { get; set; }

    public virtual DbSet<FlwEventDefinition> FlwEventDefinitions { get; set; }

    public virtual DbSet<FlwEventDeployment> FlwEventDeployments { get; set; }

    public virtual DbSet<FlwEventResource> FlwEventResources { get; set; }

    public virtual DbSet<FlwRuBatch> FlwRuBatches { get; set; }

    public virtual DbSet<FlwRuBatchPart> FlwRuBatchParts { get; set; }

    public virtual DbSet<ParkAccdoor> ParkAccdoors { get; set; }

    public virtual DbSet<ParkAuthorize> ParkAuthorizes { get; set; }

    public virtual DbSet<ParkBlackWhite> ParkBlackWhites { get; set; }

    public virtual DbSet<ParkCarNumber> ParkCarNumbers { get; set; }

    public virtual DbSet<ParkCarType> ParkCarTypes { get; set; }

    public virtual DbSet<ParkChangeShift> ParkChangeShifts { get; set; }

    public virtual DbSet<ParkChannel> ParkChannels { get; set; }

    public virtual DbSet<ParkChargingParameter> ParkChargingParameters { get; set; }

    public virtual DbSet<ParkDailyReport> ParkDailyReports { get; set; }

    public virtual DbSet<ParkDevice> ParkDevices { get; set; }

    public virtual DbSet<ParkDeviceOprecord> ParkDeviceOprecords { get; set; }

    public virtual DbSet<ParkDeviceOption> ParkDeviceOptions { get; set; }

    public virtual DbSet<ParkDiscountStrategy> ParkDiscountStrategies { get; set; }

    public virtual DbSet<ParkDisplayDevice> ParkDisplayDevices { get; set; }

    public virtual DbSet<ParkDoubleverifyAccdevice> ParkDoubleverifyAccdevices { get; set; }

    public virtual DbSet<ParkEntranceArea> ParkEntranceAreas { get; set; }

    public virtual DbSet<ParkFinancialStatement> ParkFinancialStatements { get; set; }

    public virtual DbSet<ParkFixedCharge> ParkFixedCharges { get; set; }

    public virtual DbSet<ParkLevelRecord> ParkLevelRecords { get; set; }

    public virtual DbSet<ParkMediaFile> ParkMediaFiles { get; set; }

    public virtual DbSet<ParkMessageTemplate> ParkMessageTemplates { get; set; }

    public virtual DbSet<ParkMonthlyReport> ParkMonthlyReports { get; set; }

    public virtual DbSet<ParkOvertimeCharge> ParkOvertimeCharges { get; set; }

    public virtual DbSet<ParkOvertimeChargeExtend> ParkOvertimeChargeExtends { get; set; }

    public virtual DbSet<ParkParkingArea> ParkParkingAreas { get; set; }

    public virtual DbSet<ParkParkingLot> ParkParkingLots { get; set; }

    public virtual DbSet<ParkParkingMeter> ParkParkingMeters { get; set; }

    public virtual DbSet<ParkParkingMeterSide> ParkParkingMeterSides { get; set; }

    public virtual DbSet<ParkParkingspace> ParkParkingspaces { get; set; }

    public virtual DbSet<ParkPavilio> ParkPavilios { get; set; }

    public virtual DbSet<ParkPerson> ParkPeople { get; set; }

    public virtual DbSet<ParkPrintingTicket> ParkPrintingTickets { get; set; }

    public virtual DbSet<ParkRecordin> ParkRecordins { get; set; }

    public virtual DbSet<ParkRecordinSide> ParkRecordinSides { get; set; }

    public virtual DbSet<ParkRecordout> ParkRecordouts { get; set; }

    public virtual DbSet<ParkRecordoutSide> ParkRecordoutSides { get; set; }

    public virtual DbSet<ParkReleaseReason> ParkReleaseReasons { get; set; }

    public virtual DbSet<ParkShiftDefinition> ParkShiftDefinitions { get; set; }

    public virtual DbSet<ParkShop> ParkShops { get; set; }

    public virtual DbSet<ParkTempBilling> ParkTempBillings { get; set; }

    public virtual DbSet<ParkTemporaryCharge> ParkTemporaryCharges { get; set; }

    public virtual DbSet<ParkTemporaryChargeExtend> ParkTemporaryChargeExtends { get; set; }

    public virtual DbSet<ParkThirdParty> ParkThirdParties { get; set; }

    public virtual DbSet<ParkTicketRecord> ParkTicketRecords { get; set; }

    public virtual DbSet<ParkTransaction> ParkTransactions { get; set; }

    public virtual DbSet<ParkVidchannel> ParkVidchannels { get; set; }

    public virtual DbSet<ParkWorkRecord> ParkWorkRecords { get; set; }

    public virtual DbSet<PersAttribute> PersAttributes { get; set; }

    public virtual DbSet<PersAttributeExt> PersAttributeExts { get; set; }

    public virtual DbSet<PersBiophoto> PersBiophotos { get; set; }

    public virtual DbSet<PersBiotemplate> PersBiotemplates { get; set; }

    public virtual DbSet<PersCard> PersCards { get; set; }

    public virtual DbSet<PersCertificate> PersCertificates { get; set; }

    public virtual DbSet<PersIdentityCardInfo> PersIdentityCardInfos { get; set; }

    public virtual DbSet<PersIssuecard> PersIssuecards { get; set; }

    public virtual DbSet<PersLeaveperson> PersLeavepeople { get; set; }

    public virtual DbSet<PersPerson> PersPeople { get; set; }

    public virtual DbSet<PersPersonLink> PersPersonLinks { get; set; }

    public virtual DbSet<PersPersonchange> PersPersonchanges { get; set; }

    public virtual DbSet<PersPersonnalList> PersPersonnalLists { get; set; }

    public virtual DbSet<PersPersonnallistPerson> PersPersonnallistPeople { get; set; }

    public virtual DbSet<PersPosition> PersPositions { get; set; }

    public virtual DbSet<PersTempPerson> PersTempPeople { get; set; }

    public virtual DbSet<PersWiegandfmt> PersWiegandfmts { get; set; }

    public virtual DbSet<PersWiegandfmtBid> PersWiegandfmtBids { get; set; }

    public virtual DbSet<SeqAccAlarmMonitor> SeqAccAlarmMonitors { get; set; }

    public virtual DbSet<SeqAccCombopendoorid> SeqAccCombopendoorids { get; set; }

    public virtual DbSet<SeqAccCombopenpersonid> SeqAccCombopenpersonids { get; set; }

    public virtual DbSet<SeqAccDeviceid> SeqAccDeviceids { get; set; }

    public virtual DbSet<SeqAccDstimeid> SeqAccDstimeids { get; set; }

    public virtual DbSet<SeqAccTimesegid> SeqAccTimesegids { get; set; }

    public virtual DbSet<SeqAdmsDevcmd> SeqAdmsDevcmds { get; set; }

    public virtual DbSet<SeqPersWiegandfmtbid> SeqPersWiegandfmtbids { get; set; }

    public virtual DbSet<SystemClientInfo> SystemClientInfos { get; set; }

    public virtual DbSet<SystemModuleInfo> SystemModuleInfos { get; set; }

    public virtual DbSet<WfFlow> WfFlows { get; set; }

    public virtual DbSet<WfFlowNode> WfFlowNodes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.0.45;Database=ZKBIO;User Id=adm;Password=jhv@12345;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccAlarmBeventnum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_alar__3213E83F0EE45451");

            entity.ToTable("acc_alarm_beventnum");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccAlarmMonitor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_alar__3213E83F21636E0D");

            entity.ToTable("acc_alarm_monitor");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaName)
                .HasMaxLength(255)
                .HasColumnName("area_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevAlias)
                .HasMaxLength(255)
                .HasColumnName("dev_alias");
            entity.Property(e => e.DevSn)
                .HasMaxLength(30)
                .HasColumnName("dev_sn");
            entity.Property(e => e.EventName)
                .HasMaxLength(255)
                .HasColumnName("event_name");
            entity.Property(e => e.EventNum).HasColumnName("event_num");
            entity.Property(e => e.EventPointName)
                .HasMaxLength(255)
                .HasColumnName("event_point_name");
            entity.Property(e => e.EventTime)
                .HasColumnType("datetime")
                .HasColumnName("event_time");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(255)
                .HasColumnName("pin");
            entity.Property(e => e.Priority).HasColumnName("priority");
            entity.Property(e => e.ReaderName)
                .HasMaxLength(255)
                .HasColumnName("reader_name");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccAlarmmonitorHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_alar__3213E83F25AF0F30");

            entity.ToTable("acc_alarmmonitor_history");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Acknowledgement)
                .HasMaxLength(255)
                .HasColumnName("acknowledgement");
            entity.Property(e => e.AlarmMonitorId)
                .HasMaxLength(50)
                .HasColumnName("alarm_monitor_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AlarmMonitor).WithMany(p => p.AccAlarmmonitorHistories)
                .HasForeignKey(d => d.AlarmMonitorId)
                .HasConstraintName("FK8vumgwi8k69je9qfgmvvg82e6");
        });

        modelBuilder.Entity<AccAntipassback>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_anti__3213E83F09299AF2");

            entity.ToTable("acc_antipassback");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ApbRule).HasColumnName("apb_rule");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RuleType).HasColumnName("rule_type");
            entity.Property(e => e.TriggerGroup1)
                .HasMaxLength(50)
                .HasColumnName("trigger_group1");
            entity.Property(e => e.TriggerGroup2)
                .HasMaxLength(50)
                .HasColumnName("trigger_group2");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccAntipassbacks)
                .HasForeignKey(d => d.DevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKp2b9odgd8fkun25eukytc14mn");

            entity.HasOne(d => d.TriggerGroup1Navigation).WithMany(p => p.AccAntipassbackTriggerGroup1Navigations)
                .HasForeignKey(d => d.TriggerGroup1)
                .HasConstraintName("FK4pn5tl5ijst2wcv0irak1s0ik");

            entity.HasOne(d => d.TriggerGroup2Navigation).WithMany(p => p.AccAntipassbackTriggerGroup2Navigations)
                .HasForeignKey(d => d.TriggerGroup2)
                .HasConstraintName("FKbhbavfkxlfjr11osvks11loha");
        });

        modelBuilder.Entity<AccAuxin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_auxi__3213E83F1B639320");

            entity.ToTable("acc_auxin");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuxNo).HasColumnName("aux_no");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.Disable).HasColumnName("disable");
            entity.Property(e => e.ExtDevId)
                .HasMaxLength(255)
                .HasColumnName("ext_dev_id");
            entity.Property(e => e.InputMode)
                .HasMaxLength(255)
                .HasColumnName("input_mode");
            entity.Property(e => e.InputType)
                .HasMaxLength(255)
                .HasColumnName("input_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PrinterNumber)
                .HasMaxLength(20)
                .HasColumnName("printer_number");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.SupervisedResistor)
                .HasMaxLength(255)
                .HasColumnName("supervised_resistor");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(255)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccAuxins)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FKeg6f6ahwru2hcoxtpjiqiuqa6");
        });

        modelBuilder.Entity<AccAuxout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_auxo__3213E83F1A581E4F");

            entity.ToTable("acc_auxout");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuxNo).HasColumnName("aux_no");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.ExtDevId)
                .HasMaxLength(255)
                .HasColumnName("ext_dev_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PrinterNumber)
                .HasMaxLength(20)
                .HasColumnName("printer_number");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(255)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccAuxouts)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FK9xf46nfyn58l9mywf6dgnpris");
        });

        modelBuilder.Entity<AccCombopenComb>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_comb__3213E83F86608492");

            entity.ToTable("acc_combopen_comb");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CombopenDoorId)
                .HasMaxLength(50)
                .HasColumnName("combopen_door_id");
            entity.Property(e => e.CombopenPersonId)
                .HasMaxLength(50)
                .HasColumnName("combopen_person_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpenerNumber).HasColumnName("opener_number");
            entity.Property(e => e.Sort).HasColumnName("sort");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.CombopenDoor).WithMany(p => p.AccCombopenCombs)
                .HasForeignKey(d => d.CombopenDoorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKn1w5dr14cj4pn3dg1at2o2weu");

            entity.HasOne(d => d.CombopenPerson).WithMany(p => p.AccCombopenCombs)
                .HasForeignKey(d => d.CombopenPersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK5kmcm8ah8yq0qygso0fgkgq17");
        });

        modelBuilder.Entity<AccCombopenDoor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_comb__3213E83F4639E218");

            entity.ToTable("acc_combopen_door");

            entity.HasIndex(e => e.Name, "UK_45qg7eyjsse4du0iek4x935ih").IsUnique();

            entity.HasIndex(e => e.BusinessId, "UK_h148fwstgj00d1wlt139h5h0h").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(50)
                .HasColumnName("door_id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Door).WithMany(p => p.AccCombopenDoors)
                .HasForeignKey(d => d.DoorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK6dsxivrxlaf4fjy1bokvdkgkd");
        });

        modelBuilder.Entity<AccCombopenPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_comb__3213E83FA946508C");

            entity.ToTable("acc_combopen_person");

            entity.HasIndex(e => e.Name, "UK_1wv0p53g9b2yucywittx2kodi").IsUnique();

            entity.HasIndex(e => e.BusinessId, "UK_4nlhvlcg0rl27av22qg9uf0hl").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccCombopendoorBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_comb__3213E83F0EE498B8");

            entity.ToTable("acc_combopendoor_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccCombopenpersonBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_comb__3213E83F2783C7A2");

            entity.ToTable("acc_combopenperson_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_devi__3213E83F03F201D5");

            entity.ToTable("acc_device");

            entity.HasIndex(e => e.Sn, "UK_d8a4xa2owwf0jqwujfuy6u792").IsUnique();

            entity.HasIndex(e => e.BusinessId, "UK_fmtd6p858bsk1ji0fewp9abbt").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AcpanelType).HasColumnName("acpanel_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(255)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.Baudrate).HasColumnName("baudrate");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.ComAddress).HasColumnName("com_address");
            entity.Property(e => e.ComPort).HasColumnName("com_port");
            entity.Property(e => e.CommPwd)
                .HasMaxLength(255)
                .HasColumnName("comm_pwd");
            entity.Property(e => e.CommType).HasColumnName("comm_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevAlias)
                .HasMaxLength(100)
                .HasColumnName("dev_alias");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(30)
                .HasColumnName("device_name");
            entity.Property(e => e.DstimeId)
                .HasMaxLength(50)
                .HasColumnName("dstime_id");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.FourToTwo).HasColumnName("four_to_two");
            entity.Property(e => e.FwVersion)
                .HasMaxLength(50)
                .HasColumnName("fw_version");
            entity.Property(e => e.Gateway)
                .HasMaxLength(15)
                .HasColumnName("gateway");
            entity.Property(e => e.IconType).HasColumnName("icon_type");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(15)
                .HasColumnName("ip_address");
            entity.Property(e => e.IpPort).HasColumnName("ip_port");
            entity.Property(e => e.IsRegistrationdevice).HasColumnName("is_registrationdevice");
            entity.Property(e => e.MacAddress)
                .HasMaxLength(30)
                .HasColumnName("mac_address");
            entity.Property(e => e.MachineType).HasColumnName("machine_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.Sn)
                .HasMaxLength(30)
                .HasColumnName("sn");
            entity.Property(e => e.SubnetMask)
                .HasMaxLength(15)
                .HasColumnName("subnet_mask");
            entity.Property(e => e.TimeZone)
                .HasMaxLength(10)
                .HasColumnName("time_zone");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WgReaderId)
                .HasMaxLength(255)
                .HasColumnName("wg_reader_id");

            entity.HasOne(d => d.Dstime).WithMany(p => p.AccDevices)
                .HasForeignKey(d => d.DstimeId)
                .HasConstraintName("FKnip2dv63uttxi4tvqehuy0abg");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKdfv0sd0sw96cqrr7w72eprqpg");
        });

        modelBuilder.Entity<AccDeviceBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_devi__3213E83F656CA02E");

            entity.ToTable("acc_device_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccDeviceEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_devi__3213E83F3BA22E62");

            entity.ToTable("acc_device_event");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BaseMediaFileId)
                .HasMaxLength(255)
                .HasColumnName("base_media_file_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.EventLevel).HasColumnName("event_level");
            entity.Property(e => e.EventNo).HasColumnName("event_no");
            entity.Property(e => e.EventPriority).HasColumnName("event_priority");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccDeviceEvents)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FK7ujak66jah2h4uj5el9w2gbmn");
        });

        modelBuilder.Entity<AccDeviceOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_devi__3213E83F7BB3FDBD");

            entity.ToTable("acc_device_option");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OptionName)
                .HasMaxLength(50)
                .HasColumnName("option_name");
            entity.Property(e => e.OptionType).HasColumnName("option_type");
            entity.Property(e => e.OptionValue)
                .HasMaxLength(150)
                .HasColumnName("option_value");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccDeviceOptions)
                .HasForeignKey(d => d.DevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK284w6cip61mpimmfgh11dfhvp");
        });

        modelBuilder.Entity<AccDeviceVerifymode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_devi__3213E83F596E836A");

            entity.ToTable("acc_device_verifymode");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyNo).HasColumnName("verify_no");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccDeviceVerifymodes)
                .HasForeignKey(d => d.DevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKjqnhk2bud84vch8elqefsfois");
        });

        modelBuilder.Entity<AccDoor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_door__3213E83FD1CDCF29");

            entity.ToTable("acc_door");

            entity.HasIndex(e => e.DevId, "IDX6d0elahef4unpe02pmtoraafn");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionInterval).HasColumnName("action_interval");
            entity.Property(e => e.ActiveTimesegId)
                .HasMaxLength(255)
                .HasColumnName("active_timeseg_id");
            entity.Property(e => e.AllowSuaccessLock)
                .HasMaxLength(255)
                .HasColumnName("allow_suaccess_lock");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BackLock).HasColumnName("back_lock");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CombopenInterval).HasColumnName("combopen_interval");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DelayOpenTime).HasColumnName("delay_open_time");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.DoorNo).HasColumnName("door_no");
            entity.Property(e => e.DoorPwd)
                .HasMaxLength(255)
                .HasColumnName("door_pwd");
            entity.Property(e => e.DoorSensorStatus).HasColumnName("door_sensor_status");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.ExtDelayDrivertime).HasColumnName("ext_delay_drivertime");
            entity.Property(e => e.ExtDevId)
                .HasMaxLength(255)
                .HasColumnName("ext_dev_id");
            entity.Property(e => e.ForcePwd)
                .HasMaxLength(255)
                .HasColumnName("force_pwd");
            entity.Property(e => e.HostStatus).HasColumnName("host_status");
            entity.Property(e => e.InApbDuration).HasColumnName("in_apb_duration");
            entity.Property(e => e.IsDisableAudio).HasColumnName("is_disable_audio");
            entity.Property(e => e.LatchDoorType).HasColumnName("latch_door_type");
            entity.Property(e => e.LatchTimeOut).HasColumnName("latch_time_out");
            entity.Property(e => e.LatchTimesegId)
                .HasMaxLength(255)
                .HasColumnName("latch_timeseg_id");
            entity.Property(e => e.LockDelay).HasColumnName("lock_delay");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PassmodeTimesegId)
                .HasMaxLength(255)
                .HasColumnName("passmode_timeseg_id");
            entity.Property(e => e.ReaderType).HasColumnName("reader_type");
            entity.Property(e => e.RexButtonType)
                .HasMaxLength(255)
                .HasColumnName("rex_button_type");
            entity.Property(e => e.SenInputMode)
                .HasMaxLength(255)
                .HasColumnName("sen_input_mode");
            entity.Property(e => e.SenSupervisedResistor)
                .HasMaxLength(255)
                .HasColumnName("sen_supervised_resistor");
            entity.Property(e => e.SensorDelay).HasColumnName("sensor_delay");
            entity.Property(e => e.SexInputMode)
                .HasMaxLength(255)
                .HasColumnName("sex_input_mode");
            entity.Property(e => e.SexSupervisedResistor)
                .HasMaxLength(255)
                .HasColumnName("sex_supervised_resistor");
            entity.Property(e => e.SlaveStatus).HasColumnName("slave_status");
            entity.Property(e => e.SupperPwd)
                .HasMaxLength(255)
                .HasColumnName("supper_pwd");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyMode).HasColumnName("verify_mode");
            entity.Property(e => e.WgInputId)
                .HasMaxLength(255)
                .HasColumnName("wg_input_id");
            entity.Property(e => e.WgInputType).HasColumnName("wg_input_type");
            entity.Property(e => e.WgOutputId)
                .HasMaxLength(255)
                .HasColumnName("wg_output_id");
            entity.Property(e => e.WgOutputType).HasColumnName("wg_output_type");
            entity.Property(e => e.WgReversed).HasColumnName("wg_reversed");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccDoors)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FKij25hiqkmug371vrk8pb3mwl4");
        });

        modelBuilder.Entity<AccDoorVerifymoderule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_door__3213E83FA1C0D644");

            entity.ToTable("acc_door_verifymoderule");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccDoorId)
                .HasMaxLength(50)
                .HasColumnName("acc_door_id");
            entity.Property(e => e.AccVerifymoderuleId)
                .HasMaxLength(50)
                .HasColumnName("acc_verifymoderule_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccDoor).WithMany(p => p.AccDoorVerifymoderules)
                .HasForeignKey(d => d.AccDoorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKr1yxqg0q4d8duyo5mn35kx468");

            entity.HasOne(d => d.AccVerifymoderule).WithMany(p => p.AccDoorVerifymoderules)
                .HasForeignKey(d => d.AccVerifymoderuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKs5y3m56mipy09659u342htk2d");
        });

        modelBuilder.Entity<AccDstime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_dsti__3213E83F80023649");

            entity.ToTable("acc_dstime");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BussinessId).HasColumnName("bussiness_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DstimeMode).HasColumnName("dstime_mode");
            entity.Property(e => e.EndTime)
                .HasMaxLength(20)
                .HasColumnName("end_time");
            entity.Property(e => e.EndYear)
                .HasMaxLength(20)
                .HasColumnName("end_year");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasMaxLength(20)
                .HasColumnName("start_time");
            entity.Property(e => e.StartYear)
                .HasMaxLength(20)
                .HasColumnName("start_year");
            entity.Property(e => e.TimeZone)
                .HasMaxLength(255)
                .HasColumnName("time_zone");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccDstimeBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_dsti__3213E83FD7977774");

            entity.ToTable("acc_dstime_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccExtDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_ext___3213E83F0CFFD8F7");

            entity.ToTable("acc_ext_device");

            entity.HasIndex(e => e.Alias, "UK_4a25gboc68vkyln9ust82g0m1").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Alias)
                .HasMaxLength(100)
                .HasColumnName("alias");
            entity.Property(e => e.AperioMacaddrMode).HasColumnName("aperio_macaddr_mode");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CommAddress).HasColumnName("comm_address");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(255)
                .HasColumnName("dev_id");
            entity.Property(e => e.DevProtocolType).HasColumnName("dev_protocol_type");
            entity.Property(e => e.ExtBoardNo).HasColumnName("ext_board_no");
            entity.Property(e => e.ExtBoardType).HasColumnName("ext_board_type");
            entity.Property(e => e.FwVersion)
                .HasMaxLength(50)
                .HasColumnName("fw_version");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(255)
                .HasColumnName("parent_id");
            entity.Property(e => e.SerialPort).HasColumnName("serial_port");
            entity.Property(e => e.Sn)
                .HasMaxLength(30)
                .HasColumnName("sn");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccFirstinLastout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_firs__3213E83F3D765313");

            entity.ToTable("acc_firstin_lastout");

            entity.HasIndex(e => new { e.Pin, e.FirstInTime, e.LastOutTime }, "UKs5ki284ew4ttgsgu96d3habka").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(100)
                .HasColumnName("dept_code");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasColumnName("dept_name");
            entity.Property(e => e.FirstInTime)
                .HasColumnType("datetime")
                .HasColumnName("first_in_time");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.LastOutTime)
                .HasColumnType("datetime")
                .HasColumnName("last_out_time");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.ReaderNameIn)
                .HasMaxLength(100)
                .HasColumnName("reader_name_in");
            entity.Property(e => e.ReaderNameOut)
                .HasMaxLength(100)
                .HasColumnName("reader_name_out");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccFirstopen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_firs__3213E83F07550BBA");

            entity.ToTable("acc_firstopen");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(50)
                .HasColumnName("door_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(255)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Door).WithMany(p => p.AccFirstopens)
                .HasForeignKey(d => d.DoorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKhrwjmwsu6d5ljc5ihj1iecqst");
        });

        modelBuilder.Entity<AccGlobalapb>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83FAB841B00");

            entity.ToTable("acc_globalapb");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ApbType).HasColumnName("apb_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.ApplyTo).HasColumnName("apply_to");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsResetApb).HasColumnName("is_reset_apb");
            entity.Property(e => e.LockoutDuration).HasColumnName("lockout_duration");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpendoorRule).HasColumnName("opendoor_rule");
            entity.Property(e => e.ResetTime)
                .HasMaxLength(255)
                .HasColumnName("reset_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ZoneId)
                .HasMaxLength(50)
                .HasColumnName("zone_id");

            entity.HasOne(d => d.Zone).WithMany(p => p.AccGlobalapbs)
                .HasForeignKey(d => d.ZoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKchehbt9n3q9hnvnbom1x0u9xs");
        });

        modelBuilder.Entity<AccGlobalinterlock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F2FD99A54");

            entity.ToTable("acc_globalinterlock");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccGlobalinterlockDoor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F3F01ECD0");

            entity.ToTable("acc_globalinterlock_door");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(255)
                .HasColumnName("door_id");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Group).WithMany(p => p.AccGlobalinterlockDoors)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK8fjme36xsluyoaku2etgfxha7");
        });

        modelBuilder.Entity<AccGlobalinterlockGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F87802536");

            entity.ToTable("acc_globalinterlock_group");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsGroupinterlock).HasColumnName("is_groupinterlock");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccGlobalinterlockMid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F259977B2");

            entity.ToTable("acc_globalinterlock_mid");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GlobalinterlockId)
                .HasMaxLength(50)
                .HasColumnName("globalinterlock_id");
            entity.Property(e => e.GlobalinterlockgroupId)
                .HasMaxLength(50)
                .HasColumnName("globalinterlockgroup_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Globalinterlock).WithMany(p => p.AccGlobalinterlockMids)
                .HasForeignKey(d => d.GlobalinterlockId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKrhvhkpvxykv3wk5p1ggqtie2j");

            entity.HasOne(d => d.Globalinterlockgroup).WithMany(p => p.AccGlobalinterlockMids)
                .HasForeignKey(d => d.GlobalinterlockgroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKe76a77bj9w64jrjq7dyr64vfx");
        });

        modelBuilder.Entity<AccGloballinkage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F6C5F3E1E");

            entity.ToTable("acc_globallinkage");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.IsApplyToAll).HasColumnName("is_apply_to_all");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(255)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccGloballinkageIa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83FC6BA17AD");

            entity.ToTable("acc_globallinkage_ias");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.ArmType).HasColumnName("arm_type");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.Manufacture)
                .HasMaxLength(50)
                .HasColumnName("manufacture");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PartitionId)
                .HasMaxLength(100)
                .HasColumnName("partition_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageIa)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKa1lsq7plx8wyjdwfd9lmt0l6s");
        });

        modelBuilder.Entity<AccGloballinkageIn>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83FCDC9E8D4");

            entity.ToTable("acc_globallinkage_in");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InputId)
                .HasMaxLength(255)
                .HasColumnName("input_id");
            entity.Property(e => e.InputType)
                .HasMaxLength(30)
                .HasColumnName("input_type");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageIns)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKg0mkvdgnj6vj0kacv48lmsd6f");
        });

        modelBuilder.Entity<AccGloballinkageMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F7993FE7B");

            entity.ToTable("acc_globallinkage_media");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BaseMediaFileId)
                .HasMaxLength(255)
                .HasColumnName("base_media_file_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.MediaContent)
                .HasMaxLength(255)
                .HasColumnName("media_content");
            entity.Property(e => e.MediaType).HasColumnName("media_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageMedia)
                .HasForeignKey(d => d.LinkageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK4q00r8xy9r2oijl94taoe0bfl");
        });

        modelBuilder.Entity<AccGloballinkageOut>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F1537FD7A");

            entity.ToTable("acc_globallinkage_out");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionTime).HasColumnName("action_time");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OutputId)
                .HasMaxLength(255)
                .HasColumnName("output_id");
            entity.Property(e => e.OutputType)
                .HasMaxLength(30)
                .HasColumnName("output_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageOuts)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKalkroyx71eahd7ti3wiqff4so");
        });

        modelBuilder.Entity<AccGloballinkagePerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F8C9BE827");

            entity.ToTable("acc_globallinkage_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkagePeople)
                .HasForeignKey(d => d.LinkageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKb3nk52s90w8g6w9ww9u1q3gbl");
        });

        modelBuilder.Entity<AccGloballinkageTrigger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83F348D40FF");

            entity.ToTable("acc_globallinkage_trigger");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TriggerCond).HasColumnName("trigger_cond");
            entity.Property(e => e.TriggerCondName)
                .HasMaxLength(100)
                .HasColumnName("trigger_cond_name");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageTriggers)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FK2ahlvtiuqrygcea4f6dupn518");
        });

        modelBuilder.Entity<AccGloballinkageVid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_glob__3213E83FB41BC2EF");

            entity.ToTable("acc_globallinkage_vid");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionTime).HasColumnName("action_time");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RecordBeforeTime).HasColumnName("record_before_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccGloballinkageVids)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKldry7wax7mdj81q4tp30bd3n");
        });

        modelBuilder.Entity<AccHoliday>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_holi__3213E83F0FFF8AE3");

            entity.ToTable("acc_holiday");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.HolidayType).HasColumnName("holiday_type");
            entity.Property(e => e.IsLoopByYear).HasColumnName("is_loop_by_year");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccInterlock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_inte__3213E83F1CC06E94");

            entity.ToTable("acc_interlock");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.InterlockRule).HasColumnName("interlock_rule");
            entity.Property(e => e.LockRule).HasColumnName("lock_rule");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TriggerGroup1)
                .HasMaxLength(50)
                .HasColumnName("trigger_group1");
            entity.Property(e => e.TriggerGroup2)
                .HasMaxLength(50)
                .HasColumnName("trigger_group2");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccInterlocks)
                .HasForeignKey(d => d.DevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKwfqvs3co837rh43gp3gvntqg");

            entity.HasOne(d => d.TriggerGroup1Navigation).WithMany(p => p.AccInterlockTriggerGroup1Navigations)
                .HasForeignKey(d => d.TriggerGroup1)
                .HasConstraintName("FK8n9is6w7qf34qicmrntyf3cw8");

            entity.HasOne(d => d.TriggerGroup2Navigation).WithMany(p => p.AccInterlockTriggerGroup2Navigations)
                .HasForeignKey(d => d.TriggerGroup2)
                .HasConstraintName("FK6npeh6dyj13mghtcksjivuv5n");
        });

        modelBuilder.Entity<AccLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_leve__3213E83F0339DA6B");

            entity.ToTable("acc_level");

            entity.HasIndex(e => e.TimesegId, "IDXaxb3ell8upatb3bivt4e1bbok");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(255)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(255)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccLevelDept>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_leve__3213E83FD7C2B049");

            entity.ToTable("acc_level_dept");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeptId)
                .HasMaxLength(255)
                .HasColumnName("dept_id");
            entity.Property(e => e.LevelId)
                .HasMaxLength(50)
                .HasColumnName("level_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Level).WithMany(p => p.AccLevelDepts)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKe3ky6tbwc0d72kdnmqajkb9yc");
        });

        modelBuilder.Entity<AccLevelDoor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_leve__3213E83F3AABE3AB");

            entity.ToTable("acc_level_door");

            entity.HasIndex(e => e.LevelId, "IDX2a9en98v5iosp979uyuvwoklx");

            entity.HasIndex(e => e.DoorId, "IDX4p4xy5r1x10factvsgrhfvaq2");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(50)
                .HasColumnName("door_id");
            entity.Property(e => e.LevelId)
                .HasMaxLength(50)
                .HasColumnName("level_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Door).WithMany(p => p.AccLevelDoors)
                .HasForeignKey(d => d.DoorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK7lcv6jt9umrqpoa8p214y71r4");

            entity.HasOne(d => d.Level).WithMany(p => p.AccLevelDoors)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKfg8k19rdvi7notbbdyjle2t2y");
        });

        modelBuilder.Entity<AccLevelPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_leve__3213E83F6651A2EF");

            entity.ToTable("acc_level_person");

            entity.HasIndex(e => e.PersPersonId, "IDXb2ankmh727h7liyaj7s1fa1bq");

            entity.HasIndex(e => e.LevelId, "IDXgftn3ts9yy1kh6xumumtw9dck");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.LevelId)
                .HasMaxLength(50)
                .HasColumnName("level_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Level).WithMany(p => p.AccLevelPeople)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK3cscnldk4c7m3fn9mjvbacyon");
        });

        modelBuilder.Entity<AccLinkage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83FAF4D8064");

            entity.ToTable("acc_linkage");

            entity.HasIndex(e => e.Name, "UK_s23p1gv638qvvrmvuir9wo734").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccLinkages)
                .HasForeignKey(d => d.DevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKpte45lm1favcr54897ssfv355");
        });

        modelBuilder.Entity<AccLinkageIa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83F985F9FA1");

            entity.ToTable("acc_linkage_ias");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.ArmType).HasColumnName("arm_type");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.Manufacture)
                .HasMaxLength(50)
                .HasColumnName("manufacture");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PartitionId)
                .HasMaxLength(100)
                .HasColumnName("partition_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccLinkageIa)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKa2jbqt2dhsj813xvupc5gam3f");
        });

        modelBuilder.Entity<AccLinkageIndex>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83F41C4482B");

            entity.ToTable("acc_linkage_index");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.MaxIndex).HasColumnName("max_index");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AccLinkageIndices)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FK9gtnellqindkb4ax2lsdo66b2");
        });

        modelBuilder.Entity<AccLinkageInout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83F042E34E6");

            entity.ToTable("acc_linkage_inout");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionTime).HasColumnName("action_time");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InputId)
                .HasMaxLength(255)
                .HasColumnName("input_id");
            entity.Property(e => e.InputType)
                .HasMaxLength(30)
                .HasColumnName("input_type");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OutputId)
                .HasMaxLength(255)
                .HasColumnName("output_id");
            entity.Property(e => e.OutputType)
                .HasMaxLength(30)
                .HasColumnName("output_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccLinkageInouts)
                .HasForeignKey(d => d.LinkageId)
                .HasConstraintName("FKpww2ns8jcovujs8py6jkjmgm3");
        });

        modelBuilder.Entity<AccLinkageMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83FA72E55B5");

            entity.ToTable("acc_linkage_media");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.MediaContent)
                .HasMaxLength(255)
                .HasColumnName("media_content");
            entity.Property(e => e.MediaType).HasColumnName("media_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccLinkageMedia)
                .HasForeignKey(d => d.LinkageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKiuxeh5snl5j3ygabl9fd4qky6");
        });

        modelBuilder.Entity<AccLinkageTrigger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83F6E4D96E0");

            entity.ToTable("acc_linkage_trigger");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.LinkageIndex).HasColumnName("linkage_index");
            entity.Property(e => e.LinkageInoutId)
                .HasMaxLength(50)
                .HasColumnName("linkage_inout_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TriggerCond).HasColumnName("trigger_cond");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccLinkageTriggers)
                .HasForeignKey(d => d.LinkageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKdmspf0x7clsj6xhfprd8fkvck");

            entity.HasOne(d => d.LinkageInout).WithMany(p => p.AccLinkageTriggers)
                .HasForeignKey(d => d.LinkageInoutId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKo9nvqkyikti9xtsje95siqj7c");
        });

        modelBuilder.Entity<AccLinkageVid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_link__3213E83FEC768814");

            entity.ToTable("acc_linkage_vid");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionTime).HasColumnName("action_time");
            entity.Property(e => e.ActionType).HasColumnName("action_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkageId)
                .HasMaxLength(50)
                .HasColumnName("linkage_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RecordBeforeTime).HasColumnName("record_before_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Linkage).WithMany(p => p.AccLinkageVids)
                .HasForeignKey(d => d.LinkageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKfone9gvjojx15lbci28somsvc");
        });

        modelBuilder.Entity<AccMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_map__3213E83F68DDE9F8");

            entity.ToTable("acc_map");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(255)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.MapPath)
                .HasMaxLength(255)
                .HasColumnName("map_path");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Width).HasColumnName("width");
        });

        modelBuilder.Entity<AccMapPo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_map___3213E83F20E6701D");

            entity.ToTable("acc_map_pos");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EntityId)
                .HasMaxLength(255)
                .HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(30)
                .HasColumnName("entity_type");
            entity.Property(e => e.LeftX).HasColumnName("left_x");
            entity.Property(e => e.MapId)
                .HasMaxLength(50)
                .HasColumnName("map_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TopY).HasColumnName("top_y");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Width).HasColumnName("width");

            entity.HasOne(d => d.Map).WithMany(p => p.AccMapPos)
                .HasForeignKey(d => d.MapId)
                .HasConstraintName("FK41sbaug4prlkwnfajbxi2nm4e");
        });

        modelBuilder.Entity<AccMusterPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_must__3213E83F17E00B08");

            entity.ToTable("acc_muster_point");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Activated).HasColumnName("activated");
            entity.Property(e => e.ActivatedTime)
                .HasColumnType("datetime")
                .HasColumnName("activated_time");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EmailRecipients)
                .HasMaxLength(500)
                .HasColumnName("email_recipients");
            entity.Property(e => e.IntervalTime)
                .HasMaxLength(20)
                .HasColumnName("interval_time");
            entity.Property(e => e.MessageNotification).HasColumnName("message_notification");
            entity.Property(e => e.MessageNotificationType)
                .HasMaxLength(200)
                .HasColumnName("message_notification_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasColumnName("remark");
            entity.Property(e => e.SendReport).HasColumnName("send_report");
            entity.Property(e => e.StatisticsVisitors).HasColumnName("statistics_visitors");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccMusterpointDept>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_must__3213E83F52FD4F40");

            entity.ToTable("acc_musterpoint_dept");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(255)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.MusterpointId)
                .HasMaxLength(50)
                .HasColumnName("musterpoint_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Musterpoint).WithMany(p => p.AccMusterpointDepts)
                .HasForeignKey(d => d.MusterpointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKsbyb5kdytrfgptsdxbmoa80q1");
        });

        modelBuilder.Entity<AccMusterpointReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_must__3213E83FDB9E6A4D");

            entity.ToTable("acc_musterpoint_report");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaName)
                .HasMaxLength(100)
                .HasColumnName("area_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(100)
                .HasColumnName("dept_code");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasColumnName("dept_name");
            entity.Property(e => e.EnterTime)
                .HasColumnType("datetime")
                .HasColumnName("enter_time");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(250)
                .HasColumnName("mobile_phone");
            entity.Property(e => e.MusterPointId)
                .HasMaxLength(255)
                .HasColumnName("muster_point_id");
            entity.Property(e => e.MusterPointName)
                .HasMaxLength(100)
                .HasColumnName("muster_point_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonPin)
                .HasMaxLength(30)
                .HasColumnName("person_pin");
            entity.Property(e => e.SignPointName)
                .HasMaxLength(100)
                .HasColumnName("sign_point_name");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccMusterpointSignpoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_must__3213E83F80D17FD2");

            entity.ToTable("acc_musterpoint_signpoint");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.MusterpointId)
                .HasMaxLength(50)
                .HasColumnName("musterpoint_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SignPointId)
                .HasMaxLength(255)
                .HasColumnName("sign_point_id");
            entity.Property(e => e.SignPointType)
                .HasMaxLength(255)
                .HasColumnName("sign_point_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Musterpoint).WithMany(p => p.AccMusterpointSignpoints)
                .HasForeignKey(d => d.MusterpointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKel9uosckd7sl2lkkthm199ufb");
        });

        modelBuilder.Entity<AccOccupancy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_occu__3213E83F49C47932");

            entity.ToTable("acc_occupancy");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.MaxNum).HasColumnName("max_num");
            entity.Property(e => e.MinNum).HasColumnName("min_num");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ZoneId)
                .HasMaxLength(50)
                .HasColumnName("zone_id");

            entity.HasOne(d => d.Zone).WithMany(p => p.AccOccupancies)
                .HasForeignKey(d => d.ZoneId)
                .HasConstraintName("FK8ns2ba0raswsgbl9i80yqesie");
        });

        modelBuilder.Entity<AccPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F14B66B17");

            entity.ToTable("acc_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DelayPassage).HasColumnName("delay_passage");
            entity.Property(e => e.Disabled).HasColumnName("disabled");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.IsSetValidTime).HasColumnName("is_set_valid_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.Privilege).HasColumnName("privilege");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.SuperAuth).HasColumnName("super_auth");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccPersonCombopenperson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F565F8C4A");

            entity.ToTable("acc_person_combopenperson");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccCombopenpersonId)
                .HasMaxLength(50)
                .HasColumnName("acc_combopenperson_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccCombopenperson).WithMany(p => p.AccPersonCombopenpeople)
                .HasForeignKey(d => d.AccCombopenpersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKi4pfqhd43k7b4308fioghmoav");
        });

        modelBuilder.Entity<AccPersonFirstopen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F1D3712A0");

            entity.ToTable("acc_person_firstopen");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccFirstopenId)
                .HasMaxLength(50)
                .HasColumnName("acc_firstopen_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccFirstopen).WithMany(p => p.AccPersonFirstopens)
                .HasForeignKey(d => d.AccFirstopenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKow6oed0lc55057irhs9x2lxw6");
        });

        modelBuilder.Entity<AccPersonGlobalapb>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83FDF18C536");

            entity.ToTable("acc_person_globalapb");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccGlobalapbId)
                .HasMaxLength(50)
                .HasColumnName("acc_globalapb_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccGlobalapb).WithMany(p => p.AccPersonGlobalapbs)
                .HasForeignKey(d => d.AccGlobalapbId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK5p1b07bvc2teqammahiiu1l4k");
        });

        modelBuilder.Entity<AccPersonLastaddr>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83FC13D39D5");

            entity.ToTable("acc_person_lastaddr");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccZone)
                .HasMaxLength(30)
                .HasColumnName("acc_zone");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaName)
                .HasMaxLength(100)
                .HasColumnName("area_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(100)
                .HasColumnName("dept_code");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasColumnName("dept_name");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.DevAlias)
                .HasMaxLength(100)
                .HasColumnName("dev_alias");
            entity.Property(e => e.DevId)
                .HasMaxLength(255)
                .HasColumnName("dev_id");
            entity.Property(e => e.DevSn)
                .HasMaxLength(30)
                .HasColumnName("dev_sn");
            entity.Property(e => e.EventName)
                .HasMaxLength(100)
                .HasColumnName("event_name");
            entity.Property(e => e.EventNo).HasColumnName("event_no");
            entity.Property(e => e.EventPointId)
                .HasMaxLength(255)
                .HasColumnName("event_point_id");
            entity.Property(e => e.EventPointName)
                .HasMaxLength(100)
                .HasColumnName("event_point_name");
            entity.Property(e => e.EventPointType).HasColumnName("event_point_type");
            entity.Property(e => e.EventTime)
                .HasColumnType("datetime")
                .HasColumnName("event_time");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.ReaderName)
                .HasMaxLength(100)
                .HasColumnName("reader_name");
            entity.Property(e => e.ReaderState).HasColumnName("reader_state");
            entity.Property(e => e.TriggerCond).HasColumnName("trigger_cond");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyModeName)
                .HasMaxLength(100)
                .HasColumnName("verify_mode_name");
            entity.Property(e => e.VerifyModeNo).HasColumnName("verify_mode_no");
            entity.Property(e => e.VidLinkageHandle)
                .HasMaxLength(256)
                .HasColumnName("vid_linkage_handle");
        });

        modelBuilder.Entity<AccPersonPersonlimit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83FD9AAB786");

            entity.ToTable("acc_person_personlimit");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccPersonlimitId)
                .HasMaxLength(50)
                .HasColumnName("acc_personlimit_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccPersonlimit).WithMany(p => p.AccPersonPersonlimits)
                .HasForeignKey(d => d.AccPersonlimitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKlpckiqkps73uhl21ef8v8c4xp");
        });

        modelBuilder.Entity<AccPersonPersonlimitzone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F8F4016D6");

            entity.ToTable("acc_person_personlimitzone");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccPersonlimitzoneId)
                .HasMaxLength(255)
                .HasColumnName("acc_personlimitzone_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccPersonVerifymoderule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F18016E78");

            entity.ToTable("acc_person_verifymoderule");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccVerifymoderuleId)
                .HasMaxLength(50)
                .HasColumnName("acc_verifymoderule_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AccVerifymoderule).WithMany(p => p.AccPersonVerifymoderules)
                .HasForeignKey(d => d.AccVerifymoderuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK9fhwk15nfl40mdspl5s6ax0y4");
        });

        modelBuilder.Entity<AccPersonlimit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83FDA04C2BF");

            entity.ToTable("acc_personlimit");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidDate)
                .HasColumnType("datetime")
                .HasColumnName("valid_date");
            entity.Property(e => e.ValidDays).HasColumnName("valid_days");
            entity.Property(e => e.ValidTimes).HasColumnName("valid_times");
            entity.Property(e => e.ValidType).HasColumnName("valid_type");
        });

        modelBuilder.Entity<AccPersonlimitZone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83FF5C89297");

            entity.ToTable("acc_personlimit_zone");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RuleId)
                .HasMaxLength(50)
                .HasColumnName("rule_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidDateTime)
                .HasMaxLength(255)
                .HasColumnName("valid_date_time");
            entity.Property(e => e.ValidType).HasColumnName("valid_type");
            entity.Property(e => e.ZoneId)
                .HasMaxLength(50)
                .HasColumnName("zone_id");

            entity.HasOne(d => d.Rule).WithMany(p => p.AccPersonlimitZones)
                .HasForeignKey(d => d.RuleId)
                .HasConstraintName("FKa4g8h8517tjodxvmbix7kfcfs");

            entity.HasOne(d => d.Zone).WithMany(p => p.AccPersonlimitZones)
                .HasForeignKey(d => d.ZoneId)
                .HasConstraintName("FKrg54habrlvd32mq954n0kg91a");
        });

        modelBuilder.Entity<AccPersonlimitzoneDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_pers__3213E83F25E5CF8C");

            entity.ToTable("acc_personlimitzone_detail");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccPersonlimitzoneId)
                .HasMaxLength(255)
                .HasColumnName("acc_personlimitzone_id");
            entity.Property(e => e.AccZoneId)
                .HasMaxLength(255)
                .HasColumnName("acc_zone_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.RealValidDateTime)
                .HasMaxLength(255)
                .HasColumnName("real_valid_date_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidDateTime)
                .HasMaxLength(255)
                .HasColumnName("valid_date_time");
            entity.Property(e => e.ValidType)
                .HasMaxLength(255)
                .HasColumnName("valid_type");
        });

        modelBuilder.Entity<AccReader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_read__3213E83F955C0CEC");

            entity.ToTable("acc_reader");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CommAddress).HasColumnName("comm_address");
            entity.Property(e => e.CommType).HasColumnName("comm_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(50)
                .HasColumnName("door_id");
            entity.Property(e => e.ExtDevId)
                .HasMaxLength(255)
                .HasColumnName("ext_dev_id");
            entity.Property(e => e.FwVersion)
                .HasMaxLength(50)
                .HasColumnName("fw_version");
            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .HasColumnName("ip");
            entity.Property(e => e.Mac)
                .HasMaxLength(30)
                .HasColumnName("mac");
            entity.Property(e => e.Multicast)
                .HasMaxLength(30)
                .HasColumnName("multicast");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OfflineRefuse).HasColumnName("offline_refuse");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Port).HasColumnName("port");
            entity.Property(e => e.ReaderEncrypt).HasColumnName("reader_encrypt");
            entity.Property(e => e.ReaderNo).HasColumnName("reader_no");
            entity.Property(e => e.ReaderState).HasColumnName("reader_state");
            entity.Property(e => e.Rs485ProtocolType).HasColumnName("rs485_protocol_type");
            entity.Property(e => e.SerialPort).HasColumnName("serial_port");
            entity.Property(e => e.Sn)
                .HasMaxLength(30)
                .HasColumnName("sn");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserLockFun).HasColumnName("user_lock_fun");
            entity.Property(e => e.WgInputfmtId)
                .HasMaxLength(255)
                .HasColumnName("wg_inputfmt_id");
            entity.Property(e => e.WgReversed).HasColumnName("wg_reversed");

            entity.HasOne(d => d.Door).WithMany(p => p.AccReaders)
                .HasForeignKey(d => d.DoorId)
                .HasConstraintName("FK4amwipjfr1whp1qij3eoig8ss");
        });

        modelBuilder.Entity<AccReaderOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_read__3213E83F8CFB1787");

            entity.ToTable("acc_reader_option");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OptionName)
                .HasMaxLength(50)
                .HasColumnName("option_name");
            entity.Property(e => e.OptionType).HasColumnName("option_type");
            entity.Property(e => e.OptionValue)
                .HasMaxLength(150)
                .HasColumnName("option_value");
            entity.Property(e => e.ReaderId)
                .HasMaxLength(50)
                .HasColumnName("reader_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Reader).WithMany(p => p.AccReaderOptions)
                .HasForeignKey(d => d.ReaderId)
                .HasConstraintName("FK2sh3f9pm1s14wfdd2aqkoh4ac");
        });

        modelBuilder.Entity<AccReaderZone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_read__3213E83F7D08147A");

            entity.ToTable("acc_reader_zone");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccReaderId)
                .HasMaxLength(255)
                .HasColumnName("acc_reader_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FromZoneId)
                .HasMaxLength(50)
                .HasColumnName("from_zone_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ToZoneId)
                .HasMaxLength(50)
                .HasColumnName("to_zone_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.FromZone).WithMany(p => p.AccReaderZoneFromZones)
                .HasForeignKey(d => d.FromZoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKrfs9vb2x5nyjpmk65dfqeh7op");

            entity.HasOne(d => d.ToZone).WithMany(p => p.AccReaderZoneToZones)
                .HasForeignKey(d => d.ToZoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKs02bispob94kwicfhs9ujw9vq");
        });

        modelBuilder.Entity<AccTimeseg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_time__3213E83F57F0CBA5");

            entity.ToTable("acc_timeseg");

            entity.HasIndex(e => e.BusinessId, "UK_hfqc9813m08be9g0ux6iysii3").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.FridayEnd1)
                .HasMaxLength(20)
                .HasColumnName("friday_end1");
            entity.Property(e => e.FridayEnd2)
                .HasMaxLength(20)
                .HasColumnName("friday_end2");
            entity.Property(e => e.FridayEnd3)
                .HasMaxLength(20)
                .HasColumnName("friday_end3");
            entity.Property(e => e.FridayStart1)
                .HasMaxLength(20)
                .HasColumnName("friday_start1");
            entity.Property(e => e.FridayStart2)
                .HasMaxLength(20)
                .HasColumnName("friday_start2");
            entity.Property(e => e.FridayStart3)
                .HasMaxLength(20)
                .HasColumnName("friday_start3");
            entity.Property(e => e.Holidaytype1End1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_end1");
            entity.Property(e => e.Holidaytype1End2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_end2");
            entity.Property(e => e.Holidaytype1End3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_end3");
            entity.Property(e => e.Holidaytype1Start1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_start1");
            entity.Property(e => e.Holidaytype1Start2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_start2");
            entity.Property(e => e.Holidaytype1Start3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype1_start3");
            entity.Property(e => e.Holidaytype2End1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_end1");
            entity.Property(e => e.Holidaytype2End2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_end2");
            entity.Property(e => e.Holidaytype2End3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_end3");
            entity.Property(e => e.Holidaytype2Start1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_start1");
            entity.Property(e => e.Holidaytype2Start2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_start2");
            entity.Property(e => e.Holidaytype2Start3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype2_start3");
            entity.Property(e => e.Holidaytype3End1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_end1");
            entity.Property(e => e.Holidaytype3End2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_end2");
            entity.Property(e => e.Holidaytype3End3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_end3");
            entity.Property(e => e.Holidaytype3Start1)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_start1");
            entity.Property(e => e.Holidaytype3Start2)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_start2");
            entity.Property(e => e.Holidaytype3Start3)
                .HasMaxLength(20)
                .HasColumnName("holidaytype3_start3");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.MondayEnd1)
                .HasMaxLength(20)
                .HasColumnName("monday_end1");
            entity.Property(e => e.MondayEnd2)
                .HasMaxLength(20)
                .HasColumnName("monday_end2");
            entity.Property(e => e.MondayEnd3)
                .HasMaxLength(20)
                .HasColumnName("monday_end3");
            entity.Property(e => e.MondayStart1)
                .HasMaxLength(20)
                .HasColumnName("monday_start1");
            entity.Property(e => e.MondayStart2)
                .HasMaxLength(20)
                .HasColumnName("monday_start2");
            entity.Property(e => e.MondayStart3)
                .HasMaxLength(20)
                .HasColumnName("monday_start3");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.SaturdayEnd1)
                .HasMaxLength(20)
                .HasColumnName("saturday_end1");
            entity.Property(e => e.SaturdayEnd2)
                .HasMaxLength(20)
                .HasColumnName("saturday_end2");
            entity.Property(e => e.SaturdayEnd3)
                .HasMaxLength(20)
                .HasColumnName("saturday_end3");
            entity.Property(e => e.SaturdayStart1)
                .HasMaxLength(20)
                .HasColumnName("saturday_start1");
            entity.Property(e => e.SaturdayStart2)
                .HasMaxLength(20)
                .HasColumnName("saturday_start2");
            entity.Property(e => e.SaturdayStart3)
                .HasMaxLength(20)
                .HasColumnName("saturday_start3");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.SundayEnd1)
                .HasMaxLength(20)
                .HasColumnName("sunday_end1");
            entity.Property(e => e.SundayEnd2)
                .HasMaxLength(20)
                .HasColumnName("sunday_end2");
            entity.Property(e => e.SundayEnd3)
                .HasMaxLength(20)
                .HasColumnName("sunday_end3");
            entity.Property(e => e.SundayStart1)
                .HasMaxLength(20)
                .HasColumnName("sunday_start1");
            entity.Property(e => e.SundayStart2)
                .HasMaxLength(20)
                .HasColumnName("sunday_start2");
            entity.Property(e => e.SundayStart3)
                .HasMaxLength(20)
                .HasColumnName("sunday_start3");
            entity.Property(e => e.ThursdayEnd1)
                .HasMaxLength(20)
                .HasColumnName("thursday_end1");
            entity.Property(e => e.ThursdayEnd2)
                .HasMaxLength(20)
                .HasColumnName("thursday_end2");
            entity.Property(e => e.ThursdayEnd3)
                .HasMaxLength(20)
                .HasColumnName("thursday_end3");
            entity.Property(e => e.ThursdayStart1)
                .HasMaxLength(20)
                .HasColumnName("thursday_start1");
            entity.Property(e => e.ThursdayStart2)
                .HasMaxLength(20)
                .HasColumnName("thursday_start2");
            entity.Property(e => e.ThursdayStart3)
                .HasMaxLength(20)
                .HasColumnName("thursday_start3");
            entity.Property(e => e.TuesdayEnd1)
                .HasMaxLength(20)
                .HasColumnName("tuesday_end1");
            entity.Property(e => e.TuesdayEnd2)
                .HasMaxLength(20)
                .HasColumnName("tuesday_end2");
            entity.Property(e => e.TuesdayEnd3)
                .HasMaxLength(20)
                .HasColumnName("tuesday_end3");
            entity.Property(e => e.TuesdayStart1)
                .HasMaxLength(20)
                .HasColumnName("tuesday_start1");
            entity.Property(e => e.TuesdayStart2)
                .HasMaxLength(20)
                .HasColumnName("tuesday_start2");
            entity.Property(e => e.TuesdayStart3)
                .HasMaxLength(20)
                .HasColumnName("tuesday_start3");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WednesdayEnd1)
                .HasMaxLength(20)
                .HasColumnName("wednesday_end1");
            entity.Property(e => e.WednesdayEnd2)
                .HasMaxLength(20)
                .HasColumnName("wednesday_end2");
            entity.Property(e => e.WednesdayEnd3)
                .HasMaxLength(20)
                .HasColumnName("wednesday_end3");
            entity.Property(e => e.WednesdayStart1)
                .HasMaxLength(20)
                .HasColumnName("wednesday_start1");
            entity.Property(e => e.WednesdayStart2)
                .HasMaxLength(20)
                .HasColumnName("wednesday_start2");
            entity.Property(e => e.WednesdayStart3)
                .HasMaxLength(20)
                .HasColumnName("wednesday_start3");
        });

        modelBuilder.Entity<AccTimesegBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_time__3213E83F2AD97907");

            entity.ToTable("acc_timeseg_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AccTopdoorByPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_topd__3213E83F1A67D965");

            entity.ToTable("acc_topdoor_by_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DoorId)
                .HasMaxLength(255)
                .HasColumnName("door_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(255)
                .HasColumnName("person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_tran__3213E83F0CAC8FB4");

            entity.ToTable("acc_transaction");

            entity.HasIndex(e => e.CreateTime, "ACC_TRANSACTION_CRT_IDX");

            entity.HasIndex(e => e.EventTime, "ACC_TRANSACTION_EVT_IDX");

            entity.HasIndex(e => e.UpdateTime, "ACC_TRANSACTION_UPT_IDX");

            entity.HasIndex(e => new { e.EventName, e.EventTime, e.Pin }, "NonClusteredIndex-20250724-145821");

            entity.HasIndex(e => e.UniqueKey, "UK_6b0x8u1iijbubj0jol10j9hp9").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccZone)
                .HasMaxLength(30)
                .HasColumnName("acc_zone");
            entity.Property(e => e.AccZoneCode)
                .HasMaxLength(30)
                .HasColumnName("acc_zone_code");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaName)
                .HasMaxLength(100)
                .HasColumnName("area_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CapturePhotoPath)
                .HasMaxLength(200)
                .HasColumnName("capture_photo_path");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(100)
                .HasColumnName("dept_code");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasColumnName("dept_name");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.DevAlias)
                .HasMaxLength(100)
                .HasColumnName("dev_alias");
            entity.Property(e => e.DevId)
                .HasMaxLength(255)
                .HasColumnName("dev_id");
            entity.Property(e => e.DevSn)
                .HasMaxLength(30)
                .HasColumnName("dev_sn");
            entity.Property(e => e.EventAddr).HasColumnName("event_addr");
            entity.Property(e => e.EventName)
                .HasMaxLength(100)
                .HasColumnName("event_name");
            entity.Property(e => e.EventNo).HasColumnName("event_no");
            entity.Property(e => e.EventPointId)
                .HasMaxLength(255)
                .HasColumnName("event_point_id");
            entity.Property(e => e.EventPointName)
                .HasMaxLength(100)
                .HasColumnName("event_point_name");
            entity.Property(e => e.EventPointType).HasColumnName("event_point_type");
            entity.Property(e => e.EventPriority).HasColumnName("event_priority");
            entity.Property(e => e.EventTime)
                .HasColumnType("datetime")
                .HasColumnName("event_time");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.MaskFlag)
                .HasMaxLength(10)
                .HasColumnName("mask_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.ReaderName)
                .HasMaxLength(100)
                .HasColumnName("reader_name");
            entity.Property(e => e.ReaderState).HasColumnName("reader_state");
            entity.Property(e => e.Temperature)
                .HasMaxLength(50)
                .HasColumnName("temperature");
            entity.Property(e => e.TriggerCond).HasColumnName("trigger_cond");
            entity.Property(e => e.UniqueKey)
                .HasMaxLength(250)
                .HasColumnName("unique_key");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyModeName)
                .HasMaxLength(500)
                .HasColumnName("verify_mode_name");
            entity.Property(e => e.VerifyModeNo).HasColumnName("verify_mode_no");
            entity.Property(e => e.VidLinkageHandle)
                .HasMaxLength(256)
                .HasColumnName("vid_linkage_handle");
        });

        modelBuilder.Entity<AccTriggergroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_trig__3213E83F228FF34C");

            entity.ToTable("acc_triggergroup");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BussinessId).HasColumnName("bussiness_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AccTriggergroupAddr>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_trig__3213E83F9E0B5985");

            entity.ToTable("acc_triggergroup_addr");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Group).WithMany(p => p.AccTriggergroupAddrs)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKamcs6fkfgomsys8ilhnnaarwe");
        });

        modelBuilder.Entity<AccVerifymodeRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_veri__3213E83FF7F461E5");

            entity.ToTable("acc_verifymode_rule");

            entity.HasIndex(e => e.Name, "UK_e6qhn2tjje3dfmm23qjoj84m7").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FridayTime1VsDoor).HasColumnName("friday_time1_vs_door");
            entity.Property(e => e.FridayTime1VsPerson).HasColumnName("friday_time1_vs_person");
            entity.Property(e => e.FridayTime2VsDoor).HasColumnName("friday_time2_vs_door");
            entity.Property(e => e.FridayTime2VsPerson).HasColumnName("friday_time2_vs_person");
            entity.Property(e => e.FridayTime3VsDoor).HasColumnName("friday_time3_vs_door");
            entity.Property(e => e.FridayTime3VsPerson).HasColumnName("friday_time3_vs_person");
            entity.Property(e => e.Holidaytype1Time1VsDoor).HasColumnName("holidaytype1_time1_vs_door");
            entity.Property(e => e.Holidaytype1Time1VsPerson).HasColumnName("holidaytype1_time1_vs_person");
            entity.Property(e => e.Holidaytype1Time2VsDoor).HasColumnName("holidaytype1_time2_vs_door");
            entity.Property(e => e.Holidaytype1Time2VsPerson).HasColumnName("holidaytype1_time2_vs_person");
            entity.Property(e => e.Holidaytype1Time3VsDoor).HasColumnName("holidaytype1_time3_vs_door");
            entity.Property(e => e.Holidaytype1Time3VsPerson).HasColumnName("holidaytype1_time3_vs_person");
            entity.Property(e => e.Holidaytype2Time1VsDoor).HasColumnName("holidaytype2_time1_vs_door");
            entity.Property(e => e.Holidaytype2Time1VsPerson).HasColumnName("holidaytype2_time1_vs_person");
            entity.Property(e => e.Holidaytype2Time2VsDoor).HasColumnName("holidaytype2_time2_vs_door");
            entity.Property(e => e.Holidaytype2Time2VsPerson).HasColumnName("holidaytype2_time2_vs_person");
            entity.Property(e => e.Holidaytype2Time3VsDoor).HasColumnName("holidaytype2_time3_vs_door");
            entity.Property(e => e.Holidaytype2Time3VsPerson).HasColumnName("holidaytype2_time3_vs_person");
            entity.Property(e => e.Holidaytype3Time1VsDoor).HasColumnName("holidaytype3_time1_vs_door");
            entity.Property(e => e.Holidaytype3Time1VsPerson).HasColumnName("holidaytype3_time1_vs_person");
            entity.Property(e => e.Holidaytype3Time2VsDoor).HasColumnName("holidaytype3_time2_vs_door");
            entity.Property(e => e.Holidaytype3Time2VsPerson).HasColumnName("holidaytype3_time2_vs_person");
            entity.Property(e => e.Holidaytype3Time3VsDoor).HasColumnName("holidaytype3_time3_vs_door");
            entity.Property(e => e.Holidaytype3Time3VsPerson).HasColumnName("holidaytype3_time3_vs_person");
            entity.Property(e => e.MondayTime1VsDoor).HasColumnName("monday_time1_vs_door");
            entity.Property(e => e.MondayTime1VsPerson).HasColumnName("monday_time1_vs_person");
            entity.Property(e => e.MondayTime2VsDoor).HasColumnName("monday_time2_vs_door");
            entity.Property(e => e.MondayTime2VsPerson).HasColumnName("monday_time2_vs_person");
            entity.Property(e => e.MondayTime3VsDoor).HasColumnName("monday_time3_vs_door");
            entity.Property(e => e.MondayTime3VsPerson).HasColumnName("monday_time3_vs_person");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.NewVerifyMode).HasColumnName("new_verify_mode");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SaturdayTime1VsDoor).HasColumnName("saturday_time1_vs_door");
            entity.Property(e => e.SaturdayTime1VsPerson).HasColumnName("saturday_time1_vs_person");
            entity.Property(e => e.SaturdayTime2VsDoor).HasColumnName("saturday_time2_vs_door");
            entity.Property(e => e.SaturdayTime2VsPerson).HasColumnName("saturday_time2_vs_person");
            entity.Property(e => e.SaturdayTime3VsDoor).HasColumnName("saturday_time3_vs_door");
            entity.Property(e => e.SaturdayTime3VsPerson).HasColumnName("saturday_time3_vs_person");
            entity.Property(e => e.SundayTime1VsDoor).HasColumnName("sunday_time1_vs_door");
            entity.Property(e => e.SundayTime1VsPerson).HasColumnName("sunday_time1_vs_person");
            entity.Property(e => e.SundayTime2VsDoor).HasColumnName("sunday_time2_vs_door");
            entity.Property(e => e.SundayTime2VsPerson).HasColumnName("sunday_time2_vs_person");
            entity.Property(e => e.SundayTime3VsDoor).HasColumnName("sunday_time3_vs_door");
            entity.Property(e => e.SundayTime3VsPerson).HasColumnName("sunday_time3_vs_person");
            entity.Property(e => e.ThursdayTime1VsDoor).HasColumnName("thursday_time1_vs_door");
            entity.Property(e => e.ThursdayTime1VsPerson).HasColumnName("thursday_time1_vs_person");
            entity.Property(e => e.ThursdayTime2VsDoor).HasColumnName("thursday_time2_vs_door");
            entity.Property(e => e.ThursdayTime2VsPerson).HasColumnName("thursday_time2_vs_person");
            entity.Property(e => e.ThursdayTime3VsDoor).HasColumnName("thursday_time3_vs_door");
            entity.Property(e => e.ThursdayTime3VsPerson).HasColumnName("thursday_time3_vs_person");
            entity.Property(e => e.TimesegId)
                .HasMaxLength(50)
                .HasColumnName("timeseg_id");
            entity.Property(e => e.TuesdayTime1VsDoor).HasColumnName("tuesday_time1_vs_door");
            entity.Property(e => e.TuesdayTime1VsPerson).HasColumnName("tuesday_time1_vs_person");
            entity.Property(e => e.TuesdayTime2VsDoor).HasColumnName("tuesday_time2_vs_door");
            entity.Property(e => e.TuesdayTime2VsPerson).HasColumnName("tuesday_time2_vs_person");
            entity.Property(e => e.TuesdayTime3VsDoor).HasColumnName("tuesday_time3_vs_door");
            entity.Property(e => e.TuesdayTime3VsPerson).HasColumnName("tuesday_time3_vs_person");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WednesdayTime1VsDoor).HasColumnName("wednesday_time1_vs_door");
            entity.Property(e => e.WednesdayTime1VsPerson).HasColumnName("wednesday_time1_vs_person");
            entity.Property(e => e.WednesdayTime2VsDoor).HasColumnName("wednesday_time2_vs_door");
            entity.Property(e => e.WednesdayTime2VsPerson).HasColumnName("wednesday_time2_vs_person");
            entity.Property(e => e.WednesdayTime3VsDoor).HasColumnName("wednesday_time3_vs_door");
            entity.Property(e => e.WednesdayTime3VsPerson).HasColumnName("wednesday_time3_vs_person");

            entity.HasOne(d => d.Timeseg).WithMany(p => p.AccVerifymodeRules)
                .HasForeignKey(d => d.TimesegId)
                .HasConstraintName("FKqnktyyt9infpsdw0p8n1e46mj");
        });

        modelBuilder.Entity<AccZone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_zone__3213E83FBFDC6043");

            entity.ToTable("acc_zone");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Initflag).HasColumnName("initflag");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKo2ywsm3qdtevc4mp8btsrrun3");
        });

        modelBuilder.Entity<AccZonePerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__acc_zone__3213E83F58C91432");

            entity.ToTable("acc_zone_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccZoneId)
                .HasMaxLength(255)
                .HasColumnName("acc_zone_id");
            entity.Property(e => e.AccZoneName)
                .HasMaxLength(30)
                .HasColumnName("acc_zone_name");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(20)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LastAccessReader)
                .HasMaxLength(100)
                .HasColumnName("last_access_reader");
            entity.Property(e => e.LastAccessTime)
                .HasColumnType("datetime")
                .HasColumnName("last_access_time");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersDepartmentId)
                .HasMaxLength(255)
                .HasColumnName("pers_department_id");
            entity.Property(e => e.PersDepartmentName)
                .HasMaxLength(100)
                .HasColumnName("pers_department_name");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ActEvtLog>(entity =>
        {
            entity.HasKey(e => e.LogNr).HasName("PK__ACT_EVT___DE8852D86B071BCF");

            entity.ToTable("ACT_EVT_LOG");

            entity.Property(e => e.LogNr)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("LOG_NR_");
            entity.Property(e => e.Data).HasColumnName("DATA_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.IsProcessed).HasColumnName("IS_PROCESSED_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.LockTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_TIME_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("datetime")
                .HasColumnName("TIME_STAMP_");
            entity.Property(e => e.Type)
                .HasMaxLength(64)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActGeBytearray>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_GE_B__C4971C0F9BACEAD6");

            entity.ToTable("ACT_GE_BYTEARRAY");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Bytes).HasColumnName("BYTES_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(64)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.Generated).HasColumnName("GENERATED_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");

            entity.HasOne(d => d.Deployment).WithMany(p => p.ActGeBytearrays)
                .HasForeignKey(d => d.DeploymentId)
                .HasConstraintName("ACT_FK_BYTEARR_DEPL");
        });

        modelBuilder.Entity<ActGeProperty>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__ACT_GE_P__A7BE44DE095D882E");

            entity.ToTable("ACT_GE_PROPERTY");

            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.Value)
                .HasMaxLength(300)
                .HasColumnName("VALUE_");
        });

        modelBuilder.Entity<ActHiActinst>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_A__C4971C0F32B23A35");

            entity.ToTable("ACT_HI_ACTINST");

            entity.HasIndex(e => e.EndTime, "ACT_IDX_HI_ACT_INST_END");

            entity.HasIndex(e => new { e.ExecutionId, e.ActId }, "ACT_IDX_HI_ACT_INST_EXEC");

            entity.HasIndex(e => new { e.ProcInstId, e.ActId }, "ACT_IDX_HI_ACT_INST_PROCINST");

            entity.HasIndex(e => e.StartTime, "ACT_IDX_HI_ACT_INST_START");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ActId)
                .HasMaxLength(255)
                .HasColumnName("ACT_ID_");
            entity.Property(e => e.ActName)
                .HasMaxLength(255)
                .HasColumnName("ACT_NAME_");
            entity.Property(e => e.ActType)
                .HasMaxLength(255)
                .HasColumnName("ACT_TYPE_");
            entity.Property(e => e.Assignee)
                .HasMaxLength(255)
                .HasColumnName("ASSIGNEE_");
            entity.Property(e => e.CallProcInstId)
                .HasMaxLength(64)
                .HasColumnName("CALL_PROC_INST_ID_");
            entity.Property(e => e.DeleteReason)
                .HasMaxLength(4000)
                .HasColumnName("DELETE_REASON_");
            entity.Property(e => e.Duration)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("DURATION_");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("END_TIME_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("START_TIME_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.TransactionOrder).HasColumnName("TRANSACTION_ORDER_");
        });

        modelBuilder.Entity<ActHiAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_A__C4971C0F160221CA");

            entity.ToTable("ACT_HI_ATTACHMENT");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ContentId)
                .HasMaxLength(64)
                .HasColumnName("CONTENT_ID_");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("TIME_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
            entity.Property(e => e.Url)
                .HasMaxLength(4000)
                .HasColumnName("URL_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActHiComment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_C__C4971C0F093E09AC");

            entity.ToTable("ACT_HI_COMMENT");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Action)
                .HasMaxLength(255)
                .HasColumnName("ACTION_");
            entity.Property(e => e.FullMsg).HasColumnName("FULL_MSG_");
            entity.Property(e => e.Message)
                .HasMaxLength(4000)
                .HasColumnName("MESSAGE_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("TIME_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActHiDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_D__C4971C0FA0FB548C");

            entity.ToTable("ACT_HI_DETAIL");

            entity.HasIndex(e => e.ActInstId, "ACT_IDX_HI_DETAIL_ACT_INST");

            entity.HasIndex(e => e.Name, "ACT_IDX_HI_DETAIL_NAME");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_HI_DETAIL_PROC_INST");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_HI_DETAIL_TASK_ID");

            entity.HasIndex(e => e.Time, "ACT_IDX_HI_DETAIL_TIME");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ActInstId)
                .HasMaxLength(64)
                .HasColumnName("ACT_INST_ID_");
            entity.Property(e => e.BytearrayId)
                .HasMaxLength(64)
                .HasColumnName("BYTEARRAY_ID_");
            entity.Property(e => e.Double).HasColumnName("DOUBLE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.Long)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("LONG_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Text)
                .HasMaxLength(4000)
                .HasColumnName("TEXT_");
            entity.Property(e => e.Text2)
                .HasMaxLength(4000)
                .HasColumnName("TEXT2_");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("TIME_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
            entity.Property(e => e.VarType)
                .HasMaxLength(255)
                .HasColumnName("VAR_TYPE_");
        });

        modelBuilder.Entity<ActHiEntitylink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_E__C4971C0F6EA3E307");

            entity.ToTable("ACT_HI_ENTITYLINK");

            entity.HasIndex(e => new { e.RefScopeId, e.RefScopeType, e.LinkType }, "ACT_IDX_HI_ENT_LNK_REF_SCOPE");

            entity.HasIndex(e => new { e.RootScopeId, e.RootScopeType, e.LinkType }, "ACT_IDX_HI_ENT_LNK_ROOT_SCOPE");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType, e.LinkType }, "ACT_IDX_HI_ENT_LNK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType, e.LinkType }, "ACT_IDX_HI_ENT_LNK_SCOPE_DEF");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.HierarchyType)
                .HasMaxLength(255)
                .HasColumnName("HIERARCHY_TYPE_");
            entity.Property(e => e.LinkType)
                .HasMaxLength(255)
                .HasColumnName("LINK_TYPE_");
            entity.Property(e => e.ParentElementId)
                .HasMaxLength(255)
                .HasColumnName("PARENT_ELEMENT_ID_");
            entity.Property(e => e.RefScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_DEFINITION_ID_");
            entity.Property(e => e.RefScopeId)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_ID_");
            entity.Property(e => e.RefScopeType)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_TYPE_");
            entity.Property(e => e.RootScopeId)
                .HasMaxLength(255)
                .HasColumnName("ROOT_SCOPE_ID_");
            entity.Property(e => e.RootScopeType)
                .HasMaxLength(255)
                .HasColumnName("ROOT_SCOPE_TYPE_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
        });

        modelBuilder.Entity<ActHiIdentitylink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_I__C4971C0FC1B97F20");

            entity.ToTable("ACT_HI_IDENTITYLINK");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_HI_IDENT_LNK_PROCINST");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_HI_IDENT_LNK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_HI_IDENT_LNK_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_HI_IDENT_LNK_SUB_SCOPE");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_HI_IDENT_LNK_TASK");

            entity.HasIndex(e => e.UserId, "ACT_IDX_HI_IDENT_LNK_USER");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.GroupId)
                .HasMaxLength(255)
                .HasColumnName("GROUP_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActHiProcinst>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_P__C4971C0F36959918");

            entity.ToTable("ACT_HI_PROCINST");

            entity.HasIndex(e => e.EndTime, "ACT_IDX_HI_PRO_INST_END");

            entity.HasIndex(e => e.BusinessKey, "ACT_IDX_HI_PRO_I_BUSKEY");

            entity.HasIndex(e => e.ProcInstId, "UQ__ACT_HI_P__C03415722D5E6EDA").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(255)
                .HasColumnName("BUSINESS_KEY_");
            entity.Property(e => e.BusinessStatus)
                .HasMaxLength(255)
                .HasColumnName("BUSINESS_STATUS_");
            entity.Property(e => e.CallbackId)
                .HasMaxLength(255)
                .HasColumnName("CALLBACK_ID_");
            entity.Property(e => e.CallbackType)
                .HasMaxLength(255)
                .HasColumnName("CALLBACK_TYPE_");
            entity.Property(e => e.DeleteReason)
                .HasMaxLength(4000)
                .HasColumnName("DELETE_REASON_");
            entity.Property(e => e.Duration)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("DURATION_");
            entity.Property(e => e.EndActId)
                .HasMaxLength(255)
                .HasColumnName("END_ACT_ID_");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("END_TIME_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.PropagatedStageInstId)
                .HasMaxLength(255)
                .HasColumnName("PROPAGATED_STAGE_INST_ID_");
            entity.Property(e => e.ReferenceId)
                .HasMaxLength(255)
                .HasColumnName("REFERENCE_ID_");
            entity.Property(e => e.ReferenceType)
                .HasMaxLength(255)
                .HasColumnName("REFERENCE_TYPE_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.StartActId)
                .HasMaxLength(255)
                .HasColumnName("START_ACT_ID_");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("START_TIME_");
            entity.Property(e => e.StartUserId)
                .HasMaxLength(255)
                .HasColumnName("START_USER_ID_");
            entity.Property(e => e.SuperProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("SUPER_PROCESS_INSTANCE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
        });

        modelBuilder.Entity<ActHiTaskinst>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_T__C4971C0FA3F8B343");

            entity.ToTable("ACT_HI_TASKINST");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_HI_TASK_INST_PROCINST");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_HI_TASK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_HI_TASK_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_HI_TASK_SUB_SCOPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Assignee)
                .HasMaxLength(255)
                .HasColumnName("ASSIGNEE_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.ClaimTime)
                .HasColumnType("datetime")
                .HasColumnName("CLAIM_TIME_");
            entity.Property(e => e.DeleteReason)
                .HasMaxLength(4000)
                .HasColumnName("DELETE_REASON_");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.DueDate)
                .HasColumnType("datetime")
                .HasColumnName("DUE_DATE_");
            entity.Property(e => e.Duration)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("DURATION_");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("END_TIME_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.FormKey)
                .HasMaxLength(255)
                .HasColumnName("FORM_KEY_");
            entity.Property(e => e.LastUpdatedTime).HasColumnName("LAST_UPDATED_TIME_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Owner)
                .HasMaxLength(255)
                .HasColumnName("OWNER_");
            entity.Property(e => e.ParentTaskId)
                .HasMaxLength(64)
                .HasColumnName("PARENT_TASK_ID_");
            entity.Property(e => e.Priority).HasColumnName("PRIORITY_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.PropagatedStageInstId)
                .HasMaxLength(255)
                .HasColumnName("PROPAGATED_STAGE_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("START_TIME_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskDefId)
                .HasMaxLength(64)
                .HasColumnName("TASK_DEF_ID_");
            entity.Property(e => e.TaskDefKey)
                .HasMaxLength(255)
                .HasColumnName("TASK_DEF_KEY_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
        });

        modelBuilder.Entity<ActHiTskLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_T__C4971C0FE070159F");

            entity.ToTable("ACT_HI_TSK_LOG");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("ID_");
            entity.Property(e => e.Data)
                .HasMaxLength(4000)
                .HasColumnName("DATA_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("datetime")
                .HasColumnName("TIME_STAMP_");
            entity.Property(e => e.Type)
                .HasMaxLength(64)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActHiVarinst>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_HI_V__C4971C0F9ED04D40");

            entity.ToTable("ACT_HI_VARINST");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_HI_PROCVAR_EXE");

            entity.HasIndex(e => new { e.Name, e.VarType }, "ACT_IDX_HI_PROCVAR_NAME_TYPE");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_HI_PROCVAR_PROC_INST");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_HI_PROCVAR_TASK_ID");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_HI_VAR_SCOPE_ID_TYPE");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_HI_VAR_SUB_ID_TYPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.BytearrayId)
                .HasMaxLength(64)
                .HasColumnName("BYTEARRAY_ID_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.Double).HasColumnName("DOUBLE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.LastUpdatedTime).HasColumnName("LAST_UPDATED_TIME_");
            entity.Property(e => e.Long)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("LONG_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Text)
                .HasMaxLength(4000)
                .HasColumnName("TEXT_");
            entity.Property(e => e.Text2)
                .HasMaxLength(4000)
                .HasColumnName("TEXT2_");
            entity.Property(e => e.VarType)
                .HasMaxLength(100)
                .HasColumnName("VAR_TYPE_");
        });

        modelBuilder.Entity<ActIdBytearray>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_B__C4971C0F618330C8");

            entity.ToTable("ACT_ID_BYTEARRAY");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Bytes).HasColumnName("BYTES_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
        });

        modelBuilder.Entity<ActIdGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_G__C4971C0FBED30AD2");

            entity.ToTable("ACT_ID_GROUP");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
        });

        modelBuilder.Entity<ActIdInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_I__C4971C0F8E5E71C8");

            entity.ToTable("ACT_ID_INFO");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY_");
            entity.Property(e => e.ParentId)
                .HasMaxLength(255)
                .HasColumnName("PARENT_ID_");
            entity.Property(e => e.Password).HasColumnName("PASSWORD_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.Type)
                .HasMaxLength(64)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(64)
                .HasColumnName("USER_ID_");
            entity.Property(e => e.Value)
                .HasMaxLength(255)
                .HasColumnName("VALUE_");
        });

        modelBuilder.Entity<ActIdPriv>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_P__C4971C0FCAA29E67");

            entity.ToTable("ACT_ID_PRIV");

            entity.HasIndex(e => e.Name, "ACT_UNIQ_PRIV_NAME").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
        });

        modelBuilder.Entity<ActIdPrivMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_P__C4971C0F82B30F6E");

            entity.ToTable("ACT_ID_PRIV_MAPPING");

            entity.HasIndex(e => e.GroupId, "ACT_IDX_PRIV_GROUP");

            entity.HasIndex(e => e.UserId, "ACT_IDX_PRIV_USER");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.GroupId)
                .HasMaxLength(255)
                .HasColumnName("GROUP_ID_");
            entity.Property(e => e.PrivId)
                .HasMaxLength(64)
                .HasColumnName("PRIV_ID_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");

            entity.HasOne(d => d.Priv).WithMany(p => p.ActIdPrivMappings)
                .HasForeignKey(d => d.PrivId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACT_FK_PRIV_MAPPING");
        });

        modelBuilder.Entity<ActIdProperty>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__ACT_ID_P__A7BE44DE25F303A6");

            entity.ToTable("ACT_ID_PROPERTY");

            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.Value)
                .HasMaxLength(300)
                .HasColumnName("VALUE_");
        });

        modelBuilder.Entity<ActIdToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_T__C4971C0FB7DA7B9D");

            entity.ToTable("ACT_ID_TOKEN");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(255)
                .HasColumnName("IP_ADDRESS_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.TokenData)
                .HasMaxLength(2000)
                .HasColumnName("TOKEN_DATA_");
            entity.Property(e => e.TokenDate)
                .HasColumnType("datetime")
                .HasColumnName("TOKEN_DATE_");
            entity.Property(e => e.TokenValue)
                .HasMaxLength(255)
                .HasColumnName("TOKEN_VALUE_");
            entity.Property(e => e.UserAgent)
                .HasMaxLength(255)
                .HasColumnName("USER_AGENT_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");
        });

        modelBuilder.Entity<ActIdUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_ID_U__C4971C0F70643071");

            entity.ToTable("ACT_ID_USER");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(255)
                .HasColumnName("DISPLAY_NAME_");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("EMAIL_");
            entity.Property(e => e.First)
                .HasMaxLength(255)
                .HasColumnName("FIRST_");
            entity.Property(e => e.Last)
                .HasMaxLength(255)
                .HasColumnName("LAST_");
            entity.Property(e => e.PictureId)
                .HasMaxLength(64)
                .HasColumnName("PICTURE_ID_");
            entity.Property(e => e.Pwd)
                .HasMaxLength(255)
                .HasColumnName("PWD_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");

            entity.HasMany(d => d.Groups).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "ActIdMembership",
                    r => r.HasOne<ActIdGroup>().WithMany()
                        .HasForeignKey("GroupId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("ACT_FK_MEMB_GROUP"),
                    l => l.HasOne<ActIdUser>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("ACT_FK_MEMB_USER"),
                    j =>
                    {
                        j.HasKey("UserId", "GroupId").HasName("PK__ACT_ID_M__C2371B0F93EB41D9");
                        j.ToTable("ACT_ID_MEMBERSHIP");
                        j.IndexerProperty<string>("UserId")
                            .HasMaxLength(64)
                            .HasColumnName("USER_ID_");
                        j.IndexerProperty<string>("GroupId")
                            .HasMaxLength(64)
                            .HasColumnName("GROUP_ID_");
                    });
        });

        modelBuilder.Entity<ActProcdefInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_PROC__C4971C0F7225BCB1");

            entity.ToTable("ACT_PROCDEF_INFO");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_INFO_PROCDEF");

            entity.HasIndex(e => e.ProcDefId, "ACT_UNIQ_INFO_PROCDEF").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.InfoJsonId)
                .HasMaxLength(64)
                .HasColumnName("INFO_JSON_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");

            entity.HasOne(d => d.InfoJson).WithMany(p => p.ActProcdefInfos)
                .HasForeignKey(d => d.InfoJsonId)
                .HasConstraintName("ACT_FK_INFO_JSON_BA");

            entity.HasOne(d => d.ProcDef).WithOne(p => p.ActProcdefInfo)
                .HasForeignKey<ActProcdefInfo>(d => d.ProcDefId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACT_FK_INFO_PROCDEF");
        });

        modelBuilder.Entity<ActReDeployment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RE_D__C4971C0F4FF92BB2");

            entity.ToTable("ACT_RE_DEPLOYMENT");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.DeployTime)
                .HasColumnType("datetime")
                .HasColumnName("DEPLOY_TIME_");
            entity.Property(e => e.DerivedFrom)
                .HasMaxLength(64)
                .HasColumnName("DERIVED_FROM_");
            entity.Property(e => e.DerivedFromRoot)
                .HasMaxLength(64)
                .HasColumnName("DERIVED_FROM_ROOT_");
            entity.Property(e => e.EngineVersion)
                .HasMaxLength(255)
                .HasColumnName("ENGINE_VERSION_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ParentDeploymentId)
                .HasMaxLength(255)
                .HasColumnName("PARENT_DEPLOYMENT_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
        });

        modelBuilder.Entity<ActReModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RE_M__C4971C0F3FBA3B5F");

            entity.ToTable("ACT_RE_MODEL");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(64)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.EditorSourceExtraValueId)
                .HasMaxLength(64)
                .HasColumnName("EDITOR_SOURCE_EXTRA_VALUE_ID_");
            entity.Property(e => e.EditorSourceValueId)
                .HasMaxLength(64)
                .HasColumnName("EDITOR_SOURCE_VALUE_ID_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY_");
            entity.Property(e => e.LastUpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("LAST_UPDATE_TIME_");
            entity.Property(e => e.MetaInfo)
                .HasMaxLength(4000)
                .HasColumnName("META_INFO_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Version).HasColumnName("VERSION_");

            entity.HasOne(d => d.Deployment).WithMany(p => p.ActReModels)
                .HasForeignKey(d => d.DeploymentId)
                .HasConstraintName("ACT_FK_MODEL_DEPLOYMENT");

            entity.HasOne(d => d.EditorSourceExtraValue).WithMany(p => p.ActReModelEditorSourceExtraValues)
                .HasForeignKey(d => d.EditorSourceExtraValueId)
                .HasConstraintName("ACT_FK_MODEL_SOURCE_EXTRA");

            entity.HasOne(d => d.EditorSourceValue).WithMany(p => p.ActReModelEditorSourceValues)
                .HasForeignKey(d => d.EditorSourceValueId)
                .HasConstraintName("ACT_FK_MODEL_SOURCE");
        });

        modelBuilder.Entity<ActReProcdef>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RE_P__C4971C0FCA82B2D5");

            entity.ToTable("ACT_RE_PROCDEF");

            entity.HasIndex(e => new { e.Key, e.Version, e.DerivedVersion, e.TenantId }, "ACT_UNIQ_PROCDEF").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(64)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.DerivedFrom)
                .HasMaxLength(64)
                .HasColumnName("DERIVED_FROM_");
            entity.Property(e => e.DerivedFromRoot)
                .HasMaxLength(64)
                .HasColumnName("DERIVED_FROM_ROOT_");
            entity.Property(e => e.DerivedVersion).HasColumnName("DERIVED_VERSION_");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.DgrmResourceName)
                .HasMaxLength(4000)
                .HasColumnName("DGRM_RESOURCE_NAME_");
            entity.Property(e => e.EngineVersion)
                .HasMaxLength(255)
                .HasColumnName("ENGINE_VERSION_");
            entity.Property(e => e.HasGraphicalNotation).HasColumnName("HAS_GRAPHICAL_NOTATION_");
            entity.Property(e => e.HasStartFormKey).HasColumnName("HAS_START_FORM_KEY_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .HasColumnName("KEY_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ResourceName)
                .HasMaxLength(4000)
                .HasColumnName("RESOURCE_NAME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.SuspensionState).HasColumnName("SUSPENSION_STATE_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Version).HasColumnName("VERSION_");
        });

        modelBuilder.Entity<ActRuActinst>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_A__C4971C0F3AF4AF8A");

            entity.ToTable("ACT_RU_ACTINST");

            entity.HasIndex(e => e.EndTime, "ACT_IDX_RU_ACTI_END");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_RU_ACTI_EXEC");

            entity.HasIndex(e => new { e.ExecutionId, e.ActId }, "ACT_IDX_RU_ACTI_EXEC_ACT");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_RU_ACTI_PROC");

            entity.HasIndex(e => new { e.ProcInstId, e.ActId }, "ACT_IDX_RU_ACTI_PROC_ACT");

            entity.HasIndex(e => e.StartTime, "ACT_IDX_RU_ACTI_START");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_RU_ACTI_TASK");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ActId)
                .HasMaxLength(255)
                .HasColumnName("ACT_ID_");
            entity.Property(e => e.ActName)
                .HasMaxLength(255)
                .HasColumnName("ACT_NAME_");
            entity.Property(e => e.ActType)
                .HasMaxLength(255)
                .HasColumnName("ACT_TYPE_");
            entity.Property(e => e.Assignee)
                .HasMaxLength(255)
                .HasColumnName("ASSIGNEE_");
            entity.Property(e => e.CallProcInstId)
                .HasMaxLength(64)
                .HasColumnName("CALL_PROC_INST_ID_");
            entity.Property(e => e.DeleteReason)
                .HasMaxLength(4000)
                .HasColumnName("DELETE_REASON_");
            entity.Property(e => e.Duration)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("DURATION_");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("END_TIME_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("START_TIME_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.TransactionOrder).HasColumnName("TRANSACTION_ORDER_");
        });

        modelBuilder.Entity<ActRuDeadletterJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_D__C4971C0FC0158F86");

            entity.ToTable("ACT_RU_DEADLETTER_JOB");

            entity.HasIndex(e => e.CorrelationId, "ACT_IDX_DEADLETTER_JOB_CORRELATION_ID");

            entity.HasIndex(e => e.CustomValuesId, "ACT_IDX_DEADLETTER_JOB_CUSTOM_VALUES_ID");

            entity.HasIndex(e => e.ExceptionStackId, "ACT_IDX_DEADLETTER_JOB_EXCEPTION_STACK_ID");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_DEADLETTER_JOB_EXECUTION_ID");

            entity.HasIndex(e => e.ProcessInstanceId, "ACT_IDX_DEADLETTER_JOB_PROCESS_INSTANCE_ID");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_DEADLETTER_JOB_PROC_DEF_ID");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_DJOB_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_DJOB_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_DJOB_SUB_SCOPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CorrelationId)
                .HasMaxLength(255)
                .HasColumnName("CORRELATION_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE_");
            entity.Property(e => e.ElementId)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_ID_");
            entity.Property(e => e.ElementName)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_NAME_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.Exclusive).HasColumnName("EXCLUSIVE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("PROCESS_INSTANCE_ID_");
            entity.Property(e => e.Repeat)
                .HasMaxLength(255)
                .HasColumnName("REPEAT_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.CustomValues).WithMany(p => p.ActRuDeadletterJobCustomValues)
                .HasForeignKey(d => d.CustomValuesId)
                .HasConstraintName("ACT_FK_DEADLETTER_JOB_CUSTOM_VALUES");

            entity.HasOne(d => d.ExceptionStack).WithMany(p => p.ActRuDeadletterJobExceptionStacks)
                .HasForeignKey(d => d.ExceptionStackId)
                .HasConstraintName("ACT_FK_DEADLETTER_JOB_EXCEPTION");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuDeadletterJobExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_DEADLETTER_JOB_EXECUTION");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuDeadletterJobs)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_DEADLETTER_JOB_PROC_DEF");

            entity.HasOne(d => d.ProcessInstance).WithMany(p => p.ActRuDeadletterJobProcessInstances)
                .HasForeignKey(d => d.ProcessInstanceId)
                .HasConstraintName("ACT_FK_DEADLETTER_JOB_PROCESS_INSTANCE");
        });

        modelBuilder.Entity<ActRuEntitylink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_E__C4971C0FC7D944AC");

            entity.ToTable("ACT_RU_ENTITYLINK");

            entity.HasIndex(e => new { e.RefScopeId, e.RefScopeType, e.LinkType }, "ACT_IDX_ENT_LNK_REF_SCOPE");

            entity.HasIndex(e => new { e.RootScopeId, e.RootScopeType, e.LinkType }, "ACT_IDX_ENT_LNK_ROOT_SCOPE");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType, e.LinkType }, "ACT_IDX_ENT_LNK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType, e.LinkType }, "ACT_IDX_ENT_LNK_SCOPE_DEF");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.HierarchyType)
                .HasMaxLength(255)
                .HasColumnName("HIERARCHY_TYPE_");
            entity.Property(e => e.LinkType)
                .HasMaxLength(255)
                .HasColumnName("LINK_TYPE_");
            entity.Property(e => e.ParentElementId)
                .HasMaxLength(255)
                .HasColumnName("PARENT_ELEMENT_ID_");
            entity.Property(e => e.RefScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_DEFINITION_ID_");
            entity.Property(e => e.RefScopeId)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_ID_");
            entity.Property(e => e.RefScopeType)
                .HasMaxLength(255)
                .HasColumnName("REF_SCOPE_TYPE_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.RootScopeId)
                .HasMaxLength(255)
                .HasColumnName("ROOT_SCOPE_ID_");
            entity.Property(e => e.RootScopeType)
                .HasMaxLength(255)
                .HasColumnName("ROOT_SCOPE_TYPE_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
        });

        modelBuilder.Entity<ActRuEventSubscr>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_E__C4971C0F8151B5F8");

            entity.ToTable("ACT_RU_EVENT_SUBSCR");

            entity.HasIndex(e => e.Configuration, "ACT_IDX_EVENT_SUBSCR_CONFIG_");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_EVENT_SUBSCR_EXEC_ID");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ActivityId)
                .HasMaxLength(64)
                .HasColumnName("ACTIVITY_ID_");
            entity.Property(e => e.Configuration)
                .HasMaxLength(255)
                .HasColumnName("CONFIGURATION_");
            entity.Property(e => e.Created)
                .HasColumnType("datetime")
                .HasColumnName("CREATED_");
            entity.Property(e => e.EventName)
                .HasMaxLength(255)
                .HasColumnName("EVENT_NAME_");
            entity.Property(e => e.EventType)
                .HasMaxLength(255)
                .HasColumnName("EVENT_TYPE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(64)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(64)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(64)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(64)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuEventSubscrs)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_EVENT_EXEC");
        });

        modelBuilder.Entity<ActRuExecution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_E__C4971C0F5EA3854A");

            entity.ToTable("ACT_RU_EXECUTION");

            entity.HasIndex(e => new { e.Id, e.Rev }, "ACT_IDX_EXECUTION_IDANDREV");

            entity.HasIndex(e => e.ParentId, "ACT_IDX_EXECUTION_PARENT");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_EXECUTION_PROC");

            entity.HasIndex(e => e.SuperExec, "ACT_IDX_EXECUTION_SUPER");

            entity.HasIndex(e => e.BusinessKey, "ACT_IDX_EXEC_BUSKEY");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_EXEC_PROC_INST_ID");

            entity.HasIndex(e => e.ReferenceId, "ACT_IDX_EXEC_REF_ID_");

            entity.HasIndex(e => e.RootProcInstId, "ACT_IDX_EXEC_ROOT");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.ActId)
                .HasMaxLength(255)
                .HasColumnName("ACT_ID_");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(255)
                .HasColumnName("BUSINESS_KEY_");
            entity.Property(e => e.BusinessStatus)
                .HasMaxLength(255)
                .HasColumnName("BUSINESS_STATUS_");
            entity.Property(e => e.CachedEntState).HasColumnName("CACHED_ENT_STATE_");
            entity.Property(e => e.CallbackId)
                .HasMaxLength(255)
                .HasColumnName("CALLBACK_ID_");
            entity.Property(e => e.CallbackType)
                .HasMaxLength(255)
                .HasColumnName("CALLBACK_TYPE_");
            entity.Property(e => e.DeadletterJobCount).HasColumnName("DEADLETTER_JOB_COUNT_");
            entity.Property(e => e.EvtSubscrCount).HasColumnName("EVT_SUBSCR_COUNT_");
            entity.Property(e => e.ExternalWorkerJobCount).HasColumnName("EXTERNAL_WORKER_JOB_COUNT_");
            entity.Property(e => e.IdLinkCount).HasColumnName("ID_LINK_COUNT_");
            entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE_");
            entity.Property(e => e.IsConcurrent).HasColumnName("IS_CONCURRENT_");
            entity.Property(e => e.IsCountEnabled).HasColumnName("IS_COUNT_ENABLED_");
            entity.Property(e => e.IsEventScope).HasColumnName("IS_EVENT_SCOPE_");
            entity.Property(e => e.IsMiRoot).HasColumnName("IS_MI_ROOT_");
            entity.Property(e => e.IsScope).HasColumnName("IS_SCOPE_");
            entity.Property(e => e.JobCount).HasColumnName("JOB_COUNT_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.LockTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_TIME_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ParentId)
                .HasMaxLength(64)
                .HasColumnName("PARENT_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.PropagatedStageInstId)
                .HasMaxLength(255)
                .HasColumnName("PROPAGATED_STAGE_INST_ID_");
            entity.Property(e => e.ReferenceId)
                .HasMaxLength(255)
                .HasColumnName("REFERENCE_ID_");
            entity.Property(e => e.ReferenceType)
                .HasMaxLength(255)
                .HasColumnName("REFERENCE_TYPE_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.RootProcInstId)
                .HasMaxLength(64)
                .HasColumnName("ROOT_PROC_INST_ID_");
            entity.Property(e => e.StartActId)
                .HasMaxLength(255)
                .HasColumnName("START_ACT_ID_");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("START_TIME_");
            entity.Property(e => e.StartUserId)
                .HasMaxLength(255)
                .HasColumnName("START_USER_ID_");
            entity.Property(e => e.SuperExec)
                .HasMaxLength(64)
                .HasColumnName("SUPER_EXEC_");
            entity.Property(e => e.SuspJobCount).HasColumnName("SUSP_JOB_COUNT_");
            entity.Property(e => e.SuspensionState).HasColumnName("SUSPENSION_STATE_");
            entity.Property(e => e.TaskCount).HasColumnName("TASK_COUNT_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.TimerJobCount).HasColumnName("TIMER_JOB_COUNT_");
            entity.Property(e => e.VarCount).HasColumnName("VAR_COUNT_");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("ACT_FK_EXE_PARENT");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuExecutions)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_EXE_PROCDEF");

            entity.HasOne(d => d.SuperExecNavigation).WithMany(p => p.InverseSuperExecNavigation)
                .HasForeignKey(d => d.SuperExec)
                .HasConstraintName("ACT_FK_EXE_SUPER");
        });

        modelBuilder.Entity<ActRuExternalJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_E__C4971C0F11499938");

            entity.ToTable("ACT_RU_EXTERNAL_JOB");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_EJOB_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_EJOB_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_EJOB_SUB_SCOPE");

            entity.HasIndex(e => e.CorrelationId, "ACT_IDX_EXTERNAL_JOB_CORRELATION_ID");

            entity.HasIndex(e => e.CustomValuesId, "ACT_IDX_EXTERNAL_JOB_CUSTOM_VALUES_ID");

            entity.HasIndex(e => e.ExceptionStackId, "ACT_IDX_EXTERNAL_JOB_EXCEPTION_STACK_ID");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CorrelationId)
                .HasMaxLength(255)
                .HasColumnName("CORRELATION_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE_");
            entity.Property(e => e.ElementId)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_ID_");
            entity.Property(e => e.ElementName)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_NAME_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.Exclusive).HasColumnName("EXCLUSIVE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.LockExpTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_EXP_TIME_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("PROCESS_INSTANCE_ID_");
            entity.Property(e => e.Repeat)
                .HasMaxLength(255)
                .HasColumnName("REPEAT_");
            entity.Property(e => e.Retries).HasColumnName("RETRIES_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.CustomValues).WithMany(p => p.ActRuExternalJobCustomValues)
                .HasForeignKey(d => d.CustomValuesId)
                .HasConstraintName("ACT_FK_EXTERNAL_JOB_CUSTOM_VALUES");

            entity.HasOne(d => d.ExceptionStack).WithMany(p => p.ActRuExternalJobExceptionStacks)
                .HasForeignKey(d => d.ExceptionStackId)
                .HasConstraintName("ACT_FK_EXTERNAL_JOB_EXCEPTION");
        });

        modelBuilder.Entity<ActRuHistoryJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_H__C4971C0FCDEF355C");

            entity.ToTable("ACT_RU_HISTORY_JOB");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.AdvHandlerCfgId)
                .HasMaxLength(64)
                .HasColumnName("ADV_HANDLER_CFG_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.LockExpTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_EXP_TIME_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.Retries).HasColumnName("RETRIES_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
        });

        modelBuilder.Entity<ActRuIdentitylink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_I__C4971C0F38909279");

            entity.ToTable("ACT_RU_IDENTITYLINK");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_ATHRZ_PROCEDEF");

            entity.HasIndex(e => e.GroupId, "ACT_IDX_IDENT_LNK_GROUP");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_IDENT_LNK_PROCINST");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_IDENT_LNK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_IDENT_LNK_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_IDENT_LNK_SUB_SCOPE");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_IDENT_LNK_TASK");

            entity.HasIndex(e => e.UserId, "ACT_IDX_IDENT_LNK_USER");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.GroupId)
                .HasMaxLength(255)
                .HasColumnName("GROUP_ID_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");
            entity.Property(e => e.UserId)
                .HasMaxLength(255)
                .HasColumnName("USER_ID_");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuIdentitylinks)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_ATHRZ_PROCEDEF");

            entity.HasOne(d => d.ProcInst).WithMany(p => p.ActRuIdentitylinks)
                .HasForeignKey(d => d.ProcInstId)
                .HasConstraintName("ACT_FK_IDL_PROCINST");

            entity.HasOne(d => d.Task).WithMany(p => p.ActRuIdentitylinks)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("ACT_FK_TSKASS_TASK");
        });

        modelBuilder.Entity<ActRuJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_J__C4971C0FBB2E55DE");

            entity.ToTable("ACT_RU_JOB");

            entity.HasIndex(e => e.CorrelationId, "ACT_IDX_JOB_CORRELATION_ID");

            entity.HasIndex(e => e.CustomValuesId, "ACT_IDX_JOB_CUSTOM_VALUES_ID");

            entity.HasIndex(e => e.ExceptionStackId, "ACT_IDX_JOB_EXCEPTION_STACK_ID");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_JOB_EXECUTION_ID");

            entity.HasIndex(e => e.ProcessInstanceId, "ACT_IDX_JOB_PROCESS_INSTANCE_ID");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_JOB_PROC_DEF_ID");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_JOB_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_JOB_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_JOB_SUB_SCOPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CorrelationId)
                .HasMaxLength(255)
                .HasColumnName("CORRELATION_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE_");
            entity.Property(e => e.ElementId)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_ID_");
            entity.Property(e => e.ElementName)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_NAME_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.Exclusive).HasColumnName("EXCLUSIVE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.LockExpTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_EXP_TIME_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("PROCESS_INSTANCE_ID_");
            entity.Property(e => e.Repeat)
                .HasMaxLength(255)
                .HasColumnName("REPEAT_");
            entity.Property(e => e.Retries).HasColumnName("RETRIES_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.CustomValues).WithMany(p => p.ActRuJobCustomValues)
                .HasForeignKey(d => d.CustomValuesId)
                .HasConstraintName("ACT_FK_JOB_CUSTOM_VALUES");

            entity.HasOne(d => d.ExceptionStack).WithMany(p => p.ActRuJobExceptionStacks)
                .HasForeignKey(d => d.ExceptionStackId)
                .HasConstraintName("ACT_FK_JOB_EXCEPTION");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuJobExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_JOB_EXECUTION");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuJobs)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_JOB_PROC_DEF");

            entity.HasOne(d => d.ProcessInstance).WithMany(p => p.ActRuJobProcessInstances)
                .HasForeignKey(d => d.ProcessInstanceId)
                .HasConstraintName("ACT_FK_JOB_PROCESS_INSTANCE");
        });

        modelBuilder.Entity<ActRuSuspendedJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_S__C4971C0F71B9BAF3");

            entity.ToTable("ACT_RU_SUSPENDED_JOB");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_SJOB_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_SJOB_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_SJOB_SUB_SCOPE");

            entity.HasIndex(e => e.CorrelationId, "ACT_IDX_SUSPENDED_JOB_CORRELATION_ID");

            entity.HasIndex(e => e.CustomValuesId, "ACT_IDX_SUSPENDED_JOB_CUSTOM_VALUES_ID");

            entity.HasIndex(e => e.ExceptionStackId, "ACT_IDX_SUSPENDED_JOB_EXCEPTION_STACK_ID");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_SUSPENDED_JOB_EXECUTION_ID");

            entity.HasIndex(e => e.ProcessInstanceId, "ACT_IDX_SUSPENDED_JOB_PROCESS_INSTANCE_ID");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_SUSPENDED_JOB_PROC_DEF_ID");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CorrelationId)
                .HasMaxLength(255)
                .HasColumnName("CORRELATION_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE_");
            entity.Property(e => e.ElementId)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_ID_");
            entity.Property(e => e.ElementName)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_NAME_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.Exclusive).HasColumnName("EXCLUSIVE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("PROCESS_INSTANCE_ID_");
            entity.Property(e => e.Repeat)
                .HasMaxLength(255)
                .HasColumnName("REPEAT_");
            entity.Property(e => e.Retries).HasColumnName("RETRIES_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.CustomValues).WithMany(p => p.ActRuSuspendedJobCustomValues)
                .HasForeignKey(d => d.CustomValuesId)
                .HasConstraintName("ACT_FK_SUSPENDED_JOB_CUSTOM_VALUES");

            entity.HasOne(d => d.ExceptionStack).WithMany(p => p.ActRuSuspendedJobExceptionStacks)
                .HasForeignKey(d => d.ExceptionStackId)
                .HasConstraintName("ACT_FK_SUSPENDED_JOB_EXCEPTION");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuSuspendedJobExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_SUSPENDED_JOB_EXECUTION");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuSuspendedJobs)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_SUSPENDED_JOB_PROC_DEF");

            entity.HasOne(d => d.ProcessInstance).WithMany(p => p.ActRuSuspendedJobProcessInstances)
                .HasForeignKey(d => d.ProcessInstanceId)
                .HasConstraintName("ACT_FK_SUSPENDED_JOB_PROCESS_INSTANCE");
        });

        modelBuilder.Entity<ActRuTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_T__C4971C0FA0558B4F");

            entity.ToTable("ACT_RU_TASK");

            entity.HasIndex(e => e.CreateTime, "ACT_IDX_TASK_CREATE");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_TASK_EXEC");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_TASK_PROCINST");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_TASK_PROC_DEF_ID");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_TASK_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_TASK_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_TASK_SUB_SCOPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Assignee)
                .HasMaxLength(255)
                .HasColumnName("ASSIGNEE_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.ClaimTime)
                .HasColumnType("datetime")
                .HasColumnName("CLAIM_TIME_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.Delegation)
                .HasMaxLength(64)
                .HasColumnName("DELEGATION_");
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.DueDate)
                .HasColumnType("datetime")
                .HasColumnName("DUE_DATE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.FormKey)
                .HasMaxLength(255)
                .HasColumnName("FORM_KEY_");
            entity.Property(e => e.IdLinkCount).HasColumnName("ID_LINK_COUNT_");
            entity.Property(e => e.IsCountEnabled).HasColumnName("IS_COUNT_ENABLED_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.Owner)
                .HasMaxLength(255)
                .HasColumnName("OWNER_");
            entity.Property(e => e.ParentTaskId)
                .HasMaxLength(64)
                .HasColumnName("PARENT_TASK_ID_");
            entity.Property(e => e.Priority).HasColumnName("PRIORITY_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.PropagatedStageInstId)
                .HasMaxLength(255)
                .HasColumnName("PROPAGATED_STAGE_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.SubTaskCount).HasColumnName("SUB_TASK_COUNT_");
            entity.Property(e => e.SuspensionState).HasColumnName("SUSPENSION_STATE_");
            entity.Property(e => e.TaskDefId)
                .HasMaxLength(64)
                .HasColumnName("TASK_DEF_ID_");
            entity.Property(e => e.TaskDefKey)
                .HasMaxLength(255)
                .HasColumnName("TASK_DEF_KEY_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.VarCount).HasColumnName("VAR_COUNT_");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuTaskExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_TASK_EXE");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuTasks)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_TASK_PROCDEF");

            entity.HasOne(d => d.ProcInst).WithMany(p => p.ActRuTaskProcInsts)
                .HasForeignKey(d => d.ProcInstId)
                .HasConstraintName("ACT_FK_TASK_PROCINST");
        });

        modelBuilder.Entity<ActRuTimerJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_T__C4971C0F7D302640");

            entity.ToTable("ACT_RU_TIMER_JOB");

            entity.HasIndex(e => e.CorrelationId, "ACT_IDX_TIMER_JOB_CORRELATION_ID");

            entity.HasIndex(e => e.CustomValuesId, "ACT_IDX_TIMER_JOB_CUSTOM_VALUES_ID");

            entity.HasIndex(e => e.Duedate, "ACT_IDX_TIMER_JOB_DUEDATE");

            entity.HasIndex(e => e.ExceptionStackId, "ACT_IDX_TIMER_JOB_EXCEPTION_STACK_ID");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_TIMER_JOB_EXECUTION_ID");

            entity.HasIndex(e => e.ProcessInstanceId, "ACT_IDX_TIMER_JOB_PROCESS_INSTANCE_ID");

            entity.HasIndex(e => e.ProcDefId, "ACT_IDX_TIMER_JOB_PROC_DEF_ID");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_TJOB_SCOPE");

            entity.HasIndex(e => new { e.ScopeDefinitionId, e.ScopeType }, "ACT_IDX_TJOB_SCOPE_DEF");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_TJOB_SUB_SCOPE");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CorrelationId)
                .HasMaxLength(255)
                .HasColumnName("CORRELATION_ID_");
            entity.Property(e => e.CreateTime).HasColumnName("CREATE_TIME_");
            entity.Property(e => e.CustomValuesId)
                .HasMaxLength(64)
                .HasColumnName("CUSTOM_VALUES_ID_");
            entity.Property(e => e.Duedate)
                .HasColumnType("datetime")
                .HasColumnName("DUEDATE_");
            entity.Property(e => e.ElementId)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_ID_");
            entity.Property(e => e.ElementName)
                .HasMaxLength(255)
                .HasColumnName("ELEMENT_NAME_");
            entity.Property(e => e.ExceptionMsg)
                .HasMaxLength(4000)
                .HasColumnName("EXCEPTION_MSG_");
            entity.Property(e => e.ExceptionStackId)
                .HasMaxLength(64)
                .HasColumnName("EXCEPTION_STACK_ID_");
            entity.Property(e => e.Exclusive).HasColumnName("EXCLUSIVE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.HandlerCfg)
                .HasMaxLength(4000)
                .HasColumnName("HANDLER_CFG_");
            entity.Property(e => e.HandlerType)
                .HasMaxLength(255)
                .HasColumnName("HANDLER_TYPE_");
            entity.Property(e => e.LockExpTime)
                .HasColumnType("datetime")
                .HasColumnName("LOCK_EXP_TIME_");
            entity.Property(e => e.LockOwner)
                .HasMaxLength(255)
                .HasColumnName("LOCK_OWNER_");
            entity.Property(e => e.ProcDefId)
                .HasMaxLength(64)
                .HasColumnName("PROC_DEF_ID_");
            entity.Property(e => e.ProcessInstanceId)
                .HasMaxLength(64)
                .HasColumnName("PROCESS_INSTANCE_ID_");
            entity.Property(e => e.Repeat)
                .HasMaxLength(255)
                .HasColumnName("REPEAT_");
            entity.Property(e => e.Retries).HasColumnName("RETRIES_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_DEFINITION_ID_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.CustomValues).WithMany(p => p.ActRuTimerJobCustomValues)
                .HasForeignKey(d => d.CustomValuesId)
                .HasConstraintName("ACT_FK_TIMER_JOB_CUSTOM_VALUES");

            entity.HasOne(d => d.ExceptionStack).WithMany(p => p.ActRuTimerJobExceptionStacks)
                .HasForeignKey(d => d.ExceptionStackId)
                .HasConstraintName("ACT_FK_TIMER_JOB_EXCEPTION");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuTimerJobExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_TIMER_JOB_EXECUTION");

            entity.HasOne(d => d.ProcDef).WithMany(p => p.ActRuTimerJobs)
                .HasForeignKey(d => d.ProcDefId)
                .HasConstraintName("ACT_FK_TIMER_JOB_PROC_DEF");

            entity.HasOne(d => d.ProcessInstance).WithMany(p => p.ActRuTimerJobProcessInstances)
                .HasForeignKey(d => d.ProcessInstanceId)
                .HasConstraintName("ACT_FK_TIMER_JOB_PROCESS_INSTANCE");
        });

        modelBuilder.Entity<ActRuVariable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ACT_RU_V__C4971C0F34D0FD0D");

            entity.ToTable("ACT_RU_VARIABLE");

            entity.HasIndex(e => new { e.ScopeId, e.ScopeType }, "ACT_IDX_RU_VAR_SCOPE_ID_TYPE");

            entity.HasIndex(e => new { e.SubScopeId, e.ScopeType }, "ACT_IDX_RU_VAR_SUB_ID_TYPE");

            entity.HasIndex(e => e.BytearrayId, "ACT_IDX_VARIABLE_BA");

            entity.HasIndex(e => e.ExecutionId, "ACT_IDX_VARIABLE_EXEC");

            entity.HasIndex(e => e.ProcInstId, "ACT_IDX_VARIABLE_PROCINST");

            entity.HasIndex(e => e.TaskId, "ACT_IDX_VARIABLE_TASK_ID");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.BytearrayId)
                .HasMaxLength(64)
                .HasColumnName("BYTEARRAY_ID_");
            entity.Property(e => e.Double).HasColumnName("DOUBLE_");
            entity.Property(e => e.ExecutionId)
                .HasMaxLength(64)
                .HasColumnName("EXECUTION_ID_");
            entity.Property(e => e.Long)
                .HasColumnType("numeric(19, 0)")
                .HasColumnName("LONG_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("NAME_");
            entity.Property(e => e.ProcInstId)
                .HasMaxLength(64)
                .HasColumnName("PROC_INST_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(255)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(255)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TaskId)
                .HasMaxLength(64)
                .HasColumnName("TASK_ID_");
            entity.Property(e => e.Text)
                .HasMaxLength(4000)
                .HasColumnName("TEXT_");
            entity.Property(e => e.Text2)
                .HasMaxLength(4000)
                .HasColumnName("TEXT2_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.Bytearray).WithMany(p => p.ActRuVariables)
                .HasForeignKey(d => d.BytearrayId)
                .HasConstraintName("ACT_FK_VAR_BYTEARRAY");

            entity.HasOne(d => d.Execution).WithMany(p => p.ActRuVariableExecutions)
                .HasForeignKey(d => d.ExecutionId)
                .HasConstraintName("ACT_FK_VAR_EXE");

            entity.HasOne(d => d.ProcInst).WithMany(p => p.ActRuVariableProcInsts)
                .HasForeignKey(d => d.ProcInstId)
                .HasConstraintName("ACT_FK_VAR_PROCINST");
        });

        modelBuilder.Entity<AdmsAccDeviceLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_acc__3213E83F62C572B9");

            entity.ToTable("adms_acc_device_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EventAddr)
                .HasMaxLength(255)
                .HasColumnName("event_addr");
            entity.Property(e => e.EventDesc)
                .HasMaxLength(255)
                .HasColumnName("event_desc");
            entity.Property(e => e.EventNo)
                .HasMaxLength(255)
                .HasColumnName("event_no");
            entity.Property(e => e.EventTime)
                .HasMaxLength(255)
                .HasColumnName("event_time");
            entity.Property(e => e.InoutStatus)
                .HasMaxLength(255)
                .HasColumnName("inout_status");
            entity.Property(e => e.LogIndex)
                .HasMaxLength(255)
                .HasColumnName("log_index");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpenMode)
                .HasMaxLength(255)
                .HasColumnName("open_mode");
            entity.Property(e => e.Pin)
                .HasMaxLength(255)
                .HasColumnName("pin");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyType)
                .HasMaxLength(255)
                .HasColumnName("verify_type");
        });

        modelBuilder.Entity<AdmsAttDeviceLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_att__3213E83F3FE1EAAE");

            entity.ToTable("adms_att_device_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(255)
                .HasColumnName("pin");
            entity.Property(e => e.RecordStatus)
                .HasMaxLength(5)
                .HasColumnName("record_status");
            entity.Property(e => e.RecordTime)
                .HasMaxLength(255)
                .HasColumnName("record_time");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyType)
                .HasMaxLength(5)
                .HasColumnName("verify_type");
        });

        modelBuilder.Entity<AdmsAuthDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_aut__3213E83FFCC61A93");

            entity.ToTable("adms_auth_device");

            entity.HasIndex(e => e.Sn, "UK_6mxpbo7wi85ohfvq3d3mqthp2").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccSupportFunList)
                .HasMaxLength(300)
                .HasColumnName("acc_support_fun_list");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthFlag).HasColumnName("auth_flag");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(255)
                .HasColumnName("device_name");
            entity.Property(e => e.DeviceSecret)
                .HasMaxLength(255)
                .HasColumnName("device_secret");
            entity.Property(e => e.DeviceType)
                .HasMaxLength(255)
                .HasColumnName("device_type");
            entity.Property(e => e.Dns)
                .HasMaxLength(255)
                .HasColumnName("dns");
            entity.Property(e => e.DnsFunOn)
                .HasMaxLength(255)
                .HasColumnName("dns_fun_on");
            entity.Property(e => e.ExParam).HasColumnName("ex_param");
            entity.Property(e => e.Gateway)
                .HasMaxLength(50)
                .HasColumnName("gateway");
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .HasColumnName("ip");
            entity.Property(e => e.IsSupportSsl)
                .HasMaxLength(255)
                .HasColumnName("is_support_ssl");
            entity.Property(e => e.MacAddress)
                .HasMaxLength(50)
                .HasColumnName("mac_address");
            entity.Property(e => e.MasterControlOn)
                .HasMaxLength(255)
                .HasColumnName("master_control_on");
            entity.Property(e => e.ModeType)
                .HasMaxLength(255)
                .HasColumnName("mode_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ProductId)
                .HasMaxLength(255)
                .HasColumnName("product_id");
            entity.Property(e => e.ProductKey)
                .HasMaxLength(255)
                .HasColumnName("product_key");
            entity.Property(e => e.Protype)
                .HasMaxLength(255)
                .HasColumnName("protype");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.ServerUrl)
                .HasMaxLength(255)
                .HasColumnName("server_url");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.SubControlOn)
                .HasMaxLength(255)
                .HasColumnName("sub_control_on");
            entity.Property(e => e.SubnetMask)
                .HasMaxLength(50)
                .HasColumnName("subnet_mask");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Ver)
                .HasMaxLength(255)
                .HasColumnName("ver");
        });

        modelBuilder.Entity<AdmsCmdId>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_cmd__3213E83FD2E7380F");

            entity.ToTable("adms_cmd_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<AdmsDevcmd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_dev__3213E83F7F4F6ADB");

            entity.ToTable("adms_devcmd");

            entity.HasIndex(e => e.CreateTime, "ADMS_DEVCMD_CREATE_TIME_IDX");

            entity.HasIndex(e => e.UpdateTime, "ADMS_DEVCMD_UPDATE_TIME_IDX");

            entity.HasIndex(e => e.CmdId, "UK_cierhu13xc1fnkjk0x4q6a3e5").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AppName)
                .HasMaxLength(10)
                .HasColumnName("app_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CmdId).HasColumnName("cmd_id");
            entity.Property(e => e.CommType).HasColumnName("comm_type");
            entity.Property(e => e.CommitTime)
                .HasColumnType("datetime")
                .HasColumnName("commit_time");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsImme).HasColumnName("is_imme");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.ReturnTime)
                .HasColumnType("datetime")
                .HasColumnName("return_time");
            entity.Property(e => e.ReturnValue).HasColumnName("return_value");
            entity.Property(e => e.Sn)
                .HasMaxLength(50)
                .HasColumnName("sn");
            entity.Property(e => e.Sync).HasColumnName("sync");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AdmsDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_dev__3213E83FC796A370");

            entity.ToTable("adms_device");

            entity.HasIndex(e => e.Sn, "UK_4htmckwchmjk0jpqcr1jaudms").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Baudrate).HasColumnName("baudrate");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ComAddress).HasColumnName("com_address");
            entity.Property(e => e.ComPort).HasColumnName("com_port");
            entity.Property(e => e.CommPwd)
                .HasMaxLength(32)
                .HasColumnName("comm_pwd");
            entity.Property(e => e.CommType).HasColumnName("comm_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevAlias)
                .HasMaxLength(100)
                .HasColumnName("dev_alias");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(50)
                .HasColumnName("device_name");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.FwVersion)
                .HasMaxLength(50)
                .HasColumnName("fw_version");
            entity.Property(e => e.Gateway)
                .HasMaxLength(15)
                .HasColumnName("gateway");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(15)
                .HasColumnName("ip_address");
            entity.Property(e => e.IpPort).HasColumnName("ip_port");
            entity.Property(e => e.Module)
                .HasMaxLength(10)
                .HasColumnName("module");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.PushVersion)
                .HasMaxLength(255)
                .HasColumnName("push_version");
            entity.Property(e => e.Sn)
                .HasMaxLength(50)
                .HasColumnName("sn");
            entity.Property(e => e.SubnetMask)
                .HasMaxLength(15)
                .HasColumnName("subnet_mask");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKnjhdx30g2xkxl2tr1shxcjtk5");
        });

        modelBuilder.Entity<AdmsDeviceOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_dev__3213E83F9E9298EC");

            entity.ToTable("adms_device_option");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OptionName)
                .HasMaxLength(50)
                .HasColumnName("option_name");
            entity.Property(e => e.OptionType).HasColumnName("option_type");
            entity.Property(e => e.OptionValue)
                .HasMaxLength(200)
                .HasColumnName("option_value");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AdmsDeviceOptions)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FK3vu767epp0m4l4plhyv2wseu6");
        });

        modelBuilder.Entity<AdmsPosAllowLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_pos__3213E83F9DEAFD76");

            entity.ToTable("adms_pos_allow_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AllowMoney).HasColumnName("allow_money");
            entity.Property(e => e.AllowTime)
                .HasMaxLength(255)
                .HasColumnName("allow_time");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Balance).HasColumnName("balance");
            entity.Property(e => e.BaseBatch)
                .HasMaxLength(255)
                .HasColumnName("base_batch");
            entity.Property(e => e.Batch)
                .HasMaxLength(255)
                .HasColumnName("batch");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CardRecId)
                .HasMaxLength(255)
                .HasColumnName("card_rec_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RecNo)
                .HasMaxLength(255)
                .HasColumnName("rec_no");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.State)
                .HasMaxLength(255)
                .HasColumnName("state");
            entity.Property(e => e.SysId)
                .HasMaxLength(255)
                .HasColumnName("sys_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AdmsPosBuyLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_pos__3213E83F91C128F8");

            entity.ToTable("adms_pos_buy_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Balance).HasColumnName("balance");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CardRecId)
                .HasMaxLength(255)
                .HasColumnName("card_rec_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.MealDate)
                .HasMaxLength(255)
                .HasColumnName("meal_date");
            entity.Property(e => e.MealType)
                .HasMaxLength(255)
                .HasColumnName("meal_type");
            entity.Property(e => e.OpId)
                .HasMaxLength(255)
                .HasColumnName("op_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PosMoney).HasColumnName("pos_money");
            entity.Property(e => e.PosTime)
                .HasMaxLength(255)
                .HasColumnName("pos_time");
            entity.Property(e => e.RecNo)
                .HasMaxLength(255)
                .HasColumnName("rec_no");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.State)
                .HasMaxLength(255)
                .HasColumnName("state");
            entity.Property(e => e.SysId)
                .HasMaxLength(255)
                .HasColumnName("sys_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AdmsPosFullLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_pos__3213E83FD2FBE8B0");

            entity.ToTable("adms_pos_full_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Balance).HasColumnName("balance");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(255)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LogType)
                .HasMaxLength(255)
                .HasColumnName("log_type");
            entity.Property(e => e.OpId)
                .HasMaxLength(255)
                .HasColumnName("op_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RecNo)
                .HasMaxLength(255)
                .HasColumnName("rec_no");
            entity.Property(e => e.Sn)
                .HasMaxLength(255)
                .HasColumnName("sn");
            entity.Property(e => e.SupMoney).HasColumnName("sup_money");
            entity.Property(e => e.SupTime)
                .HasMaxLength(255)
                .HasColumnName("sup_time");
            entity.Property(e => e.SysId)
                .HasMaxLength(255)
                .HasColumnName("sys_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AdmsProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__adms_pro__3213E83FB89E0390");

            entity.ToTable("adms_product");

            entity.HasIndex(e => e.ProductKey, "UK_hnawxfb2d0g93j90kgjfoktqy").IsUnique();

            entity.HasIndex(e => e.Name, "UK_prajknbeu36wyvs24gow7ke4").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ProductKey)
                .HasMaxLength(50)
                .HasColumnName("product_key");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttAdjust>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_adju__3213E83FB7BF0E55");

            entity.ToTable("att_adjust");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AdjustDate)
                .HasColumnType("datetime")
                .HasColumnName("adjust_date");
            entity.Property(e => e.AdjustType).HasColumnName("adjust_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(30)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.ShiftId)
                .HasMaxLength(50)
                .HasColumnName("shift_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttAreaPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_area__3213E83F234E1D4D");

            entity.ToTable("att_area_person");

            entity.HasIndex(e => new { e.AuthAreaId, e.PersPersonId }, "ATT_AREA_PERSON_AREA_PERS").IsUnique();

            entity.HasIndex(e => e.CreateTime, "ATT_AR_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "ATT_AR_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(50)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttAutoexport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_auto__3213E83F38B8D868");

            entity.ToTable("att_autoexport");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(50)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EmailContent)
                .HasMaxLength(255)
                .HasColumnName("email_content");
            entity.Property(e => e.EmailRecipients)
                .HasMaxLength(500)
                .HasColumnName("email_recipients");
            entity.Property(e => e.EmailSubject)
                .HasMaxLength(255)
                .HasColumnName("email_subject");
            entity.Property(e => e.EmailType)
                .HasMaxLength(30)
                .HasColumnName("email_type");
            entity.Property(e => e.FileContentFormat)
                .HasMaxLength(255)
                .HasColumnName("file_content_format");
            entity.Property(e => e.FileDateFormat)
                .HasMaxLength(30)
                .HasColumnName("file_date_format");
            entity.Property(e => e.FileFieldConvert)
                .HasMaxLength(255)
                .HasColumnName("file_field_convert");
            entity.Property(e => e.FileName)
                .HasMaxLength(50)
                .HasColumnName("file_name");
            entity.Property(e => e.FileTimeFormat)
                .HasMaxLength(50)
                .HasColumnName("file_time_format");
            entity.Property(e => e.FileType)
                .HasMaxLength(30)
                .HasColumnName("file_type");
            entity.Property(e => e.FtpPassword)
                .HasMaxLength(250)
                .HasColumnName("ftp_password");
            entity.Property(e => e.FtpPort).HasColumnName("ftp_port");
            entity.Property(e => e.FtpUrl)
                .HasMaxLength(30)
                .HasColumnName("ftp_url");
            entity.Property(e => e.FtpUsername)
                .HasMaxLength(30)
                .HasColumnName("ftp_username");
            entity.Property(e => e.JobClass)
                .HasMaxLength(50)
                .HasColumnName("job_class");
            entity.Property(e => e.JobCron)
                .HasMaxLength(50)
                .HasColumnName("job_cron");
            entity.Property(e => e.JobName)
                .HasMaxLength(50)
                .HasColumnName("job_name");
            entity.Property(e => e.JobStatus)
                .HasMaxLength(30)
                .HasColumnName("job_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ReportType)
                .HasMaxLength(30)
                .HasColumnName("report_type");
            entity.Property(e => e.SendFormat)
                .HasMaxLength(30)
                .HasColumnName("send_format");
            entity.Property(e => e.TimeSendFrequency)
                .HasMaxLength(30)
                .HasColumnName("time_send_frequency");
            entity.Property(e => e.TimeSendInterval)
                .HasMaxLength(50)
                .HasColumnName("time_send_interval");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttBreakTime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_brea__3213E83F20781624");

            entity.ToTable("att_break_time");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasMaxLength(255)
                .HasColumnName("end_time");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasMaxLength(255)
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Timeslots).WithMany(p => p.Breaktimes)
                .UsingEntity<Dictionary<string, object>>(
                    "AttTimeslotBreaktime",
                    r => r.HasOne<AttTimeslot>().WithMany()
                        .HasForeignKey("TimeslotId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK680qwdp44xp4f0r62lnav0tpv"),
                    l => l.HasOne<AttBreakTime>().WithMany()
                        .HasForeignKey("BreaktimeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK7dxil57g98naulbvb4iexuln5"),
                    j =>
                    {
                        j.HasKey("BreaktimeId", "TimeslotId").HasName("PK__att_time__700FEDDD48CFD3B9");
                        j.ToTable("att_timeslot_breaktime");
                        j.IndexerProperty<string>("BreaktimeId")
                            .HasMaxLength(50)
                            .HasColumnName("breaktime_id");
                        j.IndexerProperty<string>("TimeslotId")
                            .HasMaxLength(50)
                            .HasColumnName("timeslot_id");
                    });
        });

        modelBuilder.Entity<AttClass>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_clas__3213E83F76512DB0");

            entity.ToTable("att_class");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AdjustDate)
                .HasColumnType("datetime")
                .HasColumnName("adjust_date");
            entity.Property(e => e.AdjustType).HasColumnName("adjust_type");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAdjustdeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_adjustdept_id");
            entity.Property(e => e.AuthSwapdeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_swapdept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersAdjustpersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_adjustperson_id");
            entity.Property(e => e.PersAdjustpersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_adjustperson_pin");
            entity.Property(e => e.PersSwappersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_swapperson_id");
            entity.Property(e => e.PersSwappersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_swapperson_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.SwapDate)
                .HasColumnType("datetime")
                .HasColumnName("swap_date");
            entity.Property(e => e.SwapshiftId)
                .HasMaxLength(255)
                .HasColumnName("swapshift_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttCustomRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_cust__3213E83F1F98DFA2");

            entity.ToTable("att_custom_rule");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CountOvertime)
                .HasMaxLength(255)
                .HasColumnName("count_overtime");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CrossDay)
                .HasMaxLength(255)
                .HasColumnName("cross_day");
            entity.Property(e => e.LateAndEarly)
                .HasMaxLength(255)
                .HasColumnName("late_and_early");
            entity.Property(e => e.MaxovertimeMinutes)
                .HasMaxLength(255)
                .HasColumnName("maxovertime_minutes");
            entity.Property(e => e.MaxovertimeType)
                .HasMaxLength(255)
                .HasColumnName("maxovertime_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RuleName)
                .HasMaxLength(255)
                .HasColumnName("rule_name");
            entity.Property(e => e.RuleType)
                .HasMaxLength(4)
                .HasColumnName("rule_type");
            entity.Property(e => e.ShortestOvertimeMinutes)
                .HasMaxLength(255)
                .HasColumnName("shortest_overtime_minutes");
            entity.Property(e => e.SignBreakTime)
                .HasMaxLength(255)
                .HasColumnName("sign_break_time");
            entity.Property(e => e.SignIn)
                .HasMaxLength(255)
                .HasColumnName("sign_in");
            entity.Property(e => e.SignOut)
                .HasMaxLength(255)
                .HasColumnName("sign_out");
            entity.Property(e => e.SmartFindClass)
                .HasMaxLength(255)
                .HasColumnName("smart_find_class");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttCustomRuleOrg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_cust__3213E83FD9CE6ED6");

            entity.ToTable("att_custom_rule_org");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OrgId)
                .HasMaxLength(255)
                .HasColumnName("org_id");
            entity.Property(e => e.RuleId)
                .HasMaxLength(255)
                .HasColumnName("rule_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttCyclesch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_cycl__3213E83F6BFFDE88");

            entity.ToTable("att_cyclesch");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CycleType).HasColumnName("cycle_type");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.ScheduleType).HasColumnName("schedule_type");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Shifts).WithMany(p => p.Cyclesches)
                .UsingEntity<Dictionary<string, object>>(
                    "AttCycleschShift",
                    r => r.HasOne<AttShift>().WithMany()
                        .HasForeignKey("ShiftId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKkpv75b1011mwgbf84gux2w7l6"),
                    l => l.HasOne<AttCyclesch>().WithMany()
                        .HasForeignKey("CycleschId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK4hp2s7odag0qrkytmwwpw03s8"),
                    j =>
                    {
                        j.HasKey("CycleschId", "ShiftId").HasName("PK__att_cycl__3A25501C30AFE058");
                        j.ToTable("att_cyclesch_shift");
                        j.IndexerProperty<string>("CycleschId")
                            .HasMaxLength(50)
                            .HasColumnName("cyclesch_id");
                        j.IndexerProperty<string>("ShiftId")
                            .HasMaxLength(50)
                            .HasColumnName("shift_id");
                    });
        });

        modelBuilder.Entity<AttDayCardDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_day___3213E83F4A831693");

            entity.ToTable("att_day_card_detail");

            entity.HasIndex(e => e.AttDate, "ATT_DAY_CARD_ATT_DATE_IDX");

            entity.HasIndex(e => e.AuthDeptId, "ATT_DAY_CARD_DEPT_ID_IDX");

            entity.HasIndex(e => e.PersPersonPin, "ATT_DAY_CARD_PERSON_PIN_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttDate)
                .HasMaxLength(50)
                .HasColumnName("att_date");
            entity.Property(e => e.AttTimes)
                .HasMaxLength(255)
                .HasColumnName("att_times");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardCount).HasColumnName("card_count");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EarliestTime)
                .HasMaxLength(20)
                .HasColumnName("earliest_time");
            entity.Property(e => e.LatestTime)
                .HasMaxLength(20)
                .HasColumnName("latest_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonLastname)
                .HasMaxLength(50)
                .HasColumnName("pers_person_lastname");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttDeptsch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_dept__3213E83FF4AB7B0C");

            entity.ToTable("att_deptsch");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttendanceMode).HasColumnName("attendance_mode");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OvertimeMode).HasColumnName("overtime_mode");
            entity.Property(e => e.OvertimeRemark).HasColumnName("overtime_remark");
            entity.Property(e => e.ScheduleType).HasColumnName("schedule_type");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Shifts).WithMany(p => p.Deptsches)
                .UsingEntity<Dictionary<string, object>>(
                    "AttDeptschShift",
                    r => r.HasOne<AttShift>().WithMany()
                        .HasForeignKey("ShiftId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK5d5qgvs1263b15p92w3a2bmh1"),
                    l => l.HasOne<AttDeptsch>().WithMany()
                        .HasForeignKey("DeptschId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKmcdcas14atbtx0dklty112i3n"),
                    j =>
                    {
                        j.HasKey("DeptschId", "ShiftId").HasName("PK__att_dept__0C6780691D7BAB20");
                        j.ToTable("att_deptsch_shift");
                        j.IndexerProperty<string>("DeptschId")
                            .HasMaxLength(50)
                            .HasColumnName("deptsch_id");
                        j.IndexerProperty<string>("ShiftId")
                            .HasMaxLength(50)
                            .HasColumnName("shift_id");
                    });
        });

        modelBuilder.Entity<AttDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_devi__3213E83F9AF95BBB");

            entity.ToTable("att_device");

            entity.HasIndex(e => e.DevSn, "UK_lecu7g79dnliep6acav6syi2k").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(255)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CmdCount).HasColumnName("cmd_count");
            entity.Property(e => e.CommPort).HasColumnName("comm_port");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DataDownFlag)
                .HasMaxLength(255)
                .HasColumnName("data_down_flag");
            entity.Property(e => e.DevModel)
                .HasMaxLength(50)
                .HasColumnName("dev_model");
            entity.Property(e => e.DevName)
                .HasMaxLength(50)
                .HasColumnName("dev_name");
            entity.Property(e => e.DevSn)
                .HasMaxLength(50)
                .HasColumnName("dev_sn");
            entity.Property(e => e.DevStatus).HasColumnName("dev_status");
            entity.Property(e => e.FaceCount).HasColumnName("face_count");
            entity.Property(e => e.FaceVersion)
                .HasMaxLength(50)
                .HasColumnName("face_version");
            entity.Property(e => e.FpCount).HasColumnName("fp_count");
            entity.Property(e => e.FpVersion)
                .HasMaxLength(50)
                .HasColumnName("fp_version");
            entity.Property(e => e.FwVersion)
                .HasMaxLength(50)
                .HasColumnName("fw_version");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .HasColumnName("ip_address");
            entity.Property(e => e.IsRegDevice).HasColumnName("is_reg_device");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonCount).HasColumnName("person_count");
            entity.Property(e => e.Protocol)
                .HasMaxLength(50)
                .HasColumnName("protocol");
            entity.Property(e => e.PushCommkey)
                .HasMaxLength(50)
                .HasColumnName("push_commkey");
            entity.Property(e => e.RealTime).HasColumnName("real_time");
            entity.Property(e => e.RecordCount).HasColumnName("record_count");
            entity.Property(e => e.SearchInterval).HasColumnName("search_interval");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeZone)
                .HasMaxLength(50)
                .HasColumnName("time_zone");
            entity.Property(e => e.TransInterval).HasColumnName("trans_interval");
            entity.Property(e => e.TransTimes)
                .HasMaxLength(255)
                .HasColumnName("trans_times");
            entity.Property(e => e.UpdateFlag)
                .HasMaxLength(50)
                .HasColumnName("update_flag");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttDeviceOpLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_devi__3213E83F41C1113B");

            entity.ToTable("att_device_op_log");

            entity.HasIndex(e => e.CreateTime, "ATT_DEVICE_OP_LOG_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "ATT_DEVICE_OP_LOG_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(50)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevSn)
                .HasMaxLength(50)
                .HasColumnName("dev_sn");
            entity.Property(e => e.OpContent)
                .HasMaxLength(100)
                .HasColumnName("op_content");
            entity.Property(e => e.OpTime)
                .HasColumnType("datetime")
                .HasColumnName("op_time");
            entity.Property(e => e.OpType)
                .HasMaxLength(50)
                .HasColumnName("op_type");
            entity.Property(e => e.OpValue1)
                .HasMaxLength(50)
                .HasColumnName("op_value1");
            entity.Property(e => e.OpValue2)
                .HasMaxLength(50)
                .HasColumnName("op_value2");
            entity.Property(e => e.OpValue3)
                .HasMaxLength(50)
                .HasColumnName("op_value3");
            entity.Property(e => e.OpValueContent1)
                .HasMaxLength(100)
                .HasColumnName("op_value_content1");
            entity.Property(e => e.OpValueContent2)
                .HasMaxLength(100)
                .HasColumnName("op_value_content2");
            entity.Property(e => e.OpValueContent3)
                .HasMaxLength(100)
                .HasColumnName("op_value_content3");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpWhoContent)
                .HasMaxLength(100)
                .HasColumnName("op_who_content");
            entity.Property(e => e.OpWhoValue)
                .HasMaxLength(50)
                .HasColumnName("op_who_value");
            entity.Property(e => e.OperatorName)
                .HasMaxLength(50)
                .HasColumnName("operator_name");
            entity.Property(e => e.OperatorPin)
                .HasMaxLength(50)
                .HasColumnName("operator_pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttDeviceOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_devi__3213E83FA125C0DF");

            entity.ToTable("att_device_option");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OptionName)
                .HasMaxLength(50)
                .HasColumnName("option_name");
            entity.Property(e => e.OptionValue)
                .HasMaxLength(150)
                .HasColumnName("option_value");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.AttDeviceOptions)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FKr5dehf9o8in0r46a77porhwl1");
        });

        modelBuilder.Entity<AttGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_grou__3213E83F7DE23F74");

            entity.ToTable("att_group");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GroupName)
                .HasMaxLength(30)
                .HasColumnName("group_name");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(5)
                .HasColumnName("group_no");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttGroupPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_grou__3213E83F20BDB54B");

            entity.ToTable("att_group_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GroupId)
                .HasMaxLength(255)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttGroupsch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_grou__3213E83F925654BD");

            entity.ToTable("att_groupsch");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttendanceMode).HasColumnName("attendance_mode");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OvertimeMode).HasColumnName("overtime_mode");
            entity.Property(e => e.OvertimeRemark).HasColumnName("overtime_remark");
            entity.Property(e => e.ScheduleType).HasColumnName("schedule_type");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Shifts).WithMany(p => p.Groupsches)
                .UsingEntity<Dictionary<string, object>>(
                    "AttGroupschShift",
                    r => r.HasOne<AttShift>().WithMany()
                        .HasForeignKey("ShiftId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKnqdmd20fhmwfvb1h9mc4pfeqq"),
                    l => l.HasOne<AttGroupsch>().WithMany()
                        .HasForeignKey("GroupschId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKa0ejlkrjla6nd77q4udvspe54"),
                    j =>
                    {
                        j.HasKey("GroupschId", "ShiftId").HasName("PK__att_grou__95CFB7DA99EC8133");
                        j.ToTable("att_groupsch_shift");
                        j.IndexerProperty<string>("GroupschId")
                            .HasMaxLength(50)
                            .HasColumnName("groupsch_id");
                        j.IndexerProperty<string>("ShiftId")
                            .HasMaxLength(50)
                            .HasColumnName("shift_id");
                    });
        });

        modelBuilder.Entity<AttHoliday>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_holi__3213E83F24297539");

            entity.ToTable("att_holiday");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DayNumber).HasColumnName("day_number");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.HolidayName)
                .HasMaxLength(30)
                .HasColumnName("holiday_name");
            entity.Property(e => e.HolidayNo)
                .HasMaxLength(10)
                .HasColumnName("holiday_no");
            entity.Property(e => e.IsAllTheHolidays).HasColumnName("is_all_the_holidays");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttLeave>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_leav__3213E83FCA50BABD");

            entity.ToTable("att_leave");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CloudImageUrl)
                .HasMaxLength(2000)
                .HasColumnName("cloud_image_url");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Days).HasColumnName("days");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.LeaveImagePath)
                .HasMaxLength(2000)
                .HasColumnName("leave_image_path");
            entity.Property(e => e.LeaveLong).HasColumnName("leave_long");
            entity.Property(e => e.LeavetypeId)
                .HasMaxLength(50)
                .HasColumnName("leavetype_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonLastName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_last_name");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttLeavetype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_leav__3213E83F3D300281");

            entity.ToTable("att_leavetype");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Color)
                .HasMaxLength(255)
                .HasColumnName("color");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.ConvertCount).HasColumnName("convert_count");
            entity.Property(e => e.ConvertType)
                .HasMaxLength(20)
                .HasColumnName("convert_type");
            entity.Property(e => e.ConvertUnit)
                .HasMaxLength(20)
                .HasColumnName("convert_unit");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EnableMaxDays).HasColumnName("enable_max_days");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.IsDeductWorkLong).HasColumnName("is_deduct_work_long");
            entity.Property(e => e.LeavetypeName)
                .HasMaxLength(50)
                .HasColumnName("leavetype_name");
            entity.Property(e => e.LeavetypeNo)
                .HasMaxLength(50)
                .HasColumnName("leavetype_no");
            entity.Property(e => e.Mark)
                .HasMaxLength(20)
                .HasColumnName("mark");
            entity.Property(e => e.MaxDays).HasColumnName("max_days");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SortNo).HasColumnName("sort_no");
            entity.Property(e => e.Symbol)
                .HasMaxLength(20)
                .HasColumnName("symbol");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttOut>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_out__3213E83FE1408DB6");

            entity.ToTable("att_out");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OutLong).HasColumnName("out_long");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttOvertime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_over__3213E83FA269A0D9");

            entity.ToTable("att_overtime");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OvertimeLong).HasColumnName("overtime_long");
            entity.Property(e => e.OvertimeSign).HasColumnName("overtime_sign");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_pers__3213E83FD58DE6EA");

            entity.ToTable("att_person");

            entity.HasIndex(e => e.AuthDeptId, "ATT_PERS_DEPT_ID_IDX");

            entity.HasIndex(e => e.GroupId, "ATT_PERS_GROUP_ID_IDX");

            entity.HasIndex(e => e.PersPersonId, "ATT_PERS_PERSON_ID_IDX");

            entity.HasIndex(e => e.PersPersonPin, "ATT_PERS_PERSON_PIN_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AnnualAdjustDays).HasColumnName("annual_adjust_days");
            entity.Property(e => e.AnnualLeaveDays).HasColumnName("annual_leave_days");
            entity.Property(e => e.AnnualValidDate)
                .HasColumnType("datetime")
                .HasColumnName("annual_valid_date");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.HireDate)
                .HasColumnType("datetime")
                .HasColumnName("hire_date");
            entity.Property(e => e.IsAttendance).HasColumnName("is_attendance");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PerDevAuth).HasColumnName("per_dev_auth");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonLastname)
                .HasMaxLength(50)
                .HasColumnName("pers_person_lastname");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(30)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VerifyMode).HasColumnName("verify_mode");
            entity.Property(e => e.WorkLong)
                .HasMaxLength(255)
                .HasColumnName("work_long");
        });

        modelBuilder.Entity<AttPersonsch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_pers__3213E83F5F8DA83D");

            entity.ToTable("att_personsch");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.ScheduleId)
                .HasMaxLength(50)
                .HasColumnName("schedule_id");
            entity.Property(e => e.ScheduleType).HasColumnName("schedule_type");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_poin__3213E83F1E17DD46");

            entity.ToTable("att_point");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaId)
                .HasMaxLength(50)
                .HasColumnName("area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(50)
                .HasColumnName("device_id");
            entity.Property(e => e.DeviceModule)
                .HasMaxLength(10)
                .HasColumnName("device_module");
            entity.Property(e => e.DeviceSn)
                .HasMaxLength(50)
                .HasColumnName("device_sn");
            entity.Property(e => e.DoorNo).HasColumnName("door_no");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .HasColumnName("ip_address");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PointName)
                .HasMaxLength(50)
                .HasColumnName("point_name");
            entity.Property(e => e.RecordType).HasColumnName("record_type");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_reco__3213E83F1C0FE579");

            entity.ToTable("att_record");

            entity.HasIndex(e => e.AttDate, "ATT_RECORD_ATT_DATE_IDX");

            entity.HasIndex(e => e.AuthDeptId, "ATT_RECORD_DEPT_ID_IDX");

            entity.HasIndex(e => e.PersPersonPin, "ATT_RECORD_PERS_PIN_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AbsentDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("absent_days");
            entity.Property(e => e.AbsentMinute).HasColumnName("absent_minute");
            entity.Property(e => e.ActualDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("actual_days");
            entity.Property(e => e.ActualMinute).HasColumnName("actual_minute");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttDate)
                .HasColumnType("datetime")
                .HasColumnName("att_date");
            entity.Property(e => e.AttendanceStatus)
                .HasMaxLength(255)
                .HasColumnName("attendance_status");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardStatus)
                .HasMaxLength(255)
                .HasColumnName("card_status");
            entity.Property(e => e.CardValidCount).HasColumnName("card_valid_count");
            entity.Property(e => e.CardValidData)
                .HasMaxLength(255)
                .HasColumnName("card_valid_data");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CrossDay)
                .HasMaxLength(255)
                .HasColumnName("cross_day");
            entity.Property(e => e.EarlyCountData)
                .HasMaxLength(255)
                .HasColumnName("early_count_data");
            entity.Property(e => e.EarlyCountTotal).HasColumnName("early_count_total");
            entity.Property(e => e.EarlyMinuteData)
                .HasMaxLength(255)
                .HasColumnName("early_minute_data");
            entity.Property(e => e.EarlyMinuteTotal).HasColumnName("early_minute_total");
            entity.Property(e => e.ExceptionSchType).HasColumnName("exception_sch_type");
            entity.Property(e => e.LateCountData)
                .HasMaxLength(255)
                .HasColumnName("late_count_data");
            entity.Property(e => e.LateCountTotal).HasColumnName("late_count_total");
            entity.Property(e => e.LateMinuteData)
                .HasMaxLength(255)
                .HasColumnName("late_minute_data");
            entity.Property(e => e.LateMinuteTotal).HasColumnName("late_minute_total");
            entity.Property(e => e.LeaveDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("leave_days");
            entity.Property(e => e.LeaveDetails)
                .HasMaxLength(255)
                .HasColumnName("leave_details");
            entity.Property(e => e.LeaveMinute).HasColumnName("leave_minute");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OutDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("out_days");
            entity.Property(e => e.OutMinute).HasColumnName("out_minute");
            entity.Property(e => e.OvertimeHolidayMinute).HasColumnName("overtime_holiday_minute");
            entity.Property(e => e.OvertimeMinute).HasColumnName("overtime_minute");
            entity.Property(e => e.OvertimeRestMinute).HasColumnName("overtime_rest_minute");
            entity.Property(e => e.OvertimeUsualMinute).HasColumnName("overtime_usual_minute");
            entity.Property(e => e.PersPersonLastName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_last_name");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.ShiftName)
                .HasMaxLength(255)
                .HasColumnName("shift_name");
            entity.Property(e => e.ShiftNo)
                .HasMaxLength(255)
                .HasColumnName("shift_no");
            entity.Property(e => e.ShiftTimeData)
                .HasMaxLength(255)
                .HasColumnName("shift_time_data");
            entity.Property(e => e.ShouldDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("should_days");
            entity.Property(e => e.ShouldMinute).HasColumnName("should_minute");
            entity.Property(e => e.TimeslotName)
                .HasMaxLength(255)
                .HasColumnName("timeslot_name");
            entity.Property(e => e.TripDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("trip_days");
            entity.Property(e => e.TripMinute).HasColumnName("trip_minute");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidDays)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("valid_days");
            entity.Property(e => e.ValidMinute).HasColumnName("valid_minute");
            entity.Property(e => e.Week)
                .HasMaxLength(255)
                .HasColumnName("week");
        });

        modelBuilder.Entity<AttShift>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_shif__3213E83F7B5D446C");

            entity.ToTable("att_shift");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttendanceMode).HasColumnName("attendance_mode");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsShiftWithinMonth).HasColumnName("is_shift_within_month");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OvertimeMode).HasColumnName("overtime_mode");
            entity.Property(e => e.OvertimeSign).HasColumnName("overtime_sign");
            entity.Property(e => e.PeriodNumber).HasColumnName("period_number");
            entity.Property(e => e.PeriodStartMode)
                .HasMaxLength(255)
                .HasColumnName("period_start_mode");
            entity.Property(e => e.PeriodicUnit).HasColumnName("periodic_unit");
            entity.Property(e => e.ShiftColor)
                .HasMaxLength(255)
                .HasColumnName("shift_color");
            entity.Property(e => e.ShiftName)
                .HasMaxLength(50)
                .HasColumnName("shift_name");
            entity.Property(e => e.ShiftNo)
                .HasMaxLength(50)
                .HasColumnName("shift_no");
            entity.Property(e => e.ShiftType).HasColumnName("shift_type");
            entity.Property(e => e.ShiftWorktype)
                .HasMaxLength(255)
                .HasColumnName("shift_worktype");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.TimeSlotDetailIds).HasColumnName("time_slot_detail_ids");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Personsches).WithMany(p => p.Shifts)
                .UsingEntity<Dictionary<string, object>>(
                    "AttPersonschShift",
                    r => r.HasOne<AttPersonsch>().WithMany()
                        .HasForeignKey("PersonschId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKi92tc6tx126m4csk1ijxx4vku"),
                    l => l.HasOne<AttShift>().WithMany()
                        .HasForeignKey("ShiftId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKox5iyumivlae2y9kxvrpr4nvk"),
                    j =>
                    {
                        j.HasKey("ShiftId", "PersonschId").HasName("PK__att_pers__B48B176B33E6172D");
                        j.ToTable("att_personsch_shift");
                        j.IndexerProperty<string>("ShiftId")
                            .HasMaxLength(50)
                            .HasColumnName("shift_id");
                        j.IndexerProperty<string>("PersonschId")
                            .HasMaxLength(50)
                            .HasColumnName("personsch_id");
                    });

            entity.HasMany(d => d.Timeslots).WithMany(p => p.Shifts)
                .UsingEntity<Dictionary<string, object>>(
                    "AttShiftTimeslot",
                    r => r.HasOne<AttTimeslot>().WithMany()
                        .HasForeignKey("TimeslotId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKsurpmhjfwcbxtfc4fx5k8qubl"),
                    l => l.HasOne<AttShift>().WithMany()
                        .HasForeignKey("ShiftId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKf6qxseej811svj0g2utxxq2k7"),
                    j =>
                    {
                        j.HasKey("ShiftId", "TimeslotId").HasName("PK__att_shif__170F1C920BDBDFB7");
                        j.ToTable("att_shift_timeslot");
                        j.IndexerProperty<string>("ShiftId")
                            .HasMaxLength(50)
                            .HasColumnName("shift_id");
                        j.IndexerProperty<string>("TimeslotId")
                            .HasMaxLength(50)
                            .HasColumnName("timeslot_id");
                    });
        });

        modelBuilder.Entity<AttSign>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_sign__3213E83FA4C0425F");

            entity.ToTable("att_sign");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AfterSignRecord)
                .HasMaxLength(255)
                .HasColumnName("after_sign_record");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttState)
                .HasMaxLength(255)
                .HasColumnName("att_state");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BeforeSignRecord)
                .HasMaxLength(255)
                .HasColumnName("before_sign_record");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(30)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.SignDatetime)
                .HasColumnType("datetime")
                .HasColumnName("sign_datetime");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttSignAddress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_sign__3213E83FC325EBA1");

            entity.ToTable("att_sign_address");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Latitude)
                .HasMaxLength(255)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasMaxLength(255)
                .HasColumnName("longitude");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidRange).HasColumnName("valid_range");
        });

        modelBuilder.Entity<AttSignAddressArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_sign__3213E83F8CA93085");

            entity.ToTable("att_sign_address_area");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaId)
                .HasMaxLength(255)
                .HasColumnName("area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SignAddressId)
                .HasMaxLength(255)
                .HasColumnName("sign_address_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttTempsch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_temp__3213E83FD7545DF2");

            entity.ToTable("att_tempsch");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttendanceMode).HasColumnName("attendance_mode");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("group_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OvertimeMode).HasColumnName("overtime_mode");
            entity.Property(e => e.OvertimeRemark).HasColumnName("overtime_remark");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.ScheduleType).HasColumnName("schedule_type");
            entity.Property(e => e.ShiftWorktype)
                .HasMaxLength(255)
                .HasColumnName("shift_worktype");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.TempType).HasColumnName("temp_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.Timeslots).WithMany(p => p.Tempsches)
                .UsingEntity<Dictionary<string, object>>(
                    "AttTempschTimeslot",
                    r => r.HasOne<AttTimeslot>().WithMany()
                        .HasForeignKey("TimeslotId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKejj8qcnkvw957jcrt4bqncwk0"),
                    l => l.HasOne<AttTempsch>().WithMany()
                        .HasForeignKey("TempschId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK8ld2enouyl8uq95qs66xes7ga"),
                    j =>
                    {
                        j.HasKey("TempschId", "TimeslotId").HasName("PK__att_temp__F743AB74A6B601F2");
                        j.ToTable("att_tempsch_timeslot");
                        j.IndexerProperty<string>("TempschId")
                            .HasMaxLength(50)
                            .HasColumnName("tempsch_id");
                        j.IndexerProperty<string>("TimeslotId")
                            .HasMaxLength(50)
                            .HasColumnName("timeslot_id");
                    });
        });

        modelBuilder.Entity<AttTimeslot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_time__3213E83FCA9C6C1C");

            entity.ToTable("att_timeslot");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AdvanceWorkMinutes).HasColumnName("advance_work_minutes");
            entity.Property(e => e.AfterOffWorkMinutes).HasColumnName("after_off_work_minutes");
            entity.Property(e => e.AfterToWorkMinutes).HasColumnName("after_to_work_minutes");
            entity.Property(e => e.AfterWorkOvertimeMinutes).HasColumnName("after_work_overtime_minutes");
            entity.Property(e => e.AllowEarlyMinutes).HasColumnName("allow_early_minutes");
            entity.Property(e => e.AllowLateMinutes).HasColumnName("allow_late_minutes");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BeforeOffWorkMinutes).HasColumnName("before_off_work_minutes");
            entity.Property(e => e.BeforeToWorkMinutes).HasColumnName("before_to_work_minutes");
            entity.Property(e => e.BeforeWorkOvertimeMinutes).HasColumnName("before_work_overtime_minutes");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DelayedWorkMinutes).HasColumnName("delayed_work_minutes");
            entity.Property(e => e.ElasticCal)
                .HasMaxLength(4)
                .HasColumnName("elastic_cal");
            entity.Property(e => e.EnableFlexibleWork)
                .HasMaxLength(10)
                .HasColumnName("enable_flexible_work");
            entity.Property(e => e.EnableWorkingHours)
                .HasMaxLength(255)
                .HasColumnName("enable_working_hours");
            entity.Property(e => e.EndSegmentTime)
                .HasMaxLength(20)
                .HasColumnName("end_segment_time");
            entity.Property(e => e.EndSignInTime)
                .HasMaxLength(20)
                .HasColumnName("end_sign_in_time");
            entity.Property(e => e.EndSignOffTime)
                .HasMaxLength(20)
                .HasColumnName("end_sign_off_time");
            entity.Property(e => e.InterSegmentDeduction).HasColumnName("inter_segment_deduction");
            entity.Property(e => e.IsAdvanceCountOvertime).HasColumnName("is_advance_count_overtime");
            entity.Property(e => e.IsCountOvertime).HasColumnName("is_count_overtime");
            entity.Property(e => e.IsDelayCountOvertime).HasColumnName("is_delay_count_overtime");
            entity.Property(e => e.IsMustSignIn).HasColumnName("is_must_sign_in");
            entity.Property(e => e.IsMustSignOff).HasColumnName("is_must_sign_off");
            entity.Property(e => e.IsPostponeCountOvertime).HasColumnName("is_postpone_count_overtime");
            entity.Property(e => e.IsSegmentDeduction).HasColumnName("is_segment_deduction");
            entity.Property(e => e.MarkWorkingDays)
                .HasMaxLength(20)
                .HasColumnName("mark_working_days");
            entity.Property(e => e.MaxAfterOvertimeMinutes).HasColumnName("max_after_overtime_minutes");
            entity.Property(e => e.MaxBeforeOvertimeMinutes).HasColumnName("max_before_overtime_minutes");
            entity.Property(e => e.MinAfterOvertimeMinutes).HasColumnName("min_after_overtime_minutes");
            entity.Property(e => e.MinBeforeOvertimeMinutes).HasColumnName("min_before_overtime_minutes");
            entity.Property(e => e.OffWorkTime)
                .HasMaxLength(20)
                .HasColumnName("off_work_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PeriodName)
                .HasMaxLength(50)
                .HasColumnName("period_name");
            entity.Property(e => e.PeriodNo)
                .HasMaxLength(50)
                .HasColumnName("period_no");
            entity.Property(e => e.PeriodType).HasColumnName("period_type");
            entity.Property(e => e.SignInAdvanceTime)
                .HasMaxLength(20)
                .HasColumnName("sign_in_advance_time");
            entity.Property(e => e.SignOutPosponeTime)
                .HasMaxLength(20)
                .HasColumnName("sign_out_pospone_time");
            entity.Property(e => e.StartOvertime)
                .HasMaxLength(20)
                .HasColumnName("start_overtime");
            entity.Property(e => e.StartSegmentTime)
                .HasMaxLength(20)
                .HasColumnName("start_segment_time");
            entity.Property(e => e.StartSignInTime)
                .HasMaxLength(20)
                .HasColumnName("start_sign_in_time");
            entity.Property(e => e.StartSignOffTime)
                .HasMaxLength(20)
                .HasColumnName("start_sign_off_time");
            entity.Property(e => e.ToWorkTime)
                .HasMaxLength(20)
                .HasColumnName("to_work_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");
        });

        modelBuilder.Entity<AttTiming>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_timi__3213E83FC18C3CF3");

            entity.ToTable("att_timing");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.JobClass)
                .HasMaxLength(50)
                .HasColumnName("job_class");
            entity.Property(e => e.JobCron)
                .HasMaxLength(50)
                .HasColumnName("job_cron");
            entity.Property(e => e.JobName)
                .HasMaxLength(50)
                .HasColumnName("job_name");
            entity.Property(e => e.JobStatus).HasColumnName("job_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.TimeCalcFrequency)
                .HasMaxLength(1)
                .HasColumnName("time_calc_frequency");
            entity.Property(e => e.TimeCalcInterval)
                .HasMaxLength(100)
                .HasColumnName("time_calc_interval");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_tran__3213E83F05BB6411");

            entity.ToTable("att_transaction");

            entity.HasIndex(e => e.AttDate, "ATT_TRAN_ATT_DATE_IDX");

            entity.HasIndex(e => e.AuthDeptId, "ATT_TRAN_DEPT_ID_IDX");

            entity.HasIndex(e => e.DeviceSn, "ATT_TRAN_DEVICE_ID_IDX");

            entity.HasIndex(e => new { e.PersPersonPin, e.AttDatetime }, "ATT_TRAN_PIN_DATETIME_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttDate)
                .HasMaxLength(30)
                .HasColumnName("att_date");
            entity.Property(e => e.AttDatetime)
                .HasColumnType("datetime")
                .HasColumnName("att_datetime");
            entity.Property(e => e.AttPhotoUrl)
                .HasMaxLength(255)
                .HasColumnName("att_photo_url");
            entity.Property(e => e.AttPlace)
                .HasMaxLength(250)
                .HasColumnName("att_place");
            entity.Property(e => e.AttState)
                .HasMaxLength(20)
                .HasColumnName("att_state");
            entity.Property(e => e.AttTime)
                .HasMaxLength(30)
                .HasColumnName("att_time");
            entity.Property(e => e.AttVerify)
                .HasMaxLength(10)
                .HasColumnName("att_verify");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(50)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.AuthAreaName)
                .HasMaxLength(100)
                .HasColumnName("auth_area_name");
            entity.Property(e => e.AuthAreaNo)
                .HasMaxLength(50)
                .HasColumnName("auth_area_no");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(50)
                .HasColumnName("device_id");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(50)
                .HasColumnName("device_name");
            entity.Property(e => e.DeviceSn)
                .HasMaxLength(50)
                .HasColumnName("device_sn");
            entity.Property(e => e.DoorNo).HasColumnName("door_no");
            entity.Property(e => e.Latitude)
                .HasMaxLength(20)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasMaxLength(20)
                .HasColumnName("longitude");
            entity.Property(e => e.Mark)
                .HasMaxLength(10)
                .HasColumnName("mark");
            entity.Property(e => e.MaskFlag)
                .HasMaxLength(10)
                .HasColumnName("mask_flag");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonLastName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_last_name");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(50)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Temperature)
                .HasMaxLength(10)
                .HasColumnName("temperature");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AttTrip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__att_trip__3213E83F0596E111");

            entity.ToTable("att_trip");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessKey)
                .HasMaxLength(50)
                .HasColumnName("business_key");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("datetime")
                .HasColumnName("end_datetime");
            entity.Property(e => e.FlowStatus)
                .HasMaxLength(255)
                .HasColumnName("flow_status");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(50)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("datetime")
                .HasColumnName("start_datetime");
            entity.Property(e => e.TripLong).HasColumnName("trip_long");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthApiLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_api__3213E83F8D672B88");

            entity.ToTable("auth_api_log");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ClientToken)
                .HasMaxLength(255)
                .HasColumnName("client_token");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CostTime).HasColumnName("cost_time");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RequestIp)
                .HasMaxLength(50)
                .HasColumnName("request_ip");
            entity.Property(e => e.RequestParams)
                .HasMaxLength(255)
                .HasColumnName("request_params");
            entity.Property(e => e.RequestResult)
                .HasMaxLength(255)
                .HasColumnName("request_result");
            entity.Property(e => e.RequestUrl)
                .HasMaxLength(100)
                .HasColumnName("request_url");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthApiToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_api__3213E83F298AAABE");

            entity.ToTable("auth_api_token");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ClientName)
                .HasMaxLength(50)
                .HasColumnName("client_name");
            entity.Property(e => e.ClientToken)
                .HasMaxLength(255)
                .HasColumnName("client_token");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthApp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_app__3213E83FD30180FA");

            entity.ToTable("auth_app");

            entity.HasIndex(e => e.CreateTime, "AUTH_APP_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_APP_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AppKey)
                .HasMaxLength(100)
                .HasColumnName("app_key");
            entity.Property(e => e.AppSecret)
                .HasMaxLength(500)
                .HasColumnName("app_secret");
            entity.Property(e => e.ApplicationId)
                .HasMaxLength(100)
                .HasColumnName("application_id");
            entity.Property(e => e.AuthAppType)
                .HasMaxLength(200)
                .HasColumnName("auth_app_type");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LicenseId)
                .HasMaxLength(200)
                .HasColumnName("license_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasColumnName("remark");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Token)
                .HasMaxLength(200)
                .HasColumnName("token");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthAppmenu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_app__3213E83FB739F1A3");

            entity.ToTable("auth_appmenus");

            entity.HasIndex(e => e.Code, "UK_k7xpxqqlj7vauwkijm5jou30l").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthAppmenusChild>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_app__3213E83F3CAD9C89");

            entity.ToTable("auth_appmenus_children");

            entity.HasIndex(e => e.Name, "UK_ep9nn3yiec9rr86ioj867av9d").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AppMenusId)
                .HasMaxLength(50)
                .HasColumnName("app_menus_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Color)
                .HasMaxLength(100)
                .HasColumnName("color");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .HasColumnName("icon");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Text)
                .HasMaxLength(100)
                .HasColumnName("text");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AppMenus).WithMany(p => p.AuthAppmenusChildren)
                .HasForeignKey(d => d.AppMenusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKh28dptlcb332ykrxim26nw64d");
        });

        modelBuilder.Entity<AuthArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_are__3213E83F305FFA25");

            entity.ToTable("auth_area");

            entity.HasIndex(e => e.CreateTime, "AUTH_AREA_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_AREA_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKpybeg1491dud0gkk77rrhboty");

            entity.HasMany(d => d.AuthUsers).WithMany(p => p.AuthAreas)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthUserArea",
                    r => r.HasOne<AuthUser>().WithMany()
                        .HasForeignKey("AuthUserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKdui22g2jpmv5vj6q9rhnaxq0v"),
                    l => l.HasOne<AuthArea>().WithMany()
                        .HasForeignKey("AuthAreaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK4jf35nor20xjx9csafgwsok1b"),
                    j =>
                    {
                        j.HasKey("AuthAreaId", "AuthUserId").HasName("PK__auth_use__E36FB8F43F3044E9");
                        j.ToTable("auth_user_area");
                        j.IndexerProperty<string>("AuthAreaId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_area_id");
                        j.IndexerProperty<string>("AuthUserId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_user_id");
                    });
        });

        modelBuilder.Entity<AuthBiotemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_bio__3213E83FAA1ED2FD");

            entity.ToTable("auth_biotemplate");

            entity.HasIndex(e => new { e.UserId, e.BioType, e.Version, e.TemplateNo }, "UKmre3ab7lhqg077xv3hil86drs").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BioType).HasColumnName("bio_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Template)
                .HasMaxLength(3000)
                .HasColumnName("template");
            entity.Property(e => e.TemplateNo).HasColumnName("template_no");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("user_id");
            entity.Property(e => e.Version)
                .HasMaxLength(20)
                .HasColumnName("version");

            entity.HasOne(d => d.User).WithMany(p => p.AuthBiotemplates)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FKs8w7jafwatmi8r30drn7s8xbq");
        });

        modelBuilder.Entity<AuthCompany>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_com__3213E83FE4F090BA");

            entity.ToTable("auth_company");

            entity.HasIndex(e => e.CreateTime, "AUTH_COMPANY_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_COMPANY_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AdminName)
                .HasMaxLength(50)
                .HasColumnName("admin_name");
            entity.Property(e => e.AdminPwd)
                .HasMaxLength(50)
                .HasColumnName("admin_pwd");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttDistance).HasColumnName("att_distance");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyAddress)
                .HasMaxLength(255)
                .HasColumnName("company_address");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(200)
                .HasColumnName("company_name");
            entity.Property(e => e.ContactName)
                .HasMaxLength(50)
                .HasColumnName("contact_name");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("email");
            entity.Property(e => e.Latitude)
                .HasMaxLength(50)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasMaxLength(50)
                .HasColumnName("longitude");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .HasColumnName("status");
            entity.Property(e => e.Telephone)
                .HasMaxLength(50)
                .HasColumnName("telephone");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthDepartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_dep__3213E83F740D9126");

            entity.ToTable("auth_department");

            entity.HasIndex(e => e.CreateTime, "AUTH_DEPARTMENT_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_DEPARTMENT_UPT_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitCode)
                .HasMaxLength(30)
                .HasColumnName("init_code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.Sort).HasColumnName("sort");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKr3a1jtk03b8b186kpwqsvu6qc");

            entity.HasMany(d => d.AuthUsers).WithMany(p => p.AuthDepts)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthUserDept",
                    r => r.HasOne<AuthUser>().WithMany()
                        .HasForeignKey("AuthUserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKl61mxxa2rq36amgudy9yey1xc"),
                    l => l.HasOne<AuthDepartment>().WithMany()
                        .HasForeignKey("AuthDeptId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK17gxgrsc0fh91kbarbwdhr3fp"),
                    j =>
                    {
                        j.HasKey("AuthDeptId", "AuthUserId").HasName("PK__auth_use__668D7FA51296024A");
                        j.ToTable("auth_user_dept");
                        j.IndexerProperty<string>("AuthDeptId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_dept_id");
                        j.IndexerProperty<string>("AuthUserId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_user_id");
                    });
        });

        modelBuilder.Entity<AuthPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_per__3213E83F684663F6");

            entity.ToTable("auth_permission");

            entity.HasIndex(e => e.CreateTime, "AUTH_PERMISSION_CRT_TIME_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_PERMISSION_UPT_TIME_IDX");

            entity.HasIndex(e => e.Code, "UK_somba37al7jncqwbq818vx13e").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActionLink)
                .HasMaxLength(255)
                .HasColumnName("action_link");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthPermissionParentId)
                .HasMaxLength(50)
                .HasColumnName("auth_permission_parent_id");
            entity.Property(e => e.Available)
                .HasMaxLength(10)
                .HasColumnName("available");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Img)
                .HasMaxLength(120)
                .HasColumnName("img");
            entity.Property(e => e.ImgHover)
                .HasMaxLength(150)
                .HasColumnName("img_hover");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OrderNo).HasColumnName("order_no");
            entity.Property(e => e.Permission)
                .HasMaxLength(128)
                .HasColumnName("permission");
            entity.Property(e => e.ResourceType)
                .HasMaxLength(255)
                .HasColumnName("resource_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.AuthPermissionParent).WithMany(p => p.InverseAuthPermissionParent)
                .HasForeignKey(d => d.AuthPermissionParentId)
                .HasConstraintName("FKbiyhkakl58d4fh1urfoya49hr");

            entity.HasMany(d => d.AuthRoles).WithMany(p => p.AuthPermissions)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthRolePermission",
                    r => r.HasOne<AuthRole>().WithMany()
                        .HasForeignKey("AuthRoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK7ndbee91kroysycq5ddjjnipn"),
                    l => l.HasOne<AuthPermission>().WithMany()
                        .HasForeignKey("AuthPermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKqgnjvxbqwtepqgvy9bgh37t6p"),
                    j =>
                    {
                        j.HasKey("AuthPermissionId", "AuthRoleId").HasName("PK__auth_rol__A2D97F9ABCCC28C5");
                        j.ToTable("auth_role_permission");
                        j.IndexerProperty<string>("AuthPermissionId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_permission_id");
                        j.IndexerProperty<string>("AuthRoleId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_role_id");
                    });
        });

        modelBuilder.Entity<AuthRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_rol__3213E83FB5A2BD73");

            entity.ToTable("auth_role");

            entity.HasIndex(e => e.CreateTime, "AUTH_ROLE_CRT_TIME_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_ROLE_UPT_TIME_IDX");

            entity.HasIndex(e => e.Code, "UK_k8dhmc0q3l9h59gv9gjeokib0").IsUnique();

            entity.HasIndex(e => e.Name, "UK_lc1sij60969nsgl5cy8bfgbsm").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(200)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.AuthUsers).WithMany(p => p.AuthRoles)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthUserRole",
                    r => r.HasOne<AuthUser>().WithMany()
                        .HasForeignKey("AuthUserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKptn1b1vvejcvel3tq402eyl2c"),
                    l => l.HasOne<AuthRole>().WithMany()
                        .HasForeignKey("AuthRoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKn1lpth3d429d22yj3g9eg7743"),
                    j =>
                    {
                        j.HasKey("AuthRoleId", "AuthUserId").HasName("PK__auth_use__3CB9AE5F3D9EF897");
                        j.ToTable("auth_user_role");
                        j.IndexerProperty<string>("AuthRoleId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_role_id");
                        j.IndexerProperty<string>("AuthUserId")
                            .HasMaxLength(50)
                            .HasColumnName("auth_user_id");
                    });
        });

        modelBuilder.Entity<AuthSecurityParam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_sec__3213E83FE2F0358F");

            entity.ToTable("auth_security_param");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DateValue)
                .HasColumnType("datetime")
                .HasColumnName("date_value");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Value)
                .HasMaxLength(255)
                .HasColumnName("value");
        });

        modelBuilder.Entity<AuthShortcutMenu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_sho__3213E83F200E10C3");

            entity.ToTable("auth_shortcut_menu");

            entity.HasIndex(e => e.AuthPermissionId, "AUTH_SM_PERM_ID_IDX");

            entity.HasIndex(e => e.AuthUserId, "AUTH_SM_USER_ID_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthPermissionId)
                .HasMaxLength(50)
                .HasColumnName("auth_permission_id");
            entity.Property(e => e.AuthUserId)
                .HasMaxLength(50)
                .HasColumnName("auth_user_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__auth_use__3213E83F7B043F8A");

            entity.ToTable("auth_user");

            entity.HasIndex(e => e.CreateTime, "AUTH_USER_CRT_IDX");

            entity.HasIndex(e => e.UpdateTime, "AUTH_USER_UPT_IDX");

            entity.HasIndex(e => e.Username, "UK_t1iph3dfc25ukwcl9xemtnojn").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsStaff).HasColumnName("is_staff");
            entity.Property(e => e.IsSuperuser).HasColumnName("is_superuser");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.LoginPwd)
                .HasMaxLength(128)
                .HasColumnName("login_pwd");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .HasColumnName("phone");
            entity.Property(e => e.PwdCreateTime)
                .HasColumnType("datetime")
                .HasColumnName("pwd_create_time");
            entity.Property(e => e.PwdInitFlag)
                .HasMaxLength(10)
                .HasColumnName("pwd_init_flag");
            entity.Property(e => e.Salt)
                .HasMaxLength(50)
                .HasColumnName("salt");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserLoginLimit).HasColumnName("user_login_limit");
            entity.Property(e => e.UserType)
                .HasMaxLength(2)
                .HasColumnName("user_type");
            entity.Property(e => e.Username)
                .HasMaxLength(30)
                .HasColumnName("username");
        });

        modelBuilder.Entity<BaseCustomReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_cus__3213E83FAE014B2D");

            entity.ToTable("base_custom_report");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(20)
                .HasColumnName("module_code");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ReportType)
                .HasMaxLength(50)
                .HasColumnName("report_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseCustomReportField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_cus__3213E83F4DD9B7A1");

            entity.ToTable("base_custom_report_field");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CustomReportId)
                .HasMaxLength(50)
                .HasColumnName("custom_report_id");
            entity.Property(e => e.FieldLabel)
                .HasMaxLength(50)
                .HasColumnName("field_label");
            entity.Property(e => e.FieldName)
                .HasMaxLength(50)
                .HasColumnName("field_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SortNo).HasColumnName("sort_no");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseDbbackup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_dbb__3213E83FADC8262E");

            entity.ToTable("base_dbbackup");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BackupPath)
                .HasMaxLength(200)
                .HasColumnName("backup_path");
            entity.Property(e => e.BackupResult).HasColumnName("backup_result");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DbVersion)
                .HasMaxLength(20)
                .HasColumnName("db_version");
            entity.Property(e => e.FileName)
                .HasMaxLength(200)
                .HasColumnName("file_name");
            entity.Property(e => e.FileType).HasColumnName("file_type");
            entity.Property(e => e.IsImme).HasColumnName("is_imme");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseDictionary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_dic__3213E83F77420051");

            entity.ToTable("base_dictionary");

            entity.HasIndex(e => e.Code, "UK_t12cl0q8u2dybvlcqrprd5o4x").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(60)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsAllowModify).HasColumnName("is_allow_modify");
            entity.Property(e => e.ModuleName)
                .HasMaxLength(50)
                .HasColumnName("module_name");
            entity.Property(e => e.Name)
                .HasMaxLength(60)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseDictionaryValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_dic__3213E83F5AF74D4E");

            entity.ToTable("base_dictionary_value");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(60)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DictId)
                .HasMaxLength(50)
                .HasColumnName("dict_id");
            entity.Property(e => e.DictValue)
                .HasMaxLength(100)
                .HasColumnName("dict_value");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.Sort).HasColumnName("sort");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dict).WithMany(p => p.BaseDictionaryValues)
                .HasForeignKey(d => d.DictId)
                .HasConstraintName("FKe5i41ofoctd1bw4fstp1myhk7");
        });

        modelBuilder.Entity<BaseLangRe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_lan__3213E83F63D87F2C");

            entity.ToTable("base_lang_res");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsUnconformity).HasColumnName("is_unconformity");
            entity.Property(e => e.LangId)
                .HasMaxLength(50)
                .HasColumnName("lang_id");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("module_code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ProOrder).HasColumnName("pro_order");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Lang).WithMany(p => p.BaseLangRes)
                .HasForeignKey(d => d.LangId)
                .HasConstraintName("FK9lkgvbb025ltfm0yj0sia736s");
        });

        modelBuilder.Entity<BaseLanguage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_lan__3213E83F174D807D");

            entity.ToTable("base_language");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BuildInFlag).HasColumnName("build_in_flag");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseMail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_mai__3213E83FF92BBAC1");

            entity.ToTable("base_mail");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Attachments)
                .HasMaxLength(600)
                .HasColumnName("attachments");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CommitTime)
                .HasColumnType("datetime")
                .HasColumnName("commit_time");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content)
                .HasMaxLength(600)
                .HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Receiver)
                .HasMaxLength(600)
                .HasColumnName("receiver");
            entity.Property(e => e.Ret).HasColumnName("ret");
            entity.Property(e => e.RetMessage)
                .HasMaxLength(200)
                .HasColumnName("ret_message");
            entity.Property(e => e.SendTime)
                .HasColumnType("datetime")
                .HasColumnName("send_time");
            entity.Property(e => e.Sender)
                .HasMaxLength(100)
                .HasColumnName("sender");
            entity.Property(e => e.Subject)
                .HasMaxLength(50)
                .HasColumnName("subject");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseMediaFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_med__3213E83FF0A86900");

            entity.ToTable("base_media_file");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FileSize)
                .HasMaxLength(100)
                .HasColumnName("file_size");
            entity.Property(e => e.FileType)
                .HasMaxLength(2)
                .HasColumnName("file_type");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Path)
                .HasMaxLength(100)
                .HasColumnName("path");
            entity.Property(e => e.Suffix)
                .HasMaxLength(15)
                .HasColumnName("suffix");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_mes__3213E83F596B5FE9");

            entity.ToTable("base_message");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessCode)
                .HasMaxLength(255)
                .HasColumnName("business_code");
            entity.Property(e => e.BusinessId)
                .HasMaxLength(255)
                .HasColumnName("business_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content)
                .HasMaxLength(250)
                .HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.ExpireTime)
                .HasColumnType("datetime")
                .HasColumnName("expire_time");
            entity.Property(e => e.ExtendJson).HasColumnName("extend_json");
            entity.Property(e => e.Href)
                .HasMaxLength(511)
                .HasColumnName("href");
            entity.Property(e => e.HrefTitle)
                .HasMaxLength(50)
                .HasColumnName("href_title");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ReceiverId)
                .HasMaxLength(50)
                .HasColumnName("receiver_id");
            entity.Property(e => e.RemindTime)
                .HasColumnType("datetime")
                .HasColumnName("remind_time");
            entity.Property(e => e.RemindType)
                .HasMaxLength(50)
                .HasColumnName("remind_type");
            entity.Property(e => e.SortNum).HasColumnName("sort_num");
            entity.Property(e => e.Status)
                .HasMaxLength(2)
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseOplog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_opl__3213E83F51572D79");

            entity.ToTable("base_oplog");

            entity.HasIndex(e => e.CreateTime, "BASE_OPLOG_CREATE_TIME_IDX");

            entity.HasIndex(e => e.UpdateTime, "BASE_OPLOG_UPDATE_TIME_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CostTime).HasColumnName("cost_time");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpIp)
                .HasMaxLength(40)
                .HasColumnName("op_ip");
            entity.Property(e => e.OpObject)
                .HasMaxLength(200)
                .HasColumnName("op_object");
            entity.Property(e => e.OpResult).HasColumnName("op_result");
            entity.Property(e => e.OpSys)
                .HasMaxLength(40)
                .HasColumnName("op_sys");
            entity.Property(e => e.OpTime)
                .HasColumnType("datetime")
                .HasColumnName("op_time");
            entity.Property(e => e.OpType)
                .HasMaxLength(200)
                .HasColumnName("op_type");
            entity.Property(e => e.OpUserId)
                .HasMaxLength(50)
                .HasColumnName("op_user_id");
            entity.Property(e => e.OpUsername)
                .HasMaxLength(30)
                .HasColumnName("op_username");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BasePrintParam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_pri__3213E83F7F0D2FE9");

            entity.ToTable("base_print_param");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Align)
                .HasMaxLength(50)
                .HasColumnName("align");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Cell)
                .HasMaxLength(100)
                .HasColumnName("cell");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .HasColumnName("color");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Direction)
                .HasMaxLength(50)
                .HasColumnName("direction");
            entity.Property(e => e.FontFamily)
                .HasMaxLength(50)
                .HasColumnName("font_family");
            entity.Property(e => e.FontSize)
                .HasMaxLength(50)
                .HasColumnName("font_size");
            entity.Property(e => e.Height)
                .HasMaxLength(50)
                .HasColumnName("height");
            entity.Property(e => e.LeftPoint)
                .HasMaxLength(50)
                .HasColumnName("left_point");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PrintType)
                .HasMaxLength(50)
                .HasColumnName("print_type");
            entity.Property(e => e.PrintValue)
                .HasMaxLength(100)
                .HasColumnName("print_value");
            entity.Property(e => e.Style)
                .HasMaxLength(50)
                .HasColumnName("style");
            entity.Property(e => e.TemplateId)
                .HasMaxLength(50)
                .HasColumnName("template_id");
            entity.Property(e => e.TopPoint)
                .HasMaxLength(50)
                .HasColumnName("top_point");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Width)
                .HasMaxLength(50)
                .HasColumnName("width");

            entity.HasOne(d => d.Template).WithMany(p => p.BasePrintParams)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("FKkmfyytipp8qn4swj3tgsegaym");
        });

        modelBuilder.Entity<BasePrintTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_pri__3213E83F2C06EC3C");

            entity.ToTable("base_print_template");

            entity.HasIndex(e => e.Code, "UK_ie7bwyfnnve31rn9rx18cx97e").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.ModuleCode)
                .HasMaxLength(50)
                .HasColumnName("module_code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Orientation).HasColumnName("orientation");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Width).HasColumnName("width");
        });

        modelBuilder.Entity<BaseRegister>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_reg__3213E83FEE4E86A4");

            entity.ToTable("base_register");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthorizationTime)
                .HasColumnType("datetime")
                .HasColumnName("authorization_time");
            entity.Property(e => e.AuthorizedValidtime)
                .HasColumnType("datetime")
                .HasColumnName("authorized_validtime");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ClientName)
                .HasMaxLength(100)
                .HasColumnName("client_name");
            entity.Property(e => e.ClientType)
                .HasMaxLength(2)
                .HasColumnName("client_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IsActivation).HasColumnName("is_activation");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RegistrationCode)
                .HasMaxLength(50)
                .HasColumnName("registration_code");
            entity.Property(e => e.RegistrationKey)
                .HasMaxLength(300)
                .HasColumnName("registration_key");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseSysparam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_sys__3213E83FDDB114E9");

            entity.ToTable("base_sysparam");

            entity.HasIndex(e => e.ParamName, "UK_g08ppis9a0u7vpbj80ntlfgub").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.IsVisible).HasColumnName("is_visible");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParamName)
                .HasMaxLength(50)
                .HasColumnName("param_name");
            entity.Property(e => e.ParamValue)
                .HasMaxLength(300)
                .HasColumnName("param_value");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseTimeSeg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_tim__3213E83F12D582F8");

            entity.ToTable("base_time_seg");

            entity.HasIndex(e => e.Name, "UK_tlp1q5d4nluqq2wtu7fdvspjs").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<BaseTimeSegSlice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__base_tim__3213E83F43D4522F");

            entity.ToTable("base_time_seg_slice");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BaseTimeSeg)
                .HasMaxLength(50)
                .HasColumnName("base_time_seg");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasMaxLength(50)
                .HasColumnName("end_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasMaxLength(50)
                .HasColumnName("start_time");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.BaseTimeSegNavigation).WithMany(p => p.BaseTimeSegSlices)
                .HasForeignKey(d => d.BaseTimeSeg)
                .HasConstraintName("FKj40o5164035a04wvhldgtldte");
        });

        modelBuilder.Entity<DataSource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__data_sou__3213E83FD9E367C0");

            entity.ToTable("data_source");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DbName)
                .HasMaxLength(255)
                .HasColumnName("db_name");
            entity.Property(e => e.Ip)
                .HasMaxLength(255)
                .HasColumnName("ip");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Port)
                .HasMaxLength(255)
                .HasColumnName("port");
            entity.Property(e => e.SoftVersion)
                .HasMaxLength(255)
                .HasColumnName("soft_version");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .HasColumnName("username");
        });

        modelBuilder.Entity<FlwChannelDefinition>(entity =>
        {
            entity.ToTable("FLW_CHANNEL_DEFINITION");

            entity.HasIndex(e => new { e.Key, e.Version, e.TenantId }, "ACT_IDX_CHANNEL_DEF_UNIQ").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.Implementation)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("IMPLEMENTATION_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("KEY_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NAME_");
            entity.Property(e => e.ResourceName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("RESOURCE_NAME_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TYPE_");
            entity.Property(e => e.Version).HasColumnName("VERSION_");
        });

        modelBuilder.Entity<FlwEvDatabasechangelog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FLW_EV_DATABASECHANGELOG");

            entity.Property(e => e.Author)
                .HasMaxLength(255)
                .HasColumnName("AUTHOR");
            entity.Property(e => e.Comments)
                .HasMaxLength(255)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Contexts)
                .HasMaxLength(255)
                .HasColumnName("CONTEXTS");
            entity.Property(e => e.Dateexecuted)
                .HasPrecision(3)
                .HasColumnName("DATEEXECUTED");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(10)
                .HasColumnName("DEPLOYMENT_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Exectype)
                .HasMaxLength(10)
                .HasColumnName("EXECTYPE");
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .HasColumnName("FILENAME");
            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .HasColumnName("ID");
            entity.Property(e => e.Labels)
                .HasMaxLength(255)
                .HasColumnName("LABELS");
            entity.Property(e => e.Liquibase)
                .HasMaxLength(20)
                .HasColumnName("LIQUIBASE");
            entity.Property(e => e.Md5sum)
                .HasMaxLength(35)
                .HasColumnName("MD5SUM");
            entity.Property(e => e.Orderexecuted).HasColumnName("ORDEREXECUTED");
            entity.Property(e => e.Tag)
                .HasMaxLength(255)
                .HasColumnName("TAG");
        });

        modelBuilder.Entity<FlwEvDatabasechangeloglock>(entity =>
        {
            entity.ToTable("FLW_EV_DATABASECHANGELOGLOCK");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Locked).HasColumnName("LOCKED");
            entity.Property(e => e.Lockedby)
                .HasMaxLength(255)
                .HasColumnName("LOCKEDBY");
            entity.Property(e => e.Lockgranted)
                .HasPrecision(3)
                .HasColumnName("LOCKGRANTED");
        });

        modelBuilder.Entity<FlwEventDefinition>(entity =>
        {
            entity.ToTable("FLW_EVENT_DEFINITION");

            entity.HasIndex(e => new { e.Key, e.Version, e.TenantId }, "ACT_IDX_EVENT_DEF_UNIQ").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION_");
            entity.Property(e => e.Key)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("KEY_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NAME_");
            entity.Property(e => e.ResourceName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("RESOURCE_NAME_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Version).HasColumnName("VERSION_");
        });

        modelBuilder.Entity<FlwEventDeployment>(entity =>
        {
            entity.ToTable("FLW_EVENT_DEPLOYMENT");

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID_");
            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_");
            entity.Property(e => e.DeployTime)
                .HasColumnType("datetime")
                .HasColumnName("DEPLOY_TIME_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NAME_");
            entity.Property(e => e.ParentDeploymentId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PARENT_DEPLOYMENT_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TENANT_ID_");
        });

        modelBuilder.Entity<FlwEventResource>(entity =>
        {
            entity.ToTable("FLW_EVENT_RESOURCE");

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID_");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DEPLOYMENT_ID_");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NAME_");
            entity.Property(e => e.ResourceBytes).HasColumnName("RESOURCE_BYTES_");
        });

        modelBuilder.Entity<FlwRuBatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FLW_RU_B__C4971C0F38425AB6");

            entity.ToTable("FLW_RU_BATCH");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.BatchDocId)
                .HasMaxLength(64)
                .HasColumnName("BATCH_DOC_ID_");
            entity.Property(e => e.CompleteTime)
                .HasColumnType("datetime")
                .HasColumnName("COMPLETE_TIME_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.SearchKey)
                .HasMaxLength(255)
                .HasColumnName("SEARCH_KEY_");
            entity.Property(e => e.SearchKey2)
                .HasMaxLength(255)
                .HasColumnName("SEARCH_KEY2_");
            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .HasColumnName("STATUS_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(64)
                .HasColumnName("TYPE_");
        });

        modelBuilder.Entity<FlwRuBatchPart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FLW_RU_B__C4971C0F62D1EDF2");

            entity.ToTable("FLW_RU_BATCH_PART");

            entity.HasIndex(e => e.BatchId, "FLW_IDX_BATCH_PART");

            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID_");
            entity.Property(e => e.BatchId)
                .HasMaxLength(64)
                .HasColumnName("BATCH_ID_");
            entity.Property(e => e.CompleteTime)
                .HasColumnType("datetime")
                .HasColumnName("COMPLETE_TIME_");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_TIME_");
            entity.Property(e => e.ResultDocId)
                .HasMaxLength(64)
                .HasColumnName("RESULT_DOC_ID_");
            entity.Property(e => e.Rev).HasColumnName("REV_");
            entity.Property(e => e.ScopeId)
                .HasMaxLength(64)
                .HasColumnName("SCOPE_ID_");
            entity.Property(e => e.ScopeType)
                .HasMaxLength(64)
                .HasColumnName("SCOPE_TYPE_");
            entity.Property(e => e.SearchKey)
                .HasMaxLength(255)
                .HasColumnName("SEARCH_KEY_");
            entity.Property(e => e.SearchKey2)
                .HasMaxLength(255)
                .HasColumnName("SEARCH_KEY2_");
            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .HasColumnName("STATUS_");
            entity.Property(e => e.SubScopeId)
                .HasMaxLength(64)
                .HasColumnName("SUB_SCOPE_ID_");
            entity.Property(e => e.TenantId)
                .HasMaxLength(255)
                .HasColumnName("TENANT_ID_");
            entity.Property(e => e.Type)
                .HasMaxLength(64)
                .HasColumnName("TYPE_");

            entity.HasOne(d => d.Batch).WithMany(p => p.FlwRuBatchParts)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FLW_FK_BATCH_PART_PARENT");
        });

        modelBuilder.Entity<ParkAccdoor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_acc__3213E83F3E60B5B7");

            entity.ToTable("park_accdoor");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ChannelId)
                .HasMaxLength(50)
                .HasColumnName("channel_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceAlias)
                .HasMaxLength(50)
                .HasColumnName("device_alias");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(50)
                .HasColumnName("device_id");
            entity.Property(e => e.DeviceType).HasColumnName("device_type");
            entity.Property(e => e.DoorId)
                .HasMaxLength(50)
                .HasColumnName("door_id");
            entity.Property(e => e.DoorName)
                .HasMaxLength(50)
                .HasColumnName("door_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Channel).WithMany(p => p.ParkAccdoors)
                .HasForeignKey(d => d.ChannelId)
                .HasConstraintName("FKpkmc2d6f99cvqkm2ncqpeq4i4");
        });

        modelBuilder.Entity<ParkAuthorize>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_aut__3213E83FD5D91407");

            entity.ToTable("park_authorize");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumberId)
                .HasMaxLength(50)
                .HasColumnName("car_number_id");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Debt).HasColumnName("debt");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.FixedChargeId)
                .HasMaxLength(50)
                .HasColumnName("fixed_charge_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkPersonId)
                .HasMaxLength(50)
                .HasColumnName("park_person_id");
            entity.Property(e => e.ParkingspaceId)
                .HasMaxLength(50)
                .HasColumnName("parkingspace_id");
            entity.Property(e => e.SourceType)
                .HasMaxLength(10)
                .HasColumnName("source_type");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.CarNumber).WithMany(p => p.ParkAuthorizes)
                .HasForeignKey(d => d.CarNumberId)
                .HasConstraintName("FKb7qtsrq6i1d15kj0rfr96vtwq");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkAuthorizes)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FKogygmdc6vp04hq1chyi0vhggd");

            entity.HasOne(d => d.FixedCharge).WithMany(p => p.ParkAuthorizes)
                .HasForeignKey(d => d.FixedChargeId)
                .HasConstraintName("FKtbyabfxlkffeoaxuadxpu2hy0");

            entity.HasOne(d => d.ParkPerson).WithMany(p => p.ParkAuthorizes)
                .HasForeignKey(d => d.ParkPersonId)
                .HasConstraintName("FK27n8mqy7lrbg8ulogeo2qdtjb");

            entity.HasOne(d => d.Parkingspace).WithMany(p => p.ParkAuthorizes)
                .HasForeignKey(d => d.ParkingspaceId)
                .HasConstraintName("FK20c913ugvbih71a79baye74nw");

            entity.HasMany(d => d.EntranceAreas).WithMany(p => p.Authorizes)
                .UsingEntity<Dictionary<string, object>>(
                    "ParkAuthorizeArea",
                    r => r.HasOne<ParkEntranceArea>().WithMany()
                        .HasForeignKey("EntranceAreaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKqgi3unx2gh6k5pcygfr1m0sie"),
                    l => l.HasOne<ParkAuthorize>().WithMany()
                        .HasForeignKey("AuthorizeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKgyemcgq7suko6ck4ljoh6x1uw"),
                    j =>
                    {
                        j.HasKey("AuthorizeId", "EntranceAreaId").HasName("PK__park_aut__22D29A32A1139991");
                        j.ToTable("park_authorize_area");
                        j.IndexerProperty<string>("AuthorizeId")
                            .HasMaxLength(50)
                            .HasColumnName("authorize_id");
                        j.IndexerProperty<string>("EntranceAreaId")
                            .HasMaxLength(50)
                            .HasColumnName("entrance_area_id");
                    });
        });

        modelBuilder.Entity<ParkBlackWhite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_bla__3213E83F947371D2");

            entity.ToTable("park_black_white");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarArea)
                .HasMaxLength(10)
                .HasColumnName("car_area");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.SourceType)
                .HasMaxLength(10)
                .HasColumnName("source_type");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.StratTime)
                .HasColumnType("datetime")
                .HasColumnName("strat_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkCarNumber>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_car__3213E83F35212A10");

            entity.ToTable("park_car_number");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarArea)
                .HasMaxLength(10)
                .HasColumnName("car_area");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CardNo)
                .HasMaxLength(100)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingLot)
                .HasMaxLength(200)
                .HasColumnName("parking_lot");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.SourceType)
                .HasMaxLength(10)
                .HasColumnName("source_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Person).WithMany(p => p.ParkCarNumbers)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK4ecovk4eyoxcwuuyiihjc38s");
        });

        modelBuilder.Entity<ParkCarType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_car__3213E83F2433BBF7");

            entity.ToTable("park_car_type");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("code");
            entity.Property(e => e.ColorStatus).HasColumnName("color_status");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PlateColor)
                .HasMaxLength(255)
                .HasColumnName("plate_color");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasColumnName("remark");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkChangeShift>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_cha__3213E83F7B472D8E");

            entity.ToTable("park_change_shifts");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActualAmount).HasColumnName("actual_amount");
            entity.Property(e => e.AdvanceAmount).HasColumnName("advance_amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");
            entity.Property(e => e.DutyId)
                .HasMaxLength(255)
                .HasColumnName("duty_id");
            entity.Property(e => e.DutyName)
                .HasMaxLength(100)
                .HasColumnName("duty_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.FreeoutCarNum).HasColumnName("freeout_car_num");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpenByHandNum).HasColumnName("open_by_hand_num");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount");
            entity.Property(e => e.Turnover).HasColumnName("turnover");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WorkrecordId)
                .HasMaxLength(255)
                .HasColumnName("workrecord_id");
        });

        modelBuilder.Entity<ParkChannel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_cha__3213E83FD309B55E");

            entity.ToTable("park_channel");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardDeviceType).HasColumnName("card_device_type");
            entity.Property(e => e.ChannelCode)
                .HasMaxLength(255)
                .HasColumnName("channel_code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EnableTicket)
                .HasMaxLength(255)
                .HasColumnName("enable_ticket");
            entity.Property(e => e.EndTime)
                .HasMaxLength(50)
                .HasColumnName("end_time");
            entity.Property(e => e.LimitMode).HasColumnName("limit_mode");
            entity.Property(e => e.MonthcarOpenType).HasColumnName("monthcar_open_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpengageDeviceid).HasColumnName("opengage_deviceid");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.PavilioId)
                .HasMaxLength(50)
                .HasColumnName("pavilio_id");
            entity.Property(e => e.PictureCaptureMode).HasColumnName("picture_capture_mode");
            entity.Property(e => e.Port)
                .HasMaxLength(20)
                .HasColumnName("port");
            entity.Property(e => e.RestrictVehicletype)
                .HasMaxLength(200)
                .HasColumnName("restrict_vehicletype");
            entity.Property(e => e.StartTime)
                .HasMaxLength(50)
                .HasColumnName("start_time");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.TempcarOpenType).HasColumnName("tempcar_open_type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Pavilio).WithMany(p => p.ParkChannels)
                .HasForeignKey(d => d.PavilioId)
                .HasConstraintName("FKhse4an5aucrfshdudj3hwvufq");
        });

        modelBuilder.Entity<ParkChargingParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_cha__3213E83F4F370973");

            entity.ToTable("park_charging_parameter");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(20)
                .HasColumnName("car_number");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.HaveFees).HasColumnName("have_fees");
            entity.Property(e => e.LastCheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("last_check_in_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkDailyReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dai__3213E83F11B5B3C9");

            entity.ToTable("park_daily_report");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActualAmount).HasColumnName("actual_amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAmount).HasColumnName("auth_amount");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");
            entity.Property(e => e.FreeoutCarNum).HasColumnName("freeout_car_num");
            entity.Property(e => e.OnlineAmount).HasColumnName("online_amount");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpenByHandNum).HasColumnName("open_by_hand_num");
            entity.Property(e => e.PavilioAmount).HasColumnName("pavilio_amount");
            entity.Property(e => e.RecordTime)
                .HasMaxLength(255)
                .HasColumnName("record_time");
            entity.Property(e => e.Turnover).HasColumnName("turnover");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dev__3213E83F02C56628");

            entity.ToTable("park_device");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AlgorithmVersion)
                .HasMaxLength(50)
                .HasColumnName("algorithm_version");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Avoption).HasColumnName("avoption");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ChannelId)
                .HasMaxLength(50)
                .HasColumnName("channel_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceAlias)
                .HasMaxLength(50)
                .HasColumnName("device_alias");
            entity.Property(e => e.DeviceType).HasColumnName("device_type");
            entity.Property(e => e.DisplayType).HasColumnName("display_type");
            entity.Property(e => e.FirmVersion)
                .HasMaxLength(50)
                .HasColumnName("firm_version");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(100)
                .HasColumnName("ip_address");
            entity.Property(e => e.LprDeviceType).HasColumnName("lpr_device_type");
            entity.Property(e => e.MacAddress)
                .HasMaxLength(100)
                .HasColumnName("mac_address");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.P2p)
                .HasMaxLength(20)
                .HasColumnName("p2p");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.Password)
                .HasMaxLength(30)
                .HasColumnName("password");
            entity.Property(e => e.Port).HasColumnName("port");
            entity.Property(e => e.Priorities).HasColumnName("priorities");
            entity.Property(e => e.Protype)
                .HasMaxLength(30)
                .HasColumnName("protype");
            entity.Property(e => e.RtspUrl)
                .HasMaxLength(100)
                .HasColumnName("rtsp_url");
            entity.Property(e => e.SdkVersion)
                .HasMaxLength(50)
                .HasColumnName("sdk_version");
            entity.Property(e => e.Sn)
                .HasMaxLength(30)
                .HasColumnName("sn");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Username)
                .HasMaxLength(30)
                .HasColumnName("username");
            entity.Property(e => e.Vendorstype)
                .HasMaxLength(30)
                .HasColumnName("vendorstype");

            entity.HasOne(d => d.Channel).WithMany(p => p.ParkDevices)
                .HasForeignKey(d => d.ChannelId)
                .HasConstraintName("FKmr738m37i889vkmosyq9s9ehc");
        });

        modelBuilder.Entity<ParkDeviceOprecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dev__3213E83F3FF2AC4D");

            entity.ToTable("park_device_oprecord");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevIpaddress)
                .HasMaxLength(30)
                .HasColumnName("dev_ipaddress");
            entity.Property(e => e.DevName)
                .HasMaxLength(100)
                .HasColumnName("dev_name");
            entity.Property(e => e.OpIds).HasColumnName("op_ids");
            entity.Property(e => e.OpNames).HasColumnName("op_names");
            entity.Property(e => e.OpRet).HasColumnName("op_ret");
            entity.Property(e => e.OpRetName)
                .HasMaxLength(255)
                .HasColumnName("op_ret_name");
            entity.Property(e => e.OpTime)
                .HasColumnType("datetime")
                .HasColumnName("op_time");
            entity.Property(e => e.OpType)
                .HasMaxLength(30)
                .HasColumnName("op_type");
            entity.Property(e => e.OpTypeName)
                .HasMaxLength(255)
                .HasColumnName("op_type_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkDeviceOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dev__3213E83F8FA75E08");

            entity.ToTable("park_device_option");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DevId)
                .HasMaxLength(50)
                .HasColumnName("dev_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OptionName)
                .HasMaxLength(100)
                .HasColumnName("option_name");
            entity.Property(e => e.OptionType).HasColumnName("option_type");
            entity.Property(e => e.OptionValue)
                .HasMaxLength(100)
                .HasColumnName("option_value");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Dev).WithMany(p => p.ParkDeviceOptions)
                .HasForeignKey(d => d.DevId)
                .HasConstraintName("FK4l11xw5e6c3y6ska9v16gc68d");
        });

        modelBuilder.Entity<ParkDiscountStrategy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dis__3213E83F13114334");

            entity.ToTable("park_discount_strategy");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeductibleAmount).HasColumnName("deductible_amount");
            entity.Property(e => e.DeductibleHours).HasColumnName("deductible_hours");
            entity.Property(e => e.DeductiblePercent).HasColumnName("deductible_percent");
            entity.Property(e => e.DiscountType).HasColumnName("discount_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkDisplayDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dis__3213E83F5B869044");

            entity.ToTable("park_display_device");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FontSize)
                .HasMaxLength(10)
                .HasColumnName("font_size");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(100)
                .HasColumnName("ip_address");
            entity.Property(e => e.LcdBright).HasColumnName("lcd_bright");
            entity.Property(e => e.LineType)
                .HasMaxLength(10)
                .HasColumnName("line_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkDeviceId)
                .HasMaxLength(50)
                .HasColumnName("park_device_id");
            entity.Property(e => e.ParkParkingAreaId)
                .HasMaxLength(50)
                .HasColumnName("park_parking_area_id");
            entity.Property(e => e.Port).HasColumnName("port");
            entity.Property(e => e.ScreenHeight).HasColumnName("screen_height");
            entity.Property(e => e.ScreenWidth).HasColumnName("screen_width");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.ParkDevice).WithMany(p => p.ParkDisplayDevices)
                .HasForeignKey(d => d.ParkDeviceId)
                .HasConstraintName("FK4291dej6jvxu5kq127q77t62k");

            entity.HasOne(d => d.ParkParkingArea).WithMany(p => p.ParkDisplayDevices)
                .HasForeignKey(d => d.ParkParkingAreaId)
                .HasConstraintName("FK6s3yuiicncu4r4yg3rlo8l1yh");
        });

        modelBuilder.Entity<ParkDoubleverifyAccdevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_dou__3213E83FDD78FFDF");

            entity.ToTable("park_doubleverify_accdevice");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccDeviceId)
                .HasMaxLength(255)
                .HasColumnName("acc_device_id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BoundChannelId)
                .HasMaxLength(255)
                .HasColumnName("bound_channel_id");
            entity.Property(e => e.BoundChannelName)
                .HasMaxLength(255)
                .HasColumnName("bound_channel_name");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DeviceModule)
                .HasMaxLength(50)
                .HasColumnName("device_module");
            entity.Property(e => e.DoorId)
                .HasMaxLength(255)
                .HasColumnName("door_id");
            entity.Property(e => e.DoorName)
                .HasMaxLength(255)
                .HasColumnName("door_name");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkEntranceArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_ent__3213E83F7636E9CF");

            entity.ToTable("park_entrance_area");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingAreaId)
                .HasMaxLength(50)
                .HasColumnName("parking_area_id");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.ParkingArea).WithMany(p => p.ParkEntranceAreas)
                .HasForeignKey(d => d.ParkingAreaId)
                .HasConstraintName("FKgnqt0b1c2erw9louq39f31pp4");
        });

        modelBuilder.Entity<ParkFinancialStatement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_fin__3213E83F5D7D10C8");

            entity.ToTable("park_financial_statements");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ChangeShiftsId)
                .HasMaxLength(50)
                .HasColumnName("change_shifts_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.ConfirmMoney).HasColumnName("confirm_money");
            entity.Property(e => e.ConfirmUserName)
                .HasMaxLength(100)
                .HasColumnName("confirm_user_name");
            entity.Property(e => e.ConfirmUserid)
                .HasMaxLength(255)
                .HasColumnName("confirm_userid");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Opttime)
                .HasColumnType("datetime")
                .HasColumnName("opttime");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.ChangeShifts).WithMany(p => p.ParkFinancialStatements)
                .HasForeignKey(d => d.ChangeShiftsId)
                .HasConstraintName("FKi4fi8v61hw89ksi3ajkwwas1l");
        });

        modelBuilder.Entity<ParkFixedCharge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_fix__3213E83F3418EF8C");

            entity.ToTable("park_fixed_charge");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BillingMethod).HasColumnName("billing_method");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.HourLong).HasColumnName("hour_long");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkFixedCharges)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FKaid3fqv3l26uf372cadnbosft");
        });

        modelBuilder.Entity<ParkLevelRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_lev__3213E83FFA469AD3");

            entity.ToTable("park_level_record");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarNumberId)
                .HasMaxLength(255)
                .HasColumnName("car_number_id");
            entity.Property(e => e.CardId)
                .HasMaxLength(255)
                .HasColumnName("card_id");
            entity.Property(e => e.CardNumber)
                .HasMaxLength(100)
                .HasColumnName("card_number");
            entity.Property(e => e.CartypeId)
                .HasMaxLength(255)
                .HasColumnName("cartype_id");
            entity.Property(e => e.CartypeName)
                .HasMaxLength(100)
                .HasColumnName("cartype_name");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Debt).HasColumnName("debt");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.EntranceareasName).HasColumnName("entranceareas_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OperateType).HasColumnName("operate_type");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(1000)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingspaceName)
                .HasMaxLength(100)
                .HasColumnName("parkingspace_name");
            entity.Property(e => e.PersonId)
                .HasMaxLength(255)
                .HasColumnName("person_id");
            entity.Property(e => e.PersonName)
                .HasMaxLength(100)
                .HasColumnName("person_name");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkMediaFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_med__3213E83FF16E7B01");

            entity.ToTable("park_media_file");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Background).HasColumnName("background");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FileCheck)
                .HasMaxLength(100)
                .HasColumnName("file_check");
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .HasColumnName("file_path");
            entity.Property(e => e.FileSize)
                .HasMaxLength(100)
                .HasColumnName("file_size");
            entity.Property(e => e.FileSuffix)
                .HasMaxLength(20)
                .HasColumnName("file_suffix");
            entity.Property(e => e.FileType)
                .HasMaxLength(10)
                .HasColumnName("file_type");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SortNo).HasColumnName("sort_no");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkMessageTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_mes__3213E83F526AA5A8");

            entity.ToTable("park_message_template");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Bottom)
                .HasMaxLength(50)
                .HasColumnName("bottom");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Content)
                .HasMaxLength(200)
                .HasColumnName("content");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Subject)
                .HasMaxLength(50)
                .HasColumnName("subject");
            entity.Property(e => e.TemplateName)
                .HasMaxLength(50)
                .HasColumnName("template_name");
            entity.Property(e => e.TemplateSort).HasColumnName("template_sort");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkMonthlyReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_mon__3213E83FFCDDBB89");

            entity.ToTable("park_monthly_report");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActualAmount).HasColumnName("actual_amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAmount).HasColumnName("auth_amount");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");
            entity.Property(e => e.FreeoutCarNum).HasColumnName("freeout_car_num");
            entity.Property(e => e.OnlineAmount).HasColumnName("online_amount");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpenByHandNum).HasColumnName("open_by_hand_num");
            entity.Property(e => e.PavilioAmount).HasColumnName("pavilio_amount");
            entity.Property(e => e.RecordTime)
                .HasMaxLength(255)
                .HasColumnName("record_time");
            entity.Property(e => e.Turnover).HasColumnName("turnover");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkOvertimeCharge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_ove__3213E83F08FFCC08");

            entity.ToTable("park_overtime_charge");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkOvertimeChargeExtend>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_ove__3213E83F17AC53B9");

            entity.ToTable("park_overtime_charge_extend");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IncludeRetentionTime).HasColumnName("include_retention_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkOvertimeChargeId)
                .HasMaxLength(50)
                .HasColumnName("park_overtime_charge_id");
            entity.Property(e => e.RetentionTime).HasColumnName("retention_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkOvertimeChargeExtends)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FK1yav801iky7rvn6br43aiv5p7");

            entity.HasOne(d => d.ParkOvertimeCharge).WithMany(p => p.ParkOvertimeChargeExtends)
                .HasForeignKey(d => d.ParkOvertimeChargeId)
                .HasConstraintName("FK3kbk0sat3t72e8sypiujqoygd");
        });

        modelBuilder.Entity<ParkParkingArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_par__3213E83FE356E09E");

            entity.ToTable("park_parking_area");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Areatype).HasColumnName("areatype");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.ParkingLot).HasColumnName("parking_lot");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKf37wojt2x09u8icr2mwqu2o1d");
        });

        modelBuilder.Entity<ParkParkingLot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_par__3213E83F9420EB7C");

            entity.ToTable("park_parking_lot");

            entity.HasIndex(e => e.ParkCode, "UK_bne2lekv729361ekrr69iy1ol").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthAreaId)
                .HasMaxLength(255)
                .HasColumnName("auth_area_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(255)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.Binding)
                .HasMaxLength(255)
                .HasColumnName("binding");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.ContactName)
                .HasMaxLength(50)
                .HasColumnName("contact_name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(200)
                .HasColumnName("contact_phone");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Latitude)
                .HasMaxLength(30)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasMaxLength(30)
                .HasColumnName("longitude");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkCode)
                .HasMaxLength(50)
                .HasColumnName("park_code");
            entity.Property(e => e.ParkType).HasColumnName("park_type");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkParkingMeter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_par__3213E83F69F75449");

            entity.ToTable("park_parking_meter");

            entity.HasIndex(e => e.RecordInId, "PARKPARKINGMETER_INID_IDX");

            entity.HasIndex(e => e.RecordOutId, "PARKPARKINGMETER_OUTID_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AmountReceivable).HasColumnName("amount_receivable");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(255)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(255)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CarTypeName)
                .HasMaxLength(255)
                .HasColumnName("car_type_name");
            entity.Property(e => e.ChargeTime)
                .HasColumnType("datetime")
                .HasColumnName("charge_time");
            entity.Property(e => e.ChargingType).HasColumnName("charging_type");
            entity.Property(e => e.CheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("check_in_time");
            entity.Property(e => e.CheckOutTime)
                .HasColumnType("datetime")
                .HasColumnName("check_out_time");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");
            entity.Property(e => e.DutyName)
                .HasMaxLength(255)
                .HasColumnName("duty_name");
            entity.Property(e => e.Isprint).HasColumnName("isprint");
            entity.Property(e => e.MeterLogId).HasColumnName("meter_log_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingLotinfName)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_name");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.PhotoPathIn)
                .HasMaxLength(255)
                .HasColumnName("photo_path_in");
            entity.Property(e => e.PhotoPathOut)
                .HasMaxLength(255)
                .HasColumnName("photo_path_out");
            entity.Property(e => e.PrintingTicketsId)
                .HasMaxLength(255)
                .HasColumnName("printing_tickets_id");
            entity.Property(e => e.ReceiveAmount).HasColumnName("receive_amount");
            entity.Property(e => e.RecordInId)
                .HasMaxLength(255)
                .HasColumnName("record_in_id");
            entity.Property(e => e.RecordOutId)
                .HasMaxLength(255)
                .HasColumnName("record_out_id");
            entity.Property(e => e.RecordoutLogid).HasColumnName("recordout_logid");
            entity.Property(e => e.ReliefAmount).HasColumnName("relief_amount");
            entity.Property(e => e.SourceDevip)
                .HasMaxLength(100)
                .HasColumnName("source_devip");
            entity.Property(e => e.TicketRecordId)
                .HasMaxLength(255)
                .HasColumnName("ticket_record_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserName)
                .HasMaxLength(255)
                .HasColumnName("user_name");
        });

        modelBuilder.Entity<ParkParkingMeterSide>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_par__3213E83F9B5CA4DB");

            entity.ToTable("park_parking_meter_side");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AmountReceivable).HasColumnName("amount_receivable");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(255)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CarTypeName)
                .HasMaxLength(255)
                .HasColumnName("car_type_name");
            entity.Property(e => e.ChargeTime)
                .HasColumnType("datetime")
                .HasColumnName("charge_time");
            entity.Property(e => e.ChargingType).HasColumnName("charging_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount");
            entity.Property(e => e.Isprint).HasColumnName("isprint");
            entity.Property(e => e.MeterLogId).HasColumnName("meter_log_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.PrintingTicketsId)
                .HasMaxLength(255)
                .HasColumnName("printing_tickets_id");
            entity.Property(e => e.ReceiveAmount).HasColumnName("receive_amount");
            entity.Property(e => e.RecordInsideId)
                .HasMaxLength(255)
                .HasColumnName("record_inside_id");
            entity.Property(e => e.RecordOutsideId)
                .HasMaxLength(255)
                .HasColumnName("record_outside_id");
            entity.Property(e => e.RecordoutLogid).HasColumnName("recordout_logid");
            entity.Property(e => e.ReliefAmount).HasColumnName("relief_amount");
            entity.Property(e => e.SourceDevip)
                .HasMaxLength(100)
                .HasColumnName("source_devip");
            entity.Property(e => e.TicketRecordId)
                .HasMaxLength(255)
                .HasColumnName("ticket_record_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkParkingspace>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_par__3213E83F24E9640E");

            entity.ToTable("park_parkingspace");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AreaId)
                .HasMaxLength(50)
                .HasColumnName("area_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SortNo).HasColumnName("sort_no");
            entity.Property(e => e.SpaceName)
                .HasMaxLength(100)
                .HasColumnName("space_name");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Area).WithMany(p => p.ParkParkingspaces)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK4si63ocfny6mq2bjqos30c54g");
        });

        modelBuilder.Entity<ParkPavilio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_pav__3213E83F7BECB3C9");

            entity.ToTable("park_pavilio");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActivationState).HasColumnName("activation_state");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ClientMode).HasColumnName("client_mode");
            entity.Property(e => e.CommunicationFlag).HasColumnName("communication_flag");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CustomDisplayPort).HasColumnName("custom_display_port");
            entity.Property(e => e.EntranceAreaId)
                .HasMaxLength(50)
                .HasColumnName("entrance_area_id");
            entity.Property(e => e.FingerVerificationflag).HasColumnName("finger_verificationflag");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(100)
                .HasColumnName("ip_address");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OnechannelFlag).HasColumnName("onechannel_flag");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OpengagebyhandFlag).HasColumnName("opengagebyhand_flag");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.RegistrationCode)
                .HasMaxLength(255)
                .HasColumnName("registration_code");
            entity.Property(e => e.Replacement).HasColumnName("replacement");
            entity.Property(e => e.ReviseCarnoIn).HasColumnName("revise_carno_in");
            entity.Property(e => e.ReviseCarnoOut).HasColumnName("revise_carno_out");
            entity.Property(e => e.TempcarQuickoutFlag).HasColumnName("tempcar_quickout_flag");
            entity.Property(e => e.TemporaryCarFree).HasColumnName("temporary_car_free");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WidechannelFlag).HasColumnName("widechannel_flag");

            entity.HasOne(d => d.EntranceArea).WithMany(p => p.ParkPavilios)
                .HasForeignKey(d => d.EntranceAreaId)
                .HasConstraintName("FKmdahxx732ga6du5tlhs4ixccu");
        });

        modelBuilder.Entity<ParkPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_per__3213E83F42EC241F");

            entity.ToTable("park_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(255)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(255)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PeopleType).HasColumnName("people_type");
            entity.Property(e => e.PersEnabled).HasColumnName("pers_enabled");
            entity.Property(e => e.PersMobilePhone)
                .HasMaxLength(250)
                .HasColumnName("pers_mobile_phone");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(255)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPersonLastname)
                .HasMaxLength(255)
                .HasColumnName("pers_person_lastname");
            entity.Property(e => e.PersPersonName)
                .HasMaxLength(255)
                .HasColumnName("pers_person_name");
            entity.Property(e => e.PersPersonPin)
                .HasMaxLength(255)
                .HasColumnName("pers_person_pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkPrintingTicket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_pri__3213E83FB4C5EF93");

            entity.ToTable("park_printing_tickets");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeName)
                .HasMaxLength(100)
                .HasColumnName("car_type_name");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.Telephone)
                .HasMaxLength(100)
                .HasColumnName("telephone");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkRecordin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_rec__3213E83FDA8E9296");

            entity.ToTable("park_recordin");

            entity.HasIndex(e => e.CheckInTime, "PARKRECORDIN_INTIME_IDX");

            entity.HasIndex(e => e.Status, "PARKRECORDIN_STATUS_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CardNumber)
                .HasMaxLength(100)
                .HasColumnName("card_number");
            entity.Property(e => e.ChannelInId)
                .HasMaxLength(255)
                .HasColumnName("channel_in_id");
            entity.Property(e => e.ChannelState).HasColumnName("channel_state");
            entity.Property(e => e.CheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("check_in_time");
            entity.Property(e => e.CheckinId)
                .HasMaxLength(255)
                .HasColumnName("checkin_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DutyId)
                .HasMaxLength(255)
                .HasColumnName("duty_id");
            entity.Property(e => e.DutyName)
                .HasMaxLength(100)
                .HasColumnName("duty_name");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.HaveFees).HasColumnName("have_fees");
            entity.Property(e => e.LastCheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("last_check_in_time");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingAreaId)
                .HasMaxLength(255)
                .HasColumnName("parking_area_id");
            entity.Property(e => e.ParkingAreaName)
                .HasMaxLength(100)
                .HasColumnName("parking_area_name");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingLotinfName)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_name");
            entity.Property(e => e.ParkingMeterId)
                .HasMaxLength(255)
                .HasColumnName("parking_meter_id");
            entity.Property(e => e.PhotoPathIn)
                .HasMaxLength(200)
                .HasColumnName("photo_path_in");
            entity.Property(e => e.PlateColor)
                .HasMaxLength(50)
                .HasColumnName("plate_color");
            entity.Property(e => e.RecordinLogId).HasColumnName("recordin_log_id");
            entity.Property(e => e.ReleaseReason)
                .HasMaxLength(255)
                .HasColumnName("release_reason");
            entity.Property(e => e.ReleaseReasonId)
                .HasMaxLength(255)
                .HasColumnName("release_reason_id");
            entity.Property(e => e.SourceDevIp)
                .HasMaxLength(100)
                .HasColumnName("source_dev_ip");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("user_name");
            entity.Property(e => e.WorkRecordId)
                .HasMaxLength(255)
                .HasColumnName("work_record_id");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkRecordins)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FKs4s3a56u2hxssttcqqa3bdxw0");
        });

        modelBuilder.Entity<ParkRecordinSide>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_rec__3213E83FF2F033DF");

            entity.ToTable("park_recordin_side");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeCode)
                .HasMaxLength(255)
                .HasColumnName("car_type_code");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(255)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CarTypeName)
                .HasMaxLength(255)
                .HasColumnName("car_type_name");
            entity.Property(e => e.CardNumber)
                .HasMaxLength(100)
                .HasColumnName("card_number");
            entity.Property(e => e.ChannelInId)
                .HasMaxLength(50)
                .HasColumnName("channel_in_id");
            entity.Property(e => e.ChannelInName)
                .HasMaxLength(255)
                .HasColumnName("channel_in_name");
            entity.Property(e => e.ChannelState).HasColumnName("channel_state");
            entity.Property(e => e.CheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("check_in_time");
            entity.Property(e => e.CheckinId)
                .HasMaxLength(255)
                .HasColumnName("checkin_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DutyId)
                .HasMaxLength(255)
                .HasColumnName("duty_id");
            entity.Property(e => e.DutyName)
                .HasMaxLength(100)
                .HasColumnName("duty_name");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkEntranceAreaId)
                .HasMaxLength(255)
                .HasColumnName("park_entrance_area_id");
            entity.Property(e => e.ParkEntranceAreaName)
                .HasMaxLength(255)
                .HasColumnName("park_entrance_area_name");
            entity.Property(e => e.ParkPavilioId)
                .HasMaxLength(255)
                .HasColumnName("park_pavilio_id");
            entity.Property(e => e.ParkPavilioName)
                .HasMaxLength(255)
                .HasColumnName("park_pavilio_name");
            entity.Property(e => e.ParkRecordinId)
                .HasMaxLength(255)
                .HasColumnName("park_recordin_id");
            entity.Property(e => e.ParkingAreaId)
                .HasMaxLength(255)
                .HasColumnName("parking_area_id");
            entity.Property(e => e.ParkingAreaName)
                .HasMaxLength(100)
                .HasColumnName("parking_area_name");
            entity.Property(e => e.ParkingAreaType).HasColumnName("parking_area_type");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingLotinfName)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_name");
            entity.Property(e => e.PhotoPathIn)
                .HasMaxLength(200)
                .HasColumnName("photo_path_in");
            entity.Property(e => e.PlateColor)
                .HasMaxLength(50)
                .HasColumnName("plate_color");
            entity.Property(e => e.RecordinLogId).HasColumnName("recordin_log_id");
            entity.Property(e => e.ReleaseReason)
                .HasMaxLength(255)
                .HasColumnName("release_reason");
            entity.Property(e => e.ReleaseReasonId)
                .HasMaxLength(255)
                .HasColumnName("release_reason_id");
            entity.Property(e => e.SourceDevIp)
                .HasMaxLength(100)
                .HasColumnName("source_dev_ip");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("user_name");
            entity.Property(e => e.WorkRecordId)
                .HasMaxLength(50)
                .HasColumnName("work_record_id");
        });

        modelBuilder.Entity<ParkRecordout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_rec__3213E83F066F71E0");

            entity.ToTable("park_recordout");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeCode)
                .HasMaxLength(255)
                .HasColumnName("car_type_code");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(255)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CarTypeName)
                .HasMaxLength(255)
                .HasColumnName("car_type_name");
            entity.Property(e => e.CardNumber)
                .HasMaxLength(100)
                .HasColumnName("card_number");
            entity.Property(e => e.ChannelOutId)
                .HasMaxLength(255)
                .HasColumnName("channel_out_id");
            entity.Property(e => e.ChannelOutName)
                .HasMaxLength(255)
                .HasColumnName("channel_out_name");
            entity.Property(e => e.ChannelState).HasColumnName("channel_state");
            entity.Property(e => e.CheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("check_in_time");
            entity.Property(e => e.CheckOutTime)
                .HasColumnType("datetime")
                .HasColumnName("check_out_time");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DutyId)
                .HasMaxLength(255)
                .HasColumnName("duty_id");
            entity.Property(e => e.DutyName)
                .HasMaxLength(100)
                .HasColumnName("duty_name");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkEntranceAreaId)
                .HasMaxLength(255)
                .HasColumnName("park_entrance_area_id");
            entity.Property(e => e.ParkEntranceAreaName)
                .HasMaxLength(255)
                .HasColumnName("park_entrance_area_name");
            entity.Property(e => e.ParkPavilioId)
                .HasMaxLength(255)
                .HasColumnName("park_pavilio_id");
            entity.Property(e => e.ParkPavilioName)
                .HasMaxLength(255)
                .HasColumnName("park_pavilio_name");
            entity.Property(e => e.ParkingAreaId)
                .HasMaxLength(255)
                .HasColumnName("parking_area_id");
            entity.Property(e => e.ParkingAreaName)
                .HasMaxLength(100)
                .HasColumnName("parking_area_name");
            entity.Property(e => e.ParkingAreaType).HasColumnName("parking_area_type");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingLotinfName)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_name");
            entity.Property(e => e.PhotoPathIn)
                .HasMaxLength(200)
                .HasColumnName("photo_path_in");
            entity.Property(e => e.PhotoPathOut)
                .HasMaxLength(200)
                .HasColumnName("photo_path_out");
            entity.Property(e => e.PlateColor)
                .HasMaxLength(50)
                .HasColumnName("plate_color");
            entity.Property(e => e.RecordInId)
                .HasMaxLength(255)
                .HasColumnName("record_in_id");
            entity.Property(e => e.RecordinLogId).HasColumnName("recordin_log_id");
            entity.Property(e => e.RecordinLogIp)
                .HasMaxLength(100)
                .HasColumnName("recordin_log_ip");
            entity.Property(e => e.RecordoutLogid).HasColumnName("recordout_logid");
            entity.Property(e => e.ReleaseReason)
                .HasMaxLength(255)
                .HasColumnName("release_reason");
            entity.Property(e => e.ReleaseReasonId)
                .HasMaxLength(255)
                .HasColumnName("release_reason_id");
            entity.Property(e => e.SourceDevip)
                .HasMaxLength(100)
                .HasColumnName("source_devip");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("user_name");
            entity.Property(e => e.WorkRecordId)
                .HasMaxLength(255)
                .HasColumnName("work_record_id");
        });

        modelBuilder.Entity<ParkRecordoutSide>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_rec__3213E83F5B53490E");

            entity.ToTable("park_recordout_side");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.CardNumber)
                .HasMaxLength(100)
                .HasColumnName("card_number");
            entity.Property(e => e.ChannelOutId)
                .HasMaxLength(255)
                .HasColumnName("channel_out_id");
            entity.Property(e => e.ChannelState).HasColumnName("channel_state");
            entity.Property(e => e.CheckOutTime)
                .HasColumnType("datetime")
                .HasColumnName("check_out_time");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DutyId)
                .HasMaxLength(255)
                .HasColumnName("duty_id");
            entity.Property(e => e.DutyName)
                .HasMaxLength(100)
                .HasColumnName("duty_name");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingAreaId)
                .HasMaxLength(255)
                .HasColumnName("parking_area_id");
            entity.Property(e => e.ParkingAreaName)
                .HasMaxLength(100)
                .HasColumnName("parking_area_name");
            entity.Property(e => e.PhotoPathOut)
                .HasMaxLength(200)
                .HasColumnName("photo_path_out");
            entity.Property(e => e.RecordoutLogid).HasColumnName("recordout_logid");
            entity.Property(e => e.ReleaseReasonId)
                .HasMaxLength(255)
                .HasColumnName("release_reason_id");
            entity.Property(e => e.SourceDevip)
                .HasMaxLength(100)
                .HasColumnName("source_devip");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("user_name");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkRecordoutSides)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FK9mc8k80vksg3dor1ha0hgft2j");
        });

        modelBuilder.Entity<ParkReleaseReason>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_rel__3213E83F5AEBCB2F");

            entity.ToTable("park_release_reason");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkShiftDefinition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_shi__3213E83F21CC9B79");

            entity.ToTable("park_shift_definition");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthUserId)
                .HasMaxLength(255)
                .HasColumnName("auth_user_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CrossDay).HasColumnName("cross_day");
            entity.Property(e => e.EndTime)
                .HasMaxLength(255)
                .HasColumnName("end_time");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PavilioId)
                .HasMaxLength(50)
                .HasColumnName("pavilio_id");
            entity.Property(e => e.StartTime)
                .HasMaxLength(255)
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Pavilio).WithMany(p => p.ParkShiftDefinitions)
                .HasForeignKey(d => d.PavilioId)
                .HasConstraintName("FKsdu0u09y4xbl1qyaoxaawm6a8");
        });

        modelBuilder.Entity<ParkShop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_sho__3213E83F6D6ACCC7");

            entity.ToTable("park_shop");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.Contact)
                .HasMaxLength(100)
                .HasColumnName("contact");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasMany(d => d.DiscountStrategies).WithMany(p => p.Shops)
                .UsingEntity<Dictionary<string, object>>(
                    "ParkShopDiscount",
                    r => r.HasOne<ParkDiscountStrategy>().WithMany()
                        .HasForeignKey("DiscountStrategyId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKkm5ggdwu4jrghw91tcrdr7gh5"),
                    l => l.HasOne<ParkShop>().WithMany()
                        .HasForeignKey("ShopId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKjvxvr794eb5fq14jvh9dn8dvw"),
                    j =>
                    {
                        j.HasKey("ShopId", "DiscountStrategyId").HasName("PK__park_sho__788B791A7EBB0149");
                        j.ToTable("park_shop_discount");
                        j.IndexerProperty<string>("ShopId")
                            .HasMaxLength(50)
                            .HasColumnName("shop_id");
                        j.IndexerProperty<string>("DiscountStrategyId")
                            .HasMaxLength(50)
                            .HasColumnName("discount_strategy_id");
                    });
        });

        modelBuilder.Entity<ParkTempBilling>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_tem__3213E83F71C45DC5");

            entity.ToTable("park_temp_billing");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EventType).HasColumnName("event_type");
            entity.Property(e => e.License)
                .HasMaxLength(100)
                .HasColumnName("license");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkChannelId)
                .HasMaxLength(255)
                .HasColumnName("park_channel_id");
            entity.Property(e => e.ParkingMeterId)
                .HasMaxLength(255)
                .HasColumnName("parking_meter_id");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.ReceiveAmount).HasColumnName("receive_amount");
            entity.Property(e => e.RecordinId)
                .HasMaxLength(255)
                .HasColumnName("recordin_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkTemporaryCharge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_tem__3213E83FCB3BE8E5");

            entity.ToTable("park_temporary_charge");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BestraddleTime).HasColumnName("bestraddle_time");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarTypeId)
                .HasMaxLength(50)
                .HasColumnName("car_type_id");
            entity.Property(e => e.ChargeMode).HasColumnName("charge_mode");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CysFreeminute).HasColumnName("cys_freeminute");
            entity.Property(e => e.EnableScrollingBilling).HasColumnName("enable_scrolling_billing");
            entity.Property(e => e.FreeMinutes).HasColumnName("free_minutes");
            entity.Property(e => e.IncludingFlag).HasColumnName("including_flag");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.MaxfeePreday).HasColumnName("maxfee_preday");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.NaturalDays).HasColumnName("natural_days");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.RollingChargeLimit).HasColumnName("rolling_charge_limit");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.CarType).WithMany(p => p.ParkTemporaryCharges)
                .HasForeignKey(d => d.CarTypeId)
                .HasConstraintName("FKlvew0dy99xrgddb4ds5tk435g");
        });

        modelBuilder.Entity<ParkTemporaryChargeExtend>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_tem__3213E83F31932C85");

            entity.ToTable("park_temporary_charge_extend");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CrossDay).HasColumnName("cross_day");
            entity.Property(e => e.EndTime)
                .HasMaxLength(50)
                .HasColumnName("end_time");
            entity.Property(e => e.FirstUnittime).HasColumnName("first_unittime");
            entity.Property(e => e.FirsttimeCharge).HasColumnName("firsttime_charge");
            entity.Property(e => e.HourLong).HasColumnName("hour_long");
            entity.Property(e => e.MaximumCharge).HasColumnName("maximum_charge");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PayPerView).HasColumnName("pay_per_view");
            entity.Property(e => e.PeriodNumber).HasColumnName("period_number");
            entity.Property(e => e.StartTime)
                .HasMaxLength(50)
                .HasColumnName("start_time");
            entity.Property(e => e.TemporaryChargeId)
                .HasMaxLength(50)
                .HasColumnName("temporary_charge_id");
            entity.Property(e => e.UnitTime).HasColumnName("unit_time");
            entity.Property(e => e.UnitTimeCharge).HasColumnName("unit_time_charge");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.TemporaryCharge).WithMany(p => p.ParkTemporaryChargeExtends)
                .HasForeignKey(d => d.TemporaryChargeId)
                .HasConstraintName("FK7soyn6c809581hloenuviw2dc");
        });

        modelBuilder.Entity<ParkThirdParty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_thi__3213E83F09D5536B");

            entity.ToTable("park_third_party");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParamKey)
                .HasMaxLength(100)
                .HasColumnName("param_key");
            entity.Property(e => e.ParamValue)
                .HasMaxLength(100)
                .HasColumnName("param_value");
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .HasColumnName("remark");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkTicketRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_tic__3213E83F3BBFC8BE");

            entity.ToTable("park_ticket_record");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DiscountStrategyId)
                .HasMaxLength(100)
                .HasColumnName("discount_strategy_id");
            entity.Property(e => e.DiscountStrategyName)
                .HasMaxLength(100)
                .HasColumnName("discount_strategy_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ShopId)
                .HasMaxLength(100)
                .HasColumnName("shop_id");
            entity.Property(e => e.ShopName)
                .HasMaxLength(100)
                .HasColumnName("shop_name");
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(100)
                .HasColumnName("ticket_number");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_tra__3213E83F0B6DDB08");

            entity.ToTable("park_transaction");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CarNumber)
                .HasMaxLength(100)
                .HasColumnName("car_number");
            entity.Property(e => e.ChannelName)
                .HasMaxLength(100)
                .HasColumnName("channel_name");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.EventId)
                .HasMaxLength(100)
                .HasColumnName("event_id");
            entity.Property(e => e.EventType)
                .HasMaxLength(100)
                .HasColumnName("event_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.ParkingLotinfName)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_name");
            entity.Property(e => e.PavilioName)
                .HasMaxLength(100)
                .HasColumnName("pavilio_name");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.RecordLogId).HasColumnName("record_log_id");
            entity.Property(e => e.SourceDevIp)
                .HasMaxLength(100)
                .HasColumnName("source_dev_ip");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<ParkVidchannel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_vid__3213E83FDD106898");

            entity.ToTable("park_vidchannel");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.Avoption).HasColumnName("avoption");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ChannelId)
                .HasMaxLength(50)
                .HasColumnName("channel_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(20)
                .HasColumnName("ip_address");
            entity.Property(e => e.LoginName)
                .HasMaxLength(50)
                .HasColumnName("login_name");
            entity.Property(e => e.LoginPwd)
                .HasMaxLength(50)
                .HasColumnName("login_pwd");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Port).HasColumnName("port");
            entity.Property(e => e.Priorities).HasColumnName("priorities");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.VidChannelid)
                .HasMaxLength(50)
                .HasColumnName("vid_channelid");
            entity.Property(e => e.VidChannelname)
                .HasMaxLength(50)
                .HasColumnName("vid_channelname");

            entity.HasOne(d => d.Channel).WithMany(p => p.ParkVidchannels)
                .HasForeignKey(d => d.ChannelId)
                .HasConstraintName("FKn3utby662n3n239krw0aqjph");
        });

        modelBuilder.Entity<ParkWorkRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__park_wor__3213E83F62093050");

            entity.ToTable("park_work_record");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthUserId)
                .HasMaxLength(255)
                .HasColumnName("auth_user_id");
            entity.Property(e => e.AuthUserName)
                .HasMaxLength(100)
                .HasColumnName("auth_user_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.HandoverState).HasColumnName("handover_state");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParkingLotinfId)
                .HasMaxLength(255)
                .HasColumnName("parking_lotinf_id");
            entity.Property(e => e.PavilioId)
                .HasMaxLength(255)
                .HasColumnName("pavilio_id");
            entity.Property(e => e.PavilioName)
                .HasMaxLength(100)
                .HasColumnName("pavilio_name");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("remark");
            entity.Property(e => e.ShiftDefinitionId)
                .HasMaxLength(255)
                .HasColumnName("shift_definition_id");
            entity.Property(e => e.ShiftDefinitionName)
                .HasMaxLength(100)
                .HasColumnName("shift_definition_name");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersAttribute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_att__3213E83F036D0B95");

            entity.ToTable("pers_attribute");

            entity.HasIndex(e => e.AttrName, "PERS_ATTRIBUTE_ATTR_NAME_IDX");

            entity.HasIndex(e => e.AttrName, "UK_1ignxhqi9dks8htttog87lxgb").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttrName)
                .HasMaxLength(100)
                .HasColumnName("attr_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.ControlType)
                .HasMaxLength(30)
                .HasColumnName("control_type");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FiledIndex).HasColumnName("filed_index");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonType).HasColumnName("person_type");
            entity.Property(e => e.PositionX).HasColumnName("position_x");
            entity.Property(e => e.PositionY).HasColumnName("position_y");
            entity.Property(e => e.ShowTable).HasColumnName("show_table");
            entity.Property(e => e.SqlStr)
                .HasMaxLength(200)
                .HasColumnName("sql_str");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValueList)
                .HasMaxLength(2000)
                .HasColumnName("value_list");
        });

        modelBuilder.Entity<PersAttributeExt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_att__3213E83FCD672520");

            entity.ToTable("pers_attribute_ext");

            entity.HasIndex(e => e.CreateTime, "PERS_ATTR_EXT_CREATE_TIME_IDX");

            entity.HasIndex(e => e.PersonId, "UK_bj1elop932qr3tapsa9mvwbfb").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AttrValue1)
                .HasMaxLength(255)
                .HasColumnName("attr_value1");
            entity.Property(e => e.AttrValue10)
                .HasMaxLength(255)
                .HasColumnName("attr_value10");
            entity.Property(e => e.AttrValue11)
                .HasMaxLength(255)
                .HasColumnName("attr_value11");
            entity.Property(e => e.AttrValue12)
                .HasMaxLength(255)
                .HasColumnName("attr_value12");
            entity.Property(e => e.AttrValue13)
                .HasMaxLength(255)
                .HasColumnName("attr_value13");
            entity.Property(e => e.AttrValue14)
                .HasMaxLength(255)
                .HasColumnName("attr_value14");
            entity.Property(e => e.AttrValue15)
                .HasMaxLength(255)
                .HasColumnName("attr_value15");
            entity.Property(e => e.AttrValue16)
                .HasMaxLength(255)
                .HasColumnName("attr_value16");
            entity.Property(e => e.AttrValue17)
                .HasMaxLength(255)
                .HasColumnName("attr_value17");
            entity.Property(e => e.AttrValue18)
                .HasMaxLength(255)
                .HasColumnName("attr_value18");
            entity.Property(e => e.AttrValue19)
                .HasMaxLength(255)
                .HasColumnName("attr_value19");
            entity.Property(e => e.AttrValue2)
                .HasMaxLength(255)
                .HasColumnName("attr_value2");
            entity.Property(e => e.AttrValue20)
                .HasMaxLength(255)
                .HasColumnName("attr_value20");
            entity.Property(e => e.AttrValue21)
                .HasMaxLength(255)
                .HasColumnName("attr_value21");
            entity.Property(e => e.AttrValue22)
                .HasMaxLength(255)
                .HasColumnName("attr_value22");
            entity.Property(e => e.AttrValue23)
                .HasMaxLength(255)
                .HasColumnName("attr_value23");
            entity.Property(e => e.AttrValue24)
                .HasMaxLength(255)
                .HasColumnName("attr_value24");
            entity.Property(e => e.AttrValue25)
                .HasMaxLength(255)
                .HasColumnName("attr_value25");
            entity.Property(e => e.AttrValue26)
                .HasMaxLength(255)
                .HasColumnName("attr_value26");
            entity.Property(e => e.AttrValue27)
                .HasMaxLength(255)
                .HasColumnName("attr_value27");
            entity.Property(e => e.AttrValue28)
                .HasMaxLength(255)
                .HasColumnName("attr_value28");
            entity.Property(e => e.AttrValue29)
                .HasMaxLength(255)
                .HasColumnName("attr_value29");
            entity.Property(e => e.AttrValue3)
                .HasMaxLength(255)
                .HasColumnName("attr_value3");
            entity.Property(e => e.AttrValue30)
                .HasMaxLength(255)
                .HasColumnName("attr_value30");
            entity.Property(e => e.AttrValue31)
                .HasMaxLength(255)
                .HasColumnName("attr_value31");
            entity.Property(e => e.AttrValue32)
                .HasMaxLength(255)
                .HasColumnName("attr_value32");
            entity.Property(e => e.AttrValue4)
                .HasMaxLength(255)
                .HasColumnName("attr_value4");
            entity.Property(e => e.AttrValue5)
                .HasMaxLength(255)
                .HasColumnName("attr_value5");
            entity.Property(e => e.AttrValue6)
                .HasMaxLength(255)
                .HasColumnName("attr_value6");
            entity.Property(e => e.AttrValue7)
                .HasMaxLength(255)
                .HasColumnName("attr_value7");
            entity.Property(e => e.AttrValue8)
                .HasMaxLength(255)
                .HasColumnName("attr_value8");
            entity.Property(e => e.AttrValue9)
                .HasMaxLength(255)
                .HasColumnName("attr_value9");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(255)
                .HasColumnName("person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersBiophoto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_bio__3213E83F28F94B80");

            entity.ToTable("pers_biophoto");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BioType).HasColumnName("bio_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.PersonPin)
                .HasMaxLength(50)
                .HasColumnName("person_pin");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersBiotemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_bio__3213E83F1C2754E9");

            entity.ToTable("pers_biotemplate");

            entity.HasIndex(e => e.PersonPin, "PERS_BIO_TEMPLATE_PIN_IDX");

            entity.HasIndex(e => new { e.PersonId, e.BioType, e.Version, e.TemplateNo, e.TemplateNoIndex }, "PERS_ID_TYPE_VER_NO_INDEX_UQ").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BioType).HasColumnName("bio_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Duress).HasColumnName("duress");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.PersonPin)
                .HasMaxLength(50)
                .HasColumnName("person_pin");
            entity.Property(e => e.Template).HasColumnName("template");
            entity.Property(e => e.TemplateNo).HasColumnName("template_no");
            entity.Property(e => e.TemplateNoIndex).HasColumnName("template_no_index");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidType).HasColumnName("valid_type");
            entity.Property(e => e.Version)
                .HasMaxLength(20)
                .HasColumnName("version");

            entity.HasOne(d => d.Person).WithMany(p => p.PersBiotemplates)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FKahx9s0vyy2xo3krtcx8i7jn32");
        });

        modelBuilder.Entity<PersCard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_car__3213E83F5EDD1378");

            entity.ToTable("pers_card");

            entity.HasIndex(e => e.CreateTime, "PERS_CARD_CREATE_TIME_IDX");

            entity.HasIndex(e => e.CardNo, "PERS_CARD_NO_IDX");

            entity.HasIndex(e => e.PersonId, "PERS_CARD_PERSON_ID_IDX");

            entity.HasIndex(e => e.PersonPin, "PERS_CARD_PERSON_PIN_IDX");

            entity.HasIndex(e => e.UpdateTime, "PERS_CARD_UPDATE_TIME_IDX");

            entity.HasIndex(e => e.LogicalCardNo, "PERS_LOGICAL_CARD_NO_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BussinessId)
                .HasMaxLength(255)
                .HasColumnName("bussiness_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(250)
                .HasColumnName("card_no");
            entity.Property(e => e.CardOpType).HasColumnName("card_op_type");
            entity.Property(e => e.CardState).HasColumnName("card_state");
            entity.Property(e => e.CardType).HasColumnName("card_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.IsFrom)
                .HasMaxLength(100)
                .HasColumnName("is_from");
            entity.Property(e => e.IssueTime)
                .HasColumnType("datetime")
                .HasColumnName("issue_time");
            entity.Property(e => e.LogicalCardNo)
                .HasMaxLength(50)
                .HasColumnName("logical_card_no");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.PersonPin)
                .HasMaxLength(50)
                .HasColumnName("person_pin");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersCertificate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_cer__3213E83F3DE1B234");

            entity.ToTable("pers_certificate");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CertNumber)
                .HasMaxLength(250)
                .HasColumnName("cert_number");
            entity.Property(e => e.CertStatus).HasColumnName("cert_status");
            entity.Property(e => e.CertType)
                .HasMaxLength(20)
                .HasColumnName("cert_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Person).WithMany(p => p.PersCertificates)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK1gmovwx4rytre52uyitjevjam");
        });

        modelBuilder.Entity<PersIdentityCardInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_ide__3213E83F7898B894");

            entity.ToTable("pers_identity_card_info");

            entity.HasIndex(e => e.IdCard, "PERS_IDENTITY_CARD_IDCARD_IDX");

            entity.HasIndex(e => e.PhysicalNo, "PERS_PHYSICAL_NO_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("birthday");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .HasColumnName("gender");
            entity.Property(e => e.IdCard)
                .HasMaxLength(255)
                .HasColumnName("id_card");
            entity.Property(e => e.IssuedOrgan)
                .HasMaxLength(255)
                .HasColumnName("issued_organ");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.Nation)
                .HasMaxLength(255)
                .HasColumnName("nation");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.PhysicalNo)
                .HasMaxLength(255)
                .HasColumnName("physical_no");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.Template1)
                .HasMaxLength(3000)
                .HasColumnName("template1");
            entity.Property(e => e.Template2)
                .HasMaxLength(3000)
                .HasColumnName("template2");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersIssuecard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_iss__3213E83F79DD57F0");

            entity.ToTable("pers_issuecard");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CardNo)
                .HasMaxLength(250)
                .HasColumnName("card_no");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.OperateType).HasColumnName("operate_type");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersLeaveperson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_lea__3213E83FEEEFD8B1");

            entity.ToTable("pers_leaveperson");

            entity.HasIndex(e => e.AuthDeptId, "PERS_LEAVEPERSON_DEPT_ID_IDX");

            entity.HasIndex(e => e.Name, "PERS_LEAVEPERSON_NAME_IDX");

            entity.HasIndex(e => e.Pin, "PERS_LEAVEPERSON_PIN_IDX");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptCode)
                .HasMaxLength(30)
                .HasColumnName("auth_dept_code");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthDeptName)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.GroupId)
                .HasMaxLength(255)
                .HasColumnName("group_id");
            entity.Property(e => e.HireDate)
                .HasColumnType("datetime")
                .HasColumnName("hire_date");
            entity.Property(e => e.IsAttendance).HasColumnName("is_attendance");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.LeaveDate)
                .HasColumnType("datetime")
                .HasColumnName("leave_date");
            entity.Property(e => e.LeaveReason)
                .HasMaxLength(200)
                .HasColumnName("leave_reason");
            entity.Property(e => e.LeavetypeId).HasColumnName("leavetype_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_per__3213E83FCB54F527");

            entity.ToTable("pers_person");

            entity.HasIndex(e => e.CreateTime, "PERS_PERSON_CREATE_TIME_IDX");

            entity.HasIndex(e => e.AuthDeptId, "PERS_PERSON_DEPT_ID_IDX");

            entity.HasIndex(e => e.Name, "PERS_PERSON_NAME_IDX");

            entity.HasIndex(e => e.Pin, "PERS_PERSON_PIN_IDX");

            entity.HasIndex(e => e.UpdateTime, "PERS_PERSON_UPDATE_TIME_IDX");

            entity.HasIndex(e => e.Pin, "UK_9978vgq9hn4maey4p7qgeveuu").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppAuthorization).HasColumnName("app_authorization");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("birthday");
            entity.Property(e => e.CarPlate)
                .HasMaxLength(20)
                .HasColumnName("car_plate");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .HasColumnName("email");
            entity.Property(e => e.EnabledCredential).HasColumnName("enabled_credential");
            entity.Property(e => e.ExceptionFlag).HasColumnName("exception_flag");
            entity.Property(e => e.ExistsMobileUser).HasColumnName("exists_mobile_user");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasColumnName("gender");
            entity.Property(e => e.HireDate)
                .HasColumnType("datetime")
                .HasColumnName("hire_date");
            entity.Property(e => e.IdCard)
                .HasMaxLength(250)
                .HasColumnName("id_card");
            entity.Property(e => e.IdCardPhysicalNo)
                .HasMaxLength(250)
                .HasColumnName("id_card_physical_no");
            entity.Property(e => e.IsFrom)
                .HasMaxLength(100)
                .HasColumnName("is_from");
            entity.Property(e => e.IsSendmail).HasColumnName("is_sendmail");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(250)
                .HasColumnName("mobile_phone");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.NameSpell)
                .HasMaxLength(420)
                .HasColumnName("name_spell");
            entity.Property(e => e.NumberPin).HasColumnName("number_pin");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersLoginLimit).HasColumnName("pers_login_limit");
            entity.Property(e => e.PersonPwd)
                .HasMaxLength(250)
                .HasColumnName("person_pwd");
            entity.Property(e => e.PersonType).HasColumnName("person_type");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.PinLetter).HasColumnName("pin_letter");
            entity.Property(e => e.PositionId)
                .HasMaxLength(50)
                .HasColumnName("position_id");
            entity.Property(e => e.SelfPwd)
                .HasMaxLength(250)
                .HasColumnName("self_pwd");
            entity.Property(e => e.SendApp).HasColumnName("send_app");
            entity.Property(e => e.SendSms).HasColumnName("send_sms");
            entity.Property(e => e.SendWhatsapp).HasColumnName("send_whatsapp");
            entity.Property(e => e.Ssn)
                .HasMaxLength(20)
                .HasColumnName("ssn");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WhatsappMobileno)
                .HasMaxLength(100)
                .HasColumnName("whatsapp_mobileno");

            entity.HasOne(d => d.Position).WithMany(p => p.PersPeople)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FKq4iq5nbcea2g13jur5yanjouf");
        });

        modelBuilder.Entity<PersPersonLink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_per__3213E83FECFF8166");

            entity.ToTable("pers_person_link");

            entity.HasIndex(e => e.CreateTime, "PERS_LINK_CREATE_TIME_IDX");

            entity.HasIndex(e => new { e.PersonId, e.Type, e.LinkId }, "PERS_PID_TYPE_LINK_ID_UQ").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.LinkId)
                .HasMaxLength(50)
                .HasColumnName("link_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersPersonchange>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_per__3213E83F7D28C94E");

            entity.ToTable("pers_personchange");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(100)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.ChangeReason)
                .HasMaxLength(100)
                .HasColumnName("change_reason");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Person).WithMany(p => p.PersPersonchanges)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK46f95ui8qika6f2dp65dekrm2");
        });

        modelBuilder.Entity<PersPersonnalList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_per__3213E83F2B942A8F");

            entity.ToTable("pers_personnal_list");

            entity.HasIndex(e => e.Name, "UK_n530r5lwsl868qen8igtlmyua").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .HasColumnName("description");
            entity.Property(e => e.GroupStrId)
                .HasMaxLength(64)
                .HasColumnName("group_str_id");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.Name)
                .HasMaxLength(250)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Scheme).HasColumnName("scheme");
            entity.Property(e => e.Tag)
                .HasMaxLength(50)
                .HasColumnName("tag");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersPersonnallistPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_per__3213E83F9C4C9DF5");

            entity.ToTable("pers_personnallist_person");

            entity.HasIndex(e => new { e.PersonnallistId, e.PersonId }, "UKop3yt9g0lhednkenxd11wy86c").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IdCard)
                .HasMaxLength(20)
                .HasColumnName("id_card");
            entity.Property(e => e.LastName)
                .HasMaxLength(200)
                .HasColumnName("last_name");
            entity.Property(e => e.LinkTbl)
                .HasMaxLength(100)
                .HasColumnName("link_tbl");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(20)
                .HasColumnName("mobile_phone");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonBirthday)
                .HasColumnType("datetime")
                .HasColumnName("person_birthday");
            entity.Property(e => e.PersonGender)
                .HasMaxLength(1)
                .HasColumnName("person_gender");
            entity.Property(e => e.PersonId)
                .HasMaxLength(50)
                .HasColumnName("person_id");
            entity.Property(e => e.PersonName)
                .HasMaxLength(200)
                .HasColumnName("person_name");
            entity.Property(e => e.PersonPin)
                .HasMaxLength(200)
                .HasColumnName("person_pin");
            entity.Property(e => e.PersonnallistId)
                .HasMaxLength(50)
                .HasColumnName("personnallist_id");
            entity.Property(e => e.PositionName)
                .HasMaxLength(100)
                .HasColumnName("position_name");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersPosition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_pos__3213E83FB4E4F479");

            entity.ToTable("pers_position");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParentId)
                .HasMaxLength(50)
                .HasColumnName("parent_id");
            entity.Property(e => e.Sort).HasColumnName("sort");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FKqm2361yu1rkpvd9a7i8wyw6fm");
        });

        modelBuilder.Entity<PersTempPerson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_tem__3213E83F74632EAD");

            entity.ToTable("pers_temp_person");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AccLevelIds)
                .HasMaxLength(255)
                .HasColumnName("acc_level_ids");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("birthday");
            entity.Property(e => e.CardNos)
                .HasMaxLength(255)
                .HasColumnName("card_nos");
            entity.Property(e => e.CertNumber)
                .HasMaxLength(255)
                .HasColumnName("cert_number");
            entity.Property(e => e.CertType)
                .HasMaxLength(255)
                .HasColumnName("cert_type");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .HasColumnName("company_name");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.CropPhotoPath)
                .HasMaxLength(255)
                .HasColumnName("crop_photo_path");
            entity.Property(e => e.DevicePwd)
                .HasMaxLength(250)
                .HasColumnName("device_pwd");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.ExistsMobileUser).HasColumnName("exists_mobile_user");
            entity.Property(e => e.FamilyAddress)
                .HasMaxLength(255)
                .HasColumnName("family_address");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasColumnName("gender");
            entity.Property(e => e.HireDate)
                .HasColumnType("datetime")
                .HasColumnName("hire_date");
            entity.Property(e => e.IsFrom)
                .HasMaxLength(100)
                .HasColumnName("is_from");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(250)
                .HasColumnName("mobile_phone");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.PersonPwd)
                .HasMaxLength(250)
                .HasColumnName("person_pwd");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasColumnName("photo_path");
            entity.Property(e => e.Pin)
                .HasMaxLength(30)
                .HasColumnName("pin");
            entity.Property(e => e.PositionCode)
                .HasMaxLength(255)
                .HasColumnName("position_code");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<PersWiegandfmt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_wie__3213E83FCF042ABF");

            entity.ToTable("pers_wiegandfmt");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.CardFmt)
                .HasMaxLength(200)
                .HasColumnName("card_fmt");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.InitFlag).HasColumnName("init_flag");
            entity.Property(e => e.IsDefaultFmt).HasColumnName("is_default_fmt");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.ParityFmt)
                .HasMaxLength(200)
                .HasColumnName("parity_fmt");
            entity.Property(e => e.SiteCode)
                .HasMaxLength(100)
                .HasColumnName("site_code");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.WiegandCount).HasColumnName("wiegand_count");
            entity.Property(e => e.WiegandMode).HasColumnName("wiegand_mode");
        });

        modelBuilder.Entity<PersWiegandfmtBid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pers_wie__3213E83FFA1428D1");

            entity.ToTable("pers_wiegandfmt_bid");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        modelBuilder.Entity<SeqAccAlarmMonitor>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_alarm_monitor");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAccCombopendoorid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_combopendoorid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAccCombopenpersonid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_combopenpersonid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAccDeviceid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_deviceid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAccDstimeid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_dstimeid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAccTimesegid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_acc_timesegid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqAdmsDevcmd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_adms_devcmd");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SeqPersWiegandfmtbid>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("seq_pers_wiegandfmtbid");

            entity.Property(e => e.NextVal).HasColumnName("next_val");
        });

        modelBuilder.Entity<SystemClientInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__system_c__3213E83F967695F7");

            entity.ToTable("system_client_info");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(255)
                .HasColumnName("company_name");
            entity.Property(e => e.Contacts)
                .HasMaxLength(255)
                .HasColumnName("contacts");
            entity.Property(e => e.CountryName)
                .HasMaxLength(255)
                .HasColumnName("country_name");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.DatabaseVersion)
                .HasMaxLength(255)
                .HasColumnName("database_version");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Industry)
                .HasMaxLength(255)
                .HasColumnName("industry");
            entity.Property(e => e.LicenseId)
                .HasMaxLength(255)
                .HasColumnName("license_id");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.Persons)
                .HasMaxLength(255)
                .HasColumnName("persons");
            entity.Property(e => e.ProductsSuppliers)
                .HasMaxLength(255)
                .HasColumnName("products_suppliers");
            entity.Property(e => e.RealPhone)
                .HasMaxLength(255)
                .HasColumnName("real_phone");
            entity.Property(e => e.Realmobile)
                .HasMaxLength(255)
                .HasColumnName("realmobile");
            entity.Property(e => e.SystemVersion)
                .HasMaxLength(255)
                .HasColumnName("system_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
        });

        modelBuilder.Entity<SystemModuleInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__system_m__3213E83F593A5E3C");

            entity.ToTable("system_module_info");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ActiveInfo)
                .HasMaxLength(255)
                .HasColumnName("active_info");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.SystemClientInfoId)
                .HasMaxLength(255)
                .HasColumnName("system_client_info_id");
            entity.Property(e => e.UntilTime)
                .HasMaxLength(255)
                .HasColumnName("until_time");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.Version)
                .HasMaxLength(255)
                .HasColumnName("version");
        });

        modelBuilder.Entity<WfFlow>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__wf_flow__3213E83F18F3AF9D");

            entity.ToTable("wf_flow");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.AppId)
                .HasMaxLength(50)
                .HasColumnName("app_id");
            entity.Property(e => e.AuthDeptId)
                .HasMaxLength(50)
                .HasColumnName("auth_dept_id");
            entity.Property(e => e.AuthPositionId)
                .HasMaxLength(50)
                .HasColumnName("auth_position_id");
            entity.Property(e => e.AuthPositionName)
                .HasMaxLength(50)
                .HasColumnName("auth_position_name");
            entity.Property(e => e.BioTblId)
                .HasMaxLength(50)
                .HasColumnName("bio_tbl_id");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("company_id");
            entity.Property(e => e.CreateTime)
                .HasColumnType("datetime")
                .HasColumnName("create_time");
            entity.Property(e => e.CreaterCode)
                .HasMaxLength(30)
                .HasColumnName("creater_code");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("creater_id");
            entity.Property(e => e.CreaterName)
                .HasMaxLength(50)
                .HasColumnName("creater_name");
            entity.Property(e => e.FlowName)
                .HasMaxLength(30)
                .HasColumnName("flow_name");
            entity.Property(e => e.FlowNo)
                .HasMaxLength(10)
                .HasColumnName("flow_no");
            entity.Property(e => e.FlowType)
                .HasMaxLength(10)
                .HasColumnName("flow_type");
            entity.Property(e => e.NotifierPerIds).HasColumnName("notifier_per_ids");
            entity.Property(e => e.NotifierType).HasColumnName("notifier_type");
            entity.Property(e => e.OpVersion).HasColumnName("op_version");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("update_time");
            entity.Property(e => e.UpdaterCode)
                .HasMaxLength(30)
                .HasColumnName("updater_code");
            entity.Property(e => e.UpdaterId)
                .HasMaxLength(50)
                .HasColumnName("updater_id");
            entity.Property(e => e.UpdaterName)
                .HasMaxLength(50)
                .HasColumnName("updater_name");
            entity.Property(e => e.ValidFlag).HasColumnName("valid_flag");
        });

        modelBuilder.Entity<WfFlowNode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__wf_flow___3213E83FE4BD25A4");

            entity.ToTable("wf_flow_node");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ExprConditionValue)
                .HasMaxLength(1000)
                .HasColumnName("expr_condition_value");
            entity.Property(e => e.Expression)
                .HasMaxLength(500)
                .HasColumnName("expression");
            entity.Property(e => e.FlowId)
                .HasMaxLength(50)
                .HasColumnName("flow_id");
            entity.Property(e => e.NodeName)
                .HasMaxLength(30)
                .HasColumnName("node_name");
            entity.Property(e => e.NodeType)
                .HasMaxLength(10)
                .HasColumnName("node_type");
            entity.Property(e => e.NotifierPerIds).HasColumnName("notifier_per_ids");
            entity.Property(e => e.NotifierType).HasColumnName("notifier_type");
            entity.Property(e => e.PersPersonId)
                .HasMaxLength(50)
                .HasColumnName("pers_person_id");
            entity.Property(e => e.PersPositionId)
                .HasMaxLength(50)
                .HasColumnName("pers_position_id");
            entity.Property(e => e.SortNo)
                .HasMaxLength(10)
                .HasColumnName("sort_no");

            entity.HasOne(d => d.Flow).WithMany(p => p.WfFlowNodes)
                .HasForeignKey(d => d.FlowId)
                .HasConstraintName("FK31f7xc1opq0n0uklbxqt4t5va");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
