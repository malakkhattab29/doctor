namespace doctor.Models
{
    public class Specialization
    {
        public int Id { get; set; }
        public string specialization_name { get; set; }
         
        public ICollection<Doctor> doctor { get; set; }
    }
}
 