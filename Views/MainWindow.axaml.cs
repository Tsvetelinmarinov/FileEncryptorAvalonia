using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace FileEncryptor.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Loads the address of a local file in the file location field
    public async void LoadFile(object? sender, RoutedEventArgs args)
    {
        try
        {
            FilePickerOpenOptions options = new()
            {
                Title = "Open file"
            };

            var files = await GetTopLevel(this)!
                .StorageProvider
                .OpenFilePickerAsync(options);

            if (files.Count == 0)
            {
                return;
            }

            this.FileLocField.Text = files[0].Path.AbsolutePath;
        }
        catch (Exception e)
        {
            Debug.WriteLine($"Error at {e.StackTrace}.\n Message: {e.Message}.\n");
        }
    }
    
    // Encrypts the content of the file with special key.
    public async void Encrypt(object? sender, RoutedEventArgs args)
    {
        try
        {
            var fileLoc = this.FileLocField.Text;

            if (string.IsNullOrWhiteSpace(fileLoc) || !Path.Exists(fileLoc!))
            {
                var manager = MessageBoxManager.GetMessageBoxStandard(
                    "Message",
                    "Invalid path!",
                    ButtonEnum.OkCancel,
                    MsBox.Avalonia.Enums.Icon.Error
                );
                
                await manager.ShowAsync();
            }

            var fileContentString = await File.ReadAllTextAsync(fileLoc!);
            var fileContent = fileContentString.ToCharArray();
            
            for (var i = 0; i < fileContent.Length; i++)
            {
                fileContent[i] = (char)(fileContent[i] ^ 666);
            }

            var newFilePath = Path.Combine(
                $"{Path.GetDirectoryName(fileLoc)}",
                $"__{Path.GetFileName(fileLoc)}"
            );

            await File.WriteAllTextAsync(newFilePath, fileContent); 
        }
        catch (Exception e)
        {
            Debug.WriteLine($"Error: {e.Message}\n.Location: {e.StackTrace}.\n");
        }
    }
}