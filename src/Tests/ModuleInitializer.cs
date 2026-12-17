public static class ModuleInitializer
{
    [ModuleInitializer]
    public static void OtherInitialize()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.InitializePlugins();
    }
}