using System.Runtime.CompilerServices;
using Xunit;

namespace Jen.Assistant.Tests;

public sealed class StudyChatsTests
{
    [Fact]
    public async Task OpenChat_AfterRestart_RestoresModelSpeakersAndOnlyItsOwnHistory()
    {
        var store = new TestStore();
        var chats = new StudyChats(store);
        var provider = new RecordingProvider();
        var jen = new CompanionPersonality("Jen", "Speak warmly and make a plan.");
        var aytee = new CompanionPersonality("Aytee", "Think systematically and speak precisely.");
        var originalId = chats.Current.Id;

        Assert.True(chats.SetModel("test-model"));
        await chats.SendAsync("Plan my week", jen, CompanionRoom.Study, provider, () => Task.CompletedTask);
        chats.NewChat();
        await chats.SendAsync("A different topic", aytee, CompanionRoom.Study, provider, () => Task.CompletedTask);
        var reopened = new StudyChats(store);
        reopened.OpenChat(originalId);
        await reopened.SendAsync("Continue the plan", aytee, CompanionRoom.Study, provider, () => Task.CompletedTask);

        Assert.Equal("test-model", reopened.Current.Model);
        Assert.Equal("Jen", reopened.Current.Messages[0].CompanionName);
        Assert.Equal("Aytee", reopened.Current.Messages[1].CompanionName);
        Assert.Equal("Aytee", reopened.Current.CompanionName);
        Assert.Equal((4, 51), reopened.Current.ContextSize);
        Assert.Equal(aytee, provider.LastRequest!.Personality);
        Assert.Equal("test-model", provider.LastRequest.Model);
        Assert.Equal(["Plan my week", "Understood.", "Continue the plan"],
            provider.LastRequest.History.Select(message => message.Text));
    }

    [Fact]
    public void OpenChat_SavedOnDisk_RestoresTopicCompanionAndModel()
    {
        var path = Path.Combine(Path.GetTempPath(), $"manor-test-{Guid.NewGuid():N}.json");
        try
        {
            var firstRun = new StudyChats(new JsonStudyChatStore(path));
            firstRun.NewChat("Pixie");
            firstRun.Rename("Weekend plans");
            Assert.True(firstRun.SetModel("weekend-model"));

            var reopened = new StudyChats(new JsonStudyChatStore(path));

            Assert.Equal(firstRun.Current.Id, reopened.Current.Id);
            Assert.Equal("Weekend plans", reopened.Current.DisplayTitle);
            Assert.Equal("Pixie", reopened.Current.CompanionName);
            Assert.Equal("weekend-model", reopened.Current.Model);
            Assert.Equal((0, 0), reopened.Current.ContextSize);
        }
        finally
        {
            File.Delete(path);
            File.Delete(path + ".tmp");
        }
    }

    private sealed class TestStore : IStudyChatStore
    {
        private StudyChatArchive? archive;
        public StudyChatArchive? Load() => archive;
        public void Save(StudyChatArchive value) => archive = value;
    }

    private sealed class RecordingProvider : IStudyReplyStream
    {
        public StudyReplyRequest? LastRequest { get; private set; }

        public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest request,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            LastRequest = request;
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            yield return "Understood.";
        }
    }
}
