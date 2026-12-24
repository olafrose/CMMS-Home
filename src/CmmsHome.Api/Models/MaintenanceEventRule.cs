namespace CmmsHome.Api.Models;

// A schedule a logged event completed. Logging restarts only the schedules named here, and
// deleting the event rolls back only these — an event that names none (a one-off repair)
// leaves every schedule on its target alone. Both sides cascade: deleting either one makes
// the link meaningless.
public class MaintenanceEventRule
{
    public Guid MaintenanceEventId { get; set; }
    public Guid MaintenanceRuleId { get; set; }

    public MaintenanceEvent? MaintenanceEvent { get; set; }
}
