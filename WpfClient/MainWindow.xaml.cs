using System.Net.Http.Headers;
using System.Text.Json;
using Common;
using Microsoft.Win32;
using System.Windows;
using System.Net.Http;
using System.Net.Http.Json;


namespace WpfClient;


public partial class MainWindow : Window
{
    private readonly HttpClient _http = new();
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);


    public MainWindow()
    {
        InitializeComponent();
    }


    private async void RefreshAgents_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var url = ServerUrlBox.Text.TrimEnd('/') + "/api/agents";
            var agents = await _http.GetFromJsonAsync<List<AgentInfo>>(url, _json);
            AgentsList.ItemsSource = agents;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error");
        }
    }


    private async void Browse_Click(object sender, RoutedEventArgs e)
    {
        if (AgentsList.SelectedItem is not AgentInfo agent) { MessageBox.Show("Select an agent first"); return; }
        var path = PathBox.Text;
        try
        {
            var url = ServerUrlBox.Text.TrimEnd('/') + $"/api/agents/{Uri.EscapeDataString(agent.AgentId)}/browse?path={Uri.EscapeDataString(path)}";
            var res = await _http.GetFromJsonAsync<BrowseResponse>(url, _json);
            FilesList.ItemsSource = res?.Items;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error");
        }
    }


    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (FilesList.SelectedItem is not DirectoryItem item) { MessageBox.Show("Select an item"); return; }
        if (!item.IsDirectory) { MessageBox.Show("Not a folder"); return; }
        PathBox.Text = item.FullPath;
        Browse_Click(sender, e);
    }


    private async void Download_Click(object sender, RoutedEventArgs e)
    {
        if (AgentsList.SelectedItem is not AgentInfo agent) { MessageBox.Show("Select an agent first"); return; }
        if (FilesList.SelectedItem is not DirectoryItem item || item.IsDirectory) { MessageBox.Show("Select a file"); return; }


        var sfd = new SaveFileDialog { FileName = item.Name };
        if (sfd.ShowDialog() != true) return;


    }
}