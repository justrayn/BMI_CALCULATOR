using System;
using Microsoft.Maui.Controls;

namespace BMI_CALCULATOR;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        
        if (double.TryParse(HeightEntry.Text, out double heightCm) && 
            double.TryParse(WeightEntry.Text, out double weightKg))
        {
            
            double heightMeters = heightCm / 100;
            double bmi = weightKg / (heightMeters * heightMeters);

            
            ResultLabel.Text = $"BMI: {bmi:F1}";

            
            if (bmi < 18.5)
                CategoryLabel.Text = "Category: Underweight";
            else if (bmi < 24.9)
                CategoryLabel.Text = "Category: Normal weight";
            else if (bmi < 29.9)
                CategoryLabel.Text = "Category: Overweight";
            else
                CategoryLabel.Text = "Category: Obese";
        }
        else
        {
            DisplayAlert("Error", "Please enter valid numbers", "OK");
        }
    }
}