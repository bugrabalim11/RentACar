using RentACar.MAUI.Services.Abstract;

namespace RentACar.MAUI.Services.Concrete
{
    public class NavigationService : INavigationService
    {
        private bool _isNavigating;

        public Task GoBackAsync(int steps = 1)
        {
            if (steps <= 0) return Task.CompletedTask;

            var route = string.Join("/", Enumerable.Repeat("..", steps));

            return NavigateToAsync(route);
        }

        public async Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null)
        {
            if (_isNavigating || string.IsNullOrWhiteSpace(route) || Shell.Current is null) return;
            try
            {
                _isNavigating = true;
                if (parameters is not null && parameters.Count > 0)
                {
                    await Shell.Current.GoToAsync(route, true, parameters);
                }
                else
                {
                    await Shell.Current.GoToAsync(route);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                _isNavigating = false;
            }
        }
    }
}
