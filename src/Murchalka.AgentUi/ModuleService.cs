using System.Collections.Immutable;
using System.Text.Json;
using Murchalka.AgentUi.Runtime;

namespace Murchalka.AgentUi;

/// <summary>Produces the accessible declarative Agent UI document used by universal clients.</summary>
public sealed class ModuleService : IModuleService
{
    /// <summary>Creates the declarative Agent UI service.</summary>
    public ModuleService()
    {
    }

    /// <inheritdoc />
    public ValueTask<JsonElement> HandleAsync(
        ModuleInvocationContext context,
        JsonElement request,
        IModuleDependencyClient dependencies,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.Equals(RequestReader.RequiredString(request, "operation", 32), "get", StringComparison.Ordinal))
        {
            throw RequestReader.Invalid("Unknown Agent UI operation.");
        }

        var conversationId = RequestReader.RequiredString(request, "conversationId", 64);
        return ValueTask.FromResult(JsonSerializer.SerializeToElement(new
        {
            viewId = "murchalka.agent.chat",
            version = 1,
            expiresAt = context.Deadline,
            stateSchema = new
            {
                type = "object",
                required = ImmutableArray.Create("conversationId", "messages", "draft")
            },
            initialState = new
            {
                conversationId,
                messages = Array.Empty<object>(),
                draft = string.Empty
            },
            componentTree = new
            {
                component = "standard.layout",
                properties = new { direction = "vertical", label = "Conversation" },
                children = new object[]
                {
                    new
                    {
                        component = "standard.list",
                        properties = new { binding = "messages", itemLabel = "Conversation message" }
                    },
                    new
                    {
                        component = "standard.form",
                        properties = new { action = "agent.turn", submitLabel = "Send", accessibleName = "Message composer" }
                    }
                }
            },
            actions = new[]
            {
                new
                {
                    id = "agent.turn",
                    inputBinding = "draft",
                    effect = "append-streamed-message"
                }
            },
            accessibility = new
            {
                liveRegion = "polite",
                keyboardNavigation = true,
                reducedMotion = true
            },
            localization = new { defaultLocale = "en", fallbackLocale = "en" },
            securityContextRef = context.ActorReference
        }));
    }
}
