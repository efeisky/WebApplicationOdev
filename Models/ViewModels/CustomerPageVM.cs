using System;
using System.Collections.Generic;

namespace WebApplicationOdev.Models.ViewModels
{
    public class CustomerPageVM
    {
        public List<CustomerAppointmentItemVm> Cancelled { get; set; } = new();
        public List<CustomerAppointmentItemVm> PendingOrApproved { get; set; } = new();
        public List<CustomerAppointmentItemVm> Completed { get; set; } = new();
    }

    public class CustomerAppointmentItemVm
    {
        public int AppointmentId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Date { get; set; }
        public string ServiceName { get; set; }
        public string CustomerFullName { get; set; }
        public bool? isApproved { get; set; }
        public int? ReviewScore { get; set; }
        public string ReviewComment { get; set; }
    }
}
