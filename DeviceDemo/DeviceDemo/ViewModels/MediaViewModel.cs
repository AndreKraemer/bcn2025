namespace DeviceDemo.ViewModels;

public class MediaViewModel : BaseViewModel
{
    private ImageSource _image;
    private readonly IMediaPicker _mediaPicker;

    public Command OpenGalleryCommand { get; }
    public Command OpenCameraCommand { get; }


    public MediaViewModel(IMediaPicker mediaPicker)
    {
        _mediaPicker = mediaPicker;
        OpenGalleryCommand = new Command(OnGalleryClicked);
        OpenCameraCommand = new Command(OnCameraClicked);
    }

    public ImageSource Image
    {
        get => _image;
        set => SetProperty(ref _image, value);
    }

    private async void OnGalleryClicked()
    {
        // Foto auswählen
        var options = new MediaPickerOptions
        {
            Title = "Bis zu drei Fotos auswählen",
            SelectionLimit = 3
        };
        var result = await _mediaPicker.PickPhotosAsync();
        // Ergebnis auslesen
        if (result != null)
        {
            foreach (var photo in result)
            {
                // Originalstream in einen MemoryStream kopieren, damit das Bild sofort
                // verfügbar ist (ImageSource kann sonst die Daten erst später lesen).
                using var original = await photo.OpenReadAsync();
                var memory = new MemoryStream();
                await original.CopyToAsync(memory);
                memory.Position = 0;

                // Ergebnisstream zur Anzeige an die Eigenschaft Image übergeben
                // (MemoryStream darf nicht disposed werden, solange die UI darauf zugreift)
                Image = ImageSource.FromStream(() => memory);

                // kurz warten, damit die UI die Chance hat, zu rendern
                await Task.Delay(2000);
            }
            return;
        }
    }

    private async void OnCameraClicked()
    {
        // Foto aufnehmen (Funktioniert derzeit unter WinUI nicht!)
        var result = await _mediaPicker.CapturePhotoAsync();
        // Ergebnis auslesen
        if (result != null)
        {
            var stream = await result.OpenReadAsync();
            // Ergebnisstream zur Anzeige an die Eigenschaft Image übergeben
            Image = ImageSource.FromStream(() => stream);
        }
    }
}

