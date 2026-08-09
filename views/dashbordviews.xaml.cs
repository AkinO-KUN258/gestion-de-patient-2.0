using System.Windows;
using System.Windows.Controls;

namespace Gestion_de_patient.views;

public partial class DashboardView : UserControl
{
    public event EventHandler? DemandeOuvrirPatient;
    public event EventHandler? DemandeOuvrirRdv;
    public event EventHandler? DemandeOuvrirConsultation;

    public DashboardView()
    {
        InitializeComponent();
    }

    private void OnOpenPatientClick(object sender, RoutedEventArgs e)
    {
        DemandeOuvrirPatient?.Invoke(this, EventArgs.Empty);
    }

    private void OnOpenRdvClick(object sender, RoutedEventArgs e)
    {
        DemandeOuvrirRdv?.Invoke(this, EventArgs.Empty);
    }

    private void OnOpenConsultationClick(object sender, RoutedEventArgs e)
    {
        DemandeOuvrirConsultation?.Invoke(this, EventArgs.Empty);
    }
}
