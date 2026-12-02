using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.PetHomeModule.Models;

namespace Modules.PetHomeModule.Controllers
{
    /// <summary>A level was won: one more win waits for the pet, to be fed with when the home next opens.</summary>
    internal sealed class CountPetHomeWinCommand : Command
    {
        [Inject] private IPetHomeModel _model { get; set; }

        public override void Execute() => _model.CountWin();
    }
}
