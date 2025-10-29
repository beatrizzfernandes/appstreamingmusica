using System;
using System.Threading.Tasks;
using CreatorPlatform.Maui.Data;
using CreatorPlatform.Maui.Models;

namespace CreatorPlatform.Maui.Views;

public partial class PlaylistsPage : ContentPage
{
    // usa o repo direto (sem DI pra simplificar)
    private readonly IPlaylistRepository _repo = new PlaylistRepository();
    private readonly int _creatorId = 1; // mock

    public PlaylistsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var items = await _repo.GetByCreatorAsync(_creatorId);
        cvPlaylists.ItemsSource = items;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        var title = txtTitle.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title)) return;

        var p = new Playlist
        {
            CreatorId = _creatorId,
            Title = title,
            Description = ""
        };

        await _repo.CreateAsync(p);
        txtTitle.Text = "";
        await LoadAsync();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Playlist p)
        {
            p.Title = $"{p.Title} (edit)";
            await _repo.UpdateAsync(p);
            await LoadAsync();
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Playlist p)
        {
            await _repo.DeleteAsync(p.Id);
            await LoadAsync();
        }
    }
}