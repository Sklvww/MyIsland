using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyIsland;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool _isPlaying = false;
    private readonly string[] _tracks = { "Track 1", "Track 2", "Track 3" };
    private int _currentTrackIndex = 0;
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TrackTitleUpdate()
    {
        TrackTitleText.Text= _tracks[_currentTrackIndex];
    }

    private void PrevButton_Click(object sender, RoutedEventArgs e)
    {
        _currentTrackIndex -= 1;

        if(_currentTrackIndex < 0)
        {
            _currentTrackIndex = _tracks.Length -1;
        }

        TrackTitleUpdate();
        
    }

     private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        _currentTrackIndex =(_currentTrackIndex + 1) % _tracks.Length;

        TrackTitleUpdate();
        
    }

   private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        _isPlaying = !_isPlaying;

        if (_isPlaying){
        MediaStatusText.Text="Playing";
        MediaStatusText.Foreground = Brushes.LightGreen;
        PlayButton.Content="Pause";
        TrackTitleUpdate();
        }
        else
        {
        MediaStatusText.Text="Paused";
        MediaStatusText.Foreground = Brushes.LightGray;
        PlayButton.Content="Play";    
        }
    }
}