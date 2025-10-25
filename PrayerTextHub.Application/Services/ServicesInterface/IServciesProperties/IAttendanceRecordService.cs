using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AttendanceRecord;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IAttendanceRecordService
    {
        BaseResponseWithData<List<AttendanceRecordDto>> GetAllAttendanceRecords();
        Task<BaseResponseWithoutData<AttendanceRecord>> CreateAttendanceRecordAsync(CreateAttendanceRecordDto createAttendanceRecordDto);

    }
}
