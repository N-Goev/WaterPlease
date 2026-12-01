public class PlayerSpeaksEvent : IGameEvent
{
    public string PlayerDialogue;

    public PlayerSpeaksEvent(string playerDialogue) {
        PlayerDialogue = playerDialogue;
    }
}
