using System.Windows;
using System.Windows.Controls;
using Gestion_de_patient.views;

namespace Gestion_de_patient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Afficher le tableau de bord par défaut au lancement
            AfficherDashboard();
        }

        private void AfficherDashboard()
        {
            var dashboard = new DashboardView();

            // 1. Si on clique sur "+ Nouveau Patient" depuis le Dashboard
            dashboard.DemandeOuvrirPatient += (s, e) => {
                var patientsView = new PatientsView();
                MainContentArea.Content = patientsView;
                patientsView.OuvrirModalPatient();
            };

            // 2. Si on clique sur "📅 Nouveau RDV" depuis le Dashboard
            dashboard.DemandeOuvrirRdv += (s, e) => {
                var appointmentsView = new AppointmentsView();
                MainContentArea.Content = appointmentsView;
                appointmentsView.OuvrirModalRdv();
            };

            // 3. Si on clique sur "📄 Consultation" depuis le Dashboard
            dashboard.DemandeOuvrirConsultation += (s, e) => {
                var consultationsView = new ConsultationsView();
                MainContentArea.Content = consultationsView;
                consultationsView.OuvrirModalConsultation();
            };

            MainContentArea.Content = dashboard;
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            AfficherDashboard();
        }

        private void BtnAppointments_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = new AppointmentsView();
        }

        private void BtnPatients_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = new PatientsView();
        }

        private void BtnConsultations_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = new ConsultationsView();
        }
    }
}
