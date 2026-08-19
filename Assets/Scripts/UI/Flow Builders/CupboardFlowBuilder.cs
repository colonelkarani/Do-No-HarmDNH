using System.Collections.Generic;

public static class CupboardFlowBuilder
{
    public static ListScreenRequest BuildRequest(Cupboard cupboard, PlayerInventory inventory, UINavigator nav)
    {
        var options = new List<ListOption>();
        foreach (var slot in cupboard.contents)
        {
            if (slot == null || slot.item == null) continue;

            CupboardSlot captured = slot;
            string stockLabel = captured.currentStock < 0 ? "" : $" ({captured.currentStock} left)";
            bool canTake = captured.HasStock && !inventory.IsFull;

            options.Add(new ListOption
            {
                Label = captured.HasStock ? $"{captured.item.itemName}{stockLabel}" : $"{captured.item.itemName} (Out of stock)",
                Interactable = canTake,
                OnSelected = () =>
                {
                    cupboard.TakeItem(captured, inventory);
                    nav.Replace(ScreenIds.CupboardSelect, BuildRequest(cupboard, inventory, nav));
                }
            });
        }
        return new ListScreenRequest { Title = cupboard.cupboardName, Options = options };
    }
}