namespace EasySystems.Application.Dtos;

public class CreateStoreRequestDto
{
    public string StoreName { get; set; } =
        string.Empty;

    public string BusinessType { get; set; } =
        string.Empty;


    /*
     * هذا هو الشيء الأساسي الجديد.
     *
     * الواجهة ترسل Id الباقة بدل الاعتماد
     * على الاسم المترجم.
     */
    public int? PackageId { get; set; }


    /*
     * نخليه مؤقتًا لدعم الكود القديم.
     *
     * بعدين لو كل صفحاتنا صارت تستخدم PackageId
     * نقدر نحذفه.
     */
    public string PackageName { get; set; } =
        string.Empty;


    public string Notes { get; set; } =
        string.Empty;


    public List<QuestionAnswerDto> Answers { get; set; } =
        new();
}