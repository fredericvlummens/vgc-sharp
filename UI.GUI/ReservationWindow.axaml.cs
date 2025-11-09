using System;
using System.Linq;
using ApplicationFacades;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Domain;

namespace UI.GUI;

public partial class ReservationWindow : Window
{
    private readonly ReservationFacade _facade;
    private readonly BoardGame _boardGame;
    
    public ReservationWindow(ReservationFacade facade, BoardGame game)
    {
        InitializeComponent();
        
        _facade = facade;
        _boardGame = game;
        
        LblTitle.Content = "Reserve " + _boardGame.Name;
        CboMembers.ItemsSource = _facade.GetMembers().OrderBy(m => m.FullName);
    }

    private void ReservationClick(object? sender, RoutedEventArgs e)
    {
        _facade.ReserveBoardGame(_boardGame, CboMembers.SelectedItem as Member ?? throw new InvalidOperationException());
        Close();
    }
}