using System;
using Microsoft.Maui.Controls;
namespace zd4_Storchevaya;

public partial class RatesPage : ContentPage
{
    private string _currentUser = "";
    public RatesPage()
	{
		InitializeComponent();
        CurrentDatePicker.Date = DateTime.Now;
    }

    public void SetUserData(string username)
    {
        _currentUser = username;
        Title = $"Курсы валют - {username}";
    }
}