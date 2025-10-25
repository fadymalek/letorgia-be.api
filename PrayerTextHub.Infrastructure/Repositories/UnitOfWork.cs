using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext _context;

        public IBaseRepository<Prayer> Prayers {  get;  private set; }
        public IBaseRepository<PrayBelongTo> PrayBelongTos { get; private set; }

        public IBaseRepository<PrayType> PrayTypes { get; private set; }
        public IBaseRepository<Tune> Tunes { get; private set; }
     
        public IBaseRepository<ChristDate> ChristDates { get; private set; }
        public IBaseRepository<CopticDate> CopticDates { get; private set; }
        public IBaseRepository<WeekDay> WeekDays { get; private set; }
        public IBaseRepository<Occasion> Occasions { get; private set; }
        public IBaseRepository<AttendanceRecord> AttendanceRecords { get; private set; }
        public IBaseRepository<DedicationEvent> DedicationEvents { get; private set; }
        public IBaseRepository<RelatedToSaint> RelatedToSaints { get; private set; }
        public IBaseRepository<RelatedTopic> RelatedTopics { get; private set; }
        public IBaseRepository<HistoricalDate> HistoricalDates { get; private set; }
        public IBaseRepository<PrayerAction> PrayerActions { get; private set; }
        public IBaseRepository<Source> Sources { get; private set; }
        public IBaseRepository<PrayerRitual> PrayerRituals { get; private set; }
        public IBaseRepository<PrayerAttachment> PrayerAttachments { get; private set; }
        public IBaseRepository<PrayerExplanation> PrayerExplanations { get; private set; }
        public IBaseRepository<PrayerContemplation> PrayerContemplations { get; private set; }
        public IBaseRepository<PrayerWitness> PrayerWitnesses { get; private set; }
        public IBaseRepository<AdditionalInformation> AdditionalInformations { get; private set; }
        public IBaseRepository<WordProperty> WordProperties { get; private set; }

        public IBaseRepository<Text> Texts { get; private set; }
        public IBaseRepository<Criticize> Criticizes { get; private set; }
        public IBaseRepository<PrayerName> PrayerNames { get; private set; }
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Prayers = new BaseRepository<Prayer>(_context);
            PrayBelongTos = new BaseRepository<PrayBelongTo>(_context);
            PrayTypes = new BaseRepository<PrayType>(_context);
            Tunes = new BaseRepository<Tune>(_context);


            ChristDates = new BaseRepository<ChristDate>(_context);
            CopticDates = new BaseRepository<CopticDate>(_context);
            WeekDays = new BaseRepository<WeekDay>(_context);
            Occasions = new BaseRepository<Occasion>(_context);
            AttendanceRecords  = new BaseRepository<AttendanceRecord>(_context);
            DedicationEvents = new BaseRepository<DedicationEvent>(_context);
            RelatedToSaints = new BaseRepository<RelatedToSaint>(_context);
            RelatedTopics = new BaseRepository<RelatedTopic>(_context);
            HistoricalDates = new BaseRepository<HistoricalDate>(_context);
            PrayerActions = new BaseRepository<PrayerAction>(_context);
            Sources = new BaseRepository<Source>(_context);
            PrayerRituals = new BaseRepository<PrayerRitual>(_context);
            PrayerAttachments = new BaseRepository<PrayerAttachment>(_context);
            PrayerExplanations = new BaseRepository<PrayerExplanation>(_context);
            PrayerContemplations = new BaseRepository<PrayerContemplation>(_context);
            PrayerWitnesses = new BaseRepository<PrayerWitness>(_context);
            AdditionalInformations = new BaseRepository<AdditionalInformation>(_context);
              
            Texts = new BaseRepository<Text>(_context);
            WordProperties = new BaseRepository<WordProperty>(_context);
            Criticizes = new BaseRepository<Criticize>(_context);
            PrayerNames = new BaseRepository<PrayerName>(_context);
        }


        public int Complete()
        {
            return _context.SaveChanges();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }


        public void Dispose()
        {
            _context.Dispose();
        }

    }
}
