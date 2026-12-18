using System;

namespace Kampus
{
    // The student who is signed in right now. Repositories use it to find the owner of private data.
    public static class Session
    {
        public static int CurrentStudentId { get; private set; }

        // True when the signed-in account is an administrator. This is only for the interface (showing or
        // hiding buttons). The repositories never trust it: they check the Students table on every write.
        public static bool IsAdmin { get; private set; }

        public static bool IsSignedIn
        {
            get { return CurrentStudentId > 0; }
        }

        public static void Start(int studentId, bool isAdmin = false)
        {
            CurrentStudentId = studentId;
            IsAdmin = isAdmin;
        }

        public static void End()
        {
            CurrentStudentId = 0;
            IsAdmin = false;
        }

        public static int RequireStudentId()
        {
            if (!IsSignedIn) throw new InvalidOperationException("Please sign in first.");
            return CurrentStudentId;
        }
    }
}
