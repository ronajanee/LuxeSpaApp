using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;

namespace LuxeSpaApp
{
    public partial class AppointmentPage : ContentPage
    {
        public ObservableCollection<Appointment> Appointments { get; set; }
        private ObservableCollection<Appointment> _allAppointments;
        private Appointment? _editingAppointment;

        public AppointmentPage()
        {
            InitializeComponent();
            _allAppointments = new ObservableCollection<Appointment>
            {
                new Appointment
                {
                    AppointmentId = "A001",
                    CustomerName = "John Doe",
                    ServiceName = "Massage",
                    StaffName = "Jane Smith",
                    AppointmentDateTimeString = "2025-10-01",
                    AppointmentTimeString = "10:00 AM",
                    Status = "Confirmed"
                },
                new Appointment
                {
                    AppointmentId = "A002",
                    CustomerName = "Alice Brown",
                    ServiceName = "Facial",
                    StaffName = "Bob Lee",
                    AppointmentDateTimeString = "2025-10-01",
                    AppointmentTimeString = "11:00 AM",
                    Status = "Pending"
                }
            };
            Appointments = new ObservableCollection<Appointment>(_allAppointments);
            BindingContext = this;
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = e.NewTextValue?.ToLower() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                AppointmentsCollectionView.ItemsSource = _allAppointments;
            }
            else
            {
                var filtered = _allAppointments.Where(a =>
                    (a.CustomerName?.ToLower().Contains(searchText) ?? false) ||
                    (a.ServiceName?.ToLower().Contains(searchText) ?? false) ||
                    (a.StaffName?.ToLower().Contains(searchText) ?? false) ||
                    (a.AppointmentDateTimeString?.ToLower().Contains(searchText) ?? false) ||
                    (a.AppointmentTimeString?.ToLower().Contains(searchText) ?? false) ||
                    (a.Status?.ToLower().Contains(searchText) ?? false)
                ).ToList();
                AppointmentsCollectionView.ItemsSource = filtered;
            }
        }

        private void OnAddAppointmentClicked(object sender, EventArgs e)
        {
            // Clear fields for new appointment
            AddCustomerEntry.Text = string.Empty;
            AddServicePicker.SelectedIndex = -1;
            AddStaffEntry.Text = string.Empty;
            AddDatePicker.Date = DateTime.Today;
            AddTimePicker.Time = new TimeSpan(9, 0, 0);
            AddStatusPicker.SelectedIndex = -1;
            AddModal.IsVisible = true;
        }

        private void OnViewDetailsClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var appointment = button?.BindingContext as Appointment;
            if (appointment != null)
            {
                IdLabel.Text = $"ID: {appointment.AppointmentId}";
                CustomerLabel.Text = $"Customer: {appointment.CustomerName}";
                ServiceLabel.Text = $"Service: {appointment.ServiceName}";
                StaffLabel.Text = $"Staff: {appointment.StaffName}";
                DateLabel.Text = $"Date: {appointment.AppointmentDateTimeString}";
                TimeLabel.Text = $"Time: {appointment.AppointmentTimeString}";
                StatusLabel.Text = $"Status: {appointment.Status}";
                DetailsModal.IsVisible = true;
            }
        }

        private void OnCloseModalClicked(object sender, EventArgs e)
        {
            DetailsModal.IsVisible = false;
        }

        private void OnEditAppointmentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var appointment = button?.BindingContext as Appointment;
            if (appointment != null)
            {
                _editingAppointment = appointment;
                EditIdLabel.Text = $"ID: {appointment.AppointmentId}";
                EditCustomerEntry.Text = appointment.CustomerName;
                EditServicePicker.SelectedItem = appointment.ServiceName;
                EditStaffEntry.Text = appointment.StaffName;
                if (DateTime.TryParse(appointment.AppointmentDateTimeString, out var parsedDate))
                    EditDatePicker.Date = parsedDate;
                else
                    EditDatePicker.Date = DateTime.Today;
                if (TimeSpan.TryParse(appointment.AppointmentTimeString, out var parsedTime))
                    EditTimePicker.Time = parsedTime;
                else
                    EditTimePicker.Time = new TimeSpan(9, 0, 0);
                EditStatusPicker.SelectedItem = appointment.Status;
                EditModal.IsVisible = true;
            }
        }

        private void OnSaveEditModalClicked(object sender, EventArgs e)
        {
            if (_editingAppointment != null)
            {
                _editingAppointment.CustomerName = EditCustomerEntry.Text ?? string.Empty;
                _editingAppointment.ServiceName = EditServicePicker.SelectedItem?.ToString() ?? string.Empty;
                _editingAppointment.StaffName = EditStaffEntry.Text ?? string.Empty;
                _editingAppointment.AppointmentDateTimeString = EditDatePicker.Date.ToString("yyyy-MM-dd");
                _editingAppointment.AppointmentTimeString = DateTime.Today.Add(EditTimePicker.Time).ToString("hh:mm tt");
                _editingAppointment.Status = EditStatusPicker.SelectedItem?.ToString() ?? string.Empty;
                // Refresh CollectionView
                AppointmentsCollectionView.ItemsSource = null;
                AppointmentsCollectionView.ItemsSource = Appointments;
                // Also update _allAppointments for search
                var idx = _allAppointments.IndexOf(_editingAppointment);
                if (idx >= 0) _allAppointments[idx] = _editingAppointment;
            }
            EditModal.IsVisible = false;
        }

        private void OnCancelEditModalClicked(object sender, EventArgs e)
        {
            EditModal.IsVisible = false;
        }

        private async void OnDeleteAppointmentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var appointment = button?.BindingContext as Appointment;
            if (appointment != null)
            {
                bool confirm = await DisplayAlert(
                    "Delete Appointment",
                    $"Do you really want to delete the appointment for {appointment.CustomerName} ({appointment.ServiceName})?",
                    "Delete", "Cancel");
                if (confirm)
                {
                    Appointments.Remove(appointment);
                    _allAppointments.Remove(appointment);
                    AppointmentsCollectionView.ItemsSource = Appointments;
                }
            }
        }

        private void OnSaveAddModalClicked(object sender, EventArgs e)
        {
            // Generate a new ID (simple increment or GUID for demo)
            string newId = $"A{_allAppointments.Count + 1:000}";
            var newAppointment = new Appointment
            {
                AppointmentId = newId,
                CustomerName = AddCustomerEntry.Text ?? string.Empty,
                ServiceName = AddServicePicker.SelectedItem?.ToString() ?? string.Empty,
                StaffName = AddStaffEntry.Text ?? string.Empty,
                AppointmentDateTimeString = AddDatePicker.Date.ToString("yyyy-MM-dd"),
                AppointmentTimeString = DateTime.Today.Add(AddTimePicker.Time).ToString("hh:mm tt"),
                Status = AddStatusPicker.SelectedItem?.ToString() ?? string.Empty
            };
            Appointments.Add(newAppointment);
            _allAppointments.Add(newAppointment);
            AppointmentsCollectionView.ItemsSource = Appointments;
            AddModal.IsVisible = false;
        }

        private void OnCancelAddModalClicked(object sender, EventArgs e)
        {
            AddModal.IsVisible = false;
        }
    }

    public class Appointment
    {
        public string AppointmentId { get; set; }
        public string CustomerName { get; set; }
        public string ServiceName { get; set; }
        public string StaffName { get; set; }
        public string AppointmentDateTimeString { get; set; }
        public string AppointmentTimeString { get; set; }
        public string Status { get; set; }
    }
}
