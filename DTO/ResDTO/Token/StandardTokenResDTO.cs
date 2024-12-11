namespace chc_pharma_API.DTO.ResDTO.Token
{
    public class StandardTokenResDTO
    {
        private string _token;
        private readonly object _lock = new();

        public string Token
        {
            get
            {
                lock (_lock)
                {
                    return _token;
                }
            }
            private set
            {
                lock (_lock)
                {
                    _token = value;
                }
            }
        }

        public void UpdateToken(string token)
        {
            Token = token;
        }
    }
}
