using Modules.AdsModule.Services;
using Modules.AudioModule.Enums;
using Modules.AudioModule.Services;
using Modules.HapticModule.Enums;
using Modules.HapticModule.Services;
using Modules.GameplayModule.Signals;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.GameplayModule.Controllers;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using Modules.LocalSaveModule.Services;

namespace Modules.GameplayModule.RootsContexts
{

    public class GameplaySystemContext : Context
    {
		private GameplaySignals _signals;
        private GameplayInternalSignals _internalSignals;
        private IJellyPuzzleModel _model;
        /// <summary>The progress asset as it is filed on LocalSaveServiceRoot.</summary>
        private const string PROGRESS = "SD_JellyProgress";

        public override void SignalBindings()
        {
            base.SignalBindings();
			_signals = InjectionBinderCrossContext.Bind<GameplaySignals>();
            _internalSignals = InjectionBinder.Bind<GameplayInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            _model = InjectionBinder.Bind<IJellyPuzzleModel, JellyPuzzleModel>();
            InjectionBinder.Bind<PuzzleFeedbackModel>();
            InjectionBinder.Bind<IDuelModel, DuelModel>();
            InjectionBinder.Bind<ISpeedRunModel, SpeedRunModel>();
            InjectionBinder.Bind<IEventPlayModel, EventPlayModel>();
            InjectionBinder.Bind<ILivesModel, LivesModel>();
            InjectionBinder.Bind<IJellyTutorialModel, JellyTutorialModel>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_signals.Incoming.Start)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<RequireLifeCommand>(WaitingLevelStart.Replay)
                .ToSequence<BreakWinStreakCommand>()
                .ToSequence<StartPuzzleCommand>()
                .ToSequence<StartDuelRaceCommand>()
                .ToSequence<RecordLevelStartCommand>()
                .ToSequence<StartTutorialCommand>()
                .ToSequence<IAudioService.Commands.PlayMusic>(MusicTrack.Gameplay)
                .ToSequence<StartPuzzleClockCommand>()
                .ToSequence<StorePuzzleProgressCommand>()
                .ToSequence<GrantBoostersCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.StartSpeedRun)
                .ToSequence<ChooseSpeedRunCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.SpeedRunChosen);
            CommandBinder.Bind(_signals.Incoming.PlayEvent)
                .ToSequence<ChooseEventLevelCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.EventLevelChosen);
            CommandBinder.Bind(_signals.Incoming.WatchAdForSpeedRun)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("speed_run")
                .ToSequence<GrantSpeedRunTryCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.StartDailyChallenge)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ChooseDailyChallengeCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.DailyChallengeChosen);
            // A player whose game is open is invited first; no yes within the wait, and a recorded run or a bot is raced.
            CommandBinder.Bind(_signals.Incoming.StartDuel)
                .ToSequence<InviteOnlinePlayerCommand>()
                .ToSequence<FindDuelOpponentCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.DuelChosen);
            // A player on the leaderboard is invited to race now; their yes arrives as a live start on both games.
            CommandBinder.Bind(_signals.Incoming.StartChallenge)
                .ToSequence<ChooseChallengeTargetCommand>()
                .ToSequence<SendLiveInviteCommand>();
            // Play again on a finished live race: asked here, sent once the level has been left (the Quit flow below).
            CommandBinder.Bind(_signals.Incoming.Rematch).ToSequence<RequestRematchCommand>();
            CommandBinder.Bind(_signals.Incoming.CancelInvite).ToSequence<CancelLiveInviteCommand>();
            // Paced by itself: listen if not listening, wait, and look again - a dropped connection is made again.
            CommandBinder.Bind(_internalSignals.ListenLive)
                .ToSequence<ListenLiveDuelCommand>()
                .ToSequence<SignalDispatchCommand>(_internalSignals.ListenLive);
            CommandBinder.Bind(_internalSignals.LiveMessage).ToSequence<LiveDuelMessageCommand>();
            CommandBinder.Bind(_internalSignals.AwaitLiveStart).ToSequence<AwaitLiveStartCommand>();
            CommandBinder.Bind(_signals.Incoming.AcceptChallenge)
                .ToSequence<AcceptChallengeCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.DuelChosen);
            CommandBinder.Bind(_signals.Incoming.DeclineChallenge).ToSequence<DeclineChallengeCommand>();
            CommandBinder.Bind(_signals.Incoming.GrantCoins)
                .ToSequence<AddCoinsCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS);
            CommandBinder.Bind(_signals.Incoming.RedeemPromo)
                .ToSequence<RedeemPromoCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>();
            CommandBinder.Bind(_signals.Incoming.SpendCoins)
                .ToSequence<SpendCoinsCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS);
            CommandBinder.Bind(_signals.Incoming.LoadRemoteLevels)
                .ToParallel<LoadRemoteLevelsCommand>()
                .ToParallel<LoadRemoteBoardColoursCommand>();
            CommandBinder.Bind(_signals.Incoming.Drag)
                .ToSequence<CapturePuzzleFeedbackCommand>()
                .ToSequence<DragJellyCommand>()
                // A move can thaw a jelly or a door, and that can give a UFO a colour to take again.
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<StartClockOnMoveCommand>()
                .ToSequence<StartPuzzleClockCommand>()
                .ToSequence<AdvanceTutorialCommand>()
                .ToSequence<RecordTutorialStepCommand>()
                .ToSequence<CountMergesCommand>()
                .ToSequence<CountMoveStatsCommand>()
                .ToSequence<CountWinCommand>()
                .ToSequence<JudgeStarsCommand>()
                .ToSequence<RecordDuelProgressCommand>()
                .ToSequence<FinishDuelCommand>()
                .ToSequence<CheckWinPaymentCommand>()
                .ToSequence<CountPuzzleComboCommand>()
                .ToSequence<CountCarnivalCommand>()
                .ToSequence<PlayPuzzleFeedbackCommand>()
                .ToSequence<PlayPuzzleSoundCommand>()
                .ToSequence<RecordPuzzleResultCommand>()
                .ToSequence<RequestReviewCommand>()
                .ToSequence<CheckComboStrikeCommand>()
                .ToSequence<AdvanceSpeedRunCommand>();
            // A combo finishes a door by itself: its jellies crackle and rise, then go in the way a rocket sends them.
            CommandBinder.Bind(_internalSignals.ComboStrike)
                .ToSequence<AnnounceComboStrikeCommand>()
                .ToSequence<WaitComboStrikeCommand>()
                .ToSequence<StrikeComboDoorCommand>()
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<CountWinCommand>()
                .ToSequence<JudgeStarsCommand>()
                .ToSequence<RecordDuelProgressCommand>()
                .ToSequence<FinishDuelCommand>()
                .ToSequence<CheckWinPaymentCommand>()
                .ToSequence<AdvanceSpeedRunCommand>();
            CommandBinder.Bind(_signals.Incoming.Undo)
                .ToSequence<UndoPuzzleCommand>()
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Undo)
                .ToSequence<StartPuzzleClockCommand>();
            CommandBinder.Bind(_signals.Incoming.Stop).ToSequence<StopPuzzleClockCommand>();
            // The gameplay screen closed: back to the menu. A level still being played costs a life.
            CommandBinder.Bind(_signals.Incoming.Quit)
                .ToSequence<ForgetWaitingLevelCommand>()
                .ToSequence<LoseLifeOnQuitCommand>()
                .ToSequence<BreakWinStreakCommand>()
                .ToSequence<StopPuzzleClockCommand>()
                .ToSequence<LeaveLevelCommand>()
                .ToSequence<EndDailyChallengeCommand>()
                .ToSequence<EndSpeedRunCommand>()
                .ToSequence<EndEventPlayCommand>()
                .ToSequence<EndDuelCommand>()
                .ToSequence<SendRematchCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.Resume)
                .ToSequence<ResumePuzzleClockCommand>()
                .ToSequence<StartPuzzleClockCommand>();
            CommandBinder.Bind(_signals.Incoming.NextLevel)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<RequireLifeCommand>(WaitingLevelStart.Next)
                .ToSequence<BreakWinStreakCommand>()
                .ToSequence<NextPuzzleLevelCommand>()
                .ToSequence<StartPuzzleCommand>()
                .ToSequence<RecordLevelStartCommand>()
                .ToSequence<StartTutorialCommand>()
                .ToSequence<IAudioService.Commands.PlayMusic>(MusicTrack.Gameplay)
                .ToSequence<StartPuzzleClockCommand>()
                .ToSequence<StorePuzzleProgressCommand>()
                .ToSequence<GrantBoostersCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.SkipLevel)
                .ToSequence<SkipPuzzleLevelCommand>()
                .ToSequence<StorePuzzleProgressCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceCurrentLevelCommand>()
                .ToSequence<RequireLevelInPlayCommand>()
                .ToSequence<StartPuzzleCommand>()
                .ToSequence<RecordLevelStartCommand>()
                .ToSequence<StartTutorialCommand>()
                .ToSequence<IAudioService.Commands.PlayMusic>(MusicTrack.Gameplay)
                .ToSequence<StartPuzzleClockCommand>()
                .ToSequence<GrantBoostersCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>();
#if UNITY_EDITOR
            CommandBinder.Bind(_signals.Incoming.ForceComboStrike).ToSequence<ForceComboStrikeCommand>();
            CommandBinder.Bind(_signals.Incoming.ForceResult)
                .ToSequence<CapturePuzzleFeedbackCommand>()
                .ToSequence<ForcePuzzleResultCommand>()
                .ToSequence<CountWinCommand>()
                .ToSequence<JudgeStarsCommand>()
                .ToSequence<RecordDuelProgressCommand>()
                .ToSequence<FinishDuelCommand>()
                .ToSequence<CheckWinPaymentCommand>()
                .ToSequence<AdvanceSpeedRunCommand>()
                .ToSequence<CountPuzzleComboCommand>()
                .ToSequence<PlayPuzzleFeedbackCommand>()
                .ToSequence<PlayPuzzleSoundCommand>()
                .ToSequence<RecordPuzzleResultCommand>()
                .ToSequence<RequestReviewCommand>()
                .ToSequence<LoseLifeCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceAdOffersCommand>();
#endif
            CommandBinder.Bind(_signals.Incoming.GrantShopProduct)
                .ToSequence<GrantShopProductCommand>()
                .ToSequence<RecordPurchaseCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<AnnounceShopSoldOutCommand>();
            CommandBinder.Bind(_signals.Incoming.RequestShopSoldOut).ToSequence<AnnounceShopSoldOutCommand>();
            CommandBinder.Bind(_signals.Incoming.RequestEvents)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.ClaimLoginReward)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ClaimLoginRewardCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.OpenCarnivalChest)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<OpenCarnivalChestCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.ClaimStarRush)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ClaimStarRushCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.ClaimQuest)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ClaimQuestCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.SpinWheel)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<SpinWheelCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForWheelSpin)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("wheel_spin")
                .ToSequence<GrantWheelSpinCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.SpinSlot)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<SpinSlotCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForSlotSpin)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("slot_spin")
                .ToSequence<GrantSlotSpinCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.DealScratchCard)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<DealScratchCardCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForScratchCard)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("scratch_card")
                .ToSequence<GrantScratchCardCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.ResetWheel)
                .ToSequence<RefreshEventsCommand>()
                .ToSequence<ResetWheelCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceEventsCommand>();
            CommandBinder.Bind(_signals.Incoming.ResetBoosters)
                .ToSequence<ResetBoostersCommand>()
                .ToSequence<GrantBoostersCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>();
            CommandBinder.Bind(_signals.Incoming.UseBooster)
                .ToSequence<CheckBoosterCommand>()
                .ToSequence<ApplyBoosterCommand>()
                .ToSequence<PlayBoosterSoundCommand>()
                .ToSequence<PayBoosterCommand>()
                .ToSequence<CountBoosterUseCommand>()
                .ToSequence<RecordBoosterUseCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<CountWinCommand>()
                .ToSequence<JudgeStarsCommand>()
                .ToSequence<RecordDuelProgressCommand>()
                .ToSequence<FinishDuelCommand>()
                .ToSequence<CheckWinPaymentCommand>()
                .ToSequence<AdvanceSpeedRunCommand>();
            CommandBinder.Bind(_internalSignals.TimeExpired)
                .ToSequence<FinishDuelCommand>()
                .ToSequence<IHapticService.Commands.Play>(HapticPreset.Failure)
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Lose)
                .ToSequence<RecordTimeOutCommand>()
                .ToSequence<LoseLifeCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceAdOffersCommand>();
            CommandBinder.Bind(_signals.Incoming.RefreshLives)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>();
            CommandBinder.Bind(_signals.Incoming.OpenLivesOffer)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<OpenLivesOfferCommand>();
            CommandBinder.Bind(_signals.Incoming.RefreshLivesOffer)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceLivesOfferCommand>();
            CommandBinder.Bind(_signals.Incoming.BuyLives)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<BuyLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceLivesOfferCommand>()
                // Bought for a level that waited for a life: that level starts.
                .ToSequence<StartWaitingLevelCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForLives)
                .ToSequence<RefreshLivesCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("lives")
                .ToSequence<GrantAdLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceLivesOfferCommand>()
                // Watched for a level that waited for a life: that level starts.
                .ToSequence<StartWaitingLevelCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForDoubleReward)
                .ToSequence<CheckDoubleRewardCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("double_reward")
                .ToSequence<DoubleWinRewardCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForTime)
                .ToSequence<CheckExtraTimeCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("extra_time")
                .ToSequence<ExtendTimeCommand>()
                .ToSequence<StartPuzzleClockCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>()
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceAdOffersCommand>();
            CommandBinder.Bind(_signals.Incoming.WatchAdForBooster)
                .ToSequence<CheckBoosterAdCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("booster")
                .ToSequence<GrantBoosterAdCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>();
            CommandBinder.Bind(_signals.Incoming.OpenBoosterOffer).ToSequence<OpenBoosterOfferCommand>();
            CommandBinder.Bind(_signals.Incoming.BuyOfferedBooster)
                .ToSequence<BuyOfferedBoosterCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.BoosterOfferFinished);
            CommandBinder.Bind(_signals.Incoming.WatchAdForOfferedBooster)
                .ToSequence<CheckOfferedBoosterAdCommand>()
                .ToSequence<IAdsService.Commands.ShowRewarded>()
                .ToSequence<RecordAdWatchedCommand>("offered_booster")
                .ToSequence<GrantOfferedBoosterAdCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.BoosterOfferFinished);
            CommandBinder.Bind(_signals.Incoming.PurchaseClosed)
                .ToSequence<CloseBoosterOfferCommand>()
                .ToSequence<ResumePuzzleClockCommand>()
                .ToSequence<StartPuzzleClockCommand>();
            CommandBinder.Bind(_signals.Incoming.ResetLives)
                .ToSequence<ResetLivesCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceLivesCommand>()
                .ToSequence<ScheduleNotificationsCommand>();
            CommandBinder.Bind(_internalSignals.Tick).ToSequence<TickPuzzleCommand>();
            // Freeze Time could not be used while the clock was frozen; now it can again.
            CommandBinder.Bind(_internalSignals.ClockThawed).ToSequence<AnnounceBoostersCommand>();
            CommandBinder.Bind(_internalSignals.PayWin)
                .ToSequence<SubmitLevelScoreCommand>()
                .ToSequence<AddCoinsCommand>()
                .ToSequence<IAudioService.Commands.Play>(AudioCue.Coin)
                .ToSequence<ILocalSaveService.Commands.Save>(PROGRESS)
                .ToSequence<AnnounceBoostersCommand>()
                .ToSequence<AnnounceAdOffersCommand>()
                .ToSequence<AnnounceEventsCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.LevelWon);
        }

        public override void Setup()
        {
            base.Setup();
        }

        public override void Launch()
        {
            base.Launch();
            _internalSignals.ListenLive.Dispatch();
        }
        public override void DestroyContext()
        {
            if (_model != null) _model.IsTicking = false;
            base.DestroyContext();
        }
    }
}
