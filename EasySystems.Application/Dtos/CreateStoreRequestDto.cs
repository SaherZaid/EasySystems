namespace EasySystems.Application.Dtos;

public class CreateStoreRequestDto
{
    public string StoreName { get; set; } =
        string.Empty;

    public string BusinessType { get; set; } =
        string.Empty;


    // هذا هو Id الباقة الحقيقي.
    // الواجهة ترسله مهما كانت لغة الموقع.
    public int? PackageId { get; set; }


    // نخليه لدعم الطلبات القديمة فقط.
    // الطلبات الجديدة ما نعتمد عليه في البحث عن الباقة.
    public string PackageName { get; set; } =
        string.Empty;


    public string Notes { get; set; } =
        string.Empty;


    public List<QuestionAnswerDto> Answers { get; set; } =
        new();
}