using API01.DTOS;
using API01.DTOS.doctors;
using API01.Entity;
using API01.Repositories.Interfaces;
using API01.Services.Interfaces;
using AutoMapper;
using C48_API_Project_G02.Repositories.Interfaces;

namespace API01.Services.Classess
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public DoctorService(
            IDoctorRepository doctorRepository,
            IGenericRepository<Clinic> clinicRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinic is null)
                throw new KeyNotFoundException($"Clinic with id {dto.ClinicId} was not found.");

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);

            var created = await _doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct);
            return _mapper.Map<DoctorDto>(created ?? doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinic is null)
                throw new KeyNotFoundException($"Clinic with id {dto.ClinicId} was not found.");

            var existingId = doctor.Id;
            _mapper.Map(dto, doctor);
            doctor.Id = existingId;

            return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
        }
    }
}