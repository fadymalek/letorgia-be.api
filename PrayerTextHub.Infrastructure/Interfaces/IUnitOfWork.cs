using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<Prayer> Prayers { get; }
        IBaseRepository<PrayBelongTo> PrayBelongTos { get; }
        IBaseRepository<PrayType> PrayTypes { get; }
        IBaseRepository<Tune> Tunes { get; }
        IBaseRepository<ChristDate> ChristDates { get; }
        IBaseRepository<CopticDate> CopticDates { get; }
        IBaseRepository<WeekDay> WeekDays { get; }
        IBaseRepository<Occasion> Occasions {  get; }
        IBaseRepository<AttendanceRecord> AttendanceRecords { get; }
        IBaseRepository<DedicationEvent> DedicationEvents { get; }
        IBaseRepository<RelatedToSaint> RelatedToSaints { get; }
        IBaseRepository<RelatedTopic> RelatedTopics { get; }
        IBaseRepository<HistoricalDate> HistoricalDates { get; }
        IBaseRepository<PrayerAction> PrayerActions { get; }
        IBaseRepository<Source> Sources { get; }
        IBaseRepository<PrayerRitual> PrayerRituals { get; }
        IBaseRepository<PrayerAttachment> PrayerAttachments { get; }
        IBaseRepository<PrayerExplanation> PrayerExplanations { get; }
        IBaseRepository<PrayerContemplation> PrayerContemplations { get; }

        IBaseRepository<PrayerWitness> PrayerWitnesses { get; }
        IBaseRepository<AdditionalInformation> AdditionalInformations { get; }
        IBaseRepository<Text> Texts { get; }
        IBaseRepository<WordProperty> WordProperties { get; }
        IBaseRepository<Criticize> Criticizes { get; }
        IBaseRepository<PrayerName> PrayerNames { get; }
        int Complete();
        Task<int> CompleteAsync();

        }
}
