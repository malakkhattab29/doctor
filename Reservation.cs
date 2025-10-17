namespace doctor.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string patient_name { get; set; }
        public DateTime reservation_date { get; set; }
        public int doctor_id { get; set; }
        public Doctor Doctor { get; set; }
    }
}
