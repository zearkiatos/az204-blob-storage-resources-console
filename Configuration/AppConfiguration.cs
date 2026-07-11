using dotenv.net;

namespace Configuration
{
    public static class AppConfiguration
    {
        private static IDictionary<string, string> envVars = null;
        static AppConfiguration()
        {
            DotEnv.Load();
            envVars = DotEnv.Read();
        }

        public static string StorageAccountName => 
            envVars["STORAGE_ACCOUNT_NAME"] 
            ?? throw new InvalidOperationException("STORAGE_ACCOUNT_NAME environment variable is not set");

        public static string BlobStorageContainerNamePrefix => 
            envVars["BLOB_STORAGE_CONTAINER_NAME_PREFIX"] 
            ?? throw new InvalidOperationException("BLOB_STORAGE_CONTAINER_NAME_PREFIX environment variable is not set");

        public static void ValidateConfiguration()
        {
            try
            {
                _ = StorageAccountName;
                _ = BlobStorageContainerNamePrefix;
                Console.WriteLine("✓ Configuration validation passed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"✗ Configuration validation failed: {ex.Message}");
                throw;
            }
        }
    }
}