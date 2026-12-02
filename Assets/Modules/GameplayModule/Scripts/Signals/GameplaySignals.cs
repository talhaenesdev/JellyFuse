using FlowIoC.BaseModule.Signals;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using Modules.GameplayModule.Shared.Enums;
using Modules.PurchaseModule.Shared.Data.ValueObjects;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.GameplayModule.Signals
{
    public class GameplaySignals : ISignalHolder
    {
        public GameplaySignalsIncoming Incoming = new();
        public GameplaySignalsOutgoing Outgoing = new();
    }

    public class GameplaySignalsIncoming
    {
        public Signal Start = new();
        /// <summary>The daily challenge button was pressed: today's daily level is played, when it is not won yet.</summary>
        public Signal StartDailyChallenge = new();
        /// <summary>Starts a Speed Run: five won levels on one clock.</summary>
        public Signal StartSpeedRun = new();
        /// <summary>Plays a level for an event: Star Rush or the Color Carnival.</summary>
        public Signal<EventPlayKind> PlayEvent = new();
        /// <summary>Watches a rewarded ad for one more Speed Run today.</summary>
        public Signal WatchAdForSpeedRun = new();
        /// <summary>The Events screen's duel card: find an opponent and race them on a level the player has won.</summary>
        public Signal StartDuel = new();
        /// <summary>A player picked on the leaderboard to be challenged: this player plays the level first.</summary>
        public Signal<DuelTargetVO> StartChallenge = new();
        /// <summary>A challenge received, by id, was accepted: its level is raced against the sender's run.</summary>
        public Signal<string> AcceptChallenge = new();
        public Signal<string> DeclineChallenge = new();
        /// <summary>Play again on a finished live duel: the same player is invited once the level is left.</summary>
        public Signal Rematch = new();
        /// <summary>The player gave up waiting on a live invite they sent: it is withdrawn.</summary>
        public Signal CancelInvite = new();
        /// <summary>Another module asks for coins under a key of its own; CoinsSpent answers with the same key.</summary>
        public Signal<string, int> SpendCoins = new();
        /// <summary>Another module pays the player coins it promised - a reward of its own.</summary>
        public Signal<int> GrantCoins = new();
        /// <summary>A promo code the player typed: redeemed on the server, its coins, lives and boosters paid here.</summary>
        public Signal<string> RedeemPromo = new();
        /// <summary>The boot has begun: fetch the level list published since this build, if there is one.</summary>
        public Signal LoadRemoteLevels = new();
        public Signal<Vector2Int, Vector2Int, bool> Drag = new(hideCommandLog: true);
        public Signal Undo = new();
        public Signal Stop = new();
        /// <summary>The level was left for the main menu: the clock stops, and a level still being played costs a life.</summary>
        public Signal Quit = new();
        /// <summary>Carry on a level that was stopped for the pause panel; the clock runs again while it is still being played.</summary>
        public Signal Resume = new();
        public Signal NextLevel = new();
        /// <summary>Developer move: go to the next (+1) or previous (-1) level without winning this one.</summary>
        public Signal<int> SkipLevel = new();
        /// <summary>Use a booster on a target: the door for a rocket, the colour (JellyColour) for a UFO, nothing for a freeze.</summary>
        public Signal<BoosterType, int> UseBooster = new();
        /// <summary>Developer move: the player's boosters go back to what a new player gets.</summary>
        public Signal ResetBoosters = new();
        /// <summary>Bring the lives up to date: a refill may be due.</summary>
        public Signal RefreshLives = new();
        /// <summary>Developer move: lives back to full.</summary>
        public Signal ResetLives = new();
        /// <summary>Open the purchase popup on the lives offer.</summary>
        public Signal OpenLivesOffer = new();
        /// <summary>Send the lives offer again: its countdown ran out.</summary>
        public Signal RefreshLivesOffer = new();
        /// <summary>Show a rewarded ad and give CD_Lives' lives per ad once it is watched.</summary>
        public Signal WatchAdForLives = new();
        /// <summary>Show a rewarded ad and pay the win's coins again (CD_AdRewards).</summary>
        public Signal WatchAdForDoubleReward = new();
        /// <summary>Show a rewarded ad and play on a level lost to the clock with more time (CD_AdRewards).</summary>
        public Signal WatchAdForTime = new();
        /// <summary>Show a rewarded ad and give today's free use of this booster (CD_AdRewards).</summary>
        public Signal<BoosterType> WatchAdForBooster = new();
        /// <summary>Buy lives with coins.</summary>
        public Signal BuyLives = new();
        /// <summary>A booster with no use left was pressed: the purchase popup offers one more.</summary>
        public Signal<BoosterType> OpenBoosterOffer = new();
        /// <summary>Buy on the booster offer.</summary>
        public Signal BuyOfferedBooster = new();
        /// <summary>Watch ad on the booster offer.</summary>
        public Signal WatchAdForOfferedBooster = new();
        /// <summary>The purchase popup closed, whatever it showed; the level's clock runs again if it showed a booster.</summary>
        public Signal PurchaseClosed = new();
        /// <summary>A product was paid for with real money: its store id. What it gives is in CD_ShopProducts.</summary>
        public Signal<string> GrantShopProduct = new();
        /// <summary>Announce which once-a-day shop products are sold out today.</summary>
        public Signal RequestShopSoldOut = new();
        /// <summary>Bring the daily events up to date - a new day may have begun - and announce them.</summary>
        public Signal RequestEvents = new();
        /// <summary>Take today's login reward.</summary>
        public Signal ClaimLoginReward = new();
        /// <summary>Take the reward of today's quest at this position.</summary>
        public Signal<int> ClaimQuest = new();
        /// <summary>Pays the Star Rush step reached first and not yet paid.</summary>
        public Signal ClaimStarRush = new();
        /// <summary>Opens the Color Carnival chest reached first and not yet opened.</summary>
        public Signal OpenCarnivalChest = new();
        /// <summary>A spin of the prize wheel: today's free one, else one an ad gave.</summary>
        public Signal SpinWheel = new();
        /// <summary>A rewarded ad for one more spin of the prize wheel, held until the player spins.</summary>
        public Signal WatchAdForWheelSpin = new();
        /// <summary>A spin of the slot machine: today's free one, else one an ad gave.</summary>
        public Signal SpinSlot = new();
        /// <summary>A rewarded ad for one more spin of the slot machine, held until the player spins.</summary>
        public Signal WatchAdForSlotSpin = new();
        /// <summary>A scratch card: today's free one, else one an ad gave.</summary>
        public Signal DealScratchCard = new();
        /// <summary>A rewarded ad for one more scratch card, held until the player takes it.</summary>
        public Signal WatchAdForScratchCard = new();
        /// <summary>Today's free wheel spin, slot spin and scratch card come back, as on a new day; for the developer panel.</summary>
        public Signal ResetWheel = new();
#if UNITY_EDITOR
        /// <summary>Editor-only cheat: end this level as won or lost at once.</summary>
        public Signal<PuzzleStatus> ForceResult = new();
        /// <summary>Editor-only cheat: charge a door with the electric combo now, whatever the combo stands at.</summary>
        public Signal ForceComboStrike = new();
#endif
    }

    public class GameplaySignalsOutgoing
    {
        /// <summary>A level was won and paid: what else in the game a win feeds, such as the pet home, hears it here.</summary>
        public Signal LevelWon = new();
        public Signal<PuzzleTurnVO> BoardChanged = new(hideCommandLog: true);
        public Signal<float> TimeChanged = new(hideCommandLog: true);
        /// <summary>The level number that just started, and whether a next level follows it.</summary>
        public Signal<int, bool> LevelChanged = new();
        /// <summary>The coins the level just won paid.</summary>
        public Signal<int> CoinsEarned = new();
        /// <summary>The leaderboard points the level just won scored, and whether they beat the level's best.</summary>
        public Signal<int, bool> LevelScored = new();
        /// <summary>The stars the level just won earned, 1 to 3, and whether they beat its best.</summary>
        public Signal<int, bool> StarsEarned = new();
        /// <summary>Today's daily challenge was picked to play: the gameplay screen opens on it.</summary>
        public Signal DailyChallengeChosen = new();
        /// <summary>A Speed Run was set up: its first level is ready to open.</summary>
        public Signal SpeedRunChosen = new();
        /// <summary>An event's level was picked and is ready to open.</summary>
        public Signal EventLevelChosen = new();
        /// <summary>Where the Speed Run stands; inactive when none is on.</summary>
        public Signal<SpeedRunRVO> SpeedRunChanged = new();
        /// <summary>An opponent was found: the gameplay screen opens on the duel level.</summary>
        public Signal DuelChosen = new();
        /// <summary>No opponent could be found - offline, or too few levels won yet.</summary>
        public Signal DuelUnavailable = new();
        /// <summary>The duel level is on the board: the race starts after the countdown it carries.</summary>
        public Signal<DuelRaceRVO> DuelStarted = new();
        /// <summary>How far the player is, 0 to 1, after every jelly that leaves the board.</summary>
        public Signal<float> DuelProgress = new();
        /// <summary>The duel level ended, won or lost.</summary>
        public Signal<DuelResultRVO> DuelFinished = new();
        /// <summary>The duel level was left: whatever shows the race closes.</summary>
        public Signal DuelEnded = new();
        /// <summary>A challenge waits for this player.</summary>
        public Signal<ChallengeInviteRVO> ChallengeReceived = new();
        /// <summary>A challenge this player sent was answered.</summary>
        public Signal<ChallengeOutcomeRVO> ChallengeOutcome = new();
        /// <summary>The answer to SpendCoins: its key, and whether the coins were taken.</summary>
        public Signal<string, bool> CoinsSpent = new();
        /// <summary>A live invite went out: the screen waits on this player's answer, by name.</summary>
        public Signal<string> LiveInviteSent = new();
        /// <summary>A live invite shown to this player was withdrawn by its sender, by match id.</summary>
        public Signal<string> ChallengeWithdrawn = new();
        /// <summary>The other player's share of the board cleared in a live race, 0 to 1.</summary>
        public Signal<float> DuelOpponentProgress = new();
        /// <summary>The coins the player now holds.</summary>
        public Signal<int> CoinsChanged = new();
        /// <summary>A promo code's outcome; its avatars and frames are for the profile to unlock.</summary>
        public Signal<PromoResultRVO> PromoRedeemed = new();
        /// <summary>The once-a-day shop products already bought today, by product id.</summary>
        public Signal<IReadOnlyList<string>> ShopSoldOutChanged = new();
        /// <summary>The level Play starts now, counted from 1.</summary>
        public Signal<int> CurrentLevelChanged = new();
        /// <summary>How each booster stands now, in the order of the HUD's booster buttons.</summary>
        public Signal<IReadOnlyList<BoosterStateRVO>> BoostersChanged = new();
        /// <summary>A booster was used, on its target (see Incoming.UseBooster).</summary>
        public Signal<BoosterType, int> BoosterUsed = new();
        /// <summary>A combo charges these jellies; after its seconds they fuse and go into the door.</summary>
        public Signal<ComboStrikeRVO> ComboStruck = new();
        /// <summary>A carnival chest was opened: what it gave, for the chest to show.</summary>
        public Signal<CarnivalPrizeRVO> CarnivalChestOpened = new();
        /// <summary>Seconds the clock stands still for; 0 when it runs again.</summary>
        public Signal<float> ClockFrozen = new(hideCommandLog: true);
        /// <summary>The lives the player holds, and when the next comes back.</summary>
        public Signal<LivesStateRVO> LivesChanged = new();
        /// <summary>A level could not start for want of a life: seconds until the next comes back.</summary>
        public Signal<float> OutOfLives = new();
        /// <summary>The lives offer, for the purchase popup to open on.</summary>
        public Signal<PurchaseOfferVO> LivesOfferOpened = new();
        /// <summary>The lives offer changed, for an open purchase popup to redraw.</summary>
        public Signal<PurchaseOfferVO> LivesOfferChanged = new();
        /// <summary>The lives offer did its job - a life bought for a level that waited - and can close.</summary>
        public Signal LivesOfferFinished = new();
        public Signal<PurchaseOfferVO> BoosterOfferOpened = new();
        /// <summary>The booster offer is done - bought or watched: the popup closes.</summary>
        public Signal BoosterOfferFinished = new();
        /// <summary>What the level's tutorial shows now; JellyTutorialRVO.None when there is none, or it is over.</summary>
        public Signal<JellyTutorialRVO> TutorialChanged = new();
        /// <summary>Something new the player should be told about - a booster that just opened: its info page's key.</summary>
        public Signal<string> InfoRequested = new();
        /// <summary>The rewarded ads the result panels offer now.</summary>
        public Signal<AdOffersRVO> AdOffersChanged = new();
        /// <summary>The daily events: weekend bonus, win streak, login days and today's quests.</summary>
        public Signal<EventsRVO> EventsChanged = new();
        /// <summary>The prize wheel was spun and its reward given: the slice it landed on, clockwise from the top.</summary>
        public Signal<int> WheelSpun = new();
        /// <summary>The slot machine was spun and its reward given: where each reel stops and what it paid.</summary>
        public Signal<SlotResultRVO> SlotSpun = new();
        /// <summary>A scratch card was dealt and its reward given: what lies under its cells.</summary>
        public Signal<ScratchCardRVO> ScratchCardDealt = new();
    }
}
