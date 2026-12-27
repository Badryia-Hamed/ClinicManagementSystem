using AutoMapper;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes
{
    public class DoctorService(IDoctorRepository doctorRepository, IMapper mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
            var doctorDto = mapper.Map<IEnumerable<DoctorDto>>(doctors);
            return doctorDto;
        }

        public async Task<DoctorDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
            return mapper.Map<DoctorDto>(doctor);

        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            // Check Name Uniqness
            var doctor = mapper.Map<Doctor>(dto);
            var created = await doctorRepository.AddAsync(doctor, ct);
            if (created > 0)
                doctor = await doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct) ?? doctor;
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            mapper.Map(dto, doctor);
            return await doctorRepository.UpdateAsync(doctor) > 0;

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

         
            return await doctorRepository.DeleteAsync(doctor) > 0;
        }

    }
}
