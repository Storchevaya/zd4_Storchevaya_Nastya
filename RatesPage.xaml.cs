using System;
using Microsoft.Maui.Controls;
namespace zd4_Storchevaya;

public partial class RatesPage : ContentPage
{
    // курсы валют
	public RatesPage()
	{
		InitializeComponent();
        // установка сегодняшней даты
        CurrentDatePicker.Date = DateTime.Now;
    }
}