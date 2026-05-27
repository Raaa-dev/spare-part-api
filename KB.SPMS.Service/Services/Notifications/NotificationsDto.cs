namespace KB.SPMS.Service.Notifications;

public class ListNotificationsRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }
}

public class MarkAllNotificationsReadRequest
{
}

public class MarkNotificationReadRequest
{
    public long NotificationId { get; set; }
}
