using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class StreamingService
    {
        private string currentMovie;

        public void PlayMovie(string title)
        {
            currentMovie = title;
            Console.WriteLine($"Playing movie: {title}");
        }

        public void StopMovie()
        {
            Console.WriteLine($"Stopping movie: {currentMovie}");
            currentMovie = null;
        }
    }
}
