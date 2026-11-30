using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using Modules.LocalizationModule.Services;
using Modules.NotificationModule.Services;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Sets the game's notifications from where the player is now: one when the lives will be full again, while
    /// some are missing, and the come-back reminders, moved on from now each time the player is seen.
    /// </summary>
    internal class ScheduleNotificationsCommand : Command
    {
        [Inject] private ISharedDataModel _shared { get; set; }
        [Inject] private INotificationService _notifications { get; set; }
        [Inject] private ILocalizationService _localization { get; set; }

        public override void Execute()
        {
            var config = _shared.GetScriptable<CD_Lives>();
            var progress = _shared.GetScriptable<SD_JellyProgress>();
            if (config == null || progress == null) return;

            // Lives full: from the next refill, one refill for every LivesPerRefill still missing after it.
            if (progress.Lives < config.MaxLives && progress.NextLifeAt > 0)
            {
                int refills = (config.MaxLives - progress.Lives + config.LivesPerRefill - 1) / config.LivesPerRefill;
                long full = progress.NextLifeAt + (refills - 1) * config.RefillSeconds;
                _notifications.Schedule(GameplayNotifications.LIVES_FULL,
                    Text("notification.lives_full.title", "Lives refilled!"),
                    Text("notification.lives_full.text", "Your lives are full. Time to fuse some jellies!"),
                    DateTimeOffset.FromUnixTimeSeconds(full).LocalDateTime);
            }
            else _notifications.Cancel(GameplayNotifications.LIVES_FULL);

            // One reminder for every day away, at the hour the player was last seen, the messages taking turns so no
            // two days in a row read the same.
            var now = DateTime.Now;
            string animal = AnimalName();
            for (int day = 1; day <= GameplayNotifications.COME_BACK_DAYS; day++)
            {
                var (title, text) = ComeBackMessage(day, animal);
                _notifications.Schedule(GameplayNotifications.ComeBack(day), title, text, now.AddDays(day));
            }
        }

        /// <summary>The reminder for a day away: the player's own hungry animal, the daily reward, a new level, a nudge.</summary>
        private (string title, string text) ComeBackMessage(int day, string animal)
        {
            switch ((day - 1) % 4)
            {
                case 0 when animal != null:
                    return (string.Format(Text("notification.hungry.title", "{0} is hungry!"), animal),
                        Text("notification.hungry.text", "Come fuse the jellies and feed them!"));
                case 1:
                    return (Text("notification.daily_reward.title", "Your daily reward is waiting"),
                        Text("notification.daily_reward.text", "Open Jelly Fuse to claim today's gift!"));
                case 3:
                    return (Text("notification.come_back_later.title", "Still there?"),
                        Text("notification.come_back_later.text", "Your jellies are getting bored. Jump back in!"));
                default:
                    return (Text("notification.come_back_soon.title", "The jellies miss you"),
                        Text("notification.come_back_soon.text", "A new level is waiting. Come back and play!"));
            }
        }

        /// <summary>The chosen avatar's animal in the player's language, the cat when none was ever chosen; null when it has no name.</summary>
        private string AnimalName()
        {
            var profile = _shared.GetScriptable<Modules.ProfileModule.Shared.Data.UnityObjects.SD_PlayerProfile>();
            string id = profile != null ? profile.SelectedIconId : null;
            // No avatar ever picked: the game shows the cat, the first one, so the cat is the one hungry.
            if (string.IsNullOrEmpty(id)) id = "pink";
            string key = "animal." + id;
            string name = _localization?.Get(key);
            return string.IsNullOrEmpty(name) || name == key ? null : name;
        }

        private string Text(string key, string english)
        {
            string text = _localization?.Get(key);
            return string.IsNullOrEmpty(text) || text == key ? english : text;
        }
    }
}
