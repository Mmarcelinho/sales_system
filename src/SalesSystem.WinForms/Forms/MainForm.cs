using Microsoft.Extensions.DependencyInjection;

namespace SalesSystem.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly IServiceProvider _serviceProvider;

    public MainForm(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    private void btnClients_Click(object sender, EventArgs e)
    {
        using var scope = _serviceProvider.CreateScope();
        var clientForm = scope.ServiceProvider.GetRequiredService<ClientForm>();
        clientForm.ShowDialog();
    }

    private void btnProducts_Click(object sender, EventArgs e)
    {
        using var scope = _serviceProvider.CreateScope();
        var clientForm = scope.ServiceProvider.GetRequiredService<ProductForm>();
        clientForm.ShowDialog();
    }

    private void btnSales_Click(object sender, EventArgs e)
    {
        using var scope = _serviceProvider.CreateScope();
        var clientForm = scope.ServiceProvider.GetRequiredService<SaleForm>();
        clientForm.ShowDialog();
    }
}
