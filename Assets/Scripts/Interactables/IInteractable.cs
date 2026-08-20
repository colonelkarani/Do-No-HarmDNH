public interface IInteractable
{
    void Interact(PlayerController player);
    string GetInteractPrompt(PlayerController player);
}