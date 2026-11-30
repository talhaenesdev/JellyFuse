namespace Modules.GameplayModule.Constants
{
    /// <summary>The notifications the game schedules: their keys, and when the reminders come.</summary>
    internal static class GameplayNotifications
    {
        public const string LIVES_FULL = "lives_full";

        /// <summary>
        /// One come-back reminder a day while the player stays away, each a day after the last time they were seen,
        /// for this many days. They are all moved on whenever the player is seen, so a player who comes back hears
        /// nothing until a day after that. Two weeks, so a player who has left for good is not nagged for ever.
        /// </summary>
        public const int COME_BACK_DAYS = 14;

        /// <summary>The key of the reminder on the given day away, 1 being the first: come_back_1d, come_back_2d…</summary>
        public static string ComeBack(int day) => "come_back_" + day + "d";
    }
}
