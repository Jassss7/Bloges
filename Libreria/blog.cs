using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria
{
   public class blog
    {
        public List<Persona> Persone { get; set; }

        public Post PiuLike()
        {
            Post Like = new Post();
            Like.MiPiace = 0;
            foreach (var p in Persone)
            {
                foreach (var P in p.Posti)
                {
                    if (Like.MiPiace <= P.MiPiace)
                    {
                        Like.MiPiace = P.MiPiace;
                    }
                }
            }
            return Like;
        }

        
    }
}
