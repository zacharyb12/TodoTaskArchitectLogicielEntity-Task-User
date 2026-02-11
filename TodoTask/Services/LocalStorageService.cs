using Blazored.LocalStorage;

namespace TodoTask.Services
{
    public class LocalStorageService
    {
        /*
         * Blazored.LocalStorage
         */

        private readonly ILocalStorageService _localStorageService;

        public LocalStorageService(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }

        #region SetItemAsync
        public async Task SetItemAsync(string key , string value)
        {
            await _localStorageService.SetItemAsStringAsync(key , value);
        }
        #endregion

        #region GetItemAsync
        public async Task<string?> GetItemAsync(string key)
        {
            return await _localStorageService.GetItemAsStringAsync(key);
        }
        #endregion

        #region RemoveItemAsync
        public async Task RemoveItemAsync(string key)
        {
            await _localStorageService.RemoveItemAsync(key);
        }
        #endregion

        #region ClearAsync
        public async Task ClearAsync()
        {
            await _localStorageService.ClearAsync();
        }
        #endregion
    }
}
