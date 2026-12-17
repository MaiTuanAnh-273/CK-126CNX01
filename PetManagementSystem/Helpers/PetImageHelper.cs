namespace PetManagementSystem.Helpers;

public static class PetImageHelper
{
    public static void Load(PictureBox picture, string? fileName)
    {
        var previousImage = picture.Image;
        picture.Image = null;
        previousImage?.Dispose();

        if (string.IsNullOrWhiteSpace(fileName)) return;

        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "PetImages", Path.GetFileName(fileName));
        if (!File.Exists(path)) return;

        using var stream = File.OpenRead(path);
        using var source = Image.FromStream(stream);
        picture.Image = new Bitmap(source);
    }
}
