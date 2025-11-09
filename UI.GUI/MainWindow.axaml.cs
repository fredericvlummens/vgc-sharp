using System;
using System.Collections.ObjectModel;
using ApplicationFacades;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Common;
using DataAccess.Mock;
using Domain;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace UI.GUI;

public partial class MainWindow : Window
{
    private readonly ReservationFacade _facade = new(new MockDaoRoot());
    
    public MainWindow()
    {
        InitializeComponent();

        InitMembers();
        InitBoardGames();
        InitCategories();
    }

    private void InitMembers()
    {
        GrdMembers.ItemsSource = 
            new ObservableCollection<Member>(_facade.GetMembers());
    }

    private void InitBoardGames()
    {
        GrdBoardGames.ItemsSource =
            new ObservableCollection<BoardGame>(_facade.GetBoardGames());
    }

    private void InitCategories()
    {
        CboCategory.ItemsSource = Enum.GetValues<Category>();
    }

    private async void AddMemberClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            Member newMember = _facade.AddMember(TxtMemberName.Text, TxtMemberFirstName.Text);
            
            ObservableCollection<Member> members = GrdMembers.ItemsSource as ObservableCollection<Member> ??
                                                   throw new InvalidOperationException("Invalid listsource");
            members.Add(newMember);
        }
        catch (VgcException ex)
        {
            await MessageBoxManager.GetMessageBoxStandard("Error", ex.Message, ButtonEnum.Ok,
                MsBox.Avalonia.Enums.Icon.Error).ShowWindowDialogAsync(this);
        }
    }

    private async void AddBoardGameClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            Category category = (Category) (CboCategory.SelectedItem ?? Category.NotSpecified);
            
            BoardGame newGame = _facade.AddBoardGame(txtBoardGameName.Text, category, txtBoardGamePublisher.Text);

            ObservableCollection<BoardGame> games = GrdBoardGames.ItemsSource as ObservableCollection<BoardGame> ??
                                                    throw new InvalidOperationException("Invalid listsource");
            games.Add(newGame);
        }
        catch (VgcException ex)
        {
            await MessageBoxManager.GetMessageBoxStandard("Error", ex.Message, ButtonEnum.Ok,
                MsBox.Avalonia.Enums.Icon.Error).ShowWindowDialogAsync(this);
        }
    }

    private async void ReserveBoardGameClick(object? sender, RoutedEventArgs e)
    {
        Button button = (Button) sender;
        BoardGame game = (BoardGame) button.DataContext;
        
        ReservationWindow win = new(_facade, game);
        await win.ShowDialog(this);

        InitBoardGames();
    }
}