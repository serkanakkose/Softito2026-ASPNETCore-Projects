namespace DpperProjectMVC.Models
{
    public class TaskModel
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public string TaskDescription { get; set; }

        public int UserId { get; set; }
        public int ProjectId { get; set; }
        public int StatusId { get; set; }

        public string FullName { get; set; }
        public string ProjectName { get; set; }
        public string StatusName { get; set; }
    }
}
