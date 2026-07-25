using Microsoft.Extensions.Logging.Abstractions;

namespace TaskManagerApi.Api.Models;
public class User
{
      public int UserId {get; set;}
      public string Name {get; set;}

      public int TaskId{get;set;}
      public IEnumerable<TaskItem> Tasks{get;set;} = null!;

}