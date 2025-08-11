using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class SoundSystem
    {
        public void SetVolume(int volume)
        {
            Console.WriteLine($"Volume set to {volume}");
        }

        public void Mute()
        {
            Console.WriteLine("Sound is muted");
        }
    }
}
