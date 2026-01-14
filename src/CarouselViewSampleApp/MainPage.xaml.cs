namespace CarouselViewSampleApp
{
    public partial class MainPage : ContentPage
    {
        private const int MaxItems = 4;

        private bool _isScrollAnimatedEnabled;
        public bool IsScrollAnimatedEnabled
        {
            get => _isScrollAnimatedEnabled;
            set => SetProperty(ref _isScrollAnimatedEnabled, value);
        }

        private int _itemPosition;
        public int ItemPosition
        {
            get => _itemPosition;
            set => SetProperty(ref _itemPosition, value);
        }

        public MainPage()
        {
            IsScrollAnimatedEnabled = true;

            InitializeComponent();
            BindingContext = this;

        }

        private void OnNextCarouselItemClicked(object? sender, EventArgs e)
        {
            if (ItemPosition >= 0 && ItemPosition < MaxItems - 1)
            {
                ItemPosition++;
            }
            else
            {
                ItemPosition = 0;
            }
        }

        private bool SetProperty<T>(ref T backingStore, T value, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
