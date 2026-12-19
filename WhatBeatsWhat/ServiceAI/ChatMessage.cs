using System.Text.Json.Serialization;

namespace WhatBeatsWhat.ServiceAI;

public class ChatMessage
{
    public string Role { get; set; } = "user";
    [JsonPropertyName("content")]
    public string Message { get; set; } = "";
}