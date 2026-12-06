using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AskMyDocs.Rag;

[ApiController]
[Route("api/qa")]
public class QaController(QaService qa, AppDbContext db) : ControllerBase
{
    public record AskRequest(string Question, List<int>? DocumentIds);

    [HttpPost("ask")]
    public async Task<ActionResult<AnswerResult>> Ask(AskRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Question)) return BadRequest("Question is required.");

        // TODO: restrict to the logged-in user's documents, e.g.
        // var mine = await db.Documents.Where(d => d.UserId == userId).Select(d => d.Id).ToListAsync(ct);
        // var ids = (req.DocumentIds ?? mine).Intersect(mine).ToList();
        var ids = req.DocumentIds ?? new List<int>();

        return await qa.AskAsync(req.Question, ids, ct: ct);
    }
}
