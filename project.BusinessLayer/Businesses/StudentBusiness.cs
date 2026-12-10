
using project.BusinessLayer.Businesses.Abstract;
using project.BusinessLayer.Dtos;
using project.BusinessLayer.Extentions;
using project.BusinessLayer.Validations;
using project.DataLayer.Enums;
using project.DataLayer.Models;
using project.DataLayer.Repositories.Abstract;

namespace project.BusinessLayer.Businesses;

/// <summary>
/// منطق کسب و کار دانشجو.
/// اعتبارسنجی و تبدیل اطلاعات در این کلاس انجام می شود.
/// </summary>
public class StudentBusiness : IStudentBusiness
{
    private readonly IStudentRepository _studentRepository;

    public StudentBusiness(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public bool Register(RegisterDto dto)
    {
        if (!IsValid(dto.name, dto.lastName, dto.mobile))
            return false;

        Student st = new Student(
            name: dto.name.Trim(),
            lastName: dto.lastName.Trim(),
            mobile: dto.mobile.ToMobileFormat(),
            nationalCode: dto.nationalCode?.Trim() ?? string.Empty)
        {
            LastDocument = ParseLastDocument(dto.LastDocument),
        };

        return Execute(() => _studentRepository.Insert(st));
    }

    public bool RegisterByAdmin(RegisterStudentByAdminDto dto)
    {
        if (!IsValid(dto.name, dto.lastName, dto.mobile))
            return false;

        if (dto.birthDate == DateTime.MinValue)
        {
            Console.WriteLine("Error: تاریخ تولد نامعتبر است.");
            return false;
        }

        Student st = new Student(
            name: dto.name.Trim(),
            lastName: dto.lastName.Trim(),
            mobile: dto.mobile.ToMobileFormat(),
            nationalCode: dto.nationalCode?.Trim() ?? string.Empty,
            birthDate: dto.birthDate);

        bool isSuccess = Execute(() => _studentRepository.Insert(st));

        if (isSuccess)
            NotifyManager();

        return isSuccess;
    }

    public bool Update(UpdateStudentDto dto)
    {
        if (!IsValid(dto.Name, dto.LastName, mobile: null, validateMobile: false))
            return false;

        Student st = new Student
        {
            Id = dto.UserId,
            Name = dto.Name.Trim(),
            LastName = dto.LastName.Trim(),
        };

        return Execute(() => _studentRepository.Update(st));
    }

    public bool HardDelete(int id)
    {
        return Execute(() => _studentRepository.HardDelete(id));
    }

    public bool SoftDelete(int id)
    {
        return Execute(() => _studentRepository.SoftDelete(id));
    }

    public Student? GetById(int id)
    {
        return Execute(() => _studentRepository.GetById(id));
    }

    public List<Student> GetStudents()
    {
        return Execute(() => _studentRepository.GetAll()) ?? new List<Student>();
    }

    public List<Student> LoadStudentMockData()
    {
        return Execute(() => _studentRepository.GetAll()) ?? new List<Student>();
    }

    private static bool IsValid(
        string? name,
        string? lastName,
        string? mobile,
        bool validateMobile = true)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            return false;

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Trim().Length < 2)
            return false;

        if (validateMobile &&
            (mobile is null || !MobileValidation.Validate(mobile.ToMobileFormat())))
            return false;

        return true;
    }

    private static void NotifyManager()
    {
        //
    }

    private static LastDocumentTypes ParseLastDocument(string? lastDocument)
    {
        return Enum.TryParse(
            lastDocument,
            ignoreCase: true,
            out LastDocumentTypes result)
            ? result
            : LastDocumentTypes.NONE;
    }

    private static T Execute<T>(Func<T> action)
    {
        try
        {
            return action();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return default!;
        }
    }
}

