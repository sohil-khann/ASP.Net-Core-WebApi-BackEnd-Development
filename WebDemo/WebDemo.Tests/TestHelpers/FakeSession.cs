using Microsoft.AspNetCore.Http;

namespace WebDemo.Tests.TestHelpers
{
    public class FakeSession : ISession
    {
        private readonly Dictionary<string, byte[]> _sessionData = new Dictionary<string, byte[]>();

        public IEnumerable<string> Keys => _sessionData.Keys;

        public string Id { get; } = Guid.NewGuid().ToString();

        public bool IsAvailable => true;

        public void Clear()
        {
            _sessionData.Clear();
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task LoadAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public void Remove(string key)
        {
            _sessionData.Remove(key);
        }

        public void Set(string key, byte[] value)
        {
            _sessionData[key] = value;
        }

        public bool TryGetValue(string key, out byte[] value)
        {
            if (_sessionData.TryGetValue(key, out byte[]? sessionValue))
            {
                value = sessionValue;
                return true;
            }

            value = Array.Empty<byte>();
            return false;
        }
    }
}
