using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.PetHomeModule.Models;

namespace Modules.PetHomeModule.Controllers
{
    /// <summary>The home opens: the levels won since last time fill the pet's empty bowls and make it happier.</summary>
    internal sealed class FeedPetHomeWinsCommand : Command
    {
        [Inject] private IPetHomeModel _model { get; set; }

        public override void Execute() => _model.FeedWins();
    }
}
