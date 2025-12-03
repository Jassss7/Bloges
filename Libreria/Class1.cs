namespace Libreria
{
    public class Persona

    {
        public string Nome { get; set; }
        public DateTime D { get; set; }
        public List<Post> Posti { get; set; }

    
        public Post PostPiuLike()
        {
            Post Like = new Post();
            Like.MiPiace = 0;
            foreach (Post p in Posti )
            {
                if (Like.MiPiace <= p.MiPiace)
                {
                    Like.MiPiace= p.MiPiace;
                }
            }
            return Like;

        }

        public float MediaPost()
        {
            float somma = 0;
            foreach (var p in Posti)
            {
                somma += p.MiPiace;
            }

            return somma / (float)Posti.Count;
        }


    }

    public class Post
    {
        public string Contatto { get; set; }
        public int MiPiace { get; set; }

        public int NonMiPiace { get; set; }
        public Post(string contatto,int piace , int nopiace)
        {
            contatto = Contatto;
            MiPiace = piace;
            NonMiPiace = nopiace;
        }
        public Post() { }
    }
}