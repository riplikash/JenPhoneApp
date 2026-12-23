namespace Jen.Workshop;

// Responsive capacity changes preserve the selected card or the first visible card.
// Closing a detail restores the page containing that card.
public sealed class SigilGallery(IReadOnlyList<Sigil> sigils, int pageSize)
{
    public int PageSize { get; private set; } = Math.Max(1, pageSize);
    public int PageIndex { get; private set; }
    public int PageCount => (sigils.Count + PageSize - 1) / PageSize;
    public int TotalCount => sigils.Count;
    public IReadOnlyList<Sigil> Page => sigils.Skip(PageIndex * PageSize).Take(PageSize).ToArray();
    public bool CanGoPrevious => PageIndex > 0;
    public bool CanGoNext => PageIndex + 1 < PageCount;
    public Sigil? Selected { get; private set; }

    public void SetPageSize(int capacity)
    {
        capacity = Math.Max(1, capacity);
        if (capacity == PageSize) return;
        var anchor = Selected is { } selected
            ? Enumerable.Range(0, sigils.Count).First(i => sigils[i].Id == selected.Id)
            : PageIndex * PageSize;
        PageSize = capacity;
        PageIndex = Math.Clamp(anchor / PageSize, 0, Math.Max(0, PageCount - 1));
    }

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
