namespace doctor.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string name { get; set; }
        public int specialization_id { get; set; }
        public Specialization Specialization { get; set; }
        public string img { get; set; }
        public string available_time { get; set; }
        public ICollection<Reservation> Reservation { get; set; }
        
    }
}
