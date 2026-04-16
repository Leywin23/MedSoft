namespace MedSoftware.Common
{
    public static class RetryHelper
    {
        public static async Task<T> RetryAsync<T>(
            Func<Task<T>> action,
            int maxRetries,
            TimeSpan delay,
            Func<Exception, bool>? shouldRetry = null)
        {
            int attempt = 0;

            while (true)
            {
                try
                {
                    return await action();
                }
                catch (Exception ex)
                {
                    if (attempt < maxRetries && (shouldRetry?.Invoke(ex) ?? true))
                    {
                        attempt++;
                        await Task.Delay(delay);
                        continue; 
                    }

                    throw new Exception($"Operation failed after {attempt + 1} attempts.", ex);
                }
            }
        }

        public static async Task RetryAsync(
           Func<Task> action,
           int maxRetries,
           TimeSpan delay,
           Func<Exception, bool>? shouldRetry = null)
        {
            int attempt = 0;

            while (true)
            {
                try
                {
                    await action();
                    return;
                }
                catch (Exception ex)
                {
                    if (attempt < maxRetries && (shouldRetry?.Invoke(ex) ?? true))
                    {
                        attempt++;
                        await Task.Delay(delay);
                        continue;
                    }

                    throw new Exception($"Operation failed after {attempt + 1} attempts.", ex);
                }
            }
        }
    }
}
