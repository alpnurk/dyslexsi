using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using DyslexiaExamFormatter.Maui.Services;
using DyslexiaExamFormatter.Maui.Models;
using Microsoft.Maui.Storage;

namespace DyslexiaExamFormatter.Maui
{
    public partial class MainPage : ContentPage
    {
        private readonly WordTransformer _transformer;

        public MainPage()
        {
            InitializeComponent();
            _transformer = new WordTransformer();

            // Varsayılan font LexieReadable
            if (FontPicker != null)
            {
                FontPicker.Items.Add("LexieReadable");
                FontPicker.Items.Add("LexieReadableBold");
                FontPicker.Items.Add("LexieReadableItalic");
                FontPicker.Items.Add("LexieReadableBoldItalic");

                FontPicker.SelectedIndex = 0;
            }
        }

        private async void OnTransformClicked(object sender, EventArgs e)
        {
            try
            {
                string inputFile = await PickWordFileAsync();
                if (string.IsNullOrEmpty(inputFile))
                    return;

                string fileName = Path.GetFileNameWithoutExtension(inputFile);
                string outputFile = Path.Combine(FileSystem.AppDataDirectory, $"{fileName}_lexie.docx");

                string selectedFont = FontPicker.SelectedItem?.ToString() ?? "LexieReadable";

                var options = new TransformOptions
                {
                    TargetFont = selectedFont,
                    FontSize = 13,
                    IncreaseLineSpacing = true,
                    IncreaseWordSpacing = true,
                    BoxChoices = true,
                    SplitLongParagraphs = true,
                    HighlightKeywords = new[] { "Soru", "Açıklama", "Uygulama", "Cevap" }
                };

                await DisplayAlert("Bilgi", "Dönüştürme işlemi başlatılıyor...", "Tamam");

                await _transformer.TransformAsync(inputFile, outputFile, options);

                await DisplayAlert("Tamamlandı", 
                    $"Dönüştürülmüş dosya kaydedildi:\n{outputFile}", "Kapat");

                // Dosyayı e-posta ile paylaşma seçeneği
                bool sendMail = await DisplayAlert("Paylaş", 
                    "Dönüştürülen dosyayı e-posta ile göndermek ister misiniz?", 
                    "Evet", "Hayır");

                if (sendMail)
                {
                    await Share.RequestAsync(new ShareFileRequest
                    {
                        Title = "Dönüştürülmüş Word Dosyası",
                        File = new ShareFile(outputFile)
                    });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"İşlem sırasında hata oluştu:\n{ex.Message}", "Tamam");
            }
        }

        private async Task<string> PickWordFileAsync()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Bir Word (.docx) dosyası seçin",
                    FileTypes = FilePickerFileType.Pdf
                });

                if (result == null)
                    return string.Empty;

                return result.FullPath;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Dosya seçilemedi:\n{ex.Message}", "Tamam");
                return string.Empty;
            }
        }
    }
}