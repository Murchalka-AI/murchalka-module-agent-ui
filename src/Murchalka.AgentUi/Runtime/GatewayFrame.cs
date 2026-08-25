using System.Text.Json;

namespace Murchalka.AgentUi.Runtime;

internal sealed record GatewayFrame(string Kind, JsonElement Payload);

