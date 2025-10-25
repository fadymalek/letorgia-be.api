using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation
{
    public class PrayerService : IPrayerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayerService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;

        }
        private string GetUserId()
        {
            // Get the current HttpContext
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext != null)
            {
                // Retrieve the uid claim
                var userIdClaim = httpContext.User.FindFirst("uid");

                if (userIdClaim != null)
                {
                    return userIdClaim.Value; // Return the value of the claim
                }
            }

            return null; // or throw an exception if preferred
        }

        public async Task<BaseResponseWithData<PrayerDto>> AddPrayerAsync(CreatePrayerDto createPrayerDto)
        {
            var response = new BaseResponseWithData<PrayerDto>();
            var userId = GetUserId();

            try
            {
                

                // Create and add new prayer
                var prayer = _mapper.Map<Prayer>(createPrayerDto);
                prayer.CreatedAt = DateTime.UtcNow;
                prayer.UpdatedAt = DateTime.UtcNow;
                prayer.CreatedBy = userId;
                prayer.UpdatedBy = userId;


                // Add PrayerNames
                prayer.PrayerNames = createPrayerDto.Names
                 .Select(name => new PrayerName
                 {
                     Name = name,
                     Prayer = prayer,
                     CreatedBy = userId,    // Set the CreatedBy field
                     CreatedAt = DateTime.UtcNow , // Optionally set the CreatedAt field if necessary
                     UpdatedBy = userId,
                     UpdatedAt = DateTime.UtcNow ,  
                 })
                 .ToList();

                await _unitOfWork.Prayers.AddAsync(prayer);
                await _unitOfWork.CompleteAsync(); 

                response.Result = true;
                response.Data = _mapper.Map<PrayerDto>(prayer);
            }
            catch (DbUpdateException ex)
            {
               
                response.Result = false;
                response.Errors.Add(new Error
                {
                    ErrorMSG = ex.InnerException?.Message ?? ex.Message,
                    ErrorCode = "500"
                });
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors.Add(new Error
                {
                    ErrorMSG = ex.Message,
                    ErrorCode = "500"
                });
            }

            return response;
        }

        public BaseResponseWithData<List<PrayerDto>> GetAll()
        {
            var response = new BaseResponseWithData<List<PrayerDto>>();
            response.Result = true;
            response.Errors = new List<Error>();
            try
            {
                Expression<Func<Prayer, bool>> predicate = p => true;

                var prayers = _unitOfWork.Prayers.FindAll(predicate,
                    new[]
                    {
                        "PrayBelongTo", "Tune", "Type", "PrayerActions", "CopticDates", "WeekDays", "ChristDates",
                        "HistoricalDates", "Occasions", "RelatedToSaints", "AttendanceRecords", "RelatedTopics",
                        "DedicationEvents", "AdditionalInformations", "PrayerAttachments", "PrayerRituals",
                        "PrayerExplanations", "Sources", "PrayerContemplations", "PrayerWitnesses","PrayerNames"
                    });

                if (prayers == null || !prayers.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                    {
                        new Error { ErrorCode = "NotFound", ErrorMSG = "No prayers found." }
                    };
                    return response;

                 }
                response.Data = _mapper.Map<List<PrayerDto>>(prayers);

            }
            catch(Exception ex)
            {
                response.Result = false;
                response.Errors = new List<Error>
                {
                    new Error{ErrorCode = "Exception",ErrorMSG=ex.Message}
                };
            }
            return response;
        }

        public BaseResponseWithData<PrayerDto> GetById(int id)
        {
            var response = new BaseResponseWithData<PrayerDto>();
            response.Result = true;
            response.Errors = new List<Error>();
            try
            {
                Expression<Func<Prayer, bool>> predicate = p => p.Id == id;

                var prayer = _unitOfWork.Prayers.Find(predicate,
                    new[]
                    {
                    "PrayBelongTo", "Tune", "Type", "PrayerActions", "CopticDates", "WeekDays", "ChristDates",
                    "HistoricalDates", "Occasions", "RelatedToSaints", "AttendanceRecords", "RelatedTopics",
                    "DedicationEvents", "AdditionalInformations", "PrayerAttachments", "PrayerRituals",
                    "PrayerExplanations", "Sources", "PrayerContemplations", "PrayerWitnesses", "Texts.WordProperties","PrayerNames"
                    });

                if (prayer == null)
                {
                    response.Result = false;
                    response.Errors = new List<Error>
            {
                new Error { ErrorCode = "NotFound", ErrorMSG = "Prayer not found." }
            };
                    return response;
                }

                response.Data = _mapper.Map<PrayerDto>(prayer);
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors = new List<Error>
        {
            new Error { ErrorCode = "Exception", ErrorMSG = ex.Message }
        };
            }
            return response;
        }
        public async Task<PrayerRecordsCountDto> GetRecordsCountByPrayerIdAsync(int prayerId)
        {
            var response = new PrayerRecordsCountDto
            {
                PrayerId = prayerId,

                // Counts for related entities
                PrayerActionsCount = await _unitOfWork.PrayerActions.CountAsync(pa => pa.PrayerId == prayerId),
                TextsCount = await _unitOfWork.Texts.CountAsync(t => t.PrayerId == prayerId),
                CopticDatesCount = await _unitOfWork.CopticDates.CountAsync(cd => cd.PrayerId == prayerId),
                ChristDatesCount = await _unitOfWork.ChristDates.CountAsync(cd => cd.PrayerId == prayerId),
                WeekDaysCount = await _unitOfWork.WeekDays.CountAsync(wd => wd.PrayerId == prayerId),
                HistoricalDatesCount = await _unitOfWork.HistoricalDates.CountAsync(hd => hd.PrayerId == prayerId),
                OccasionsCount = await _unitOfWork.Occasions.CountAsync(o => o.PrayerId == prayerId),
                RelatedToSaintsCount = await _unitOfWork.RelatedToSaints.CountAsync(rts => rts.PrayerId == prayerId),
                AttendanceRecordsCount = await _unitOfWork.AttendanceRecords.CountAsync(ar => ar.PrayerId == prayerId),
                RelatedTopicsCount = await _unitOfWork.RelatedTopics.CountAsync(rt => rt.PrayerId == prayerId),
                DedicationEventsCount = await _unitOfWork.DedicationEvents.CountAsync(de => de.PrayerId == prayerId),
                AdditionalInformationsCount = await _unitOfWork.AdditionalInformations.CountAsync(ai => ai.PrayerId == prayerId),
                PrayerAttachmentsCount = await _unitOfWork.PrayerAttachments.CountAsync(pa => pa.PrayerId == prayerId),
                PrayerRitualsCount = await _unitOfWork.PrayerRituals.CountAsync(pr => pr.PrayerId == prayerId),
                PrayerExplanationsCount = await _unitOfWork.PrayerExplanations.CountAsync(pe => pe.PrayerId == prayerId),
                SourcesCount = await _unitOfWork.Sources.CountAsync(s => s.PrayerId == prayerId),
                PrayerContemplationsCount = await _unitOfWork.PrayerContemplations.CountAsync(pc => pc.PrayerId == prayerId),
                PrayerWitnessesCount = await _unitOfWork.PrayerWitnesses.CountAsync(pw => pw.PrayerId == prayerId),
            };
            return response;
        }

    }
 }

