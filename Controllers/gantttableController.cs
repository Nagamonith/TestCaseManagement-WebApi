
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LaptopWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GanttController : ControllerBase
    {
        private readonly IConfiguration _config;

        public GanttController(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }

        [HttpGet("chart")]
        public async Task<IActionResult> GetGanttChart(
     [FromQuery] string projectName,
     [FromQuery] string targetVersion)
        {
            try
            {
                using var conn = GetConnection();
                await conn.OpenAsync();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
            SELECT * FROM Gantt1
            WHERE Project_Name = @Project_Name
              AND Target_Version = @Target_Version";
                cmd.Parameters.AddWithValue("@Project_Name", projectName);
                cmd.Parameters.AddWithValue("@Target_Version", targetVersion);

                var tasks = new List<object>();
                var dependencies = new List<object>();
                var resources = new Dictionary<string, int>(); // Resource_Name to d
                var assignments = new List<object>();
                var bugIdSet = new HashSet<int>();
                int resourceIdCounter = 1;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int bugId = reader["Mantis_BugID"] is DBNull ? 0 : Convert.ToInt32(reader["Mantis_BugID"]);
                        int? dependentId = reader["Dependent_id"] is DBNull ? null : (int?)reader["Dependent_id"];
                        string? resourceName = reader["Resource_Name"] as string;

                        if (bugId != 0)
                            bugIdSet.Add(bugId);

                        // Tasks
                        tasks.Add(new
                        {
                            id = bugId,
                            parentId = (int?)null,
                            title = reader["Task_Summary"] as string,
                            start = reader["Actual_Start"] is DBNull ? null : ((DateTime)reader["Actual_Start"]).ToString("yyyy-MM-dd"),
                            end = reader["Current_Merge_Date"] is DBNull ? null : ((DateTime)reader["Current_Merge_Date"]).ToString("yyyy-MM-dd"),
                            progress = reader["Progress"] is DBNull ? 0 : Convert.ToInt32(reader["Progress"])
                        });

                        // Dependencies
                        if (dependentId.HasValue && dependentId.Value != 0)
                        {
                            dependencies.Add(new
                            {
                                id = bugId,
                                predecessorId = dependentId.Value,
                                successorId = bugId,
                                type = 0
                            });
                        }


                        // Resources & Assignments
                        if (!string.IsNullOrWhiteSpace(resourceName))
                        {
                            if (!resources.ContainsKey(resourceName))
                            {
                                resources[resourceName] = resourceIdCounter++;
                            }
                            assignments.Add(new
                            {
                                id = assignments.Count + 1,
                                taskId = bugId,
                                resourceId = resources[resourceName]
                            });
                        }
                    }
                }

                // Filter dependencies to only those where both tasks are present
                dependencies = dependencies
                    .Where(d =>
                        bugIdSet.Contains((int)d.GetType().GetProperty("predecessorId")!.GetValue(d)!) &&
                        bugIdSet.Contains((int)d.GetType().GetProperty("successorId")!.GetValue(d)!))
                    .ToList();

                // Convert resources dictionary to list
                var resourcesList = resources.Select(r => new { id = r.Value, text = r.Key }).ToList();

                return Ok(new
                {
                    tasks,
                    dependencies,
                    resources = resourcesList,
                    assignments
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error: {ex.Message}");
            }
        }
    }
}