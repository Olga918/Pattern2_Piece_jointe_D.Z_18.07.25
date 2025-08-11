using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class HomeTheaterFacade
    {
        private readonly Projector projector;
        private readonly SoundSystem soundSystem;
        private readonly StreamingService streamingService;

        public HomeTheaterFacade(Projector projector, SoundSystem soundSystem, StreamingService streamingService)
        {
            this.projector = projector;
            this.soundSystem = soundSystem;
            this.streamingService = streamingService;
        }

        public void StartMovie(string title)
        {
            projector.TurnOn();
            soundSystem.SetVolume(50);
            streamingService.PlayMovie(title);
        }

        public void StopMovie()
        {
            streamingService.StopMovie();
            projector.TurnOff();
            soundSystem.Mute();
        }
    }
}
