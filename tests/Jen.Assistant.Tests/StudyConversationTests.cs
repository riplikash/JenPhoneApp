using System.Runtime.CompilerServices;
using Xunit;

namespace Jen.Assistant.Tests;

public sealed class StudyConversationTests
{
    [Fact]
    public async Task SendAsync_SecondTurn_IncludesPreviousExchangeAndShowsReplyIncrementally()
    {
        var conversation = new StudyConversation();
        var observed = new List<string>();
        var provider = new RecordingProvider();

        await conversation.SendAsync("My code word is acacia.", CompanionPersonality.Default, CompanionRoom.Study, provider, () => Task.CompletedTask);
        await conversation.SendAsync("What is my code word?", CompanionPersonality.Default, CompanionRoom.Study, provider, () =>
        {
            observed.Add(conversation.Messages[^1].Reply);
            return Task.CompletedTask;
        });

        Assert.Equal([new("user", "My code word is acacia."), new("assistant", "Got it."),
            new("user", "What is my code word?")], provider.Requests[1]);
        Assert.Contains("Got", observed);
        Assert.Equal("Got it.", conversation.Messages[^1].Reply);
    }

    [Fact]
    public async Task SendAsync_StoppedReply_KeepsPartialReplyVisibleAndExcludesItFromFollowUp()
    {
        var conversation = new StudyConversation();
        var provider = new RecordingProvider();

        await conversation.SendAsync("First", CompanionPersonality.Default, CompanionRoom.Study, provider, () =>
        {
            conversation.Stop();
            return Task.CompletedTask;
        });
        await conversation.SendAsync("Second", CompanionPersonality.Default, CompanionRoom.Study, provider, () => Task.CompletedTask);

        Assert.Equal("Got", conversation.Messages[0].Reply);
        Assert.Single(provider.Requests[1]);
        Assert.Equal("Second", provider.Requests[1][0].Text);
        Assert.False(conversation.IsReplying);
        Assert.Equal((2, 13), conversation.ContextSize);
    }

    [Fact]
    public async Task ContextSize_MoreThanTenCompletedTurns_CountsOnlyHistorySentWithNextReply()
    {
        var conversation = new StudyConversation();
        var provider = new RecordingProvider();
        var personality = CompanionPersonality.Default;

        for (var index = 0; index < 12; index++)
            await conversation.SendAsync($"Turn {index}", personality, CompanionRoom.Study,
                provider, () => Task.CompletedTask);

        var displayedSize = conversation.ContextSize;
        await conversation.SendAsync("Follow-up", personality, CompanionRoom.Study, provider,
            () => Task.CompletedTask);

        var sentHistory = provider.Requests[^1].SkipLast(1).ToArray();
        Assert.Equal(20, displayedSize.Messages);
        Assert.Equal(displayedSize, (sentHistory.Length, sentHistory.Sum(message => message.Text.Length)));
        Assert.Equal("Turn 2", sentHistory[0].Text);
    }

    private sealed class RecordingProvider : IStudyReplyStream
    {
        public List<StudyMessage[]> Requests { get; } = [];

        public async IAsyncEnumerable<string> ReplyAsync(StudyReplyRequest request,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            Requests.Add(request.History.ToArray());
            yield return "Got";
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            yield return " it.";
        }
    }
}
