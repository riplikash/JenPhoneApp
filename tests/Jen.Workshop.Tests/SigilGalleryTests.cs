using Jen.Workshop;
using Xunit;

namespace Jen.Workshop.Tests;

public class SigilGalleryTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(9, 1, 9)]
    [InlineData(10, 2, 9)]
    [InlineData(59, 7, 9)]
    public void PageCount_CatalogSize_ReturnsNineItemPages(int count, int pages, int firstSize)
    {
        var gallery = new SigilGallery(Create(count), 9);
        Assert.Equal(pages, gallery.PageCount);
        Assert.Equal(firstSize, gallery.Page.Count);
        Assert.False(gallery.CanGoPrevious);
    }

    [Fact]
    public void Next_LastPage_ContainsRemainderAndStops()
    {
        var gallery = new SigilGallery(Create(59), 9);
        for (var i = 0; i < 9; i++) gallery.Next();
        Assert.Equal(6, gallery.PageIndex);
        Assert.Equal(new[] { "54", "55", "56", "57", "58" }, gallery.Page.Select(s => s.Id));
        Assert.False(gallery.CanGoNext);
        gallery.Previous();
        Assert.Equal(9, gallery.Page.Count);
    }

    [Fact]
    public void Close_CardOpenedOnSecondPage_RestoresSamePage()
    {
        var gallery = new SigilGallery(Create(20), 9);
        gallery.Next();
        gallery.Open("10");
        Assert.Equal("10", gallery.Selected?.Id);
        gallery.Next();
        gallery.Close();
        Assert.Equal(1, gallery.PageIndex);
        Assert.Null(gallery.Selected);
        Assert.Equal("9", gallery.Page[0].Id);
    }

    [Fact]
    public void SetPageSize_ResizingGallery_KeepsFirstVisibleCardOnPage()
    {
        var gallery = new SigilGallery(Create(59), 9);
        gallery.Next();
        gallery.Next();
        gallery.SetPageSize(15);
        Assert.Equal(4, gallery.PageCount);
        Assert.Equal(1, gallery.PageIndex);
        Assert.Contains(gallery.Page, sigil => sigil.Id == "18");
    }

    [Fact]
    public void SetPageSize_ResizingWithOpenCard_PreservesSelectedCardAndPage()
    {
        var gallery = new SigilGallery(Create(59), 12);
        gallery.Next();
        gallery.Open("23");
        gallery.SetPageSize(6);
        Assert.Equal("23", gallery.Selected?.Id);
        gallery.Close();
        Assert.Equal(3, gallery.PageIndex);
        Assert.Contains(gallery.Page, sigil => sigil.Id == "23");
    }

    private static Sigil[] Create(int count) => Enumerable.Range(0, count)
        .Select(i => new Sigil(i.ToString(), "Example", null, [], "images/test.png", false, false, [], "")).ToArray();
}
