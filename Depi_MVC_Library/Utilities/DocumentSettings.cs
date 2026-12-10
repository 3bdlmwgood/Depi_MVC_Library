namespace Library.PL.Utilities;

public static class DocumentSettings
{
    public static string UploadFile(IFormFile file, string folderName)
    {
        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}-{Path.GetFileName(file.FileName)}";
        using var stream = new FileStream(Path.Combine(folderPath, fileName), FileMode.Create);
        file.CopyTo(stream);

        return fileName;
    }

    public static void DeleteFile(string fileName, string folderName)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, fileName);
        if (File.Exists(filePath))
            File.Delete(filePath);
    }
}