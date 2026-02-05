namespace JSONProcess.Models
{
    public class ProjectData
    {
        public string Project { get; set; }
        public string Status { get; set; }
        public Dictionary<string, int> Metrics { get; set; }
        public List<string> Team { get; set; }
    }
}
