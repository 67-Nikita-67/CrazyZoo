using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using CrazyZoo.WPF.ViewModels;

namespace CrazyZoo.WPF;

public partial class MainWindow : Window
{
    private readonly MainViewModel viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        DataContext = viewModel;
    }

    private string GetFormat()
    {
        return (StorageFormat.SelectedItem as ComboBoxItem)
            ?.Content.ToString() ?? "JSON";
    }

    private async void SaveWorld_Click(
        object sender,
        RoutedEventArgs e)
    {
        string format = GetFormat();

        string path = "";

        try
        {
            if (format != "Database")
            {
                string extension =
                    format == "JSON" ? "json" : "xml";

                var dialog = new SaveFileDialog
                {
                    Filter = $"{format} files (*.{extension})|*.{extension}",
                    FileName = $"world.{extension}",
                    DefaultExt = extension,
                    AddExtension = true
                };

                if (dialog.ShowDialog(this) != true)
                    return;

                path = dialog.FileName;
            }

            IsEnabled = false;

            await viewModel.SaveWorldAsync(format, path);

            MessageBox.Show(
                this,
                "World saved successfully!",
                "Save");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Save error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private async void LoadWorld_Click(
        object sender,
        RoutedEventArgs e)
    {
        string format = GetFormat();

        string path = "";

        try
        {
            if (format != "Database")
            {
                string extension =
                    format == "JSON" ? "json" : "xml";

                var dialog = new OpenFileDialog
                {
                    Filter = $"{format} files (*.{extension})|*.{extension}",
                    CheckFileExists = true
                };

                if (dialog.ShowDialog(this) != true)
                    return;

                path = dialog.FileName;
            }

            IsEnabled = false;

            await viewModel.LoadWorldAsync(format, path);

            MessageBox.Show(
                this,
                "World loaded successfully!",
                "Load");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Load error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private void MoveAnimal_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (TargetGroup.SelectedItem is ComboBoxItem item)
        {
            viewModel.MoveSelectedAnimal(
                item.Content.ToString()!);
        }
    }
}
