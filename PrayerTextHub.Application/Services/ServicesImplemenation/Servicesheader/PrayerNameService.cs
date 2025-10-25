using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerNameDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.IServicesHeader;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.Servicesheader
{
    public class PrayerNameService : IPrayerNameService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PrayerNameService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userIdClaim = httpContext?.User.FindFirst("uid");
            return userIdClaim?.Value;
        }

        public async Task<BaseResponseWithoutData<PrayerName>> CreatePrayerNameAsync(CreatePrayerNameDto createPrayerNameDto)
        {
            var response = new BaseResponseWithoutData<PrayerName> { Errors = new List<Error>() };
            var userId = GetUserId();

            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createPrayerNameDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
                return response;
            }

            var prayerName = _mapper.Map<PrayerName>(createPrayerNameDto);
            prayerName.CreatedAt = DateTime.UtcNow;
            prayerName.CreatedBy = userId;
            prayerName.UpdatedAt = DateTime.UtcNow;
            prayerName.UpdatedBy = userId;
            

            await _unitOfWork.PrayerNames.AddAsync(prayerName);
            await _unitOfWork.CompleteAsync();

            response.Result = true;
            return response;
        }

        public BaseResponseWithData<List<PrayerNameDto>> GetAllPrayerNames()
        {
            var response = new BaseResponseWithData<List<PrayerNameDto>>();

            try
            {
                var prayerNames = _unitOfWork.PrayerNames.FindAll(x => true);
                if (!prayerNames.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error> { new Error { ErrorCode = "NotFound", ErrorMSG = "No records found." } };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerNameDto>>(prayerNames);
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors = new List<Error> { new Error { ErrorCode = "Exception", ErrorMSG = ex.Message } };
            }

            return response;
        }

        public BaseResponseWithData<PrayerNameDto> GetById(int id)
        {
            var response = new BaseResponseWithData<PrayerNameDto>();

            response.Result = true;
            response.Errors = new List<Error>();

            try
            {
                Expression<Func<PrayerName, bool>> predicate = p => p.Id == id;

                var prayerName = _unitOfWork.PrayerNames.Find(predicate,
                    new[] { "Prayer" }
                    );

                if(prayerName == null)
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                    {
                        new Error{ ErrorCode = "Not Found",ErrorMSG = "PrayerName not found"}

                    };
                    return response;

                }

                response.Data = _mapper.Map<PrayerNameDto>(prayerName);
            }
            catch(Exception ex)
            {
                response.Result= false;
                response.Errors = new List<Error>()
                {
                    new Error{ ErrorCode = "Exception",ErrorMSG = ex.Message}
                };
            }
            return response;
        }
    }
}
