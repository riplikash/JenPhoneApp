namespace Jen.Workshop;

// The page and selected card are independent: closing a card preserves its page.
public sealed class SigilGallery(IReadOnlyList<Sigil> sigils)
{
    public const int PageSize = 9;
    public int PageIndex { get; private set; }
    public int PageCount => (sigils.Count + PageSize - 1) / PageSize;
    public int TotalCount => sigils.Count;
    public IReadOnlyList<Sigil> Page => sigils.Skip(PageIndex * PageSize).Take(PageSize).ToArray();
    public bool CanGoPrevious => PageIndex > 0;
    public bool CanGoNext => PageIndex + 1 < PageCount;
    public Sigil? Selected { get; private set; }

    public void Previous()
    {
        if (CanGoPrevious && Selected is null) PageIndex--;
    }

    public void Next()
    {
        if (CanGoNext && Selected is null) PageIndex++;
    }

    public void Open(string id) => Selected = Page.FirstOrDefault(sigil => sigil.Id == id);
    public void Close() => Selected = null;
}
