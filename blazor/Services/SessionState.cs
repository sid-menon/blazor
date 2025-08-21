using System.Collections.Generic;

namespace EventHub.Services
{
    public class SessionState
    {
        public string? CurrentUserEmail { get; private set; }
        public HashSet<int> AttendingEventIds { get; } = new();

        public void SignIn(string email) => CurrentUserEmail = email;
        public void SignOut() => CurrentUserEmail = null;
        public bool ToggleAttendance(int eventId)
        {
            if (AttendingEventIds.Contains(eventId)) { AttendingEventIds.Remove(eventId); return false; }
            AttendingEventIds.Add(eventId); return true;
        }
    }
}
