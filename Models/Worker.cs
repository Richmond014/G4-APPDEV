namespace WorkerFinderApp.Models
{
    public class Worker
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Job { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
