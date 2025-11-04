using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Services;

namespace WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly RenderBillService _renderBillService;

    public byte[]? ImageData { get; set; }
    public string? ErrorMessage { get; set; }

    public IndexModel(ILogger<IndexModel> logger, RenderBillService renderBillService)
    {
        _logger = logger;
        _renderBillService = renderBillService;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        try
        {
            var formData = new Dictionary<string, string>
            {
                {"tennguoinhan", Request.Form["tennguoinhan"].ToString()},
                {"stk", Request.Form["stk"].ToString()},
                {"sotienchuyen", Request.Form["sotienchuyen"].ToString()},
                {"nganhangnhan", Request.Form["nganhangnhan"].ToString()},
                {"thoigianchuyen", Request.Form["thoigianchuyen"].ToString()},
                {"thoigiantrendt", Request.Form["thoigiantrendt"].ToString()},
                {"noidungchuyen", Request.Form["noidungchuyen"].ToString()},
                {"stkchinh", Request.Form["stkchinh"].ToString()},
                {"soduchinh", Request.Form["soduchinh"].ToString()},
                {"kieuchuyen", Request.Form["kieuchuyen"].ToString()}
            };

            ImageData = _renderBillService.Render(formData);
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating bill");
            ErrorMessage = $"Error generating receipt: {ex.Message}";
            return Page();
        }
    }
}
