using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;


namespace vrsss.Application.Services;

public class EnquiryService(IEnquiryRepository enquiries, IUnitOfWork unitOfWork, IEnquiryFactory factory) : IEnquiryService
{
    public async Task<List<EnquiryDto>> ListAsync(CancellationToken ct) =>
        (await enquiries.ListAsync(ct)).ConvertAll(EnquiryDto.From);

    public async Task SubmitAsync(SubmitEnquiryDto dto, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(dto.BotCheck))
        {
            return;
        }

        enquiries.Add(factory.Create(dto));
        await unitOfWork.SaveChangesAsync(ct);
    }
}
