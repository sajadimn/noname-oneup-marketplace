public class BaleStoreConfig : MarketplaceConfig
{
    public float priceDivisor = 10f;
    public int confirmAttempts = 10;
    public float confirmDelaySeconds = 1f;

    public BaleStoreConfig()
    {
        priceType = "IRR";
    }
}
