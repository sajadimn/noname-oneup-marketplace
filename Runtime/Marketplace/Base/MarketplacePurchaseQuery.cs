using System.Collections.Generic;

public class MarketplacePurchaseQuery
{
    private bool running;
    private bool restore;
    private bool pending;
    private readonly List<string> consumes = new List<string>();

    public bool AskRestore()
    {
        restore = true;
        return Start();
    }

    public bool AskPending()
    {
        pending = true;
        return Start();
    }

    public bool AskConsume(string sku)
    {
        consumes.Add(sku);
        return Start();
    }

    public MarketplaceQueryAnswer Finish()
    {
        MarketplaceQueryAnswer answer = new MarketplaceQueryAnswer { restore = restore, pending = pending };
        answer.consumes.AddRange(consumes);
        running = false;
        restore = false;
        pending = false;
        consumes.Clear();
        return answer;
    }

    private bool Start()
    {
        if (running)
            return false;
        running = true;
        return true;
    }
}
