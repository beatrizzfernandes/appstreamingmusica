using System;
using Dapper;
using Microsoft.Maui.Controls;             // ContentPage
using Microsoft.Maui.Graphics;             // Colors

namespace CreatorPlatform.Maui.Views;

public partial class UploadPage : ContentPage
{
    private readonly int _creatorId = 1;

    public UploadPage()
    {
        InitializeComponent();
    }

    private async void OnSaveContent(object sender, EventArgs e)
    {
        try
        {
            var c = new CreatorPlatform.Maui.Models.Content
            {
                CreatorId = _creatorId,
                Title = txtCTitle.Text ?? "",
                Description = txtCDesc.Text ?? "",
                Url = txtUrl.Text ?? "",
                DurationSeconds = int.TryParse(txtDuration.Text, out var d) ? d : 0,
                PublishedAt = DateTime.UtcNow
            };

            using var cn = CreatorPlatform.Maui.Data.Database.Open();
            cn.Open();

            const string sql = @"INSERT INTO Contents
                (CreatorId, Title, Description, Url, DurationSeconds, PublishedAt)
                VALUES (@CreatorId, @Title, @Description, @Url, @DurationSeconds, @PublishedAt)";

            await cn.ExecuteAsync(sql, c);

            lblStatus.TextColor = Colors.Green;
            lblStatus.Text = "Conteúdo salvo!";
            txtCTitle.Text = txtCDesc.Text = txtUrl.Text = txtDuration.Text = "";
        }
        catch (Exception ex)
        {
            lblStatus.TextColor = Colors.Red;
            lblStatus.Text = ex.Message;
        }
    }
}